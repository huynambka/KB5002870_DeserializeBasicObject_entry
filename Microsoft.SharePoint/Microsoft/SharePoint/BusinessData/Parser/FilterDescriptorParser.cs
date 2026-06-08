using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036AC RID: 13996
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class FilterDescriptorParser
	{
		// Token: 0x0602070D RID: 132877 RVA: 0x00B3BF90 File Offset: 0x00B3A190
		internal static TFilterDescriptor ReadXml<TFilterDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FilterDescriptorParser.CreateFilterDescriptor<TFilterDescriptor> creationDelegate, ReadResources<TFilterDescriptor> postCreationDelegate)
		{
			TFilterDescriptor tfilterDescriptor = default(TFilterDescriptor);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("Type");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
				}
				string text3 = xmlReader.GetAttribute("FilterField");
				if (text3 == null)
				{
					text3 = string.Empty;
				}
				FilterType filterType = (FilterType)0;
				try
				{
					filterType = (FilterType)Enum.Parse(typeof(FilterType), attribute);
				}
				catch (ArgumentException)
				{
					MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
				}
				if (filterType == (FilterType)0)
				{
					MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
				}
				tfilterDescriptor = creationDelegate(text, text2, flag, filterType, text3);
				xmlReader.Read();
				postCreationDelegate(tfilterDescriptor);
				if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tfilterDescriptor;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"FilterDescriptor",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x0602070E RID: 132878 RVA: 0x00B3C170 File Offset: 0x00B3A370
		public static TFilterDescriptor MergeXml<TFilterDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TFilterDescriptor> findFilterDescriptorDelegate, ReadResources<TFilterDescriptor> postMergeDelegate)
		{
			TFilterDescriptor tfilterDescriptor = default(TFilterDescriptor);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("FilterDescriptor") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"FilterDescriptor",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tfilterDescriptor = findFilterDescriptorDelegate(text);
			if (tfilterDescriptor == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TFilterDescriptor).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tfilterDescriptor);
			if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tfilterDescriptor;
		}

		// Token: 0x020036AD RID: 13997
		// (Invoke) Token: 0x06020710 RID: 132880
		internal delegate TFilterDescriptor CreateFilterDescriptor<TFilterDescriptor>(string name, string displayName, bool isCached, FilterType type, string filterField);
	}
}
