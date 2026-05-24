using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Core.Geometry
{
    public class Point3D // hello
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double DistanceTo(Point3D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            double dz = Z - other.Z;

            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public double DistanceSquaredTo(Point3D other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            double dx = X - other.X;
            double dy = Y - other.Y;
            double dz = Z - other.Z;

            return dx * dx + dy * dy + dz * dz;
        }

        public Vector VectorTo(Point3D other)
        {
            return new Vector(
                other.X - X,
                other.Y - Y,
                other.Z - Z);
        }

        public Point3D Add(Vector vector)
        {
            return new Point3D(
                X + vector.X,
                Y + vector.Y,
                Z + vector.Z);
        }

        public bool IsEqual(Point3D other)
        {
            if (other == null)
                return false;

            return X == other.X &&
                   Y == other.Y &&
                   Z == other.Z;
        }
    }
}