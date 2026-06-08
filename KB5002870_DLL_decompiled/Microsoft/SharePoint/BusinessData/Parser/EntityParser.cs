using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class EntityParser
{
	internal delegate TEntity CreateEntity<TEntity>(string @namespace, string name, string displayName, bool isCached, Version version, uint estimatedInstanceCount, CacheUsage defaultOperationMode);

	internal delegate TMetadataObjectTarget FindNamespacedMetadataObject<TMetadataObjectTarget>(string @namespace, string name, Version version);

	internal static TEntity ReadXml<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(XmlReader xmlReader, ParseContext context, CreateEntity<TEntity> creationDelegate, ReadResources<TEntity> postCreationDelegate, ReadChildData<TEntity, TIdentifier> readIdentifiersDelegate, ReadChildData<TEntity, TMethod> readMethodsDelegate, ReadChildData<TEntity, TAssociationGroup> readAssociationGroupsDelegate, ReadChildData<TEntity, TAction> readActionsDelegate, PackageContents packageContents)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		TEntity val = default(TEntity);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Entity") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("EstimatedInstanceCount");
			string attribute2 = xmlReader.GetAttribute("Namespace");
			string attribute3 = xmlReader.GetAttribute("Version");
			string attribute4 = xmlReader.GetAttribute("DefaultOperationMode");
			Version version = null;
			try
			{
				version = new Version(attribute3);
			}
			catch (FormatException inner)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { text, attribute2 }), inner);
			}
			catch (ArgumentException inner2)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { text, attribute2 }), inner2);
			}
			CacheUsage defaultOperationMode = (CacheUsage)((!string.IsNullOrEmpty(attribute4)) ? ((CacheUsage)Enum.Parse(typeof(CacheUsage), attribute4)) : ((CacheUsage)0));
			uint estimatedInstanceCount = 15000u;
			if (!string.IsNullOrEmpty(attribute))
			{
				estimatedInstanceCount = uint.Parse(attribute, NumberFormatInfo.InvariantInfo);
			}
			val = creationDelegate(attribute2, text, displayName, isCached, version, estimatedInstanceCount, defaultOperationMode);
			if (val != null)
			{
				xmlReader.Read();
				postCreationDelegate(val);
				ReadChildren(xmlReader, context, val, readIdentifiersDelegate, readMethodsDelegate, readAssociationGroupsDelegate, readActionsDelegate);
			}
			else
			{
				xmlReader.Skip();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Entity", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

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

	public static TEntity MergeXml<TEntity, TIdentifier, TMethod, TAssociationGroup, TAction>(XmlReader xmlReader, ParseContext context, FindNamespacedMetadataObject<TEntity> findEntityDelegate, ReadResources<TEntity> postMergeDelegate, ReadChildData<TEntity, TIdentifier> readIdentifiersDelegate, ReadChildData<TEntity, TMethod> readMethodsDelegate, ReadChildData<TEntity, TAssociationGroup> readAssociationGroupsDelegate, ReadChildData<TEntity, TAction> readActionsDelegate, PackageContents packageContents)
	{
		TEntity val = default(TEntity);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Entity") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Namespace");
			string attribute2 = xmlReader.GetAttribute("Version");
			Version version = null;
			try
			{
				version = new Version(attribute2);
			}
			catch (FormatException inner)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { text, attribute }), inner);
			}
			catch (ArgumentException inner2)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { text, attribute }), inner2);
			}
			val = findEntityDelegate(attribute, text, version);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TEntity).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			ReadChildren(xmlReader, context, val, readIdentifiersDelegate, readMethodsDelegate, readAssociationGroupsDelegate, readActionsDelegate);
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Entity", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
