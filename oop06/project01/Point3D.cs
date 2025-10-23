using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace oop06.project01
{
    internal class Point3D :ICloneable 
    { public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Point3D()
        {
            
        }
        public Point3D(int x ,int y)
        {
            X = x;
            Y = y;


        }
        public Point3D(int x, int y, int z): this(x,y)
        {
         Z = z;
        }
        public static bool operator ==(Point3D p1  ,Point3D p2)

        {
            if (p1?.X == p2?.X && p1?.Y == p2?.Y && p1?.Z == p2?.Z)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool operator !=(Point3D p1, Point3D p2)
        {
           
            if (p1?.X != p2?.X || p1?.Y != p2?.Y || p1?.Z != p2?.Z)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        override public string ToString()
        {
            return $" “Point Coordinates:({X}, {Y}, {Z})";
        }

        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }
    }
}
