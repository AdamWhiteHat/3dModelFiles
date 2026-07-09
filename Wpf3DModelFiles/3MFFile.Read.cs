using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Xml.Linq;

namespace Wpf3DModelFiles
{
    public static partial class _3MFFile
    {

        private static class Read
        {
            private static string _3MF_Namespace = "http://schemas.microsoft.com/3dmanufacturing/core/2015/02";

            public static IEnumerable<CommonFileData> ModelFile(string fileContents)
            {
                XDocument xDocument = XDocument.Parse(fileContents);

                // 3MF default namespace
                XNamespace ns = _3MF_Namespace;

                var modelTransformDictionary = new Dictionary<int, Matrix3D>();

                IEnumerable<XElement> items = xDocument.Descendants(ns + "build").Descendants(ns + "item");
                foreach (XElement item in items)
                {
                    var id = item.Attribute("objectid").Value;
                    if (!int.TryParse(id, out int objectId))
                    {
                        throw new Exception($"Could not find or parse the expected attribute {XPath_TransformId} to link the transform up with the model object.");
                    }

                    // Parse build item transform (first <build>/<item> element)
                    string tAttr = (string?)item.Attribute("transform") ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(tAttr))
                    {
                        continue;
                    }

                    // Split on whitespace
                    string[] values = tAttr.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                    if (values.Length != 12)
                    {
                        continue;
                    }

                    double[] vals = new double[12];
                    for (int i = 0; i < 12; i++)
                    {
                        if (!double.TryParse(values[i], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out vals[i]))
                        {
                            throw new Exception($"A value in the attribute {XPath_Transform} failed to parse into a System.Double.");
                        }
                    }

                    // Map 12 values to a 4x4 Matrix3D:
                    // [ a b c 0
                    //   d e f 0
                    //   g h i 0
                    //   j k l 1 ]
                    Matrix3D transform = new Matrix3D(
                     vals[0], vals[1], vals[2], 0,
                     vals[3], vals[4], vals[5], 0,
                     vals[6], vals[7], vals[8], 0,
                     vals[9], vals[10], vals[11], 1);

                    modelTransformDictionary.Add(objectId, transform);
                }

                IEnumerable<XElement> objectNodes = xDocument.Descendants(ns + "object");
                foreach (XElement obj in objectNodes)
                {
                    CommonFileData result = new CommonFileData();

                    var id = obj.Attribute("id").Value;
                    if (int.TryParse(id, out int modelId))
                    {
                        result.ID = modelId;

                        if (modelTransformDictionary.ContainsKey(modelId))
                        {
                            result.Transform = modelTransformDictionary[modelId];
                        }
                    }

                    // Parse vertices into Positions
                    IEnumerable<XElement> vertexElements = xDocument.Descendants(ns + "vertex");
                    foreach (XElement v in vertexElements)
                    {
                        string sx = (string?)v.Attribute("x") ?? "0";
                        string sy = (string?)v.Attribute("y") ?? "0";
                        string sz = (string?)v.Attribute("z") ?? "0";

                        if (!double.TryParse(sx, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double x))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Vertex}"" could not parsed into a System.Double.");
                        }
                        if (!double.TryParse(sy, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double y))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Vertex}"" could not parsed into a System.Double.");
                        }
                        if (!double.TryParse(sz, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double z))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Vertex}"" could not parsed into a System.Double.");
                        }

                        result.Positions.Add(new Point3D(x, y, z));
                    }

                    // Parse triangles into TriangleIndices (v1, v2, v3 in order)
                    Int32Collection indices = new Int32Collection();
                    IEnumerable<XElement> triangleElements = xDocument.Descendants(ns + "triangle");
                    foreach (XElement t in triangleElements)
                    {
                        string sv1 = (string?)t.Attribute("v1") ?? "0";
                        string sv2 = (string?)t.Attribute("v2") ?? "0";
                        string sv3 = (string?)t.Attribute("v3") ?? "0";

                        if (!int.TryParse(sv1, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v1))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Triangle}"" could not parsed into a System.Int32.");
                        }
                        if (!int.TryParse(sv2, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v2))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Triangle}"" could not parsed into a System.Int32.");
                        }
                        if (!int.TryParse(sv3, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v3))
                        {
                            throw new Exception($@"The element at the XPath ""{XPath_Triangle}"" could not parsed into a System.Int32.");
                        }

                        result.TriangleIndices.Add(v1);
                        result.TriangleIndices.Add(v2);
                        result.TriangleIndices.Add(v3);
                    }
                    yield return result;
                }

                yield break;
            }
        }
    }
}
