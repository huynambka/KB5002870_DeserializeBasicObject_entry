using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class MethodInstanceParser
{
	internal delegate TMethodInstance CreateMethodInstance<TMethodInstance, TTypeDescriptor>(string name, string displayName, bool isCached, TTypeDescriptor returnTypeDescriptor, MethodInstanceType methodInstanceType, bool isDefault);

	internal delegate bool ContainsLimitFilter<TMethodInstance>();

	internal static TMethodInstance ReadXml<TMethodInstance, TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TParameter> findReturnParameterDelegate, FindMetadataObjectFromSource<TParameter, TTypeDescriptor> findReturnTypeDescriptorDelegate, CreateMethodInstance<TMethodInstance, TTypeDescriptor> creationDelegate, ReadResources<TMethodInstance> postCreationDelegate, ContainsLimitFilter<TMethodInstance> limitFilterCheckDelegate)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		TMethodInstance val = default(TMethodInstance);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("MethodInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
			}
			MethodInstanceType val2 = (MethodInstanceType)Enum.Parse(typeof(MethodInstanceType), attribute);
			if ((int)val2 == 13 || (int)val2 == 14 || (int)val2 == 15 || (int)val2 == 22 || (int)val2 == 23)
			{
				throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"), context);
			}
			string attribute2 = xmlReader.GetAttribute("Default");
			bool isDefault = !string.IsNullOrEmpty(attribute2) && XmlConvert.ToBoolean(attribute2);
			string attribute3 = xmlReader.GetAttribute("ReturnParameterName");
			TParameter val3 = findReturnParameterDelegate(attribute3);
			if (attribute3 != null && val3 == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstance_csI0"), new object[2] { attribute3, text }));
			}
			TTypeDescriptor returnTypeDescriptor = default(TTypeDescriptor);
			if (val3 != null)
			{
				string attribute4 = xmlReader.GetAttribute("ReturnTypeDescriptorName");
				string text2 = xmlReader.GetAttribute("ReturnTypeDescriptorPath");
				if (!string.IsNullOrEmpty(attribute4))
				{
					context.AddError(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceParser_ReturnTypeDescriptorNameDeprecated"));
				}
				if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(attribute4))
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "\0{0}", new object[1] { attribute4 });
				}
				returnTypeDescriptor = findReturnTypeDescriptorDelegate(text2, val3);
			}
			val = creationDelegate(text, displayName, isCached, returnTypeDescriptor, val2, isDefault);
			xmlReader.Read();
			if ((int)val2 == 1 && (packageContents & PackageContents.Model) == PackageContents.Model && !limitFilterCheckDelegate())
			{
				context.AddError(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceParser_NoLimitFilterForFinder"), new object[2]
				{
					((object)val2).ToString(),
					text
				}));
			}
			postCreationDelegate(val);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "MethodInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	public static TMethodInstance MergeXml<TMethodInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TMethodInstance> findMethodInstanceDelegate, ReadResources<TMethodInstance> postMergeDelegate)
	{
		TMethodInstance val = default(TMethodInstance);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("MethodInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findMethodInstanceDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TMethodInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "MethodInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
