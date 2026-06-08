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
	// Token: 0x020036BB RID: 14011
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class MethodInstanceParser
	{
		// Token: 0x0602074F RID: 132943 RVA: 0x00B3DE18 File Offset: 0x00B3C018
		internal static TMethodInstance ReadXml<TMethodInstance, TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TParameter> findReturnParameterDelegate, FindMetadataObjectFromSource<TParameter, TTypeDescriptor> findReturnTypeDescriptorDelegate, MethodInstanceParser.CreateMethodInstance<TMethodInstance, TTypeDescriptor> creationDelegate, ReadResources<TMethodInstance> postCreationDelegate, MethodInstanceParser.ContainsLimitFilter<TMethodInstance> limitFilterCheckDelegate)
		{
			TMethodInstance tmethodInstance = default(TMethodInstance);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("MethodInstance") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"MethodInstance",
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
			if (methodInstanceType == MethodInstanceType.AssociationNavigator || methodInstanceType == MethodInstanceType.Associator || methodInstanceType == MethodInstanceType.Disassociator || methodInstanceType == MethodInstanceType.BulkAssociatedIdEnumerator || methodInstanceType == MethodInstanceType.BulkAssociationNavigator)
			{
				throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"), context);
			}
			string attribute2 = xmlReader.GetAttribute("Default");
			bool flag2 = !string.IsNullOrEmpty(attribute2) && XmlConvert.ToBoolean(attribute2);
			string attribute3 = xmlReader.GetAttribute("ReturnParameterName");
			TParameter tparameter = findReturnParameterDelegate(attribute3);
			if (attribute3 != null && tparameter == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstance_csI0"), new object[] { attribute3, text }));
			}
			TTypeDescriptor ttypeDescriptor = default(TTypeDescriptor);
			if (tparameter != null)
			{
				string attribute4 = xmlReader.GetAttribute("ReturnTypeDescriptorName");
				string text3 = xmlReader.GetAttribute("ReturnTypeDescriptorPath");
				if (!string.IsNullOrEmpty(attribute4))
				{
					context.AddError(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceParser_ReturnTypeDescriptorNameDeprecated"));
				}
				if (string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(attribute4))
				{
					text3 = string.Format(CultureInfo.InvariantCulture, "\0{0}", new object[] { attribute4 });
				}
				ttypeDescriptor = findReturnTypeDescriptorDelegate(text3, tparameter);
			}
			tmethodInstance = creationDelegate(text, text2, flag, ttypeDescriptor, methodInstanceType, flag2);
			xmlReader.Read();
			if (methodInstanceType == MethodInstanceType.Finder && (packageContents & PackageContents.Model) == PackageContents.Model && !limitFilterCheckDelegate())
			{
				context.AddError(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceParser_NoLimitFilterForFinder"), new object[]
				{
					methodInstanceType.ToString(),
					text
				}));
			}
			postCreationDelegate(tmethodInstance);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tmethodInstance;
		}

		// Token: 0x06020750 RID: 132944 RVA: 0x00B3E138 File Offset: 0x00B3C338
		public static TMethodInstance MergeXml<TMethodInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TMethodInstance> findMethodInstanceDelegate, ReadResources<TMethodInstance> postMergeDelegate)
		{
			TMethodInstance tmethodInstance = default(TMethodInstance);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("MethodInstance") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"MethodInstance",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tmethodInstance = findMethodInstanceDelegate(text);
			if (tmethodInstance == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TMethodInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tmethodInstance);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tmethodInstance;
		}

		// Token: 0x020036BC RID: 14012
		// (Invoke) Token: 0x06020752 RID: 132946
		internal delegate TMethodInstance CreateMethodInstance<TMethodInstance, TTypeDescriptor>(string name, string displayName, bool isCached, TTypeDescriptor returnTypeDescriptor, MethodInstanceType methodInstanceType, bool isDefault);

		// Token: 0x020036BD RID: 14013
		// (Invoke) Token: 0x06020756 RID: 132950
		internal delegate bool ContainsLimitFilter<TMethodInstance>();
	}
}
