using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Wpf3DModelFiles
{
    public static partial class _3MFFile
    {
        private static class Write
        {
            private static string FileHeader = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<model xmlns=\"http://schemas.microsoft.com/3dmanufacturing/core/2015/02\" unit=\"millimeter\" xml:lang=\"en-US\" xmlns:m=\"http://schemas.microsoft.com/3dmanufacturing/material/2015/02\">";

            public static string Model(List<CommonFileData> datas)
            {
                List<Tuple<int,Color>> materials = new List<Tuple<int, Color>>();
                List<string> objectBlocks = new List<string>();
                List<Tuple<int,Matrix3D>> transforms = new List<Tuple<int, Matrix3D>>();

                foreach (CommonFileData data in datas)
                {
                    materials.Add(new Tuple<int, Color>(data.ID, data.MaterialColor));
                    transforms.Add(new Tuple<int, Matrix3D>(data.ID, data.Transform));
                }

                StringBuilder result = new StringBuilder();
                result.AppendLine(FileHeader);
                result.AppendLine("\t<resources>");
                result.AppendLine(Materials(1, materials));

                foreach (CommonFileData data in datas)
                {

                    result.AppendLine("\t\t" + $"<object id=\"{data.ID}\" type=\"model\">");
                    result.AppendLine("\t\t\t<mesh>");

                    result.AppendLine("\t\t\t\t<vertices>");
                    result.AppendLine("\t\t\t\t\t" + string.Join(Environment.NewLine + "\t\t\t\t\t", data.Positions.Select(p => Write.Point3d(p)).ToArray()));
                    result.AppendLine("\t\t\t\t</vertices>");

                    result.AppendLine("\t\t\t\t<triangles>");
                    result.AppendLine("\t\t\t\t\t" + string.Join(Environment.NewLine + "\t\t\t\t\t", data.TriangleIndices.Chunk(3).Select(chnk => Write.TriangleIndices3(chnk)).ToArray()));
                    result.AppendLine("\t\t\t\t</triangles>");

                    result.AppendLine("\t\t\t</mesh>");
                    result.AppendLine("\t\t</object>");

                }

                result.AppendLine("\t</resources>");
                result.AppendLine(Transforms(transforms));
                result.AppendLine("</model>");

                return result.ToString();
            }

            private static string Transforms(List<Tuple<int, Matrix3D>> transforms)
            {
                return
                    "\t<build>\r\n" +
                    string.Join(Environment.NewLine, transforms.Select(tup => Transform(tup.Item2, tup.Item1))) +
                     "\t</build>";
            }

            private static string Transform(Matrix3D m, int id)
            {
                return "\t\t" + $"<item objectid=\"{id}\" transform=\"" +
                    $"{m.M11} {m.M12} {m.M13} {m.M14} " +
                    $"{m.M21} {m.M22} {m.M23} {m.M24} " +
                    $"{m.M31} {m.M32} {m.M33} {m.M34} " +
                    $"{m.OffsetX} {m.OffsetY} {m.OffsetZ} {m.M44}\" />{Environment.NewLine}";
            }

            private static string Materials(int id, List<Tuple<int, Color>> materials)
            {
                return "\t\t" + $"<basematerials id=\"{id}\">" + Environment.NewLine +
                     string.Join(Environment.NewLine, materials.Select(tup => $"<base name=\"Material\" displaycolor=\"{HexColor(tup.Item2)}\" />")) + Environment.NewLine +
                      "\t\t</basematerials>";
            }

            private static string TriangleIndices3(int[] triangleIndices)
            {
                return $"<triangle v1=\"{triangleIndices[0]}\" v2=\"{triangleIndices[1]}\" v3=\"{triangleIndices[2]}\" pid=\"1\" p1=\"0\" />";
            }

            private static string Point3d(Point3D point3D)
            {
                return $"<vertex x=\"{Math.Round(point3D.X, 6)}\" y=\"{Math.Round(point3D.Y, 6)}\" z=\"{Math.Round(point3D.Z, 6)}\" />";
            }

            private static string HexColor(Color color)
            {
                return $"#{color.R.ToString("X2")}{color.G.ToString("X2")}{color.B.ToString("X2")}".ToUpper();
            }
        }
    }
}
