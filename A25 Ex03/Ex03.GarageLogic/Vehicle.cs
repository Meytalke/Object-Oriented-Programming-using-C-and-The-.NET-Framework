using System.Text;

namespace Ex03.GarageLogic
{
    public abstract class Vehicle
    {
        private string m_ModelName;
        private readonly string r_LicenseNumber;
        private Engine m_Engine;
        private Wheel[] m_Wheels;

        public Vehicle(string i_LicenseNumber)
        {
            this.r_LicenseNumber = i_LicenseNumber;
        }

        public string ModelName
        {
            get
            {
                return this.m_ModelName;
            }

            set
            {
                this.m_ModelName = value;
            }
        }

        public string LicenseNumber
        {
            get
            {
                return this.r_LicenseNumber;
            }
        }

        public Engine Engine
        {
            get
            {
                return this.m_Engine;
            }

            set
            {
                this.m_Engine = value;
            }
        }

        public Wheel[] Wheels
        {
            get
            {
                return this.m_Wheels;
            }

            set
            {
                this.m_Wheels = value;
            }
        }

        public abstract string ToString();

        public string ToString(string i_TypeVehicle)
        {
            StringBuilder vehicleInfo = new StringBuilder();

            vehicleInfo.AppendLine($"===== {i_TypeVehicle} Information =====");
            vehicleInfo.AppendLine($"Model Name      : {m_ModelName}");
            vehicleInfo.AppendLine($"License Number  : {r_LicenseNumber}");
            vehicleInfo.AppendLine();
            vehicleInfo.AppendLine(m_Engine.ToString());
            vehicleInfo.AppendLine();
            vehicleInfo.AppendLine("---------------------- Wheels Details ----------------------");
            vehicleInfo.AppendLine("Manufacturer         | Current Air Pressure  | Max Air Pressure ");
            vehicleInfo.AppendLine("------------------------------------------------------------");
            for (int i = 0; i < m_Wheels.Length; i++)
            {
                vehicleInfo.AppendLine(m_Wheels[i].ToString());
            }

            return vehicleInfo.ToString();
        }
    }
}
