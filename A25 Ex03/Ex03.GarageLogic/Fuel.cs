using System;
using System.Text;

namespace Ex03.GarageLogic
{
    public class Fuel : Engine
    {
        private readonly eFuelType r_FuelType;

        public Fuel(eFuelType i_FuelType, float i_RemainingEnergyPercent, float i_MaxEnergy)
            : base(i_RemainingEnergyPercent, i_MaxEnergy)
        {
            this.r_FuelType = i_FuelType;
        }

        public eFuelType FuelType
        {
            get
            {
                return this.r_FuelType;
            }
        }

        public override void RefillEnergy(float i_EnergyToAdd, eFuelType? i_FuelType)
        {
            float energyToAddInPercent = (i_EnergyToAdd * 100) / this.r_MaxEnergy;

            if (i_FuelType != this.r_FuelType)
            {
                throw new ArgumentException("Fuel type does not match the vehicle's fuel type.");
            }

            if (this.m_RemainingEnergyPercent + energyToAddInPercent <= 100)
            {
                this.m_RemainingEnergyPercent += energyToAddInPercent;
            }
            else
            {
                throw new ValueOutOfRangeException(0, this.r_MaxEnergy - (this.m_RemainingEnergyPercent * this.r_MaxEnergy) / 100);
            }
        }

        public override string ToString()
        {
            StringBuilder fuelInfo = new StringBuilder();

            fuelInfo.AppendLine("------------------- Fuel Engine Details -------------------");
            fuelInfo.AppendLine($"Fuel Type                    : {r_FuelType}");
            fuelInfo.AppendLine($"Max Fuel Capacity (in liters): {this.r_MaxEnergy}");
            fuelInfo.AppendLine($"Remaining liters(%)          : {this.m_RemainingEnergyPercent}%");

            return fuelInfo.ToString();
        }
    }
}
