using System;

namespace Ex03.GarageLogic
{
    public static class VehicleFactory
    {
        public static Vehicle CreateVehicle()
        {
            string licensePlate = (string)QuestionnaireManager.sr_GeneralQuestions["LicensePlate"].Answer;
            string vehicleType = QuestionnaireManager.sr_GeneralQuestions["VehicleType"].Answer.ToString();
            Vehicle baseVehicle = createSpecificVehicle(vehicleType, licensePlate);

            setSpecificVehicleProperties(baseVehicle, vehicleType);

            return baseVehicle;
        }

        private static Vehicle createSpecificVehicle(string i_VehicleType, string i_LicensePlate)
        {
            Vehicle specificVehicle;

            switch (i_VehicleType)
            {
                case "Motorcycle":
                    specificVehicle = new Motorcycle(i_LicensePlate);
                    break;
                case "Car":
                    specificVehicle = new Car(i_LicensePlate);
                    break;
                case "Truck":
                    specificVehicle = new Truck(i_LicensePlate);
                    break;
                default:
                    throw new ArgumentException($"Unknown vehicle type: {i_VehicleType}");
            }

            return specificVehicle;
        }

        private static void setSpecificVehicleProperties(Vehicle i_Vehicle, string I_VehicleType)
        {
            if (i_Vehicle is Motorcycle motorcycle)
            {
                motorcycle.ModelName = (string)QuestionnaireManager.sr_GeneralQuestions["ModelName"].Answer;
                motorcycle.Engine = createVehicleSpecificEngine(I_VehicleType);
                motorcycle.Wheels = createVehicleSpecificWheels(I_VehicleType);
                motorcycle.LicenseType = (eLicenseType)QuestionnaireManager.sr_SpecificQuestions["Motorcycle"]["LicenseType"].Answer;
                motorcycle.EngineVolume = (int)QuestionnaireManager.sr_SpecificQuestions["Motorcycle"]["EngineVolume"].Answer;
            }
            else if (i_Vehicle is Car car)
            {
                car.ModelName = (string)QuestionnaireManager.sr_GeneralQuestions["ModelName"].Answer;
                car.Engine = createVehicleSpecificEngine(I_VehicleType);
                car.Wheels = createVehicleSpecificWheels(I_VehicleType);
                car.CarColor = (eCarColor)QuestionnaireManager.sr_SpecificQuestions["Car"]["CarColor"].Answer;
                car.NumberOfDoors = (eCarNumberOfDoors)QuestionnaireManager.sr_SpecificQuestions["Car"]["NumberOfDoors"].Answer;
            }
            else if (i_Vehicle is Truck truck)
            {
                truck.ModelName = (string)QuestionnaireManager.sr_GeneralQuestions["ModelName"].Answer;
                truck.Engine = createVehicleSpecificEngine(I_VehicleType);
                truck.Wheels = createVehicleSpecificWheels(I_VehicleType);
                truck.IsCarryingRefrigeratedGoods = (bool)QuestionnaireManager.sr_SpecificQuestions["Truck"]["IsCarryingRefrigeratedGoods"].Answer;
                truck.CargoVolume = (float)QuestionnaireManager.sr_SpecificQuestions["Truck"]["CargoVolume"].Answer;
            }
            else
            {
                throw new ArgumentException($"Unknown vehicle type: {I_VehicleType}");
            }
        }

        private static Wheel[] createVehicleSpecificWheels(string i_VehicleType)
        {
            Wheel[] specificWheels = null;

            switch (i_VehicleType)
            {
                case "Motorcycle":
                    specificWheels = createWheels(Motorcycle.Specification.MaxAirPressure, Motorcycle.Specification.NumberOfWheels);
                    break;
                case "Car":
                    specificWheels = createWheels(Car.Specification.MaxAirPressure, Car.Specification.NumberOfWheels);
                    break;
                case "Truck":
                    specificWheels = createWheels(Truck.Specification.MaxAirPressure, Truck.Specification.NumberOfWheels);
                    break;
                default:
                    throw new ArgumentException($"Unknown vehicle type: {i_VehicleType}");
            }

            return specificWheels;
        }
        private static Wheel[] createWheels(float i_WheelMaxAirPressure, int i_NumberOfWheels)
        {
            Wheel[] wheel = new Wheel[i_NumberOfWheels];

            for (int i = 0; i < i_NumberOfWheels; i++)
            {
                wheel[i] = new Wheel(i_WheelMaxAirPressure);
            }

            return wheel;
        }

        private static Engine createVehicleSpecificEngine(string i_vehicleType)
        {
            Engine SpecificEngine = null;

            switch (i_vehicleType)
            {
                case "Motorcycle":
                    SpecificEngine = createEngine("Motorcycle", Motorcycle.Specification.FuelType,
                        Motorcycle.Specification.MaxLiterFuelTank, Motorcycle.Specification.MaxBatteryTime);
                    break;
                case "Car":
                    SpecificEngine = createEngine("Car", Car.Specification.FuelType, Car.Specification.MaxLiterFuelTank,
                        Car.Specification.MaxBatteryTime);
                    break;
                case "Truck":
                    SpecificEngine = createEngine("Truck", Truck.Specification.FuelType, Truck.Specification.MaxLiterFuelTank,
                        Truck.Specification.MaxBatteryTime);
                    break;
                default:
                    throw new ArgumentException($"Unknown vehicle type: {i_vehicleType}");
            }

            return SpecificEngine;
        }

        private static Engine createEngine(string i_VehicleType, eFuelType i_FuelType, float i_MaxLiterFuelTank, float i_MaxBatteryTime)
        {
            Engine engine = null;
            float remainingEnergyPercent = (float)QuestionnaireManager.sr_GeneralQuestions["RemainingEnergyPercent"].Answer;
            eEngineType engineType = (eEngineType)QuestionnaireManager.sr_GeneralQuestions["EngineType"].Answer;

            if (engineType == eEngineType.Fuel)
            {
                engine = new Fuel(i_FuelType, remainingEnergyPercent, i_MaxLiterFuelTank);
            }
            else if (engineType == eEngineType.Electric)
            {
                engine = new Electric(remainingEnergyPercent, i_MaxBatteryTime);
            }

            return engine;
        }
    }
}
