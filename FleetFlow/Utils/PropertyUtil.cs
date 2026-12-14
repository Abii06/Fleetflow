
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.SqlClient;

namespace FleetFlow.Utils
{
    public static class PropertyUtil
    {
        private static readonly Dictionary<string, string> properties = new();

        static PropertyUtil()
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "settings.properties"
            );

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "settings.properties file was not found."
                );
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                string trimmedLine = line.Trim();

                if (string.IsNullOrWhiteSpace(trimmedLine) ||
                    trimmedLine.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = trimmedLine.Split('=', 2);

                if (parts.Length == 2)
                {
                    properties[parts[0].Trim()] = parts[1].Trim();
                }
            }
        }

        public static string getPropertyString()
        {
            string hostname = GetRequiredProperty("hostname");
            string database = GetRequiredProperty("database");
            string username = GetRequiredProperty("username");
            string password = GetRequiredProperty("password");
            string port = GetRequiredProperty("port");

            SqlConnectionStringBuilder builder = new()
            {
                DataSource = hostname,
                InitialCatalog = database,
                UserID = username,
                Password = password,
                TrustServerCertificate = true
            };

            return builder.ConnectionString;
        }

        private static string GetRequiredProperty(string key)
        {
            if (!properties.TryGetValue(key, out string? value) ||
                string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Missing or empty property: {key}"
                );
            }

            return value;
        }
    }
}
