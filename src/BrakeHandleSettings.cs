using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Kusaanko.Bvets.NumerousControllerInterface
{
    internal static class BrakeInputScale
    {
        internal static bool TryNormalize(double value, double minimum, double maximum, out double normalized)
        {
            normalized = 0;
            if (double.IsNaN(value) || double.IsInfinity(value) || double.IsNaN(minimum) || double.IsInfinity(minimum) ||
                double.IsNaN(maximum) || double.IsInfinity(maximum) || minimum >= maximum || value < minimum || value > maximum) return false;
            normalized = (value - minimum) / (maximum - minimum);
            return true;
        }
        internal static double ToInput(double normalized, double minimum, double maximum)
        {
            return minimum + normalized * (maximum - minimum);
        }
    }
    public enum BrakeHandleMode { Existing, Angle, ManualLap }

    [DataContract]
    public sealed class BrakeAngleProfile
    {
        [DataMember] public string Name;
        // 空の場合は、切位置からMaximumAngleまでを車両の段数に応じて均等に分割する。
        [DataMember] public List<double> Thresholds = new List<double>();
        [DataMember] public double MaximumAngle;
        [DataMember] public bool UsesInputAngles;
        [DataMember] public bool UsesPositions;

        public BrakeAngleProfile Clone()
        {
            return new BrakeAngleProfile { Name = Name, MaximumAngle = MaximumAngle, UsesInputAngles = UsesInputAngles, UsesPositions = UsesPositions,
                Thresholds = Thresholds == null ? new List<double>() : new List<double>(Thresholds) };
        }

        public bool IsValid(int serviceNotches, double releaseAngle)
        {
            if (serviceNotches < 1 || !UsesPositions || double.IsNaN(releaseAngle) || double.IsInfinity(releaseAngle) ||
                double.IsNaN(MaximumAngle) || double.IsInfinity(MaximumAngle) || MaximumAngle > 360 || MaximumAngle < -360) return false;
            if (Thresholds == null || Thresholds.Count == 0) return MaximumAngle > releaseAngle;
            if (Thresholds.Count != serviceNotches) return false;
            double previous = double.NegativeInfinity;
            foreach (double threshold in Thresholds)
            {
                if (double.IsNaN(threshold) || threshold < -360 || threshold <= previous || threshold > MaximumAngle) return false;
                previous = threshold;
            }
            return true;
        }

        public double GetThreshold(int notch, int serviceNotches, double releaseAngle)
        {
            return Thresholds != null && Thresholds.Count > 0 ? Thresholds[notch - 1]
                : releaseAngle + (MaximumAngle - releaseAngle) * notch / serviceNotches;
        }
    }

    [DataContract]
    public sealed class BrakeHandleSettings
    {
        [DataMember] public BrakeHandleMode Mode;
        [DataMember] public bool AskAtStart;
        [DataMember] public List<BrakeAngleProfile> Profiles;
        [DataMember] public int SelectedProfile;
        // 保存値は入力範囲を0～1に正規化した値。UIはコントローラーの入力値で表示する。
        [DataMember] public double ReleasePosition;
        [DataMember] public double FullServicePosition;
        [DataMember] public double HoldPosition;
        [DataMember] public double HoldDeadZone;
        [DataMember] public double ApplyRate;
        [DataMember] public double ReleaseRate;

        public static BrakeHandleSettings CreateDefault()
        {
            return new BrakeHandleSettings { Mode = BrakeHandleMode.Existing, AskAtStart = false,
                Profiles = new List<BrakeAngleProfile> {
                    new BrakeAngleProfile { Name = "汎用：0.3333", MaximumAngle = 1.0 / 3.0, UsesPositions = true },
                    new BrakeAngleProfile { Name = "汎用：0.4", MaximumAngle = 0.4, UsesPositions = true } },
                ReleasePosition = 0, FullServicePosition = 1, HoldPosition = 0.45,
                HoldDeadZone = 0.20, ApplyRate = 0.2, ReleaseRate = 0.2 };
        }

        public BrakeHandleSettings Clone()
        {
            BrakeHandleSettings result = (BrakeHandleSettings)MemberwiseClone();
            result.Profiles = new List<BrakeAngleProfile>();
            if (Profiles != null) foreach (BrakeAngleProfile profile in Profiles) result.Profiles.Add(profile.Clone());
            return result;
        }

        internal void ConvertLegacyAngles(double minimum, double maximum)
        {
            if (Profiles == null || double.IsNaN(minimum) || double.IsInfinity(minimum) || double.IsNaN(maximum) ||
                double.IsInfinity(maximum) || minimum >= maximum || double.IsNaN(ReleasePosition) ||
                double.IsNaN(FullServicePosition) || ReleasePosition < 0 || FullServicePosition > 1 ||
                ReleasePosition >= FullServicePosition) return;
            foreach (BrakeAngleProfile profile in Profiles)
            {
                if (profile == null || profile.UsesPositions) continue;
                double previousMaximum = profile.MaximumAngle;
                if (!profile.UsesInputAngles && (double.IsNaN(previousMaximum) || double.IsInfinity(previousMaximum) || previousMaximum <= 0)) continue;
                if (profile.Thresholds != null)
                    for (int i = 0; i < profile.Thresholds.Count; i++)
                        profile.Thresholds[i] = profile.UsesInputAngles
                            ? (profile.Thresholds[i] - minimum) / (maximum - minimum)
                            : ReleasePosition + (FullServicePosition - ReleasePosition) * profile.Thresholds[i] / previousMaximum;
                profile.MaximumAngle = profile.UsesInputAngles
                    ? (previousMaximum - minimum) / (maximum - minimum) : FullServicePosition;
                profile.UsesPositions = true;
            }
        }

        internal static BrakeHandleSettings UpdateSession(BrakeHandleSettings active, BrakeHandleSettings before, BrakeHandleSettings after)
        {
            if (after == null) return null;
            BrakeHandleSettings updated = after.Clone();
            if (active != null && before != null)
            {
                // 今回のみ選択した方式は、設定画面でデフォルトを変更しない限り維持する。
                if (before.Mode == after.Mode) updated.Mode = active.Mode;
                if (before.SelectedProfile == after.SelectedProfile && active.SelectedProfile >= 0 &&
                    active.SelectedProfile < updated.Profiles.Count) updated.SelectedProfile = active.SelectedProfile;
            }
            return updated;
        }
    }

    // 時間依存の状態は運転更新ごとに1回だけ進める。
    internal sealed class BrakeHandleState
    {
        private double _demand;
        public void Reset(double demand) { _demand = Math.Max(0, Math.Min(1, demand)); }

        public int Update(BrakeHandleSettings settings, double inputAngle, bool emergency, int maximum, double seconds, double inputMinimum, double inputMaximum)
        {
            if (maximum < 1) return 0;
            if (emergency) { _demand = 1; return maximum; }
            double position;
            if (!BrakeInputScale.TryNormalize(inputAngle, inputMinimum, inputMaximum, out position)) return maximum;
            int service = maximum - 1;
            if (service < 1) return 0;
            if (settings.Mode == BrakeHandleMode.ManualLap)
            {
                double difference = position - settings.HoldPosition;
                if (difference > settings.HoldDeadZone) _demand += settings.ApplyRate * Math.Max(0, seconds);
                else if (difference < -settings.HoldDeadZone) _demand -= settings.ReleaseRate * Math.Max(0, seconds);
                _demand = Math.Max(0, Math.Min(1, _demand));
                return Math.Min(service, (int)Math.Floor(_demand * (service + 1)));
            }
            if (settings.Mode == BrakeHandleMode.Angle && settings.Profiles != null &&
                settings.SelectedProfile >= 0 && settings.SelectedProfile < settings.Profiles.Count)
            {
                BrakeAngleProfile profile = settings.Profiles[settings.SelectedProfile];
                double release = settings.ReleasePosition;
                if (profile != null && profile.IsValid(service, release))
                {
                    int notch = 0;
                    while (notch < service && position >= profile.GetThreshold(notch + 1, service, release)) notch++;
                    return notch;
                }
            }
            // 旧バージョンとの互換、および無効な設定のフォールバック。
            return Math.Max(0, Math.Min(service, (int)(position * maximum)));
        }
    }
}
