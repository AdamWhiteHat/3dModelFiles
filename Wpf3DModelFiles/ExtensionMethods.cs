using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace Wpf3DModelFiles
{
    public static class ScaleByExtensionMethods
    {
        public static void ScaleBy(this CommonFileData data, double by)
        {
            Point3DCollection newPositions = new Point3DCollection();
            foreach (Point3D pos in data.Positions)
            {
                double x = pos.X * by;
                double y = pos.Y * by;
                double z = pos.Z * by;

                newPositions.Add(new Point3D(x, y, z));
            }
            data.Positions = newPositions;
        }
    }

    public static class LimitPrecisionExtensionMethods
    {
        public static void LimitPrecision(this CommonFileData data, int precision)
        {
            Point3DCollection newPositions = new Point3DCollection();
            foreach (Point3D pos in data.Positions)
            {
                double x = Math.Round(pos.X, precision);
                double y = Math.Round(pos.Y, precision);
                double z = Math.Round(pos.Z, precision);

                newPositions.Add(new Point3D(x, y, z));
            }
            data.Positions = newPositions;
        }

        public static void LimitPrecision(this Triangle3D source, int precision)
        {
            Point3D a = LimitPrecision(source.A.Location, precision);
            Point3D b = LimitPrecision(source.B.Location, precision);
            Point3D c = LimitPrecision(source.C.Location, precision);

            source.A = new Vertex3D(a) { Index = source.A.Index };
            source.B = new Vertex3D(b) { Index = source.B.Index };
            source.C = new Vertex3D(c) { Index = source.C.Index };
        }

        public static Point3D LimitPrecision(this Point3D source, int precision)
        {
            double x = Math.Round(source.X, precision);
            double y = Math.Round(source.Y, precision);
            double z = Math.Round(source.Z, precision);
            return new Point3D(x, y, z);
        }
    }

    public static class MakeCoordinatesPositiveExtensionMethods
    {
        public static void MakeCoordinatesPositive(this CommonFileData data)
        {
            List<double> allXs = new List<double>();
            List<double> allYs = new List<double>();
            List<double> allZs = new List<double>();

            foreach (Point3D pos in data.Positions)
            {
                allXs.Add(pos.X);
                allYs.Add(pos.Y);
                allZs.Add(pos.Z);
            }

            double minX = allXs.Min();
            double minY = allXs.Min();
            double minZ = allZs.Min();

            double toAddX = Math.Sign(minX) == -1 ? minX * -1 : 0;
            double toAddY = Math.Sign(minY) == -1 ? minY * -1 : 0;
            double toAddZ = Math.Sign(minZ) == -1 ? minZ * -1 : 0;

            Point3DCollection newPositions = new Point3DCollection();
            foreach (Point3D pos in data.Positions)
            {
                pos.Offset(toAddX, toAddY, toAddZ);
                newPositions.Add(pos);
            }

            data.Positions = newPositions;
        }
    }
}
