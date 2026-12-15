using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    public static class Constants
    {

        // ZeroMQ Endpoints for Point-to-Point Selector 
        public const string NetMqPointToPointClientSelectorServerConnect = "tcp://127.0.0.1:5551";    // -> client IN  | client -> server (client connect)
        public const string NetMqPointToPointClientSelectorBind = "tcp://*:5552";                     // <- client OUT | client binds for incoming from server

        public const string NetMqPointToPointServerSelectorClientConnect = "tcp://127.0.0.1:5552";    // -> server IN  | server -> client (server connect)
        public const string NetMqPointToPointServerSelectorBind = "tcp://*:5551";                     // <- server OUT | server binds for incoming from client


        // ZeroMQ Endpoints for Point-to-Point Communicator
        public const string NetMqPointToPointClientServerConnect = "tcp://127.0.0.1:5555";    // -> client IN  | client -> server (client connect)
        public const string NetMqPointToPointClientBind = "tcp://*:5556";                     // <- client OUT | client binds for incoming from server

        public const string NetMqPointToPointServerClientConnect = "tcp://127.0.0.1:5556";    // -> server IN  | server -> client (server connect)
        public const string NetMqPointToPointServerBind = "tcp://*:5555";                     // <- server OUT | server binds for incoming from client


        // ZeroMQ Endpoints for Request-Response Communicator
        public const string NetMqRequestResponseClientServerConnect = "tcp://127.0.0.1:5557"; // -> client IN  | client -> server (client connect) 
        public const string NetMqRequestResponseClientBind = "tcp://*:5558";                  // <- client OUT | client binds for incoming from server    .
                                                                                              // 
        public const string NetMqRequestResponseServerClientConnect = "tcp://127.0.0.1:5558"; // -> server IN  | server -> client (server connect) 
        public const string NetMqRequestResponseServerBind = "tcp://*:5557";                  // <- server OUT | server binds for incoming from client   


    }
}
