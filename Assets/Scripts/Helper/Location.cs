//-----------------------------------------------------------------------
// <copyright file="Location.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 24 2022</date>
//-----------------------------------------------------------------------


using System;
using UnityEngine;

namespace TAVU
{
    [Serializable]
    public struct Location
    {
        public double Latitude;
        public double Longitude;

        public Location(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public bool IsNull()
        {
            return Latitude == 0.0 && Longitude == 0.0;
        }

        public static implicit operator Location(LocationInfo location)
        {
            return new Location(location.latitude, location.longitude);
        }

        public static int ComputeDistanceInMetersBetweenLocations(Location l_a, Location l_b)
        {
            const double R = 6371e3; // metres

            var φ1 = l_a.Latitude * Math.PI / 180; // φ, λ in radians
            var φ2 = l_b.Latitude * Math.PI / 180;
            var Δφ = (l_b.Latitude - l_a.Latitude) * Math.PI / 180;
            var Δλ = (l_b.Longitude - l_a.Longitude) * Math.PI / 180;

            var a = Math.Sin(Δφ * 0.5) * Math.Sin(Δφ * 0.5) +
                    Math.Cos(φ1) * Math.Cos(φ2) * Math.Sin(Δλ * 0.5) * Math.Sin(Δλ * 0.5);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return Convert.ToInt32(R * c); // in metres
        }

        public override string ToString()
        {
            return $"({Latitude}, {Longitude})";
        }
    }
}