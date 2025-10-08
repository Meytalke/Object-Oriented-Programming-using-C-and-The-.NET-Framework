namespace Ex03.GarageLogic
{
    public abstract class Engine
    {
        protected float m_RemainingEnergyPercent;
        protected readonly float r_MaxEnergy;

        public Engine(float i_RemainingEnergyPercent, float i_MaxEnergy)
        {
            this.m_RemainingEnergyPercent = i_RemainingEnergyPercent;
            this.r_MaxEnergy = i_MaxEnergy;
        }

        public float RemainingEnergyPercent
        {
            get
            {
                return this.m_RemainingEnergyPercent;
            }

            set
            {
                this.m_RemainingEnergyPercent = value;
            }
        }

        public float MaxEnergy
        {
            get
            {
                return this.r_MaxEnergy;
            }
        }

        public abstract void RefillEnergy(float i_EnergyToAdd, eFuelType? i_FuelType);

        public abstract string ToString();
    }
}
