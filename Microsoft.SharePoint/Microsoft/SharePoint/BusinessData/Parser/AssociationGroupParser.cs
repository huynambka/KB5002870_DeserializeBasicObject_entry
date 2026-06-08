using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036A5 RID: 13989
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class AssociationGroupParser
	{
		// Token: 0x060206F4 RID: 132852 RVA: 0x00B3B52C File Offset: 0x00B3972C
		internal static TAssociationGroup ReadXml<TAssociationGroup>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, AssociationGroupParser.CreateAssociationGroup<TAssociationGroup> creationDelegate, AssociationGroupParser.AddAssociationReference<TAssociationGroup> addReferenceDelegate, AssociationGroupParser.GetEntityNameAndNamespace<TAssociationGroup> findMissingEntityDelegate, ReadResources<TAssociationGroup> postCreationDelegate)
		{
			TAssociationGroup tassociationGroup = default(TAssociationGroup);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("AssociationGroup") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				tassociationGroup = creationDelegate(text, text2, flag);
				xmlReader.Read();
				postCreationDelegate(tassociationGroup);
				while (xmlReader.Name != null && xmlReader.Name.Equals("AssociationReference"))
				{
					if (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
						{
							"AssociationReference",
							MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
							(xmlReader.Name != null) ? xmlReader.Name : "<null>",
							(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
						}));
					}
					string attribute = xmlReader.GetAttribute("EntityName");
					string attribute2 = xmlReader.GetAttribute("EntityNamespace");
					string attribute3 = xmlReader.GetAttribute("AssociationName");
					bool flag2 = false;
					string attribute4 = xmlReader.GetAttribute("Reverse");
					if (attribute4 != null)
					{
						flag2 = XmlConvert.ToBoolean(attribute4);
					}
					if (string.IsNullOrEmpty(attribute) && string.IsNullOrEmpty(attribute2))
					{
						findMissingEntityDelegate(out attribute, out attribute2);
					}
					else if (string.IsNullOrEmpty(attribute) || string.IsNullOrEmpty(attribute2))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroupParser_IncompleteAssociationQualification"), new object[] { attribute3 }));
					}
					tassociationGroup = addReferenceDelegate(tassociationGroup, attribute, attribute2, attribute3, flag2);
					if (xmlReader.IsEmptyElement)
					{
						xmlReader.Read();
					}
					else
					{
						xmlReader.ReadStartElement();
						xmlReader.ReadEndElement();
					}
				}
				xmlReader.ReadEndElement();
				return tassociationGroup;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"AssociationGroup",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x060206F5 RID: 132853 RVA: 0x00B3B7C8 File Offset: 0x00B399C8
		public static TAssociationGroup MergeXml<TAssociationGroup>(XmlReader xmlReader, ParseContext context, FindMetadataObject<TAssociationGroup> findAssociationGroupDelegate, ReadResources<TAssociationGroup> postMergeDelegate, PackageContents packageContents)
		{
			TAssociationGroup tassociationGroup = default(TAssociationGroup);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("AssociationGroup") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				tassociationGroup = findAssociationGroupDelegate(text);
				if (tassociationGroup == null)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
					{
						typeof(TAssociationGroup).Name,
						text
					}));
				}
				xmlReader.Read();
				postMergeDelegate(tassociationGroup);
				if (xmlReader.Name.Equals("AssociationGroup") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			else
			{
				MetadataObjectParser.ResolveMissingElement("AssociationGroup", xmlReader, context);
			}
			return tassociationGroup;
		}

		// Token: 0x020036A6 RID: 13990
		// (Invoke) Token: 0x060206F7 RID: 132855
		internal delegate TAssociationGroup CreateAssociationGroup<TAssociationGroup>(string name, string displayName, bool isCached);

		// Token: 0x020036A7 RID: 13991
		// (Invoke) Token: 0x060206FB RID: 132859
		internal delegate TAssociationGroup AddAssociationReference<TAssociationGroup>(TAssociationGroup groupToAdd, string entityName, string entityNamespace, string associationName, bool reverse);

		// Token: 0x020036A8 RID: 13992
		// (Invoke) Token: 0x060206FF RID: 132863
		internal delegate void GetEntityNameAndNamespace<TAssociationGroup>(out string entityName, out string entityNamespace);
	}
}
