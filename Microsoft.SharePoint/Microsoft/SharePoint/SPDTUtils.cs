using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D8 RID: 5848
	internal static class SPDTUtils
	{
		// Token: 0x0600EDCF RID: 60879 RVA: 0x005D26E8 File Offset: 0x005D08E8
		public static byte[] EncodeProperties(Hashtable htProps)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement(SPDTUtils.s_SerializedPropertiesRoot);
			xmlDocument.AppendChild(xmlElement);
			xmlElement.SetAttribute(SPDTUtils.Version, SPDTUtils.CurVer.ToString(CultureInfo.InvariantCulture));
			foreach (object obj in htProps.Keys)
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement(SPDTUtils.s_SerializedProperty);
				xmlElement2.SetAttribute(SPDTUtils.s_SerializedPropertyName, obj.ToString());
				xmlElement2.InnerText = htProps[obj].ToString();
				xmlElement.AppendChild(xmlElement2);
			}
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				xmlDocument.Save(memoryStream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600EDD0 RID: 60880 RVA: 0x005D27DC File Offset: 0x005D09DC
		public static Hashtable DecodeProperties(byte[] rgProps)
		{
			Hashtable hashtable = new Hashtable();
			XmlDocument xmlDocument = new XmlDocument();
			using (MemoryStream memoryStream = new MemoryStream(rgProps))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(memoryStream))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			hashtable.Add(SPDTUtils.Version, xmlDocument.DocumentElement.GetAttribute(SPDTUtils.Version));
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlElement xmlElement = (XmlElement)obj;
				string attribute = xmlElement.GetAttribute(SPDTUtils.s_SerializedPropertyName);
				hashtable.Add(attribute, xmlElement.InnerText);
			}
			return hashtable;
		}

		// Token: 0x04009542 RID: 38210
		public static int CurVer = 2;

		// Token: 0x04009543 RID: 38211
		public static string Version = "ver";

		// Token: 0x04009544 RID: 38212
		public static string ConfigInfo = "ci";

		// Token: 0x04009545 RID: 38213
		public static string PeopleToAlert = "pta";

		// Token: 0x04009546 RID: 38214
		public static string AccountName = "an";

		// Token: 0x04009547 RID: 38215
		public static string SiteUrl = "su";

		// Token: 0x04009548 RID: 38216
		public static string HandlerAssembly = "ha";

		// Token: 0x04009549 RID: 38217
		public static string HandlerClass = "hc";

		// Token: 0x0400954A RID: 38218
		public static string TransformerId = "ti";

		// Token: 0x0400954B RID: 38219
		public static string NewFileName = "nf";

		// Token: 0x0400954C RID: 38220
		public static string SendACopy = "sc";

		// Token: 0x0400954D RID: 38221
		public static string SiteId = "si";

		// Token: 0x0400954E RID: 38222
		public static string WebId = "wi";

		// Token: 0x0400954F RID: 38223
		public static string FileId = "fi";

		// Token: 0x04009550 RID: 38224
		private static string s_SerializedPropertiesRoot = "ps";

		// Token: 0x04009551 RID: 38225
		private static string s_SerializedProperty = "p";

		// Token: 0x04009552 RID: 38226
		private static string s_SerializedPropertyName = "n";
	}
}
