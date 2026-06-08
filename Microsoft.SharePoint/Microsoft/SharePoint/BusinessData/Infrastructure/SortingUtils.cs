using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200361B RID: 13851
	internal static class SortingUtils
	{
		// Token: 0x06020369 RID: 131945 RVA: 0x00B29DE8 File Offset: 0x00B27FE8
		internal static List<SortingUtils.SortType> GetListOfSortTypesFromXml(string xmlSortInput)
		{
			if (string.IsNullOrEmpty(xmlSortInput))
			{
				return null;
			}
			List<SortingUtils.SortType> list = new List<SortingUtils.SortType>();
			XmlDocument xmlDocument = new XmlDocument();
			TextReader textReader = null;
			try
			{
				textReader = new StringReader(xmlSortInput);
				using (XmlReader xmlReader = XmlReader.Create(textReader))
				{
					textReader = null;
					xmlDocument.Load(xmlReader);
				}
			}
			finally
			{
				if (textReader != null)
				{
					textReader.Dispose();
				}
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectSingleNode("Sort").SelectNodes("Param");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				SortingUtils.SortType sortType = new SortingUtils.SortType();
				bool flag = xmlNode.Attributes["Ascending"] == null || XmlConvert.ToBoolean(xmlNode.Attributes["Ascending"].Value.ToLowerInvariant());
				if (xmlNode.Attributes["Name"] != null)
				{
					sortType.ColumnName = xmlNode.Attributes["Name"].Value;
					sortType.Ascending = flag;
					list.Add(sortType);
				}
			}
			return list;
		}

		// Token: 0x0200361C RID: 13852
		internal class SortType
		{
			// Token: 0x1700A4F6 RID: 42230
			// (get) Token: 0x0602036A RID: 131946 RVA: 0x00B29F44 File Offset: 0x00B28144
			// (set) Token: 0x0602036B RID: 131947 RVA: 0x00B29F4C File Offset: 0x00B2814C
			public bool Ascending { get; set; }

			// Token: 0x1700A4F7 RID: 42231
			// (get) Token: 0x0602036C RID: 131948 RVA: 0x00B29F55 File Offset: 0x00B28155
			// (set) Token: 0x0602036D RID: 131949 RVA: 0x00B29F5D File Offset: 0x00B2815D
			public string ColumnName { get; set; }
		}
	}
}
