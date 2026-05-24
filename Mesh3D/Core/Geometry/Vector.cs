using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Core.Geometry
{
    public class Vector
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public Vector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector Add(Vector other)
        {
            return new Vector(
                X + other.X,
                Y + other.Y,
                Z + other.Z);
        }

        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public Vector Multiply(double scalar)
        {
            return new Vector(
                X * scalar,
                Y * scalar,
                Z * scalar);
        }
    }
}