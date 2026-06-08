using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036A1 RID: 13985
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class AssociationParser
	{
		// Token: 0x060206E4 RID: 132836 RVA: 0x00B3AFB4 File Offset: 0x00B391B4
		internal static TAssociation ReadXml<TAssociation, TTypeDescriptor, TEntity2, TEntity, TParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, AssociationParser.FindEntity<TEntity> findEntity, FindMetadataObject<TParameter> findReturnParameterDelegate, FindMetadataObjectFromSource<TParameter, TTypeDescriptor> findReturnTypeDescriptorDelegate, AssociationParser.CreateAssociation<TAssociation, TTypeDescriptor, TEntity> creationDelegate, AssociationParser.AppendLocalizedDisplayNamesPropertiesAndSecurity<TAssociation> postCreationDelegate) where TEntity2 : IParseContextMetadataObject
		{
			TAssociation tassociation = default(TAssociation);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Association") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Association",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
			}
			MethodInstanceType methodInstanceType = (MethodInstanceType)Enum.Parse(typeof(MethodInstanceType), attribute);
			if (methodInstanceType != MethodInstanceType.AssociationNavigator && methodInstanceType != MethodInstanceType.Associator && methodInstanceType != MethodInstanceType.Disassociator && methodInstanceType != MethodInstanceType.BulkAssociatedIdEnumerator && methodInstanceType != MethodInstanceType.BulkAssociationNavigator)
			{
				throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_AssociationAdmin_BadStereotype"), context);
			}
			string attribute2 = xmlReader.GetAttribute("ReturnParameterName");
			if (attribute2 == null && methodInstanceType == MethodInstanceType.AssociationNavigator)
			{
				MetadataObjectParser.ResolveMissingAttribute("ReturnParameterName", xmlReader, context);
			}
			string attribute3 = xmlReader.GetAttribute("ReturnTypeDescriptorName");
			string text3 = xmlReader.GetAttribute("ReturnTypeDescriptorPath");
			xmlReader.Read();
			IDictionary dictionary = new HybridDictionary();
			MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames, dictionary);
			IDictionary dictionary2 = new HybridDictionary();
			MetadataObjectParser.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties, dictionary2, text, typeof(TAssociation));
			IAccessControlList accessControlList = AccessControlListParser.ReadXml(xmlReader, context, (packageContents & PackageContents.Permissions) != PackageContents.Permissions);
			IList<TEntity> sources = AssociationParser.GetSources<TEntity>(xmlReader, context, findEntity);
			TEntity destination = AssociationParser.GetDestination<TEntity>(xmlReader, context, findEntity);
			TParameter tparameter = findReturnParameterDelegate(attribute2);
			TTypeDescriptor ttypeDescriptor = default(TTypeDescriptor);
			if (tparameter != null)
			{
				if (!string.IsNullOrEmpty(attribute3))
				{
					context.AddError(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceParser_ReturnTypeDescriptorNameDeprecated"));
				}
				if (string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(attribute3))
				{
					text3 = string.Format(CultureInfo.InvariantCulture, "\0{0}", new object[] { attribute3 });
				}
				ttypeDescriptor = findReturnTypeDescriptorDelegate(text3, tparameter);
			}
			TEntity[] array = new TEntity[sources.Count];
			sources.CopyTo(array, 0);
			tassociation = creationDelegate(text, text2, flag, methodInstanceType, ttypeDescriptor, destination, array);
			postCreationDelegate(tassociation, dictionary, dictionary2, accessControlList);
			xmlReader.Read();
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tassociation;
		}

		// Token: 0x060206E5 RID: 132837 RVA: 0x00B3B294 File Offset: 0x00B39494
		private static TEntity GetDestination<TEntity>(XmlReader xmlReader, ParseContext context, AssociationParser.FindEntity<TEntity> findEntity)
		{
			TEntity tentity = default(TEntity);
			if (xmlReader.Name.Equals("DestinationEntity"))
			{
				string attribute = xmlReader.GetAttribute("Name");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Name", xmlReader, context);
				}
				string attribute2 = xmlReader.GetAttribute("Namespace");
				if (attribute2 == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Namespace", xmlReader, context);
				}
				tentity = findEntity(attribute, attribute2);
				xmlReader.Read();
				if (xmlReader.Name.Equals("DestinationEntity") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			return tentity;
		}

		// Token: 0x060206E6 RID: 132838 RVA: 0x00B3B328 File Offset: 0x00B39528
		private static IList<TEntity> GetSources<TEntity>(XmlReader xmlReader, ParseContext context, AssociationParser.FindEntity<TEntity> findEntity)
		{
			IList<TEntity> list = new List<TEntity>();
			while (xmlReader.Name.Equals("SourceEntity"))
			{
				string attribute = xmlReader.GetAttribute("Name");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Name", xmlReader, context);
				}
				string attribute2 = xmlReader.GetAttribute("Namespace");
				if (attribute2 == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Namespace", xmlReader, context);
				}
				list.Add(findEntity(attribute, attribute2));
				xmlReader.Read();
				if (xmlReader.Name.Equals("SourceEntity") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			return list;
		}

		// Token: 0x060206E7 RID: 132839 RVA: 0x00B3B3C0 File Offset: 0x00B395C0
		public static TAssociation MergeXml<TAssociation>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TAssociation> findAssociationDelegate, ReadResources<TAssociation> postMergeDelegate)
		{
			TAssociation tassociation = default(TAssociation);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Association") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Association",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tassociation = findAssociationDelegate(text);
			if (tassociation == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TAssociation).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tassociation);
			if (xmlReader.Name.Equals("Association") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tassociation;
		}

		// Token: 0x020036A2 RID: 13986
		// (Invoke) Token: 0x060206E9 RID: 132841
		internal delegate TEntity FindEntity<TEntity>(string name, string @namespace);

		// Token: 0x020036A3 RID: 13987
		// (Invoke) Token: 0x060206ED RID: 132845
		internal delegate TAssociation CreateAssociation<TAssociation, TTypeDescriptor, TEntity>(string name, string displayName, bool isCached, MethodInstanceType miType, TTypeDescriptor returnTypeDescriptor, TEntity destination, TEntity[] sources);

		// Token: 0x020036A4 RID: 13988
		// (Invoke) Token: 0x060206F1 RID: 132849
		internal delegate void AppendLocalizedDisplayNamesPropertiesAndSecurity<TAssociation>(TAssociation association, IDictionary locNames, IDictionary properties, IAccessControlList acl);
	}
}
