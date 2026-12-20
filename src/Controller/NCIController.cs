using System;
using System.Collections.Generic;

namespace Kusaanko.Bvets.NumerousControllerInterface.Controller
{
    public abstract class NCIController : IDisposable
    {
        public enum Reverser
        {
            CENTER,
            FORWARD,
            BACKWARD,
        }
        public static int DEFAULT_SLIDER_MIN_VALUE { get => -1000; }
        public static int DEFAULT_SLIDER_MAX_VALUE { get => 1000; }
        public abstract bool[] GetButtons();
        public abstract int[] GetSliders();
        public abstract string GetName();
        public abstract string GetControllerType();

        public bool[] GetButtonsSafe()
        {
            if(!IsDisposed())
            {
                return GetButtons();
            }
            return new bool[0];
        }

        public int[] GetSlidersSafe()
        {
            if (!IsDisposed())
            {
                return GetSliders();
            }
            return new int[0];
        }

        public virtual int GetSliderMinValue()
        {
            return DEFAULT_SLIDER_MIN_VALUE;
        }
        public virtual int GetSliderMaxValue()
        {
            return DEFAULT_SLIDER_MAX_VALUE;
        }

        /// <summary>
        /// ブレーキがアナログ入力かどうかを返します。アナログ入力のブレーキの場合、GetBrake()は常に0を返します。GetAnalogueBrake()の値を使用してください。
        /// </summary>
        /// <returns></returns>
        public virtual bool IsAnalogueBrake()
        {
            return false;
        }

        /// <summary>
        /// アナログ入力のブレーキ位置を取得します。IsAnalogueBrakeがtrueのときのみ有効です。
        /// </summary>
        /// <returns>ブレーキハンドルの位置。通常は減圧側が0、常用最大側が1です。別の範囲を返す場合は入力範囲もオーバーライドしてください。</returns>
        public virtual float GetAnalogueBrake()
        {
            return 0.0f;
        }

        internal virtual float GetLegacyBrakeMinimum() { return GetAnalogueBrakeMinimum(); }
        internal virtual float GetLegacyBrakeMaximum() { return GetAnalogueBrakeMaximum(); }

        /// <summary>アナログ入力の減圧側の端。既存プラグインの互換値は0です。</summary>
        public virtual float GetAnalogueBrakeMinimum() { return 0.0f; }

        /// <summary>アナログ入力の常用最大側の端。既存プラグインの互換値は1です。</summary>
        public virtual float GetAnalogueBrakeMaximum() { return 1.0f; }

        /// <summary>
        /// アナログ入力時のブレーキが今非常ブレーキであるかどうかを取得します。IsAnalogueBrakeがtrueのときのみ有効です。
        /// </summary>
        /// <returns>trueなら非常ブレーキ、falseなら常用ブレーキまたは切。</returns>
        public virtual bool IsAnalogueBrakeEmergency()
        {
            return false;
        }

        public virtual int GetPowerCount()
        {
            return 0;
        }

        public virtual int GetPower()
        {
            return 0;
        }

        public virtual int GetBrakeCount()
        {
            return 0;
        }

        public virtual int GetBrake()
        {
            return 0;
        }

        public virtual bool HasReverser()
        {
            return false;
        }

        public virtual Reverser GetReverser()
        {
            return Reverser.CENTER;
        }

        public virtual string[] GetButtonNames()
        {
            return new string[0];
        }
        public virtual bool HasOutputs()
        {
            return false;
        }

        public virtual Dictionary<string, OutputType> GetOutputs()
        {
            return null;
        }

        public virtual Dictionary<string, OutputHint> GetOutputHints()
        {
            return null;
        }

        public virtual void SetOutput(string key, object value)
        {

        }

        public virtual void SendOutput()
        {

        }

        public abstract void Dispose();

        public abstract bool IsDisposed();
    }

    public enum OutputHint
    {
        SpeedMeter,
        PowerNotch,
        BrakeNotch,
        ATC,
        DoorLamp,
    }

    public enum OutputType
    {
        Bool,
        Int,
        Double,
        String,
    }
}
