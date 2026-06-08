using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D1B RID: 3355
	internal class RemoteWebSiteConfigurationFile
	{
		// Token: 0x06008F54 RID: 36692 RVA: 0x003E3B26 File Offset: 0x003E1D26
		public RemoteWebSiteConfigurationFile(string filePath)
		{
			this.originalFilePath = filePath;
			this.xdoc = SPAppFileSystemUtility.ElevateToLoadXDocument(filePath);
		}

		// Token: 0x06008F55 RID: 36693 RVA: 0x003E3B44 File Offset: 0x003E1D44
		public void AddOrUpdateAppSettingsValue(string name, string value)
		{
			XElement xelement = RemoteWebSiteConfigurationFile.AddOrSelectSingleXElement(this.xdoc.Root, "appSettings");
			RemoteWebSiteConfigurationFile.AddOrUpdateKeyValueElement(xelement, name, value);
		}

		// Token: 0x06008F56 RID: 36694 RVA: 0x003E3BDC File Offset: 0x003E1DDC
		public bool TryGetAppSettingsValue(string key, out string value)
		{
			XElement xelement = this.xdoc.Root.Element("appSettings");
			IEnumerable<XElement> enumerable = xelement.Elements("add");
			IEnumerable<string> enumerable2 = enumerable.Where<XElement>((XElement e) => e.Attribute("key") != null && string.Equals(key, e.Attribute("key").Value, StringComparison.Ordinal)).Select<XElement, string>(delegate(XElement e)
			{
				if (e.Attribute("value") != null)
				{
					return e.Attribute("value").Value;
				}
				return null;
			});
			if (enumerable2.Count<string>() == 0)
			{
				value = null;
				return false;
			}
			value = enumerable2.First<string>();
			return true;
		}

		// Token: 0x06008F57 RID: 36695 RVA: 0x003E3C6D File Offset: 0x003E1E6D
		public void Save()
		{
			this.xdoc.Save(this.originalFilePath);
		}

		// Token: 0x06008F58 RID: 36696 RVA: 0x003E3CC0 File Offset: 0x003E1EC0
		private static void AddOrUpdateKeyValueElement(XElement rootElement, string keyAttributeValue, string valueAttributeValue)
		{
			IEnumerable<XElement> enumerable = from ele in rootElement.Elements("add")
				where ele.Attribute("key") != null && string.Equals(ele.Attribute("key").Value, keyAttributeValue, StringComparison.Ordinal)
				select ele;
			XElement xelement;
			if (enumerable.Count<XElement>() > 0)
			{
				xelement = enumerable.First<XElement>();
				RemoteWebSiteConfigurationFile.AddOrUpdateAttribute(xelement, "value", valueAttributeValue);
				return;
			}
			xelement = new XElement("add");
			RemoteWebSiteConfigurationFile.AddOrUpdateAttribute(xelement, "key", keyAttributeValue);
			RemoteWebSiteConfigurationFile.AddOrUpdateAttribute(xelement, "value", valueAttributeValue);
			rootElement.Add(xelement);
		}

		// Token: 0x06008F59 RID: 36697 RVA: 0x003E3D50 File Offset: 0x003E1F50
		private static void AddOrUpdateAttribute(XElement element, string attributeName, string value)
		{
			XAttribute xattribute = element.Attribute(attributeName);
			if (xattribute == null)
			{
				xattribute = new XAttribute(attributeName, value);
				element.Add(xattribute);
				return;
			}
			xattribute.Value = value;
		}

		// Token: 0x06008F5A RID: 36698 RVA: 0x003E3D8C File Offset: 0x003E1F8C
		private static XElement AddOrSelectSingleXElement(XElement rootElement, string elementName)
		{
			XElement xelement = rootElement.Elements(elementName).FirstOrDefault<XElement>();
			if (xelement == null)
			{
				xelement = new XElement(elementName);
				rootElement.AddFirst(xelement);
			}
			return xelement;
		}

		// Token: 0x04004FFC RID: 20476
		private const string appSettingsName = "appSettings";

		// Token: 0x04004FFD RID: 20477
		private const string addElementName = "add";

		// Token: 0x04004FFE RID: 20478
		private const string keyAttributeName = "key";

		// Token: 0x04004FFF RID: 20479
		private const string valueAttributeName = "value";

		// Token: 0x04005000 RID: 20480
		private XDocument xdoc;

		// Token: 0x04005001 RID: 20481
		private string originalFilePath;
	}
}
