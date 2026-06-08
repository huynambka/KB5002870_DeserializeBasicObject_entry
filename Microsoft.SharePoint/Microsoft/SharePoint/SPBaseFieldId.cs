using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E7 RID: 5095
	internal class SPBaseFieldId
	{
		// Token: 0x0600CB7E RID: 52094 RVA: 0x00517FA1 File Offset: 0x005161A1
		internal static bool Contains(SPBaseType bt, Guid fid)
		{
			if (SPBaseFieldId.s_dict == null)
			{
				SPBaseFieldId.BuildDict();
			}
			return SPBaseFieldId.s_dict.ContainsKey(bt) && SPBaseFieldId.s_dict[bt].ContainsKey(fid);
		}

		// Token: 0x0600CB7F RID: 52095 RVA: 0x00517FCF File Offset: 0x005161CF
		internal static Dictionary<Guid, bool> FieldIdsOfBaseType(SPBaseType bt)
		{
			if (SPBaseFieldId.s_dict == null)
			{
				SPBaseFieldId.BuildDict();
			}
			if (!SPBaseFieldId.s_dict.ContainsKey(bt))
			{
				return null;
			}
			return SPBaseFieldId.s_dict[bt];
		}

		// Token: 0x0600CB80 RID: 52096 RVA: 0x00517FF8 File Offset: 0x005161F8
		internal static int BaseTypesFromFieldId(Guid fid)
		{
			int num = 0;
			foreach (object obj in SPBaseFieldId.s_baseTypeValues)
			{
				SPBaseType spbaseType = (SPBaseType)obj;
				if (SPBaseFieldId.Contains(spbaseType, fid))
				{
					num |= 1 << (int)spbaseType;
				}
			}
			return num;
		}

		// Token: 0x0600CB81 RID: 52097 RVA: 0x00518060 File Offset: 0x00516260
		private static void BuildDict()
		{
			Dictionary<SPBaseType, Dictionary<Guid, bool>> dictionary = new Dictionary<SPBaseType, Dictionary<Guid, bool>>();
			XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument("Global\\xml\\onet.xml", null);
			XmlNodeList xmlNodeList = globalXmlDocument.DocumentElement.SelectNodes("/Project/BaseTypes/BaseType");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement.HasAttribute("Type"))
				{
					string value = xmlElement.Attributes["Type"].Value;
					int num = int.Parse(value, CultureInfo.InvariantCulture);
					if (num >= 0 && num <= 5)
					{
						SPBaseType spbaseType = (SPBaseType)num;
						Dictionary<Guid, bool> dictionary2 = SPBaseFieldId.ProcessBaseType(xmlElement);
						dictionary.Add(spbaseType, dictionary2);
					}
				}
			}
			SPBaseFieldId.s_dict = dictionary;
		}

		// Token: 0x0600CB82 RID: 52098 RVA: 0x00518140 File Offset: 0x00516340
		private static Dictionary<Guid, bool> ProcessBaseType(XmlElement xe)
		{
			XmlNodeList xmlNodeList = xe.SelectNodes("MetaData/Fields/Field");
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement.HasAttribute("ID"))
				{
					dictionary.Add(new Guid(xmlElement.Attributes["ID"].Value), true);
				}
			}
			return dictionary;
		}

		// Token: 0x04008311 RID: 33553
		private static Dictionary<SPBaseType, Dictionary<Guid, bool>> s_dict;

		// Token: 0x04008312 RID: 33554
		private static Array s_baseTypeValues = Enum.GetValues(typeof(SPBaseType));
	}
}
