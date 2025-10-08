using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ex03.GarageLogic
{
    public static class QuestionnaireManager
    {
        public static readonly Dictionary<string, List<eEngineType>> sr_VehicleEngineTypeMapping
            = new Dictionary<string, List<eEngineType>>
        {
            {
                "Motorcycle",
                new List<eEngineType>
                {
                    eEngineType.Fuel,
                    eEngineType.Electric
                }
            },
            {
                "Car",
                new List<eEngineType>
                {
                    eEngineType.Fuel,
                    eEngineType.Electric
                }
            },

                {
                "Truck",
                new List<eEngineType>
                {
                    eEngineType.Fuel
                }
            }
        };

        public static readonly Dictionary<string, Question> sr_GeneralQuestions = new Dictionary<string, Question>
        {
            {
                "ModelName",
                new Question(
                "Please enter the model name: ",
                typeof(string),
                1,
                20,
                eStringConstraints.MustIncludeOnlyLetterOrDigits)
            },
            {
                "LicensePlate",
                new Question(
                "Please enter the license plate number: ",
                typeof(string),
                1,
                15,
                eStringConstraints.MustIncludeOnlyDigits)
            },

            {
                "VehicleType",
                new Question(
                    GetDisplayText("Please select a Vehicle Type: ", sr_VehicleEngineTypeMapping.Keys.ToArray()),
                    typeof(string),
                    1,
                    15,
                    eStringConstraints.MustBeInList,
                    sr_VehicleEngineTypeMapping.Keys.ToList())
            },
            {
                "EngineType",
                new Question(
                    string.Empty,
                    typeof(eEngineType),
                    1,
                    Enum.GetValues(typeof(eEngineType)).Length,
                    eStringConstraints.NoStringConstraints)
            },
            {
                "RemainingEnergyPercent",
                new Question(
                "Please enter the remaining energy percentage (0-100): ",
                typeof(float),
                0f,
                100f,
                eStringConstraints.NoStringConstraints)
            },
            {
                "WheelManufacturer",
                new Question(
                "Please enter the wheel manufacturer name: ",
                typeof(string),
                1,
                20,
                eStringConstraints.MustIncludeOnlyLetter)
            },
            {
                "WheelCurrentAirPressure",
                new Question(
                "Please enter the current air pressure in the wheel: ",
                typeof(float),
                1f,
                float.MaxValue,
                eStringConstraints.NoStringConstraints)
            }
        };

        public static readonly Dictionary<string, Dictionary<string, Question>> sr_SpecificQuestions =
            new Dictionary<string, Dictionary<string, Question>>
        {
            {
                "Motorcycle",
                new Dictionary<string, Question>
                {
                    {
                        "LicenseType",
                        new Question(
                            GetDisplayText("Please select the license type: ", Enum.GetValues(typeof(eLicenseType))),
                            typeof(eLicenseType),
                            1,
                            Enum.GetValues(typeof(eLicenseType)).Length,
                            eStringConstraints.NoStringConstraints)
                    },
                    {
                        "EngineVolume",
                        new Question(
                            "Please enter the engine volume in CC: ",
                            typeof(int),
                            1,
                            50,
                            eStringConstraints.NoStringConstraints)
                    }
                }
            },
            {
                "Car",
                new Dictionary<string, Question>
                {
                    {
                        "CarColor",
                        new Question(
                            GetDisplayText("Please select the color of the car: ", Enum.GetValues(typeof(eCarColor))),
                            typeof(eCarColor),
                            1,
                            Enum.GetValues(typeof(eCarColor)).Length,
                            eStringConstraints.NoStringConstraints)
                    },
                    {
                        "NumberOfDoors",
                        new Question(
                            GetDisplayText("Please select the number of doors: ", Enum.GetValues(typeof(eCarNumberOfDoors))),
                            typeof(eCarNumberOfDoors),
                            1,
                            Enum.GetValues(typeof(eCarNumberOfDoors)).Length,
                            eStringConstraints.NoStringConstraints)
                    }
                }
            },
            {
                "Truck",
                new Dictionary<string, Question>
                {
                    {
                        "IsCarryingRefrigeratedGoods",
                        new Question(
                            GetDisplayText("Is the truck carrying refrigerated goods? ", new string[] { "Yes", "No" }),
                            typeof(bool),
                            1,
                            2,
                            eStringConstraints.NoStringConstraints)
                    },
                    { "CargoVolume",
                        new Question(
                            "Please enter the cargo volume : ",
                            typeof(float),
                            1f,
                            10000f,
                            eStringConstraints.NoStringConstraints)
                    }
                }
            }
        };

        public static string GetDisplayText(string i_Text, Array i_ObjectType)
        {
            StringBuilder displayText = new StringBuilder($"{i_Text}\n");

            if (i_ObjectType != null)
            {
                for (int i = 0; i < i_ObjectType.Length; i++)
                {
                    displayText.AppendLine($"{i + 1}) {i_ObjectType.GetValue(i)}");
                }
            }

            return displayText.ToString();
        }

        public static void UpdateEngineTypeQuestionBasedOnVehicleType(string i_VehicleType)
        {
            if (!sr_VehicleEngineTypeMapping.ContainsKey(i_VehicleType))
            {
                throw new ArgumentException($"Unknown vehicle type: {i_VehicleType}");
            }

            List<eEngineType> engineTypes = sr_VehicleEngineTypeMapping[i_VehicleType];

            sr_GeneralQuestions["EngineType"].Text = GetDisplayText("Please select the engine type: ", engineTypes.ToArray());
            sr_GeneralQuestions["EngineType"].MaxValue = engineTypes.Count;
        }

        public static void ClearAnswers()
        {
            foreach (KeyValuePair<string, Question> valuePair in sr_GeneralQuestions)
            {
                valuePair.Value.Answer = null;
            }

            foreach (var innerDictionary in sr_SpecificQuestions.Values)
            {
                foreach (var valuePair in innerDictionary)
                {
                    valuePair.Value.Answer = null;
                }
            }
        }
    }
}
