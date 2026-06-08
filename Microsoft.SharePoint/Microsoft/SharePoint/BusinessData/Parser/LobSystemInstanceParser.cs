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
	// Token: 0x020036B0 RID: 14000
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class LobSystemInstanceParser
	{
		// Token: 0x06020719 RID: 132889 RVA: 0x00B3C5F0 File Offset: 0x00B3A7F0
		public static TLobSystemInstance MergeXml<TLobSystemInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TLobSystemInstance> findLobSystemInstanceDelegate, ReadResources<TLobSystemInstance> postMergeDelegate)
		{
			TLobSystemInstance tlobSystemInstance = default(TLobSystemInstance);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("LobSystemInstance") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"LobSystemInstance",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tlobSystemInstance = findLobSystemInstanceDelegate(text);
			if (tlobSystemInstance == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(ILobSystemInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tlobSystemInstance);
			if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tlobSystemInstance;
		}

		// Token: 0x0602071A RID: 132890 RVA: 0x00B3C774 File Offset: 0x00B3A974
		public static TLobSystemInstance ReadXml<TLobSystemInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, LobSystemInstanceParser.CreateLobSystemInstance<TLobSystemInstance> creationDelegate, ReadResources<TLobSystemInstance> postCreationDelegate)
		{
			TLobSystemInstance tlobSystemInstance = default(TLobSystemInstance);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				tlobSystemInstance = creationDelegate(text, text2, flag);
				xmlReader.Read();
				postCreationDelegate(tlobSystemInstance);
				if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tlobSystemInstance;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"LobSystemInstance",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x020036B1 RID: 14001
		// (Invoke) Token: 0x0602071C RID: 132892
		internal delegate TLobSystemInstance CreateLobSystemInstance<TLobSystemInstance>(string name, string displayName, bool isCached);
	}
}
