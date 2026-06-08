using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036BE RID: 14014
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class MethodParser
	{
		// Token: 0x06020759 RID: 132953 RVA: 0x00B3E2BC File Offset: 0x00B3C4BC
		internal static TMethod ReadXml<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, MethodParser.CreateMethod<TMethod> creationDelegate, ReadResources<TMethod> postCreationDelegate, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate, MethodParser.MethodInstanceDefaultValues<TMethodInstance> writeDefaultValuesDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
		{
			TMethod tmethod = default(TMethod);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Method") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
				context.ReadMethod(text);
				string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
				bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
				string text3 = xmlReader.GetAttribute("IsStatic");
				if (text3 == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("IsStatic", xmlReader, context);
					text3 = "true";
				}
				string attribute = xmlReader.GetAttribute("LobName");
				tmethod = creationDelegate(text, text2, flag, attribute, XmlConvert.ToBoolean(text3));
				xmlReader.Read();
				postCreationDelegate(tmethod);
				MethodParser.ReadChildren<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(xmlReader, context, tmethod, packageContents, readFilterDescriptorsDelegate, readParametersDelegate, readMethodInstancesDelegate, readAssociationsDelegate, writeDefaultValuesDelegate);
				if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				return tmethod;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
			{
				"Method",
				MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
				(xmlReader.Name != null) ? xmlReader.Name : "<null>",
				(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
			}));
		}

		// Token: 0x0602075A RID: 132954 RVA: 0x00B3E444 File Offset: 0x00B3C644
		private static void ReadChildren<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, TMethod method, PackageContents packageContents, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate, MethodParser.MethodInstanceDefaultValues<TMethodInstance> writeDefaultValuesDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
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
			if (xmlReader.Name.Equals("MethodInstances"))
			{
				xmlReader.Read();
				if (!xmlReader.Name.Equals("MethodInstances") || xmlReader.NodeType != XmlNodeType.EndElement)
				{
					do
					{
						TMethodInstance tmethodInstance = default(TMethodInstance);
						if (xmlReader.Name.Equals("MethodInstance"))
						{
							tmethodInstance = readMethodInstancesDelegate(method);
						}
						else if (xmlReader.Name.Equals("Association"))
						{
							tmethodInstance = (TMethodInstance)((object)readAssociationsDelegate(method));
						}
						writeDefaultValuesDelegate(tmethodInstance, context.GetDefaultValueList(tmethodInstance));
						context.CompletedWritingDefaultValuesForMethodInstance(tmethodInstance);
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
		}

		// Token: 0x0602075B RID: 132955 RVA: 0x00B3E67C File Offset: 0x00B3C87C
		public static TMethod MergeXml<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TMethod> findMethodDelegate, ReadResources<TMethod> postMergeDelegate, ReadChildData<TMethod, TFilterDescriptor> readFilterDescriptorsDelegate, ReadChildData<TMethod, TParameter> readParametersDelegate, ReadChildData<TMethod, TMethodInstance> readMethodInstancesDelegate, ReadChildData<TMethod, TAssociation> readAssociationsDelegate) where TMethodInstance : IParseContextMethodInstance where TAssociation : TMethodInstance
		{
			MethodParser.MethodInstanceDefaultValues<TMethodInstance> methodInstanceDefaultValues = null;
			TMethod tmethod = default(TMethod);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("Method") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"Method",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tmethod = findMethodDelegate(text);
			if (tmethod == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TMethod).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tmethod);
			TMethod tmethod2 = tmethod;
			if (methodInstanceDefaultValues == null)
			{
				methodInstanceDefaultValues = delegate(TMethodInstance methodInstance, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap)
				{
				};
			}
			MethodParser.ReadChildren<TMethod, TFilterDescriptor, TParameter, TMethodInstance, TAssociation>(xmlReader, context, tmethod2, packageContents, readFilterDescriptorsDelegate, readParametersDelegate, readMethodInstancesDelegate, readAssociationsDelegate, methodInstanceDefaultValues);
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tmethod;
		}

		// Token: 0x020036BF RID: 14015
		// (Invoke) Token: 0x0602075E RID: 132958
		internal delegate TMethod CreateMethod<TMethod>(string name, string displayName, bool isCached, string lobName, bool isStatic);

		// Token: 0x020036C0 RID: 14016
		// (Invoke) Token: 0x06020762 RID: 132962
		internal delegate void MethodInstanceDefaultValues<TMethodInstance>(TMethodInstance methodInstance, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap);
	}
}
