using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x0200369D RID: 13981
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class ActionParameterParser
	{
		// Token: 0x060206D7 RID: 132823 RVA: 0x00B3A96C File Offset: 0x00B38B6C
		internal static TActionParameter ReadXml<TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, ActionParameterParser.CreateActionParameter<TActionParameter> creationDelegate, ReadResources<TActionParameter> postCreationDelegate, ReadChildData<TActionParameter, TActionParameter> postCreationValidation)
		{
			TActionParameter tactionParameter = default(TActionParameter);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("ActionParameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("Index");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Index", xmlReader, context);
				}
				tactionParameter = creationDelegate(text, text2, flag, byte.Parse(attribute, NumberFormatInfo.InvariantInfo));
				xmlReader.Read();
				postCreationDelegate(tactionParameter);
				postCreationValidation(tactionParameter);
				if (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tactionParameter;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"ActionParameter",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x060206D8 RID: 132824 RVA: 0x00B3AAE0 File Offset: 0x00B38CE0
		public static TActionParameter MergeXml<TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TActionParameter> findActionParameterDelegate, ReadResources<TActionParameter> postMergeDelegate)
		{
			TActionParameter tactionParameter = default(TActionParameter);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("ActionParameter") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"ActionParameter",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tactionParameter = findActionParameterDelegate(text);
			if (tactionParameter == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TActionParameter).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tactionParameter);
			if (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tactionParameter;
		}

		// Token: 0x0200369E RID: 13982
		// (Invoke) Token: 0x060206DA RID: 132826
		internal delegate TActionParameter CreateActionParameter<TActionParameter>(string name, string displayName, bool isCached, byte index);
	}
}
