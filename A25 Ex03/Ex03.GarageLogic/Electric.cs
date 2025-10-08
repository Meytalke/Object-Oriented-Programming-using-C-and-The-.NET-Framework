using System.Text;

namespace Ex03.GarageLogic
{
    public class Electric : Engine
    {
        public Electric(float i_RemainingEnergyPercent, float i_MaxEnergy)
            : base(i_RemainingEnergyPercent, i_MaxEnergy)
        {
        }

        public override void RefillEnergy(float i_EnergyToAddInMinutes, eFuelType? i_FuelType)
        {
            float energyToAddInHours = i_EnergyToAddInMinutes / 60f;
            float energyToAddInPercent = (energyToAddInHours * 100) / this.r_MaxEnergy;

            if (this.m_RemainingEnergyPercent + energyToAddInPercent <= 100)
            {
                this.m_RemainingEnergyPercent += energyToAddInPercent;
            }
            else
            {
                float remainingEnergyInMinutes = ((100 - this.m_RemainingEnergyPercent) * this.r_MaxEnergy) / 100 * 60;

                throw new ValueOutOfRangeException(0, remainingEnergyInMinutes);
            }
        }

        public override string ToString()
        {
            StringBuilder electricInfo = new StringBuilder();

            electricInfo.AppendLine("------------------ Electric Engine Details ------------------");
            electricInfo.AppendLine($"Maximum Battery Capacity : {r_MaxEnergy} kWh");
            electricInfo.AppendLine($"Remaining Battery (%)    : {m_RemainingEnergyPercent}%");

            return electricInfo.ToString();
        }
    }
}
