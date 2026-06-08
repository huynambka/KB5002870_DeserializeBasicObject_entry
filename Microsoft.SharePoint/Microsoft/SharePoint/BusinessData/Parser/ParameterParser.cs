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
	// Token: 0x020036C6 RID: 14022
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class ParameterParser
	{
		// Token: 0x0602077E RID: 132990 RVA: 0x00B3EE04 File Offset: 0x00B3D004
		internal static TParameter ReadXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, ParameterParser.CreateParameter<TParameter> creationDelegate, ReadResources<TParameter> postCreationDelegate, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
		{
			TParameter tparameter = default(TParameter);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Parameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string attribute = xmlReader.GetAttribute("Direction");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Direction", xmlReader, context);
				}
				DirectionType directionType = (DirectionType)Enum.Parse(typeof(DirectionType), attribute);
				tparameter = creationDelegate(text, text2, flag, directionType);
				xmlReader.Read();
				postCreationDelegate(tparameter);
				ParameterParser.ReadChildren<TParameter, TTypeDescriptor>(xmlReader, context, tparameter, packageContents, readTypeDescriptorDelegate);
				if ("Parameter".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tparameter;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Parameter",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x0602077F RID: 132991 RVA: 0x00B3EF7F File Offset: 0x00B3D17F
		private static void ReadChildren<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, TParameter parameter, PackageContents packageContents, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("TypeDescriptor"))
			{
				readTypeDescriptorDelegate(parameter);
			}
		}

		// Token: 0x06020780 RID: 132992 RVA: 0x00B3EFC0 File Offset: 0x00B3D1C0
		internal static TParameter MergeXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TParameter> findParameterDelegate, ReadResources<TParameter> postMergeDelegate, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
		{
			TParameter tparameter = default(TParameter);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Parameter") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Parameter",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tparameter = findParameterDelegate(text);
			if (tparameter == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TParameter).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tparameter);
			ParameterParser.ReadChildren<TParameter, TTypeDescriptor>(xmlReader, context, tparameter, packageContents, readTypeDescriptorDelegate);
			if ("Parameter".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tparameter;
		}

		// Token: 0x020036C7 RID: 14023
		// (Invoke) Token: 0x06020782 RID: 132994
		internal delegate TParameter CreateParameter<TParameter>(string name, string displayName, bool isCached, DirectionType directionType);
	}
}
