using System.Text;

namespace Ex03.GarageLogic
{
    public class Truck : Vehicle
    {
        private bool m_IsCarryingRefrigeratedGoods;
        private float m_CargoVolume;
        private static readonly Specification sr_Specification = new Specification(14, 29f, eFuelType.Soler,
            125f, 0);

        public Truck(string i_LicensePlate) : base(i_LicensePlate)
        {
        }

        public bool IsCarryingRefrigeratedGoods
        {
            get
            {
                return this.m_IsCarryingRefrigeratedGoods;
            }

            set
            {
                this.m_IsCarryingRefrigeratedGoods = value;
            }
        }

        public float CargoVolume
        {
            get
            {
                return this.m_CargoVolume;
            }

            set
            {
                this.m_CargoVolume = value;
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
            StringBuilder truckInfo = new StringBuilder();

            truckInfo.Append(base.ToString("Truck"));
            truckInfo.AppendLine("---------------------- other Details ----------------------");
            truckInfo.AppendLine($"Is Carry in Refrigerated Goods: {m_IsCarryingRefrigeratedGoods}");
            truckInfo.AppendLine($"Cargo Volumes: {m_CargoVolume}");
            truckInfo.AppendLine("=============================");

            return truckInfo.ToString();
        }
    }
}
