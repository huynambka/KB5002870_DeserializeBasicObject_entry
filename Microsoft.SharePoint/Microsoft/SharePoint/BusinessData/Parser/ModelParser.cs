using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C1 RID: 14017
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class ModelParser
	{
		// Token: 0x06020765 RID: 132965 RVA: 0x00B3E808 File Offset: 0x00B3CA08
		internal static TModel ReadXml<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, ModelParser.CreateModel<TModel> creationDelegate, ReadResources<TModel> postCreationDelegate, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
		{
			TModel tmodel = default(TModel);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Model") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				tmodel = creationDelegate(text, false);
				context.ImportedModel = tmodel;
				xmlReader.Read();
				postCreationDelegate(tmodel);
				ModelParser.ReadChildren<TModel, TLobSystem>(xmlReader, context, tmodel, packageContents, readLobSystemsDelegate);
				return tmodel;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageRootInvalid"), new object[]
			{
				"Model",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				xmlReader.Name,
				xmlReader.NamespaceURI
			}));
		}

		// Token: 0x06020766 RID: 132966 RVA: 0x00B3E8F8 File Offset: 0x00B3CAF8
		private static void ReadChildren<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, TModel model, PackageContents packageContents, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("LobSystems"))
			{
				try
				{
					xmlReader.Read();
				}
				catch (XmlSchemaValidationException ex)
				{
					if ((packageContents & PackageContents.Model) == PackageContents.Model)
					{
						throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelParser_ResourceInsteadOfModel"), ex);
					}
					throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelParser_ModelInsteadOfResource"), ex);
				}
				do
				{
					readLobSystemsDelegate(model);
				}
				while (xmlReader.Name.Equals("LobSystem") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("LobSystems") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
					xmlReader.Read();
				}
			}
		}

		// Token: 0x06020767 RID: 132967 RVA: 0x00B3E9D8 File Offset: 0x00B3CBD8
		internal static TModel MergeXml<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TModel> findModel, ReadResources<TModel> postMergeDelegate, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			TModel tmodel = default(TModel);
			if (xmlReader.Name != null && xmlReader.Name.Equals("Model") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				tmodel = findModel(text);
				context.ImportedModel = tmodel;
				xmlReader.Read();
				postMergeDelegate(tmodel);
				ModelParser.ReadChildren<TModel, TLobSystem>(xmlReader, context, tmodel, packageContents, readLobSystemsDelegate);
				return tmodel;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Model",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x020036C2 RID: 14018
		// (Invoke) Token: 0x06020769 RID: 132969
		internal delegate TModel CreateModel<TModel>(string name, bool isCached);
	}
}
