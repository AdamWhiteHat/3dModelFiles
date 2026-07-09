using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Xml;
using System.Xml.Linq;

namespace Wpf3DModelFiles
{
    public static partial class _3MFFile
    {
        private static string XPath_Material = "/model/resources/basematerials/base/@displaycolor";
        private static string XPath_Vertex = "/model/resources/object/mesh/vertices/vertex";
        private static string XPath_Triangle = "/model/resources/object/mesh/triangles/triangle";
        private static string XPath_Transform = "/model/build/item/@transform";
        private static string XPath_TransformId = "/model/build/item/@objectid";

        public static List<CommonFileData> Load(FileInfo source)
        {
            if (!source.Exists)
            {
                throw new FileNotFoundException("File not found.", source.FullName);
            }
            if (source.Length < 1)
            {
                throw new FileFormatException("File is empty.");
            }

            string modelFile = Archive.ExtractModelFile(source);

            List<CommonFileData> results = Read.ModelFile(modelFile).ToList();
            return results;
        }

        public static bool Save(List<CommonFileData> data, FileInfo destination)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            List<int> ids = data.Select(cfd => cfd.ID).ToList();
            List<int> uniqueIds = ids.Distinct().ToList();
            if (ids.Count != uniqueIds.Count)
            {
                AutoCounter idCounter = new AutoCounter();
                foreach (var fileData in data)
                {
                    fileData.ID = idCounter.GetNext();
                }
            }

            string modelFile = Write.Model(data);

            return Archive.PackModelFile(modelFile, destination);
        }
    }
}
