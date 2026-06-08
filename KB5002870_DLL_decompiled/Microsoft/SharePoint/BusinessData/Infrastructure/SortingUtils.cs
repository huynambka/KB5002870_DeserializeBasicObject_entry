using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class SortingUtils
{
	internal class SortType
	{
		public bool Ascending { get; set; }

		public string ColumnName { get; set; }
	}

	internal static List<SortType> GetListOfSortTypesFromXml(string xmlSortInput)
	{
		if (string.IsNullOrEmpty(xmlSortInput))
		{
			return null;
		}
		List<SortType> list = new List<SortType>();
		XmlDocument xmlDocument = new XmlDocument();
		bool flag = true;
		TextReader textReader = null;
		try
		{
			textReader = new StringReader(xmlSortInput);
			using XmlReader reader = XmlReader.Create(textReader);
			textReader = null;
			xmlDocument.Load(reader);
		}
		finally
		{
			textReader?.Dispose();
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectSingleNode("Sort").SelectNodes("Param");
		foreach (XmlNode item in xmlNodeList)
		{
			SortType sortType = new SortType();
			flag = item.Attributes["Ascending"] == null || XmlConvert.ToBoolean(item.Attributes["Ascending"].Value.ToLowerInvariant());
			if (item.Attributes["Name"] != null)
			{
				sortType.ColumnName = item.Attributes["Name"].Value;
				sortType.Ascending = flag;
				list.Add(sortType);
			}
		}
		return list;
	}
}
