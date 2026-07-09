using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using static Wpf3DModelFiles._3MFFile;
using static Wpf3DModelFiles.STLFile;

namespace Wpf3DModelFiles
{
    public static partial class SVGFile
    {
        public static CommonFileData Load(FileInfo source)
        {
            if (!source.Exists)
            {
                throw new FileNotFoundException("File not found.", source.FullName);
            }
            if (source.Length < 1)
            {
                throw new FileFormatException("File is empty.");
            }

            IEnumerable<string> pathStrings = Internal.ExtractSvgPathData(source.FullName);
            IEnumerable<Geometry> geometries = Internal.PathDataToGeometry(pathStrings);
            IEnumerable<Triangle3D> triangleCollection = Internal.ToTriangle3DCollection(geometries);

            CommonFileData result = CommonFileData.FromTriangle3DCollection(triangleCollection);
            return result;
        }

        public static bool Save(CommonFileData data, FileInfo destination)
        {
            List<Triangle3D> triangles = data.ToTriangle3DCollection();

            StringBuilder result = new StringBuilder(Internal.SvgOpenTag + Environment.NewLine);

            AutoCounter triangleCounter = new AutoCounter();
            foreach (Triangle3D t in triangles)
            {
                result.AppendLine($"  <path d=\"M {t.A.Location.X},{t.A.Location.Y} L {t.B.Location.X},{t.B.Location.Y} L {t.C.Location.X},{t.C.Location.Y} Z\" id=\"triangle{triangleCounter.GetNext()}\" />");
            }
            result.AppendLine(Internal.SvgCloseTag);

            File.WriteAllText(destination.FullName, result.ToString());

            return File.Exists(destination.FullName);
        }

        public class Internal
        {
            public static readonly string SvgOpenTag = "<svg height=\"100%\" width=\"100%\" xmlns=\"http://www.w3.org/2000/svg\">" + Environment.NewLine;
            public static readonly string SvgCloseTag = "</svg>"+ Environment.NewLine;

            public static IEnumerable<Triangle3D> ToTriangle3DCollection(IEnumerable<Geometry> geometries)
            {
                List<Triangle3D>  results = new List<Triangle3D> ();

                foreach (Geometry faceGeo in geometries)
                {
                    PathGeometry faceGeometry = faceGeo.GetFlattenedPathGeometry();
                    foreach (var pf in faceGeometry.Figures)
                    {
                        List<Vertex3D> points = new List<Vertex3D>();
                        points.Add(new Vertex3D(pf.StartPoint.X, pf.StartPoint.Y, 0.0d));

                        foreach (PathSegment segment in pf.Segments)
                        {
                            PolyLineSegment polyLine = segment as PolyLineSegment;
                            System.Windows.Media.LineSegment lineSegment = segment as System.Windows.Media.LineSegment;

                            if (polyLine != null)
                            {
                                foreach (Point pt in polyLine.Points)
                                {
                                    points.Add(new Vertex3D(pt.X, pt.Y, 0.0d));
                                }
                            }
                            else if (lineSegment != null)
                            {
                                points.Add(new Vertex3D(lineSegment.Point.X, lineSegment.Point.Y, 0.0d));
                            }
                        }

                        if (!(points.Count == 3 || points.Count == 4))
                        {
                            throw new Exception($"Expected triangle with 3 points (or 4 points if the last point is equal to the first point), but there was {points.Count} points instead.");
                        }

                        Triangle3D triangle = new Triangle3D(points[0], points[1], points[2]);
                        results.Add(triangle);
                    }
                }

                return results;
            }

            public static IEnumerable<Geometry> PathDataToGeometry(IEnumerable<string> pathDatas, double xOffset = 0)
            {
                List<Geometry> results = new List<Geometry>();

                foreach (string pathData in pathDatas)
                {
                    Geometry geometry = Geometry.Parse(pathData);
                    results.Add(geometry);
                }

                return results;
            }

            public static IEnumerable<string> ExtractSvgPathData(string svgFilePath, string idPrefix = null)
            {
                if (string.IsNullOrWhiteSpace(svgFilePath))
                {
                    throw new ArgumentException($"{nameof(svgFilePath)} is null, empty or whitespace.", nameof(svgFilePath));
                }
                if (!File.Exists(svgFilePath))
                {
                    throw new FileNotFoundException("SVG file not found.", svgFilePath);
                }

                XDocument doc = XDocument.Load(svgFilePath);

                var pathElements = doc.Descendants()
                .Where(e => string.Equals(e.Name.LocalName, "path", StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(idPrefix))
                {
                    pathElements = pathElements.Where(e => ((string)e.Attribute("id")).StartsWith(idPrefix));
                }

                return pathElements
                    .Select(e => (string)e.Attribute("d"))
                    .Where(s => !string.IsNullOrWhiteSpace(s));
            }
        }
    }
}
