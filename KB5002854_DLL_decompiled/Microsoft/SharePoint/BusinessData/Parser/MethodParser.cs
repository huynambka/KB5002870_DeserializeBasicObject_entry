using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class MethodParser
{
	internal delegate TMethod CreateMethod<TMethod>(string name, string displayName, bool isCached, string lobName, bool isStatic);

	internal delegate void MethodInstanceDefaultValues<TMethodInstance>(TMethodInstance methodInstance, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap);

	internal static TMethod ReadXml<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateMethod<TMethod> creationDelegate, ReadResources<TMethod> postCreationDelegate, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate, MethodInstanceDefaultValues<TMethodInstance> writeDefaultValuesDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
	{
		TMethod val = default(TMethod);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Method") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			context.ReadMethod(text);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string text2 = xmlReader.GetAttribute("IsStatic");
			if (text2 == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("IsStatic", xmlReader, context);
				text2 = "true";
			}
			string attribute = xmlReader.GetAttribute("LobName");
			val = creationDelegate(text, displayName, isCached, attribute, XmlConvert.ToBoolean(text2));
			xmlReader.Read();
			postCreationDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readFilterDescriptorsDelegate, readParametersDelegate, readMethodInstancesDelegate, readAssociationsDelegate, writeDefaultValuesDelegate);
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Method", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	private static void ReadChildren<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, TMethod method, PackageContents packageContents, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate, MethodInstanceDefaultValues<TMethodInstance> writeDefaultValuesDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
	{
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("FilterDescriptors"))
		{
			xmlReader.Read();
			do
			{
				readFilterDescriptorsDelegate(method);
			}
			while (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("FilterDescriptors") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Parameters"))
		{
			xmlReader.Read();
			do
			{
				readParametersDelegate(method);
			}
			while (xmlReader.Name.Equals("Parameter") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Parameters") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (!xmlReader.Name.Equals("MethodInstances"))
		{
			return;
		}
		xmlReader.Read();
		if (!xmlReader.Name.Equals("MethodInstances") || xmlReader.NodeType != XmlNodeType.EndElement)
		{
			do
			{
				TMethodInstance val = default(TMethodInstance);
				if (xmlReader.Name.Equals("MethodInstance"))
				{
					val = readMethodInstancesDelegate(method);
				}
				else if (xmlReader.Name.Equals("Association"))
				{
					val = (TMethodInstance)(object)readAssociationsDelegate(method);
				}
				writeDefaultValuesDelegate(val, context.GetDefaultValueList(val));
				context.CompletedWritingDefaultValuesForMethodInstance(val);
			}
			while ((xmlReader.Name.Equals("MethodInstance") || xmlReader.Name.Equals("Association")) && xmlReader.NodeType == XmlNodeType.Element);
		}
		if (xmlReader.Name.Equals("MethodInstances") && xmlReader.NodeType == XmlNodeType.EndElement)
		{
			xmlReader.Read();
			xmlReader.Read();
		}
		context.EnsureAllDefaultValuesWritten();
	}

	public static TMethod MergeXml<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TMethod> findMethodDelegate, ReadResources<TMethod> postMergeDelegate, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
	{
		TMethod val = default(TMethod);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Method") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findMethodDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TMethod).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readFilterDescriptorsDelegate, readParametersDelegate, readMethodInstancesDelegate, readAssociationsDelegate, delegate
			{
			});
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Method", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
