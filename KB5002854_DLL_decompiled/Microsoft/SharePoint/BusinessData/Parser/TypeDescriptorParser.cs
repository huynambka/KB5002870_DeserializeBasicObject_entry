using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class TypeDescriptorParser
{
	internal delegate TEntity FindEntity<TParameter, TEntity>(string @namespace, string name);

	internal delegate TTypeDescriptor CreateTypeDescriptor<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation>(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, TIdentifier identifier, TFilterDescriptor filterDescriptor, TAssociation association);

	internal delegate TTypeDescriptor ReadChildTypeDescriptor<TParameter, TTypeDescriptor>(TParameter parameter, TTypeDescriptor parent);

	internal delegate Type ResolveDefaultValueType<TTypeDescriptor>(string typeName, TTypeDescriptor typeDescriptor);

	internal delegate TTypeDescriptor SetRules<TTypeDescriptor>(IList<InterpretedRule> rules, TTypeDescriptor typeDescriptor);

	internal delegate void ReadTypeDescriptorResources<TMetadataObject>(TMetadataObject metadataObject, IList<InterpretedRule> rules);

	internal static TTypeDescriptor ReadXml<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation, TEntity>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, TParameter parameter, TTypeDescriptor parent, FindEntity<TParameter, TEntity> findIdentifierEntity, FindMetadataObjectFromSource<TEntity, TIdentifier> findIdentifier, FindMetadataObjectFromSource<TParameter, TFilterDescriptor> findFilterDescriptor, FindEntity<TParameter, TEntity> findAssociationEntity, FindMetadataObjectFromSource<TEntity, TAssociation> findAssociation, CreateTypeDescriptor<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation> creationDelegate, ReadTypeDescriptorResources<TTypeDescriptor> postCreationDelegate, ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate, SetRules<TTypeDescriptor> setRulesDelegate) where TParameter : IParseContextMetadataObject
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents))))
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "TypeDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
		}
		TTypeDescriptor val = default(TTypeDescriptor);
		string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
		string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
		bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
		bool flag = XmlConvert.ToBoolean(xmlReader.GetAttribute("CreatorField") ?? "false");
		bool flag2 = XmlConvert.ToBoolean(xmlReader.GetAttribute("UpdaterField") ?? "false");
		bool flag3 = XmlConvert.ToBoolean(xmlReader.GetAttribute("PreUpdaterField") ?? "false");
		bool flag4 = XmlConvert.ToBoolean(xmlReader.GetAttribute("ReadOnly") ?? "false");
		bool flag5 = XmlConvert.ToBoolean(xmlReader.GetAttribute("Significant") ?? "true");
		bool flag6 = XmlConvert.ToBoolean(xmlReader.GetAttribute("IsCollection") ?? "false");
		bool flag7 = XmlConvert.ToBoolean(xmlReader.GetAttribute("IsSortInput") ?? "false");
		string attribute = xmlReader.GetAttribute("TypeName");
		if (attribute == null)
		{
			MetadataObjectParser.ResolveMissingAttribute("TypeName", xmlReader, context);
		}
		string attribute2 = xmlReader.GetAttribute("LobName");
		string attribute3 = xmlReader.GetAttribute("IdentifierEntityNamespace");
		string attribute4 = xmlReader.GetAttribute("IdentifierEntityName");
		string attribute5 = xmlReader.GetAttribute("IdentifierName");
		TIdentifier val2 = default(TIdentifier);
		TEntity val3 = default(TEntity);
		if (attribute5 != null)
		{
			if ((!string.IsNullOrEmpty(attribute4) || !string.IsNullOrEmpty(attribute3)) && (string.IsNullOrEmpty(attribute4) || string.IsNullOrEmpty(attribute3)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_IncompleteIdentifierQualification"), new object[1] { attribute5 }));
			}
			val3 = findIdentifierEntity(attribute3, attribute4);
			val2 = findIdentifier(attribute5, val3);
		}
		string attribute6 = xmlReader.GetAttribute("AssociatedFilter");
		TFilterDescriptor val4 = default(TFilterDescriptor);
		if (attribute6 != null)
		{
			val4 = findFilterDescriptor(attribute6, parameter);
			if (val4 == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), text, parameter.Name, parameter.Name, parameter.Name));
			}
		}
		string attribute7 = xmlReader.GetAttribute("ForeignIdentifierAssociationEntityNamespace");
		string attribute8 = xmlReader.GetAttribute("ForeignIdentifierAssociationEntityName");
		string attribute9 = xmlReader.GetAttribute("ForeignIdentifierAssociationName");
		TAssociation val5 = default(TAssociation);
		TEntity val6 = default(TEntity);
		if (attribute9 != null)
		{
			if ((!string.IsNullOrEmpty(attribute8) || !string.IsNullOrEmpty(attribute7)) && (string.IsNullOrEmpty(attribute8) || string.IsNullOrEmpty(attribute7)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_IncompleteAssociationQualification"), new object[1] { attribute9 }));
			}
			val6 = findAssociationEntity(attribute7, attribute8);
			val5 = findAssociation(attribute9, val6);
			if (val5 != null && val2 == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NoForeignKeyForAssociation"), new object[2] { attribute9, text }), context);
			}
		}
		val = creationDelegate(text, displayName, isCached, attribute, attribute2, (TypeDescriptorFlags)(short)((short)((short)((short)((short)((short)((flag ? 1 : 0) | (flag3 ? 4 : 0)) | (flag4 ? 16 : 0)) | (flag2 ? 2 : 0)) | (flag5 ? 32 : 0)) | (flag6 ? 8 : 0)) | (flag7 ? 64 : 0)), val2, val4, val5);
		xmlReader.Read();
		IList<InterpretedRule> rules = new List<InterpretedRule>(3);
		ReadChildren(xmlReader, context, parameter, val, packageContents, postCreationDelegate, readChildTypeDescriptorsDelegate, rules);
		return setRulesDelegate(rules, val);
	}

	private static void ReadChildren<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, TParameter parameter, TTypeDescriptor parent, PackageContents packageContents, ReadTypeDescriptorResources<TTypeDescriptor> readLocNamesPropertiesDefaultValuesDelegate, ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate, IList<InterpretedRule> rules)
	{
		if (xmlReader.EOF || (xmlReader.Name != null && xmlReader.Name.Equals("Parameter")) || (xmlReader.Name != null && xmlReader.Name.Equals("TypeDescriptors") && xmlReader.NodeType == XmlNodeType.EndElement))
		{
			return;
		}
		if (xmlReader.NodeType == XmlNodeType.Element)
		{
			readLocNamesPropertiesDefaultValuesDelegate(parent, rules);
		}
		if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		else
		{
			if (!xmlReader.Name.Equals("TypeDescriptors") || xmlReader.NodeType != XmlNodeType.Element)
			{
				return;
			}
			xmlReader.Read();
			do
			{
				readChildTypeDescriptorsDelegate(parameter, parent);
			}
			while (xmlReader.Name.Equals("TypeDescriptor") && xmlReader.NodeType == XmlNodeType.Element);
			if ("TypeDescriptors".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
				if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			else
			{
				while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
				{
					xmlReader.Read();
					xmlReader.MoveToContent();
				}
			}
		}
	}

	internal static TTypeDescriptor MergeXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, TParameter parameter, TTypeDescriptor parent, FindMetadataObject<TTypeDescriptor> findTypeDescriptorFromParameterDelegate, FindMetadataObject<TTypeDescriptor> findTypeDescriptorFromTypeDescriptorDelegate, ReadTypeDescriptorResources<TTypeDescriptor> postMergeDelegate, ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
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
		if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents))))
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "TypeDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
		}
		string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
		TTypeDescriptor val = default(TTypeDescriptor);
		val = ((parent != null) ? findTypeDescriptorFromTypeDescriptorDelegate(text) : findTypeDescriptorFromParameterDelegate(text));
		if (val == null)
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
			{
				typeof(TTypeDescriptor).Name,
				text
			}));
		}
		xmlReader.Read();
		postMergeDelegate(val, null);
		ReadChildren(xmlReader, context, parameter, val, packageContents, postMergeDelegate, readChildTypeDescriptorsDelegate, null);
		return val;
	}

	internal static void ReadXmlInterpretation<TTypeDescriptor>(XmlReader xmlReader, ParseContext parseContext, TTypeDescriptor typeDescriptor, ILobSystemStruct lobSystemStruct, IList<InterpretedRule> rules, PackageContents packageContents) where TTypeDescriptor : IParseContextTypeDescriptor
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		if (xmlReader.Name == null || !xmlReader.Name.Equals("Interpretation") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			return;
		}
		xmlReader.Read();
		do
		{
			string localName = xmlReader.LocalName;
			IDictionary<string, string> dictionary = new Dictionary<string, string>(3);
			if (xmlReader.HasAttributes)
			{
				for (int i = 0; i < xmlReader.AttributeCount; i++)
				{
					xmlReader.MoveToAttribute(i);
					dictionary.Add(xmlReader.LocalName, xmlReader.Value);
				}
				xmlReader.MoveToElement();
			}
			if (xmlReader.IsEmptyElement)
			{
				xmlReader.ReadStartElement();
			}
			else
			{
				xmlReader.ReadStartElement();
				xmlReader.ReadEndElement();
			}
			try
			{
				InterpretedRule interpretedRule = InterpretedRule.Create(localName, dictionary);
				interpretedRule.Initialize(lobSystemStruct);
				rules.Add(interpretedRule);
			}
			catch (ArgumentException ex)
			{
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_ParserReadError"), new object[2] { localName, ex.Message }));
			}
		}
		while (xmlReader.IsStartElement());
		xmlReader.ReadEndElement();
	}

	internal static void ReadXmlDefaultValues<TTypeDescriptor>(XmlReader xmlReader, ParseContext parseContext, TTypeDescriptor typeDescriptor, ResolveDefaultValueType<TTypeDescriptor> resolveDefaultValueTypeDelegate, PackageContents packageContents) where TTypeDescriptor : IParseContextTypeDescriptor
	{
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (xmlReader.Name == null || !xmlReader.Name.Equals("DefaultValues") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			return;
		}
		if (xmlReader.ReadToDescendant("DefaultValue"))
		{
			do
			{
				string attribute = xmlReader.GetAttribute("MethodInstanceName");
				if (attribute == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("MethodInstanceName", xmlReader, parseContext);
				}
				string attribute2 = xmlReader.GetAttribute("Type");
				if (attribute2 == null)
				{
					MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, parseContext);
				}
				Type type = null;
				bool flag = false;
				try
				{
					type = resolveDefaultValueTypeDelegate(attribute2, typeDescriptor);
					if (type == null)
					{
						type = Type.GetType(attribute2, throwOnError: true);
					}
					if (type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
					{
						type = type.GetGenericArguments()[0];
						flag = true;
					}
				}
				catch (TypeLoadException)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueTypeParseException"), new object[2] { attribute2, typeDescriptor.Name }));
				}
				if (xmlReader.IsEmptyElement && type.IsValueType && !flag)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }));
				}
				object defaultValue = null;
				bool flag2 = true;
				if (xmlReader.HasAttributes)
				{
					string attribute3 = xmlReader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
					if (attribute3 != null)
					{
						flag2 = !XmlConvert.ToBoolean(attribute3);
						xmlReader.Read();
					}
				}
				if (flag2)
				{
					if (type.Equals(typeof(DateTime)))
					{
						try
						{
							DateTime dateTime = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
							if (dateTime.Kind == DateTimeKind.Unspecified)
							{
								dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
							}
							defaultValue = dateTime;
						}
						catch (FormatException inner)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }), inner, parseContext);
						}
					}
					else if (type.Equals(typeof(bool)))
					{
						try
						{
							defaultValue = XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
						}
						catch (FormatException inner2)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }), inner2, parseContext);
						}
					}
					else if (type.Equals(typeof(Guid)))
					{
						try
						{
							defaultValue = XmlConvert.ToGuid(xmlReader.ReadElementContentAsString());
						}
						catch (FormatException inner3)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }), inner3, parseContext);
						}
					}
					else if (typeof(Enum).IsAssignableFrom(type))
					{
						string value = xmlReader.ReadElementString();
						if (!Enum.IsDefined(type, value))
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }));
						}
						defaultValue = Enum.Parse(type, value);
					}
					else if (typeof(char).IsAssignableFrom(type))
					{
						string text = xmlReader.ReadElementString();
						if (text.Length != 1)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }));
						}
						defaultValue = text[0];
					}
					else if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
					{
						if (!type.Equals(typeof(ushort)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ulong)) && !type.Equals(typeof(sbyte)))
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadDefaultValue"), new object[2] { typeDescriptor.Name, typeDescriptor.InternalId }), (IMetadataObject)null, "DefaultValue", ExceptionHelper.Instance);
						}
						try
						{
							defaultValue = xmlReader.ReadElementContentAs(type, null);
						}
						catch (XmlException inner4)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }), inner4, parseContext);
						}
					}
					else
					{
						try
						{
							defaultValue = (xmlReader.IsEmptyElement ? xmlReader.ReadElementString() : xmlReader.ReadElementContentAs(type, null));
						}
						catch (XmlException inner5)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[2] { attribute2, typeDescriptor.Name }), inner5, parseContext);
						}
					}
				}
				parseContext.AddDefaultValue(attribute, typeDescriptor, defaultValue);
			}
			while (xmlReader.Name.Equals("DefaultValue"));
		}
		xmlReader.Read();
	}
}
