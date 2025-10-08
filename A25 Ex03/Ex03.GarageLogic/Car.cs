using System.Text;

namespace Ex03.GarageLogic
{
    public class Car : Vehicle
    {
        private eCarColor m_CarColor;
        private eCarNumberOfDoors m_NumberOfDoors;
        private static readonly Specification sr_Specification = new Specification(5, 34f, eFuelType.Octan95,
            52f, 5.4f);

        public Car(string i_LicensePlate) : base(i_LicensePlate)
        {
        }

        public eCarColor CarColor
        {
            get
            {
                return m_CarColor;
            }

            set
            {
                this.m_CarColor = value;
            }
        }

        public eCarNumberOfDoors NumberOfDoors
        {
            get
            {
                return m_NumberOfDoors;
            }

            set
            {
                this.m_NumberOfDoors = value;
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
            StringBuilder carInfo = new StringBuilder();

            carInfo.Append(base.ToString("Car"));
            carInfo.AppendLine("---------------------- other Details ----------------------");
            carInfo.AppendLine($"Color          : {m_CarColor}");
            carInfo.AppendLine($"Number of Doors: {m_NumberOfDoors}");
            carInfo.AppendLine("=============================");

            return carInfo.ToString();
        }
    }
}
