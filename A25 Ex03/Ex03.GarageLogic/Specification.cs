namespace Ex03.GarageLogic
{
    public struct Specification
    {
        private readonly int r_NumberOfWheels;
        private readonly float r_MaxAirPressure;
        private readonly eFuelType r_FuelType;
        private readonly float r_MaxLiterFuelTank;
        private readonly float r_MaxBatteryTime;

        public Specification(int i_NumberOfWheels, float i_MaxAirPressure,
            eFuelType i_FuelType, float i_MaxLiterFuelTank, float i_MaxBatteryTime)
        {
            this.r_NumberOfWheels = i_NumberOfWheels;
            this.r_MaxAirPressure = i_MaxAirPressure;
            this.r_FuelType = i_FuelType;
            this.r_MaxLiterFuelTank = i_MaxLiterFuelTank;
            this.r_MaxBatteryTime = i_MaxBatteryTime;
        }

        public int NumberOfWheels
        {
            get
            {
                return this.r_NumberOfWheels;
            }
        }

        public float MaxAirPressure
        {
            get
            {
                return this.r_MaxAirPressure;
            }
        }

        public eFuelType FuelType
        {
            get
            {
                return this.r_FuelType;
            }
        }

        public float MaxLiterFuelTank
        {
            get
            {
                return this.r_MaxLiterFuelTank;
            }
        }

        public float MaxBatteryTime
        {
            get
            {
                return this.r_MaxBatteryTime;
            }
        }
    }
}
