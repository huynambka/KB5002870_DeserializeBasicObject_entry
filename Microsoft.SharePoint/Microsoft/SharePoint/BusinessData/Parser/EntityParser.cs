using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036A9 RID: 13993
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class EntityParser
	{
		// Token: 0x06020702 RID: 132866 RVA: 0x00B3B8D8 File Offset: 0x00B39AD8
		internal static TEntity ReadXml<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(XmlReader xmlReader, ParseContext context, EntityParser.CreateEntity<TEntity> creationDelegate, ReadResources<TEntity> postCreationDelegate, ReadChildData<TEntity, TIdentifier> readIdentifiersDelegate, ReadChildData<TEntity, TMethod> readMethodsDelegate, ReadChildData<TEntity, TAssociationGroup> readAssociationGroupsDelegate, ReadChildData<TEntity, TAction> readActionsDelegate, PackageContents packageContents)
		{
			TEntity tentity = default(TEntity);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Entity") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("EstimatedInstanceCount");
				string attribute2 = xmlReader.GetAttribute("Namespace");
				string attribute3 = xmlReader.GetAttribute("Version");
				string attribute4 = xmlReader.GetAttribute("DefaultOperationMode");
				Version version = null;
				try
				{
					version = new Version(attribute3);
				}
				catch (FormatException ex)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { text, attribute2 }), ex);
				}
				catch (ArgumentException ex2)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { text, attribute2 }), ex2);
				}
				CacheUsage cacheUsage;
				if (string.IsNullOrEmpty(attribute4))
				{
					cacheUsage = CacheUsage.Default;
				}
				else
				{
					cacheUsage = (CacheUsage)Enum.Parse(typeof(CacheUsage), attribute4);
				}
				uint num = 15000U;
				if (!string.IsNullOrEmpty(attribute))
				{
					num = uint.Parse(attribute, NumberFormatInfo.InvariantInfo);
				}
				tentity = creationDelegate(attribute2, text, text2, flag, version, num, cacheUsage);
				if (tentity != null)
				{
					xmlReader.Read();
					postCreationDelegate(tentity);
					EntityParser.ReadChildren<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(xmlReader, context, tentity, readIdentifiersDelegate, readMethodsDelegate, readAssociationGroupsDelegate, readActionsDelegate);
				}
				else
				{
					xmlReader.Skip();
				}
				if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tentity;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Entity",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x06020703 RID: 132867 RVA: 0x00B3BB48 File Offset: 0x00B39D48
		private static void ReadChildren<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(XmlReader xmlReader, ParseContext context, TEntity entity, ReadChildData<TEntity, TIdentifier> readIdentifiersDelegate, ReadChildData<TEntity, TMethod> readMethodsDelegate, ReadChildData<TEntity, TAssociationGroup> readAssociationGroupsDelegate, ReadChildData<TEntity, TAction> readActionsDelegate)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("Identifiers"))
			{
				xmlReader.Read();
				do
				{
					readIdentifiersDelegate(entity);
				}
				while (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("Identifiers") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("Methods"))
			{
				xmlReader.Read();
				do
				{
					readMethodsDelegate(entity);
				}
				while (xmlReader.Name.Equals("Method") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("Methods") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("AssociationGroups"))
			{
				xmlReader.Read();
				do
				{
					readAssociationGroupsDelegate(entity);
				}
				while (xmlReader.Name.Equals("AssociationGroup") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("AssociationGroups") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("Actions"))
			{
				xmlReader.Read();
				do
				{
					readActionsDelegate(entity);
				}
				while (xmlReader.Name.Equals("Action") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("Actions") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
					xmlReader.Read();
				}
			}
		}

		// Token: 0x06020704 RID: 132868 RVA: 0x00B3BD60 File Offset: 0x00B39F60
		public static TEntity MergeXml<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(XmlReader xmlReader, ParseContext context, EntityParser.FindNamespacedMetadataObject<TEntity> findEntityDelegate, ReadResources<TEntity> postMergeDelegate, ReadChildData<TEntity, TIdentifier> readIdentifiersDelegate, ReadChildData<TEntity, TMethod> readMethodsDelegate, ReadChildData<TEntity, TAssociationGroup> readAssociationGroupsDelegate, ReadChildData<TEntity, TAction> readActionsDelegate, PackageContents packageContents)
		{
			TEntity tentity = default(TEntity);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Entity") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Entity",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Namespace");
			string attribute2 = xmlReader.GetAttribute("Version");
			Version version = null;
			try
			{
				version = new Version(attribute2);
			}
			catch (FormatException ex)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { text, attribute }), ex);
			}
			catch (ArgumentException ex2)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { text, attribute }), ex2);
			}
			tentity = findEntityDelegate(attribute, text, version);
			if (tentity == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TEntity).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tentity);
			EntityParser.ReadChildren<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(xmlReader, context, tentity, readIdentifiersDelegate, readMethodsDelegate, readAssociationGroupsDelegate, readActionsDelegate);
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tentity;
		}

		// Token: 0x020036AA RID: 13994
		// (Invoke) Token: 0x06020706 RID: 132870
		internal delegate TEntity CreateEntity<TEntity>(string @namespace, string name, string displayName, bool isCached, Version version, uint estimatedInstanceCount, CacheUsage defaultOperationMode);

		// Token: 0x020036AB RID: 13995
		// (Invoke) Token: 0x0602070A RID: 132874
		internal delegate TMetadataObjectTarget FindNamespacedMetadataObject<TMetadataObjectTarget>(string @namespace, string name, Version version);
	}
}
