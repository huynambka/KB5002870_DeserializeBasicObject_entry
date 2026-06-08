using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x0200369F RID: 13983
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class ActionParser
	{
		// Token: 0x060206DD RID: 132829 RVA: 0x00B3AC4C File Offset: 0x00B38E4C
		internal static TAction ReadXml<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, ActionParser.CreateAction<TAction> creationDelegate, ReadResources<TAction> postCreationDelegate, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
		{
			TAction taction = default(TAction);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Action") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("Position");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Position", xmlReader, context);
				}
				string attribute2 = xmlReader.GetAttribute("IsOpenedInNewWindow");
				string attribute3 = xmlReader.GetAttribute("Url");
				string attribute4 = xmlReader.GetAttribute("ImageUrl");
				taction = creationDelegate(text, text2, flag, byte.Parse(attribute, NumberFormatInfo.InvariantInfo), XmlConvert.ToBoolean(attribute2), attribute3, attribute4);
				xmlReader.Read();
				postCreationDelegate(taction);
				ActionParser.ReadChildren<TAction, TActionParameter>(xmlReader, context, taction, packageContents, readActionParametersDelegate);
				return taction;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Action",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x060206DE RID: 132830 RVA: 0x00B3ADCC File Offset: 0x00B38FCC
		private static void ReadChildren<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, TAction action, PackageContents packageContents, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("ActionParameters"))
			{
				xmlReader.Read();
				do
				{
					readActionParametersDelegate(action);
				}
				while (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("ActionParameters") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
					xmlReader.Read();
				}
			}
		}

		// Token: 0x060206DF RID: 132831 RVA: 0x00B3AE64 File Offset: 0x00B39064
		internal static TAction MergeXml<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TAction> findActionDelegate, ReadResources<TAction> postMergeDelegate, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
		{
			TAction taction = default(TAction);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Action") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Action",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			taction = findActionDelegate(text);
			if (taction == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TAction).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(taction);
			ActionParser.ReadChildren<TAction, TActionParameter>(xmlReader, context, taction, packageContents, readActionParametersDelegate);
			return taction;
		}

		// Token: 0x020036A0 RID: 13984
		// (Invoke) Token: 0x060206E1 RID: 132833
		internal delegate TAction CreateAction<TAction>(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl);
	}
}
