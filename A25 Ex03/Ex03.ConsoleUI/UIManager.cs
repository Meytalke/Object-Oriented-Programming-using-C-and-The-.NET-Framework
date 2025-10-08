using System;
using Ex03.GarageLogic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Ex03.ConsoleUI
{
    public class UIManager
    {
        private Garage m_Garage = new Garage();

        public void RunGarageSystem()
        {
            Console.WriteLine("Welcome to the Garage!");
            int userInput;

            do
            {
                printOptions();
                userInput = (int)validateInputByType(Console.ReadLine(), typeof(int), 0, 7);
                Console.Clear();
                handleUserChoice(userInput);

            } while (userInput != 0);

            Console.WriteLine("Thank you for using the Garage System!");
            Thread.Sleep(1000);
        }

        private void printOptions()
        {
            Console.WriteLine(@"Take a look at the options below and choose what you'd like to do (or 0 to exit):
1) Insert a new vehicle
2) Display all vehicles license plate
3) Changing the vehicle's status
4) Inflating tires
5) Refueling the vehicle
6) Charging an electric vehicle
7) Displaying vehicle details");
        }

        private void handleUserChoice(int i_UserInput)
        {
            switch (i_UserInput)
            {
                case 1:
                    insertANewVehicle();
                    break;
                case 2:
                    displayAllVehiclesLicensePlate();
                    break;
                case 3:
                    changingTheVehicleStatus();
                    break;
                case 4:
                    inflatingTires();
                    break;
                case 5:
                    refuelingTheVehicle();
                    break;
                case 6:
                    chargingAnElectricVehicle();
                    break;
                case 7:
                    displayingVehicleDetails();
                    break;
            }
        }

        private object validateInputByType(string i_Input, Type i_ExpectedType, object i_Min = null, object i_Max = null,
            eStringConstraints i_Constraints = eStringConstraints.NoStringConstraints, List<string> i_AllowedValues = null)
        {
            object returnInput = null;

            while (returnInput == null)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(i_Input))
                    {
                        throw new FormatException("Input cannot be empty or whitespace.");
                    }

                    if (i_ExpectedType == typeof(int))
                    {
                        returnInput = validateInt(i_Input, i_Min, i_Max);
                    }
                    else if (i_ExpectedType == typeof(float))
                    {
                        returnInput = validateFloat(i_Input, i_Min, i_Max);
                    }
                    else if (i_ExpectedType == typeof(string))
                    {
                        returnInput = validateString(i_Input, i_Min, i_Max, i_Constraints, i_AllowedValues);
                    }
                    else if (i_ExpectedType == typeof(bool))
                    {
                        returnInput = validateBool(i_Input, i_Min, i_Max);
                    }
                    else if (i_ExpectedType.IsEnum)
                    {
                        returnInput = validateEnum(i_Input, i_Min, i_Max, i_ExpectedType);
                    }
                    else
                    {
                        throw new ArgumentException("Unsupported type for validation.");
                    }
                }
                catch (FormatException fe)
                {
                    Console.Write($"Format Error: {fe.Message} Please try again: ");
                    i_Input = Console.ReadLine();
                }
                catch (ValueOutOfRangeException vore)
                {
                    Console.Write($"Range Error: {vore.Message} Please try again: ");
                    i_Input = Console.ReadLine();
                }
                catch (ArgumentException ae)
                {
                    Console.Write($"Error: {ae.Message} Please try again: ");
                    i_Input = Console.ReadLine();
                }
            }

            return returnInput;
        }

        private object validateInt(string i_Input, object i_Min, object i_Max)
        {
            if (!int.TryParse(i_Input, out int intValue))
            {
                throw new FormatException("Input is not a valid integer.");
            }

            if ((i_Min != null && intValue < (int)i_Min) || (i_Max != null && intValue > (int)i_Max))
            {
                throw new ValueOutOfRangeException((int)i_Min, (int)i_Max);
            }

            return intValue;
        }

        private object validateFloat(string i_Input, object i_Min, object i_Max)
        {
            if (!float.TryParse(i_Input, out float floatValue))
            {
                throw new FormatException("Input is not a valid float.");
            }

            if ((i_Min != null && floatValue < (float)i_Min) || (i_Max != null && floatValue > (float)i_Max))
            {
                throw new ValueOutOfRangeException((float)i_Min, (float)i_Max);
            }

            return floatValue;
        }

        private object validateString(string i_Input, object i_Min, object i_Max, eStringConstraints i_Constraints,
            List<string> i_AllowedValues)
        {
            if (i_Constraints != eStringConstraints.NoStringConstraints)
            {
                validateStringConstraints(i_Input, i_Constraints);
                if (i_Constraints == eStringConstraints.MustBeInList)
                {
                    if (!int.TryParse(i_Input, out int intValue) || intValue < 1 || intValue > i_AllowedValues.Count)
                    {
                        throw new ValueOutOfRangeException(1, i_AllowedValues.Count);
                    }

                    i_Input = i_AllowedValues[intValue - 1];
                }
            }

            if ((i_Min != null && i_Input.Length < (int)i_Min) || (i_Max != null && i_Input.Length > (int)i_Max))
            {
                throw new ValueOutOfRangeException((int)i_Min, (int)i_Max);
            }

            return i_Input;
        }

        private object validateBool(string i_Input, object i_Min, object i_Max)
        {
            if (!int.TryParse(i_Input, out int boolValue))
            {
                throw new FormatException("Input is not a valid int.");
            }

            if (boolValue < (int)i_Min || (i_Max != null && boolValue > (int)i_Max))
            {
                throw new ValueOutOfRangeException((int)i_Min, (int)i_Max);
            }

            return boolValue == 1;
        }

        private object validateEnum(string i_Input, object i_Min, object i_Max, Type i_ExpectedType)
        {
            Array enumValues = Enum.GetValues(i_ExpectedType);

            if (!int.TryParse(i_Input, out int enumIndex))
            {
                throw new FormatException("Input is not a valid int.");
            }

            if (enumIndex < (int)i_Min || (i_Max != null && enumIndex > (int)i_Max))
            {
                throw new ValueOutOfRangeException((int)i_Min, (int)i_Max);
            }

            return enumValues.GetValue(enumIndex - 1);
        }

        private void validateStringConstraints(string i_Input, eStringConstraints i_Constraints)
        {
            switch (i_Constraints)
            {
                case eStringConstraints.MustBeInList:
                case eStringConstraints.MustIncludeOnlyDigits:
                    if (!i_Input.All(char.IsDigit))
                    {
                        throw new FormatException("Must include only digits.");
                    }
                    break;
                case eStringConstraints.MustIncludeOnlyLetter:
                    if (!i_Input.All(char.IsLetter))
                    {
                        throw new FormatException("Must include only letters.");
                    }
                    break;
                case eStringConstraints.MustIncludeOnlyLetterOrDigits:
                    if (!i_Input.All(char.IsLetterOrDigit))
                    {
                        throw new FormatException("Must include only letters or digits.");
                    }
                    break;
            }
        }

        private void insertANewVehicle()
        {
            Client newClient = createNewClient();

            if (newClient.VehicleClient != null)
            {
                m_Garage.AddClient(newClient.VehicleClient.LicenseNumber, newClient);
                displayMessage("The vehicle has been successfully added to the system.", "Success");
            }

            QuestionnaireManager.ClearAnswers();
        }

        private Client createNewClient()
        {
            Console.Write("Please enter the client name: ");
            string clientName = (string)validateInputByType(Console.ReadLine(), typeof(string), 1, 30, eStringConstraints.MustIncludeOnlyLetter);

            Console.Write("Please enter the client phone number: ");
            string clientPhone = (string)validateInputByType(Console.ReadLine(), typeof(string), 1, 20, eStringConstraints.MustIncludeOnlyDigits);

            Vehicle clientVehicle = createNewVehicle();

            return new Client(clientName, clientPhone, clientVehicle);
        }

        private Vehicle createNewVehicle()
        {
            Vehicle newVehicle = null;

            try
            {
                foreach (KeyValuePair<string, Question> valuePair in QuestionnaireManager.sr_GeneralQuestions)
                {
                    if (valuePair.Key.Contains("Wheel"))
                    {
                        continue;
                    }

                    Console.Write(valuePair.Value.Text);
                    object validatedInput = validateInputByType(Console.ReadLine(), valuePair.Value.ExpectedValueType,
                        valuePair.Value.MinValue, valuePair.Value.MaxValue, valuePair.Value.Constraints, valuePair.Value.AllowedValues);

                    if (valuePair.Key == "LicensePlate" && m_Garage.SearchVehicle((string)validatedInput) != null)
                    {
                        Console.Clear();
                        m_Garage.ChangeVehicleStatus((string)validatedInput, eVehicleStatus.InRepair);
                        throw new ArgumentException("The License Plate has already in the garage, its status is changed to inReapir\n");
                    }

                    valuePair.Value.Answer = validatedInput;
                    if (valuePair.Key == "VehicleType")
                    {
                        QuestionnaireManager.UpdateEngineTypeQuestionBasedOnVehicleType(validatedInput.ToString());
                    }
                }

                newVehicle = createNewVehicleByVehicleType();
            }
            catch (ArgumentException ae)
            {
                displayMessage($"{ae.Message}", "The License Plate has already in the garage");
            }

            return newVehicle;
        }

        private void createWheel(Wheel[] i_Wheels)
        {
            string manufacturerName;
            float currentAirPressure;

            Console.Write(QuestionnaireManager.GetDisplayText("Would you like to apply the same manufacturer and air pressure settings to all the wheels?",
                new string[] { "Yes", "No" }));
            bool isSameManufacturerAndAirPressure = (bool)validateInputByType(Console.ReadLine(), typeof(bool), 1, 2);

            askAboutManufacturerAndAirPressureForWheels(out manufacturerName, out currentAirPressure, i_Wheels[0]);
            i_Wheels[0].ManufacturerName = manufacturerName;
            i_Wheels[0].CurrentAirPressure = currentAirPressure;
            for (int i = 1; i < i_Wheels.Length; i++)
            {
                if (isSameManufacturerAndAirPressure && i != 0)
                {
                    i_Wheels[i].ManufacturerName = i_Wheels[0].ManufacturerName;
                    i_Wheels[i].CurrentAirPressure = i_Wheels[0].CurrentAirPressure;
                }
                else
                {
                    askAboutManufacturerAndAirPressureForWheels(out manufacturerName, out currentAirPressure, i_Wheels[0]);
                    i_Wheels[i].ManufacturerName = manufacturerName;
                    i_Wheels[i].CurrentAirPressure = currentAirPressure;
                }
            }
        }

        private void askAboutManufacturerAndAirPressureForWheels(out string i_ManufacturerName,
            out float i_CurrentAirPressure, Wheel i_Wheel)
        {
            Console.Write(QuestionnaireManager.sr_GeneralQuestions["WheelManufacturer"].Text);
            i_ManufacturerName = (string)validateInputByType(Console.ReadLine(), typeof(string), 1, int.MaxValue,
                eStringConstraints.MustIncludeOnlyLetter);
            Console.Write(QuestionnaireManager.sr_GeneralQuestions["WheelCurrentAirPressure"].Text);
            i_CurrentAirPressure = (float)validateInputByType(Console.ReadLine(), typeof(float), 1f, i_Wheel.MaxAirPressure);
        }

        private Vehicle createNewVehicleByVehicleType()
        {
            Vehicle newVehicle;
            string vehicleType = QuestionnaireManager.sr_GeneralQuestions["VehicleType"].Answer.ToString();
            Dictionary<string, Question> specificQuestions = QuestionnaireManager.sr_SpecificQuestions[vehicleType];

            foreach (KeyValuePair<string, Question> valuePair in specificQuestions)
            {
                Console.Write(valuePair.Value.Text);
                object validatedInput = validateInputByType(Console.ReadLine(), valuePair.Value.ExpectedValueType,
                    valuePair.Value.MinValue, valuePair.Value.MaxValue, valuePair.Value.Constraints);

                valuePair.Value.Answer = validatedInput;
            }

            newVehicle = VehicleFactory.CreateVehicle();
            createWheel(newVehicle.Wheels);

            return newVehicle;
        }

        private void displayAllVehiclesLicensePlate()
        {
            Console.Write(QuestionnaireManager.GetDisplayText("Do you want to filter the license plates by their status in the garage?",
                new string[] { "Yes", "No" }));
            bool isFilter = (bool)validateInputByType(Console.ReadLine(), typeof(bool), 1, 2);
            string allVehiclesLicensePlate;

            if (isFilter)
            {
                Console.Write(QuestionnaireManager.GetDisplayText("Which status would you like to filter by?",
                    Enum.GetValues(typeof(eVehicleStatus))));
                eVehicleStatus statusToFilter = (eVehicleStatus)validateInputByType(Console.ReadLine(), typeof(eVehicleStatus), 1,
                    Enum.GetValues(typeof(eVehicleStatus)).Length);

                allVehiclesLicensePlate = m_Garage.GetAllVehiclesLicensePlate(statusToFilter);
            }
            else
            {
                allVehiclesLicensePlate = m_Garage.GetAllVehiclesLicensePlate(null);
            }

            displayMessage(m_Garage.Clients.Count == 0 ? string.Empty : allVehiclesLicensePlate,
               m_Garage.Clients.Count == 0 ? "Vehicles license plate not found" : "Success");
        }

        private void processVehicleAction(string i_LicensePlate, string i_ActionType, float? i_EnergyToAdd = null,
            eFuelType? i_FuelType = null)
        {
            try
            {
                Vehicle vehicle = getVehicleByLicensePlate(i_LicensePlate);

                if (i_ActionType == "ChangeStatus")
                {
                    Console.Write(QuestionnaireManager.GetDisplayText("What status you would like to change for the license plate?",
                        Enum.GetValues(typeof(eVehicleStatus))));
                    eVehicleStatus statusToChange = (eVehicleStatus)validateInputByType(Console.ReadLine(), typeof(eVehicleStatus),
                        1, Enum.GetValues(typeof(eVehicleStatus)).Length);

                    m_Garage.ChangeVehicleStatus(i_LicensePlate, statusToChange);
                    displayMessage($"License plate {i_LicensePlate} changed successfully to {statusToChange} status", "Success");
                }
                else if (i_ActionType == "InflateTires")
                {
                    foreach (Wheel wheel in vehicle.Wheels)
                    {
                        wheel.CurrentAirPressure = wheel.MaxAirPressure;
                    }

                    displayMessage($"All the wheels in license plate {i_LicensePlate} have been inflated to the maximum", "Success");
                }
                else if (i_ActionType == "Refuel")
                {
                    if (vehicle.Engine is Fuel)
                    {
                        vehicle.Engine.RefillEnergy(i_EnergyToAdd.Value, i_FuelType.Value);
                        displayMessage($"Your vehicle with license plate {i_LicensePlate} has been successfully refueled with {i_EnergyToAdd} liters of {i_FuelType} fuel.",
                            "Success");
                    }
                    else
                    {
                        throw new ArgumentException("Your vehicle does not operate on fuel");
                    }
                }
                else if (i_ActionType == "Charge")
                {
                    if (vehicle.Engine is Electric)
                    {
                        vehicle.Engine.RefillEnergy(i_EnergyToAdd.Value, null);
                        displayMessage($"Your vehicle with license plate {i_LicensePlate} has been successfully charged with {i_EnergyToAdd} minutes.", "Success");
                    }
                    else
                    {
                        throw new ArgumentException("Your vehicle does not operate on electric");
                    }
                }
                else
                {
                    throw new ArgumentException("Invalid action type");
                }
            }
            catch (KeyNotFoundException knfe)
            {
                displayMessage($"{knfe.Message}", "Error");
            }
            catch (ArgumentException ae)
            {
                displayMessage($"{ae.Message}", "Argument error");
            }
            catch (FormatException fe)
            {
                displayMessage($"{fe.Message}", "Input format error");
            }
            catch (ValueOutOfRangeException vore)
            {
                displayMessage($"{vore.Message}", "Value out of range");
            }
            catch (Exception ex)
            {
                displayMessage($"{ex.Message}", "Unexpected error");
            }
        }

        private void changingTheVehicleStatus()
        {
            string licensePlate = getValidatedLicensePlate();

            processVehicleAction(licensePlate, "ChangeStatus");
        }

        private void inflatingTires()
        {
            string licensePlate = getValidatedLicensePlate();

            processVehicleAction(licensePlate, "InflateTires");
        }

        private void refuelingTheVehicle()
        {
            string licensePlate = getValidatedLicensePlate();

            Console.Write(QuestionnaireManager.GetDisplayText("Please choose the fuel type: ",
                Enum.GetValues(typeof(eFuelType))));
            eFuelType fuelType = (eFuelType)validateInputByType(Console.ReadLine(), typeof(eFuelType), 1, Enum.GetValues(typeof(eFuelType)).Length);

            Console.Write("Please enter the amount to fuel: ");
            float energyToAdd = (float)validateInputByType(Console.ReadLine(), typeof(float));

            processVehicleAction(licensePlate, "Refuel", energyToAdd, fuelType);
        }

        private void chargingAnElectricVehicle()
        {
            string licensePlate = getValidatedLicensePlate();

            Console.WriteLine("Please enter the amount to charge (in minutes): ");
            float energyToAdd = (float)validateInputByType(Console.ReadLine(), typeof(float));

            processVehicleAction(licensePlate, "Charge", energyToAdd);
        }

        private void displayingVehicleDetails()
        {
            string licensePlate = getValidatedLicensePlate();

            try
            {
                displayMessage(m_Garage.GetClientDetails(licensePlate), "Success");
            }
            catch (KeyNotFoundException knfe)
            {
                displayMessage($"{knfe.Message}", "Error");
            }
        }

        private string getValidatedLicensePlate()
        {
            Console.WriteLine("Please enter license plate of the vehicle: ");

            return (string)validateInputByType(Console.ReadLine(), typeof(string), 1, int.MaxValue, eStringConstraints.MustIncludeOnlyDigits);
        }

        private Vehicle getVehicleByLicensePlate(string i_LicensePlate)
        {
            Vehicle vehicle = m_Garage.SearchVehicle(i_LicensePlate);

            if (vehicle == null)
            {
                throw new KeyNotFoundException($"The vehicle {i_LicensePlate} not found at garage.");
            }

            return vehicle;
        }
        private void displayMessage(string i_Message, string i_MessageType)
        {
            string dividerLine = new string('=', i_MessageType.Length + 8);
            StringBuilder messageBuilder = new StringBuilder();

            Thread.Sleep(700);
            Console.Clear();
            messageBuilder.AppendLine(dividerLine);
            messageBuilder.AppendLine($"=== {i_MessageType} ===");
            messageBuilder.AppendLine(i_Message);
            messageBuilder.AppendLine(dividerLine);
            Console.Write(messageBuilder.ToString());
        }
    }
}