using System.Collections.Generic;
using System.Text;

namespace Ex03.GarageLogic
{
    public class Garage
    {
        private readonly Dictionary<string, Client> r_Clients;

        public Garage()
        {
            this.r_Clients = new Dictionary<string, Client>();
        }

        public Dictionary<string, Client> Clients
        {
            get
            {
                return this.r_Clients;
            }
        }

        public void AddClient(string i_LicensePlate, Client i_Client)
        {
            r_Clients.Add(i_LicensePlate, i_Client);
        }

        public void ChangeVehicleStatus(string i_LicensePlate, eVehicleStatus i_Status)
        {
            r_Clients[i_LicensePlate].VehicleStatus = i_Status;
        }

        public Vehicle SearchVehicle(string i_LicensePlate)
        {
            Vehicle vehicle = null;

            if (r_Clients.ContainsKey(i_LicensePlate))
            {
                vehicle = r_Clients[i_LicensePlate].VehicleClient;
            }

            return vehicle;
        }

        public string GetAllVehiclesLicensePlate(eVehicleStatus? i_Status)
        {
            List<string> filteredVehicles = new List<string>();
            StringBuilder allVehiclesLicensePlateBuilder = new StringBuilder();

            allVehiclesLicensePlateBuilder.AppendLine("All Vehicles License Plate:");
            foreach (Client client in this.Clients.Values)
            {
                if (!i_Status.HasValue || client.VehicleStatus == i_Status)
                {
                    filteredVehicles.Add(client.VehicleClient.LicenseNumber);
                }
            }

            if (filteredVehicles.Count == 0)
            {
                allVehiclesLicensePlateBuilder.AppendLine("Vehicles license plate not found");
            }
            else
            {
                foreach (string licensePlate in filteredVehicles)
                {
                    allVehiclesLicensePlateBuilder.AppendLine(licensePlate);
                }
            }

            return allVehiclesLicensePlateBuilder.ToString();
        }

        public string GetClientDetails(string i_LicensePlate)
        {
            if (!r_Clients.ContainsKey(i_LicensePlate))
            {
                throw new KeyNotFoundException($"Client with license plate {i_LicensePlate} was not found.");
            }

            Client client = r_Clients[i_LicensePlate];
            StringBuilder details = new StringBuilder();

            details.AppendLine(client.ToString());
            details.AppendLine(client.VehicleClient.ToString());

            return details.ToString();
        }
    }
}
