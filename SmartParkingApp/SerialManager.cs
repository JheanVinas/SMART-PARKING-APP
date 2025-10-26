using System;
using System.IO.Ports;

namespace SmartParkingApp
{
    public class SerialManager
    {
        private static SerialManager _instance;
        public SerialPort Port { get; private set; }

        private SerialManager()
        {
            Port = new SerialPort("COM3", 9600);
        }

        public static SerialManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new SerialManager();
                return _instance;
            }
        }

        public void OpenPort()
        {
            if (!Port.IsOpen)
                Port.Open();
        }

        public void ClosePort()
        {
            if (Port.IsOpen)
                Port.Close();
        }

        public void Send(string message)
        {
            if (Port.IsOpen)
                Port.WriteLine(message);
        }
    }
}
