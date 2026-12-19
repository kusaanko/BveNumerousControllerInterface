using System;

namespace Kusaanko.Bvets.NumerousControllerInterface.Controller
{
    internal static class RyojoBrakeDecoder
    {
        private const int Release = 0x23;
        private const int FullService = 0xD3;
        private const int Emergency = 0xD7;

        internal static void Decode(byte input, ref float brake, ref bool emergency)
        {
            if (input >= Emergency)
            {
                emergency = true;
            }
            else if (input <= FullService)
            {
                emergency = false;
                brake = Math.Max(0.0f, Math.Min(1.0f, (input - Release) / (float)(FullService - Release)));
            }
            // 0xD4～0xD6 は、常用・非常の状態と常用入力値を維持する。
        }
    }
}
