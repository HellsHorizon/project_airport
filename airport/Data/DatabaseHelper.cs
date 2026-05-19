using Npgsql;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace airport.Data
{
    
    public static class DatabaseHelper
    {
        public static NpgsqlConnection GetConnection()
        {
            string sshHost = "82.24.195.80";
            int sshPort = 1034;
            string sshUser = "database_user";
            string sshPassword = "123";

            string dbHost = "localhost";
            int dbPort = 5432;
            string dbName = "airport";
            string dbUser = "student";
            string dbPassword = "123";
                var sshClient = new SshClient(sshHost, sshPort, sshUser, sshPassword);
                sshClient.Connect();

                if (!sshClient.IsConnected)
                    throw new Exception("Не удалось подключиться к SSH-серверу.");

                var portForwarded = new ForwardedPortLocal("127.0.0.1", dbHost, (uint)dbPort);
                sshClient.AddForwardedPort(portForwarded);
                portForwarded.Start();

                var connString = new NpgsqlConnectionStringBuilder
                {
                    Host = portForwarded.BoundHost,
                    Port = (int)portForwarded.BoundPort,
                    Database = dbName,
                    Username = dbUser,
                    Password = dbPassword,
                    Pooling = true,
                    MaxPoolSize = 10,
                    MinPoolSize = 1,
                    ConnectionIdleLifetime = 300,
                    CommandTimeout = 30,
                    KeepAlive = 30
                }.ConnectionString;

                var connection = new NpgsqlConnection(connString);
                connection.Open();

                return connection;
            }
    }
}
