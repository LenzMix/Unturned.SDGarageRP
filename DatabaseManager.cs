using MySql.Data.MySqlClient;
using Rocket.API;
using Rocket.Core.Logging;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Text.RegularExpressions;

namespace SDCarGarage
{
    public class DatabaseManager
    {
        private readonly Plugin _plugin;

        public DatabaseManager(Plugin plugin)
        {
            _plugin = plugin;
            new I18N.West.CP1250();
            SQLChecker();
        }

        private MySqlConnection createConnection()
        {
            MySqlConnection connection = null;
            connection = new MySqlConnection($"SERVER=" + _plugin.Configuration.Instance.mysqlip + ";DATABASE=" + _plugin.Configuration.Instance.mysqldb + ";UID=" + _plugin.Configuration.Instance.mysqlusr + ";PASSWORD=" + _plugin.Configuration.Instance.mysqlpass + ";PORT=" + _plugin.Configuration.Instance.mysqlport + ";");

            return connection;
        }

        private void SQLChecker()
        {
            MySqlConnection connection = createConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "show tables like '" + _plugin.Configuration.Instance.mysqltable + "'";
            connection.Open();
            object test = command.ExecuteScalar();

            if (test == null)
            {
                command.CommandText = "CREATE TABLE IF NOT EXISTS `" + _plugin.Configuration.Instance.mysqltable + "` (`id` int(11) NOT NULL AUTO_INCREMENT,`steamid` text, `carid` int(11) DEFAULT NULL,  `x` float DEFAULT NULL,  `y` float DEFAULT NULL,  `z` float DEFAULT NULL,  `health` int(11) DEFAULT NULL, `gas` int(11) DEFAULT NULL,  `isTires` int(11) DEFAULT NULL,  `isActive` int(11) DEFAULT NULL,  `rx` int(11) DEFAULT NULL,  `ry` int(11) DEFAULT NULL,  `rz` int(11) DEFAULT NULL,  `rw` int(11) DEFAULT NULL,  `battery` int(11) DEFAULT NULL,  `name` text,  PRIMARY KEY(`id`)) ENGINE = InnoDB AUTO_INCREMENT = 16 DEFAULT CHARSET = utf8;";
                command.ExecuteNonQuery();
            }
            connection.Close();
        }

        public void AddCar(UnturnedPlayer player, InteractableVehicle vehicle)
        {
            MySqlConnection connection = createConnection();
            MySqlCommand command = connection.CreateCommand();
            connection.Open();
            command.CommandText = "INSERT INTO "+ Plugin.Instance.Configuration.Instance.mysqltable + "(steamid, carid,x,y,z,health,gas,isActive,rx,ry,rz,rw,battery,name) VALUES(" + player.CSteamID.ToString() + ", '" + vehicle.id.ToString() + "', '" + vehicle.transform.position.x.ToString() + "', '" + vehicle.transform.position.y.ToString() + "', '" + vehicle.transform.position.z.ToString() + "', '" + vehicle.health.ToString() + "', '" + vehicle.fuel.ToString() + "', '1', '" + vehicle.transform.rotation.x.ToString() + "', '" + vehicle.transform.rotation.y.ToString() + "', '" + vehicle.transform.rotation.z.ToString() + "', '" + vehicle.transform.rotation.w.ToString() + "', '" + vehicle.batteryCharge.ToString() + "','" + vehicle.asset.name + "')";
            command.ExecuteNonQuery();
            connection.Close();
            Logger.Log("SQL - Car added (" + player.CharacterName + ")", System.ConsoleColor.Blue);
        }

        public int AddCarBackID(UnturnedPlayer player, InteractableVehicle vehicle)
        {
            MySqlConnection connection = createConnection();
            MySqlCommand command = connection.CreateCommand();
            connection.Open();
            command.CommandText = "INSERT INTO "+ Plugin.Instance.Configuration.Instance.mysqltable + "(steamid, carid,x,y,z,health,gas,isActive,rx,ry,rz,rw,battery,name) VALUES(" + player.CSteamID.ToString() + ", '" + vehicle.id.ToString() + "', '" + vehicle.transform.position.x.ToString() + "', '" + vehicle.transform.position.y.ToString() + "', '" + vehicle.transform.position.z.ToString() + "', '" + vehicle.health.ToString() + "', '" + vehicle.fuel.ToString() + "', '1', '" + vehicle.transform.rotation.x.ToString() + "', '" + vehicle.transform.rotation.y.ToString() + "', '" + vehicle.transform.rotation.z.ToString() + "', '" + vehicle.transform.rotation.w.ToString() + "', '" + vehicle.batteryCharge.ToString() + "','"+vehicle.asset.name+"')";
            command.ExecuteNonQuery();
            command.CommandText = "SELECT * FROM " + Plugin.Instance.Configuration.Instance.mysqltable + " WHERE steamid = '" + Convert.ToString(player.CSteamID.m_SteamID) + "' AND carid = '" + Convert.ToString(vehicle.id)+"';";
            MySqlDataReader result = command.ExecuteReader();
            int res = 0;
            if (result.HasRows)
            {
                while (result.Read())
                {
                    res = result.GetInt32("id");
                    Logger.Log("SQL - Car added (" + player.CharacterName + ")", System.ConsoleColor.Blue);
                }
            }
            result.Close();
            result.Dispose();
            connection.Close();
            return res;
        }

        public void RemoveCar(UnturnedPlayer player, int id)
        {
            MySqlConnection connection = createConnection();
            MySqlCommand command = connection.CreateCommand();
            connection.Open();
            command.CommandText = "DELETE FROM " + Plugin.Instance.Configuration.Instance.mysqltable + " WHERE id = '"+id.ToString()+"';";
            command.ExecuteNonQuery();
            connection.Close();
            Logger.Log("SQL - Car deleted (" + id.ToString() + ")", System.ConsoleColor.Blue);
        }
        
        public void GetCars(UnturnedPlayer player)
        {
            MySqlConnection connection = createConnection();
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            MySqlCommand command = connection.CreateCommand();
            connection.Open();
            command.CommandText = "SELECT * FROM " + Plugin.Instance.Configuration.Instance.mysqltable + " WHERE steamid = '" + Convert.ToString(player.CSteamID.m_SteamID) + "';";
            MySqlDataReader result = command.ExecuteReader();
            if (result.HasRows)
            {
                while (result.Read())
                {
                    bool IsActive = false;
                    if (result.GetInt32("IsActive") == 1)
                    {
                        IsActive = true;
                    }
                    Plugin.CarInfo NewCar = new Plugin.CarInfo
                    {
                        id = result.GetInt32("id"),
                        IDcar = result.GetUInt16("carid"),
                        x = result.GetFloat("x"),
                        y = result.GetFloat("y"),
                        z = result.GetFloat("z"),
                        rx = result.GetFloat("rx"),
                        ry = result.GetFloat("ry"),
                        rz = result.GetFloat("rz"),
                        rw = result.GetFloat("rw"),
                        Health = result.GetUInt16("health"),
                        Gas = result.GetUInt16("gas"),
                        Battery = result.GetUInt16("battery"),
                        name = result.GetString("name"),
                        _isTires = false,
                        _isActive = IsActive,
                    };
                    component.MyCars.Add(NewCar);
                    Logger.Log("SQL - Car getting (" + player.CharacterName + ")", System.ConsoleColor.Blue);
                }
            }
            result.Close();
            result.Dispose();
            connection.Close();
        }

        public void UpdateCars(UnturnedPlayer player)
        {
            MySqlConnection connection = createConnection();
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            MySqlCommand command = connection.CreateCommand();
            connection.Open();
            foreach (Plugin.CarInfo i in component.MyCars)
            {
                string isAct = "0";
                if (i._isActive)
                {
                    isAct = "1";
                }
                command.CommandText = "UPDATE " + Plugin.Instance.Configuration.Instance.mysqltable + " SET carid = '" + Convert.ToString(i.IDcar) + "', x = '" + Convert.ToString(i.x) + "', y = '" + Convert.ToString(i.y) + "', z = '" + Convert.ToString(i.z) + "', rx = '" + Convert.ToString(i.rx) + "', ry = '" + Convert.ToString(i.ry) + "', rz = '" + Convert.ToString(i.rz) + "', rw = '" + Convert.ToString(i.rw) + "', health = '" + Convert.ToString(i.Health) + "', gas = '" + Convert.ToString(i.Gas) + "', battery = '" + Convert.ToString(i.Battery) + "', isActive = '" + isAct + "'  WHERE id = '" + Convert.ToString(i.id) + "';";
                command.ExecuteNonQuery();
                Logger.Log("SQL - Car update ("+player.CharacterName+")", System.ConsoleColor.Blue);
            }
            connection.Close();
        }
    }
}