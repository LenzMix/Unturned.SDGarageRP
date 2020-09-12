using System;
using System.Collections.Generic;
using Rocket.API;


namespace SDCarGarage
{
    public class Config : IRocketPluginConfiguration, IDefaultable
    {
        public void LoadDefaults()
        {
            this.brokenhp = 10;
            this.costfix = 1000;
            this.costtp = 1000;
            this.blockedcars = new List<blc>()
            {
                new blc
                {
                    id = 23
                }
            };
            this.mechanic = new List<Coordinate>();
            this.mysqlip = "IP";
            this.mysqlusr = "USER";
            this.mysqlpass = "PASS";
            this.mysqlport = "PORT";
            this.mysqldb = "DATABASE";
            this.mysqltable = "TABLE";
        }

        public int brokenhp;
        public int costtp;
        public int costfix;
        public List<blc> blockedcars;
        public string mysqlip;
        public string mysqlusr;
        public string mysqlpass;
        public string mysqlport;
        public string mysqldb;
        public string mysqltable;
        public List<Coordinate> mechanic;
        public class Coordinate
        {
            public float x;
            public float y;
            public float z;
        }
        public class blc
        {
            public ushort id;
        }
    }
}
