using System.Text;

namespace Ex03.GarageLogic
{
    public class Motorcycle : Vehicle
    {
        private eLicenseType m_LicenseType;
        private int m_EngineVolume;
        private static readonly Specification sr_Specification = new Specification(2, 32f, eFuelType.Octan98,
            6.2f, 2.9f);

        public Motorcycle(string i_LicensePlate) : base(i_LicensePlate)
        {
        }

        public eLicenseType LicenseType
        {
            get
            {
                return this.m_LicenseType;
            }

            set
            {
                this.m_LicenseType = value;
            }
        }

        public int EngineVolume
        {
            get
            {
                return this.m_EngineVolume;
            }

            set
            {
                this.m_EngineVolume = value;
            }
        }

        public static Specification Specification
        {
            get
            {
                return sr_Specification;
            }
        }

        public override string ToString()
        {
            StringBuilder motorcycleInfo = new StringBuilder();

            motorcycleInfo.Append(base.ToString("Motorcycle"));
            motorcycleInfo.AppendLine("---------------------- other Details ----------------------");
            motorcycleInfo.AppendLine($"License Type: {m_LicenseType}");
            motorcycleInfo.AppendLine($"Engine Volume: {m_EngineVolume}");
            motorcycleInfo.AppendLine("=============================");

            return motorcycleInfo.ToString();

        }
    }
}
