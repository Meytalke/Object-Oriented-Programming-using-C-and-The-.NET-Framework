using System.Text;

namespace Ex03.GarageLogic
{
    public class Client
    {
        private readonly string r_ClientName;
        private readonly string r_ClientPhone;
        private eVehicleStatus m_VehicleStatus;
        private Vehicle m_VehicleClient;

        public Client(string i_ClientName, string i_ClientPhone, Vehicle i_VehicleClient)
        {
            this.r_ClientName = i_ClientName;
            this.r_ClientPhone = i_ClientPhone;
            this.m_VehicleStatus = eVehicleStatus.InRepair;
            this.m_VehicleClient = i_VehicleClient;
        }

        public string ClientName
        {
            get
            {
                return this.r_ClientName;
            }
        }

        public string ClientPhone
        {
            get
            {
                return this.r_ClientPhone;
            }
        }

        public eVehicleStatus VehicleStatus
        {
            get
            {
                return this.m_VehicleStatus;
            }

            set
            {
                this.m_VehicleStatus = value;
            }
        }

        public Vehicle VehicleClient
        {
            get
            {
                return this.m_VehicleClient;
            }

            set
            {
                this.m_VehicleClient = value;
            }
        }

        public override string ToString()
        {
            StringBuilder clientInfo = new StringBuilder();

            clientInfo.AppendLine($"Client Name   : {r_ClientName}");
            clientInfo.AppendLine($"Vehicle Status: {m_VehicleStatus}");

            return clientInfo.ToString();
        }
    }
}
