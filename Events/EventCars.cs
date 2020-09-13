using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SDCarGarage.Events
{
    public class EventCars
    {
        private readonly Plugin _plugin;

        public EventCars(Plugin plugin)
        {
            _plugin = plugin;
            new I18N.West.CP1250();
        }
        public int AddCar(UnturnedPlayer player, InteractableVehicle mycar)
        {
            return Plugin.Instance.Database.AddCarBackID(player, mycar);
        }

        public static bool IsSomeOne(uint vehid)
        {
            bool NeedInfo = false;
            foreach (SteamPlayer playersteam in Provider.clients)
            {
                UnturnedPlayer player = UnturnedPlayer.FromSteamPlayer(playersteam);
                Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
                if (component.ActiveCar == vehid)
                {
                    NeedInfo = true;
                    break;
                }
            }
            return NeedInfo;
        }

        public static bool IsBL(ushort vehid)
        {
            bool NeedKnow = false;
            foreach (Config.blc i in Plugin.Instance.Configuration.Instance.blockedcars)
            {
                if (i.id == vehid)
                {
                    NeedKnow = true;
                    break;
                }
            }
            return NeedKnow;
        }

        public static void RemoveVehicle(UnturnedPlayer player)
        {
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            if (component.ActiveCar != 0 && component.ActiveCarID != 0)
            {
                InteractableVehicle MyCar = VehicleManager.getVehicle(component.ActiveCar);
                foreach (Plugin.CarInfo i in component.MyCars)
                {
                    if (i._isActive && i.IDcar == MyCar.id && component.ActiveCarID == i.id)
                    {
                        i.x = MyCar.transform.position.x;
                        i.y = MyCar.transform.position.y;
                        i.z = MyCar.transform.position.z;
                        i.rx = MyCar.transform.rotation.x;
                        i.ry = MyCar.transform.rotation.y;
                        i.rz = MyCar.transform.rotation.z;
                        i.rw = MyCar.transform.rotation.w;
                        i.Health = MyCar.health;
                        i.Battery = MyCar.batteryCharge;
                        i.Gas = MyCar.fuel;
                        i._isActive = false;
                        i.name = MyCar.asset.name;
                        VehicleManager.askVehicleDestroy(MyCar);
                        VehicleManager.instance.channel.send("tellVehicleDestroy", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, MyCar.instanceID);
                        component.ActiveCar = 0;
                        component.ActiveCarID = 0;
                        break;
                    }
                }
            }
        }

        public static void RemoveVehicleSaveActive(UnturnedPlayer player)
        {
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            if (component.ActiveCar != 0 && component.ActiveCarID != 0)
            {
                InteractableVehicle MyCar = VehicleManager.getVehicle(component.ActiveCar);
                foreach (Plugin.CarInfo i in component.MyCars)
                {
                    if (i._isActive && i.IDcar == MyCar.id && component.ActiveCarID == i.id)
                    {
                        i.x = MyCar.transform.position.x;
                        i.y = MyCar.transform.position.y;
                        i.z = MyCar.transform.position.z;
                        i.rx = MyCar.transform.rotation.x;
                        i.ry = MyCar.transform.rotation.y;
                        i.rz = MyCar.transform.rotation.z;
                        i.rw = MyCar.transform.rotation.w;
                        i.Health = MyCar.health;
                        i.Battery = MyCar.batteryCharge;
                        i.Gas = MyCar.fuel;
                        i._isActive = true;
                        i.name = MyCar.asset.name;
                        VehicleManager.askVehicleDestroy(MyCar);
                        VehicleManager.instance.channel.send("tellVehicleDestroy", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, MyCar.instanceID);
                        component.ActiveCar = 0;
                        component.ActiveCarID = 0;
                        break;
                    }
                }
            }
        }

        public static void SpawnVehicleBad(UnturnedPlayer player, int id)
        {
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            foreach (Plugin.CarInfo i in component.MyCars)
            {
                if (i.id == id)
                {
                    Vector3 carpos = new Vector3(i.x, i.y, i.z);
                    Vector3 mehpos = carpos;
                    if (Plugin.Instance.Configuration.Instance.mechanic.Count > 0)
                    {
                        foreach (Config.Coordinate i2 in Plugin.Instance.Configuration.Instance.mechanic)
                        {
                            Vector3 newmehpos = new Vector3(i2.x, i2.y, i2.z);
                            if (Vector3.Distance(carpos, mehpos) > Vector3.Distance(carpos, newmehpos) || carpos == mehpos)
                            {
                                mehpos = newmehpos;
                            }
                        }
                    }
                    InteractableVehicle MyCar = VehicleManager.spawnLockedVehicleForPlayerV2(i.IDcar, mehpos, new Quaternion(i.rx, i.ry, i.rz, i.rw), player.Player);
                    i.x = mehpos.x;
                    i.y = mehpos.y;
                    i.z = mehpos.z;
                    VehicleManager.sendVehicleHealth(MyCar, i.Health);
                    VehicleManager.sendVehicleFuel(MyCar, i.Gas);
                    VehicleManager.sendVehicleBatteryCharge(MyCar, i.Battery);
                    VehicleManager.instance.channel.send("tellVehicleHealth", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Health
                    });
                    VehicleManager.instance.channel.send("tellVehicleFuel", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Gas
                    });
                    VehicleManager.instance.channel.send("tellVehicleBatteryCharge", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Battery
                    });
                    MyCar.updateVehicle();
                    i._isActive = true;
                    UnturnedChat.Say(player, Plugin.Instance.Translate("vehevac", new object[] { Convert.ToString(i.name) }), Color.yellow);
                    UnturnedChat.Say(player, Plugin.Instance.Translate("vehcoord", new object[0]), Color.yellow);
                    player.Player.quests.replicateSetMarker(true, MyCar.transform.position, Plugin.Instance.Translate("marker", new object[0]));
                    component.ActiveCar = MyCar.instanceID;
                    component.ActiveCarID = i.id;
                }
            }
        }


        public static void SpawnVehicle(UnturnedPlayer player, int id)
        {
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            foreach (Plugin.CarInfo i in component.MyCars)
            {
                if (i.id == id)
                {
                    InteractableVehicle MyCar = VehicleManager.spawnLockedVehicleForPlayerV2(i.IDcar, new Vector3(i.x, i.y + 3, i.z), new Quaternion(i.rx, i.ry, i.rz, i.rw), player.Player);
                    VehicleManager.sendVehicleHealth(MyCar, i.Health);
                    VehicleManager.sendVehicleFuel(MyCar, i.Gas);
                    VehicleManager.sendVehicleBatteryCharge(MyCar, i.Battery);
                    VehicleManager.instance.channel.send("tellVehicleHealth", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Health
                    });
                    VehicleManager.instance.channel.send("tellVehicleFuel", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Gas
                    });
                    VehicleManager.instance.channel.send("tellVehicleBatteryCharge", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Battery
                    });
                    MyCar.updateVehicle();
                    i._isActive = true;
                    UnturnedChat.Say(player, Plugin.Instance.Translate("vehspawn", new object[] { Convert.ToString(i.name) }), Color.yellow);
                    UnturnedChat.Say(player, Plugin.Instance.Translate("vehcoord", new object[0]), Color.yellow);
                    player.Player.quests.replicateSetMarker(true, MyCar.transform.position, Plugin.Instance.Translate("marker", new object[0]));
                    component.ActiveCar = MyCar.instanceID;
                    component.ActiveCarID = i.id;
                }
            }
        }


        public static void SpawnVehicleTP(UnturnedPlayer player, int id)
        {
            Plugin.PlayerComponent component = player.GetComponent<Plugin.PlayerComponent>();
            foreach (Plugin.CarInfo i in component.MyCars)
            {
                if (i.id == id)
                {
                    InteractableVehicle MyCar = VehicleManager.spawnLockedVehicleForPlayerV2(i.IDcar, new Vector3(player.Position.x, player.Position.y + 3, player.Position.z), new Quaternion(i.rx, i.ry, i.rz, i.rw), player.Player);
                    VehicleManager.sendVehicleHealth(MyCar, i.Health);
                    VehicleManager.sendVehicleFuel(MyCar, i.Gas);
                    VehicleManager.sendVehicleBatteryCharge(MyCar, i.Battery);
                    VehicleManager.instance.channel.send("tellVehicleHealth", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Health
                    });
                    VehicleManager.instance.channel.send("tellVehicleFuel", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Gas
                    });
                    VehicleManager.instance.channel.send("tellVehicleBatteryCharge", ESteamCall.ALL, ESteamPacket.UPDATE_RELIABLE_BUFFER, new object[2]
                    {
                        (object) MyCar.instanceID,
                        (object) i.Battery
                    });
                    MyCar.updateVehicle();
                    i.x = player.Position.x;
                    i.y = player.Position.y;
                    i.z = player.Position.z;
                    i._isActive = true;
                    UnturnedChat.Say(player, Plugin.Instance.Translate("vehspawn", new object[] { Convert.ToString(i.name) }), Color.yellow);
                    component.ActiveCar = MyCar.instanceID;
                    component.ActiveCarID = i.id;
                }
            }
        }
    }
}
