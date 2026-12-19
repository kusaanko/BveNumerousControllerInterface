using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Windows.Forms;
using LibUsbDotNet.Main;
using LibUsbDotNet;
using System.Threading;

namespace Kusaanko.Bvets.NumerousControllerInterface.Controller
{
    public class PS2DenshadeGoRyojo : NCIController
    {
        // https://traincontrollerdb.marcriera.cat/hardware/tcpp20014/
        private static int HORN_BUTTON = 0x1;
        private static int ANNOUNCE_BUTTON = 0x2;
        private static int CAMERA_BUTTON = 0x4;
        private static int RIGHT_DOORS_BUTTON = 0x8;
        private static int LEFT_DOORS_BUTTON = 0x10;
        private static int SELECT_BUTTON = 0x20;
        private static int START_BUTTON = 0x40;
        private UsbDevice _device;
        private UsbEndpointReader _reader;
        private int _power;
        private float _brake;
        private bool _brakeIsEmergency;
        private bool[] _buttons;
        private bool _loop;
        public static List<NCIController> Get()
        {
            List<NCIController> controllers = new List<NCIController>();
            foreach (UsbRegistry registry in UsbDevice.AllDevices)
            {
                if (registry.Vid == 0x0AE4 && registry.Pid == 0x0007) // Rev: 0100
                {
                    UsbDevice device;
                    if (registry.Open(out device))
                    {
                        IUsbDevice wholeUsbDevice = device as IUsbDevice;
                        if (!ReferenceEquals(wholeUsbDevice, null))
                        {
                            wholeUsbDevice.SetConfiguration(1);
                            wholeUsbDevice.ClaimInterface(0);
                        }
                        controllers.Add(new PS2DenshadeGoRyojo(device));
                        break;
                    }
                }
            }
            return controllers;
        }
        public PS2DenshadeGoRyojo(UsbDevice device)
        {
            this._device = device;
            _reader = device.OpenEndpointReader(ReadEndpointID.Ep01);
            _buttons = new bool[12];
            _loop = true;
            new Thread(() =>
            {
                try
                {
                    while (_loop)
                    {
                        byte[] buffer = new byte[8];
                        int len;
                        ErrorCode code = _reader.Read(buffer, 2000, out len);
                        if (code != ErrorCode.None) continue;
                        //力行
                        switch (buffer[1])
                        {
                            case 0x00:
                                _power = 0;
                                break;
                            case 0x3C:
                                _power = 1;
                                break;
                            case 0x78:
                                _power = 2;
                                break;
                            case 0xB4:
                                _power = 3;
                                break;
                            case 0xF0:
                                _power = 4;
                                break;
                        }
                        // 制動
                        // 0.0-1.0fに丸める。0x23がブレーキオフ、0xD6が常用最大。
                        // 0xD6と0xD7の値が安定しないので、0xD5–0xD6は読み取らないようにする。
                        // 0xD5未満の時は、ブレーキ値を更新しないことによって対応。
                        DecodeBrake(buffer[0], ref _brake, out _brakeIsEmergency);

                        // ボタン
                        int button = buffer[4];
                        _buttons[0] = (button & HORN_BUTTON) == HORN_BUTTON;
                        _buttons[1] = (button & ANNOUNCE_BUTTON) == ANNOUNCE_BUTTON;
                        _buttons[2] = (button & CAMERA_BUTTON) == CAMERA_BUTTON;
                        _buttons[3] = (button & RIGHT_DOORS_BUTTON) == RIGHT_DOORS_BUTTON;
                        _buttons[4] = (button & LEFT_DOORS_BUTTON) == LEFT_DOORS_BUTTON;
                        _buttons[5] = (button & SELECT_BUTTON) == SELECT_BUTTON;
                        _buttons[6] = (button & START_BUTTON) == START_BUTTON;
                        // ペダル
                        _buttons[7] = buffer[2] == 0x00;
                        // 十字キー
                        int pov = buffer[3];
                        _buttons[8] = pov == 0 || pov == 1 || pov == 7;
                        _buttons[9] = pov >= 1 && pov <= 3;
                        _buttons[10] = pov >= 3 && pov <= 5;
                        _buttons[11] = pov >= 5 && pov <= 7;
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message, "NumerousControllerInterface");
                }
                if (device.IsOpen)
                {
                    device.Close();
                }
            }).Start();
        }

        internal static void DecodeBrake(byte input, ref float brake, out bool emergency)
        {
            int raw = Math.Min(Math.Max(0x23, (int)input), 0xD6);
            if (raw < 0xD5)
            {
                brake = Math.Max(Math.Min((raw - 0x23) / (float)(0xD4 - 0x23), 1.0f), 0.0f);
            }
            emergency = input > 0xD6;
        }

        public override string[] GetButtonNames()
        {
            return new string[] { "Horn", "Announce", "Camera", "Right doors", "Left doors", "SELECT", "START", "Pedal", "Up", "Right", "Down", "Left" };
        }

        public override void Dispose()
        {
            _loop = false;
        }

        public override bool IsDisposed()
        {
            return !_loop;
        }

        public override int GetPowerCount()
        {
            return 4;
        }

        public override int GetPower()
        {
            return _power;
        }

        public override bool IsAnalogueBrake()
        {
            return true;
        }

        public override float GetAnalogueBrake()
        {
            return _brake;
        }

        public override bool IsAnalogueBrakeEmergency()
        {
            return _brakeIsEmergency;
        }

        public override bool[] GetButtons()
        {
            return _buttons;
        }

        public override string GetControllerType()
        {
            return "LibUsbDotNet VID:0x" + Convert.ToString(_device.UsbRegistryInfo.Vid, 16).ToUpper() + " PID:0x" + Convert.ToString(_device.UsbRegistryInfo.Pid, 16).ToUpper() + " Rev:" + _device.UsbRegistryInfo.Rev;
        }

        public override string GetName()
        {
            return "PS2 電車でGO!旅情編 コントローラー";
        }

        public override int[] GetSliders()
        {
            return null;
        }
    }
}
