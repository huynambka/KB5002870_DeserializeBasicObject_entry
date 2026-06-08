using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036AE RID: 13998
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class IdentifierParser
	{
		// Token: 0x06020713 RID: 132883 RVA: 0x00B3C2F4 File Offset: 0x00B3A4F4
		internal static TIdentifier ReadXml<TIdentifier>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, IdentifierParser.CreateIdentifier<TIdentifier> creationDelegate, ReadResources<TIdentifier> postCreationDelegate)
		{
			TIdentifier tidentifier = default(TIdentifier);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Identifier") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("TypeName");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("TypeName", xmlReader, context);
				}
				tidentifier = creationDelegate(text, text2, flag, attribute);
				xmlReader.Read();
				postCreationDelegate(tidentifier);
				if (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tidentifier;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Identifier",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x06020714 RID: 132884 RVA: 0x00B3C46C File Offset: 0x00B3A66C
		public static TIdentifier MergeXml<TIdentifier>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TIdentifier> findIdentifierDelegate, ReadResources<TIdentifier> postMergeDelegate)
		{
			TIdentifier tidentifier = default(TIdentifier);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Identifier") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Identifier",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tidentifier = findIdentifierDelegate(text);
			if (tidentifier == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TIdentifier).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tidentifier);
			if (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tidentifier;
		}

		// Token: 0x020036AF RID: 13999
		// (Invoke) Token: 0x06020716 RID: 132886
		internal delegate TIdentifier CreateIdentifier<TIdentifier>(string name, string displayName, bool isCached, string typeName);
	}
}
