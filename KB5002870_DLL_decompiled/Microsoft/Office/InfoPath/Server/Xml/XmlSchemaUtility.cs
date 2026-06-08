using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal static class XmlSchemaUtility
{
	private class XmlSchemaMaps
	{
		internal Dictionary<string, XmlSchemaBuiltInDatatype> First;

		internal Dictionary<XmlSchemaBuiltInDatatype, XmlQualifiedName> Second;

		private void mapAdd(string name, XmlSchemaBuiltInDatatype type)
		{
			First.Add(name, type);
			Second.Add(type, new XmlQualifiedName(name, "http://www.w3.org/2001/XMLSchema"));
		}

		public XmlSchemaMaps()
		{
			First = new Dictionary<string, XmlSchemaBuiltInDatatype>(StringComparer.Ordinal);
			Second = new Dictionary<XmlSchemaBuiltInDatatype, XmlQualifiedName>(EnumComparer.IntValue(XmlSchemaBuiltInDatatype.Uninitialized));
			mapAdd("anySimpleType", XmlSchemaBuiltInDatatype.AnySimpleType);
			mapAdd("anyType", XmlSchemaBuiltInDatatype.AnyType);
			mapAdd("anyURI", XmlSchemaBuiltInDatatype.AnyUri);
			mapAdd("base64Binary", XmlSchemaBuiltInDatatype.Base64Binary);
			mapAdd("boolean", XmlSchemaBuiltInDatatype.Boolean);
			mapAdd("byte", XmlSchemaBuiltInDatatype.Byte);
			mapAdd("date", XmlSchemaBuiltInDatatype.Date);
			mapAdd("dateTime", XmlSchemaBuiltInDatatype.DateTime);
			mapAdd("decimal", XmlSchemaBuiltInDatatype.Decimal);
			mapAdd("double", XmlSchemaBuiltInDatatype.Double);
			mapAdd("duration", XmlSchemaBuiltInDatatype.Duration);
			mapAdd("ENTITIES", XmlSchemaBuiltInDatatype.Entities);
			mapAdd("ENTITY", XmlSchemaBuiltInDatatype.Entity);
			mapAdd("float", XmlSchemaBuiltInDatatype.Float);
			mapAdd("gDay", XmlSchemaBuiltInDatatype.GDay);
			mapAdd("gMonth", XmlSchemaBuiltInDatatype.GMonth);
			mapAdd("gMonthDay", XmlSchemaBuiltInDatatype.GMonthDay);
			mapAdd("gYear", XmlSchemaBuiltInDatatype.GYear);
			mapAdd("gYearMonth", XmlSchemaBuiltInDatatype.GYearMonth);
			mapAdd("hexBinary", XmlSchemaBuiltInDatatype.HexBinary);
			mapAdd("ID", XmlSchemaBuiltInDatatype.Id);
			mapAdd("IDREF", XmlSchemaBuiltInDatatype.IdRef);
			mapAdd("IDREFS", XmlSchemaBuiltInDatatype.IdRefs);
			mapAdd("int", XmlSchemaBuiltInDatatype.Int);
			mapAdd("integer", XmlSchemaBuiltInDatatype.Integer);
			mapAdd("language", XmlSchemaBuiltInDatatype.Language);
			mapAdd("long", XmlSchemaBuiltInDatatype.Long);
			mapAdd("NCName", XmlSchemaBuiltInDatatype.NCName);
			mapAdd("Name", XmlSchemaBuiltInDatatype.Name);
			mapAdd("negativeInteger", XmlSchemaBuiltInDatatype.NegativeInteger);
			mapAdd("NMTOKEN", XmlSchemaBuiltInDatatype.NmToken);
			mapAdd("NMTOKENS", XmlSchemaBuiltInDatatype.NmTokens);
			mapAdd("nonNegativeInteger", XmlSchemaBuiltInDatatype.NonNegativeInteger);
			mapAdd("nonPositiveInteger", XmlSchemaBuiltInDatatype.NonPositiveInteger);
			mapAdd("normalizedString", XmlSchemaBuiltInDatatype.NormalizedString);
			mapAdd("NOTATION", XmlSchemaBuiltInDatatype.Notation);
			mapAdd("positiveInteger", XmlSchemaBuiltInDatatype.PositiveInteger);
			mapAdd("QName", XmlSchemaBuiltInDatatype.QName);
			mapAdd("short", XmlSchemaBuiltInDatatype.Short);
			mapAdd("string", XmlSchemaBuiltInDatatype.String);
			mapAdd("time", XmlSchemaBuiltInDatatype.Time);
			mapAdd("token", XmlSchemaBuiltInDatatype.Token);
			mapAdd("unsignedByte", XmlSchemaBuiltInDatatype.UnsignedByte);
			mapAdd("unsignedInt", XmlSchemaBuiltInDatatype.UnsignedInt);
			mapAdd("unsignedLong", XmlSchemaBuiltInDatatype.UnsignedLong);
			mapAdd("unsignedShort", XmlSchemaBuiltInDatatype.UnsignedShort);
		}
	}

	private const string Namespace = "http://www.w3.org/2001/XMLSchema";

	private static readonly IList<XmlSchemaParticle> _emptyParticleList = new List<XmlSchemaParticle>(0).AsReadOnly();

	private static readonly IList<XmlSchemaElement> _emptyElementList = new List<XmlSchemaElement>(0).AsReadOnly();

	private static readonly IList<XmlSchemaAttribute> _emptyAttributeList = new List<XmlSchemaAttribute>(0).AsReadOnly();

	private static readonly IList<bool> _emptyBoolList = new List<bool>(0).AsReadOnly();

	private static readonly string[] _emptyStrings = new string[0];

	private static readonly XmlSchemaMaps _Maps = new XmlSchemaMaps();

	internal static Dictionary<string, XmlSchemaBuiltInDatatype> DatatypeMap => _Maps.First;

	internal static Dictionary<XmlSchemaBuiltInDatatype, XmlQualifiedName> DatatypeMapReverse => _Maps.Second;

	internal static bool IsXmlSchemaNamespace(XmlQualifiedName qualifiedName)
	{
		return string.Equals(qualifiedName.Namespace, "http://www.w3.org/2001/XMLSchema", StringComparison.Ordinal);
	}

	internal static bool DoesMatchWildcard(string[] namespaceSet, XmlQualifiedName parentQualifiedName, XmlQualifiedName targetQualifiedName)
	{
		switch (namespaceSet.Length)
		{
		case 0:
			return true;
		case 1:
			switch (namespaceSet[0])
			{
			case "##any":
				return true;
			case "##other":
				return parentQualifiedName.Namespace != targetQualifiedName.Namespace;
			}
			break;
		}
		foreach (string text in namespaceSet)
		{
			if (text switch
			{
				"##local" => string.Empty, 
				"##targetNamespace" => parentQualifiedName.Namespace, 
				_ => text, 
			} == targetQualifiedName.Namespace)
			{
				return true;
			}
		}
		return false;
	}

	internal static string[] GetNamespaceList(string namespaceSet)
	{
		if (namespaceSet == null)
		{
			return _emptyStrings;
		}
		namespaceSet = namespaceSet.Trim();
		return namespaceSet.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
	}

	internal static XmlQualifiedName ParseQualifiedName(string qualifiedName)
	{
		int num = qualifiedName.IndexOf(":", StringComparison.Ordinal);
		if (num == -1)
		{
			return new XmlQualifiedName(qualifiedName);
		}
		return new XmlQualifiedName(qualifiedName.Substring(num + 1), qualifiedName.Substring(0, num));
	}

	internal static XmlSchemaBuiltInDatatype ParseDatatype(XmlQualifiedName qualifiedName)
	{
		XmlSchemaBuiltInDatatype xmlSchemaBuiltInDatatype = TryParseDatatype(qualifiedName);
		if (xmlSchemaBuiltInDatatype == XmlSchemaBuiltInDatatype.Invalid || xmlSchemaBuiltInDatatype == XmlSchemaBuiltInDatatype.UserDerived)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The specified name does not belong to the XML Schema namespace: {0}", new object[1] { qualifiedName }), "qualifiedName");
		}
		return xmlSchemaBuiltInDatatype;
	}

	internal static XmlSchemaBuiltInDatatype TryParseDatatype(XmlQualifiedName qualifiedName)
	{
		if (qualifiedName.IsEmpty)
		{
			return XmlSchemaBuiltInDatatype.Invalid;
		}
		if (!IsXmlSchemaNamespace(qualifiedName))
		{
			return XmlSchemaBuiltInDatatype.UserDerived;
		}
		return DatatypeMap[qualifiedName.Name];
	}

	internal static bool IsListDatatype(XmlSchemaBuiltInDatatype builtInDatatype)
	{
		switch (builtInDatatype)
		{
		case XmlSchemaBuiltInDatatype.NmTokens:
		case XmlSchemaBuiltInDatatype.IdRefs:
		case XmlSchemaBuiltInDatatype.Entities:
			return true;
		default:
			return false;
		}
	}

	internal static XmlSchemaBuiltInDatatype LookUpItemDatatype(XmlSchemaBuiltInDatatype builtInDatatype)
	{
		return builtInDatatype switch
		{
			XmlSchemaBuiltInDatatype.Entities => XmlSchemaBuiltInDatatype.Entity, 
			XmlSchemaBuiltInDatatype.IdRefs => XmlSchemaBuiltInDatatype.IdRef, 
			XmlSchemaBuiltInDatatype.NmTokens => XmlSchemaBuiltInDatatype.NmToken, 
			_ => throw new ArgumentException(string.Empty, "builtInDatatype"), 
		};
	}

	internal static void GetTopLevelElements(XmlSchemaSet schemas, XmlQualifiedName documentElement, out IList<XmlSchemaElement> elements, out IList<bool> fromWildcards)
	{
		if (documentElement != null)
		{
			if (schemas.GlobalElements[documentElement] is XmlSchemaElement item)
			{
				elements = new List<XmlSchemaElement>(1);
				fromWildcards = new List<bool>(1);
				elements.Add(item);
				fromWildcards.Add(item: false);
				return;
			}
		}
		else
		{
			int count = schemas.GlobalElements.Count;
			if (count > 0)
			{
				elements = new List<XmlSchemaElement>(count);
				fromWildcards = new List<bool>(count);
				{
					foreach (DictionaryEntry globalElement in schemas.GlobalElements)
					{
						elements.Add((XmlSchemaElement)globalElement.Value);
						fromWildcards.Add(item: false);
					}
					return;
				}
			}
		}
		elements = _emptyElementList;
		fromWildcards = _emptyBoolList;
	}

	private static void GetEmptyResult(out IList<XmlSchemaElement> elements, out IList<bool> fromWildcards)
	{
		elements = _emptyElementList;
		fromWildcards = _emptyBoolList;
	}

	internal static void GetChildElements(XmlSchemaSet schemas, XmlSchemaElement parent, out IList<XmlSchemaElement> elements, out IList<bool> fromWildcards)
	{
		if (parent.ElementSchemaType is XmlSchemaComplexType xmlSchemaComplexType)
		{
			if (xmlSchemaComplexType.QualifiedName.Name.Equals("anyType") && xmlSchemaComplexType.QualifiedName.Namespace.Equals("http://www.w3.org/2001/XMLSchema"))
			{
				GetEmptyResult(out elements, out fromWildcards);
				return;
			}
			IList<XmlSchemaParticle> elementsAndAnys = GetElementsAndAnys(xmlSchemaComplexType.ContentTypeParticle);
			if (elementsAndAnys.Count != 0)
			{
				elements = new List<XmlSchemaElement>();
				fromWildcards = new List<bool>();
				{
					foreach (XmlSchemaParticle item2 in elementsAndAnys)
					{
						if (item2 is XmlSchemaElement item)
						{
							elements.Add(item);
							fromWildcards.Add(item: false);
							continue;
						}
						if (!(item2 is XmlSchemaAny xmlSchemaAny))
						{
							throw new InvalidOperationException();
						}
						string[] namespaceList = GetNamespaceList(xmlSchemaAny.Namespace);
						foreach (DictionaryEntry globalElement in schemas.GlobalElements)
						{
							XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)globalElement.Value;
							if (DoesMatchWildcard(namespaceList, parent.QualifiedName, xmlSchemaElement.QualifiedName))
							{
								elements.Add(xmlSchemaElement);
								fromWildcards.Add(item: true);
							}
						}
					}
					return;
				}
			}
			GetEmptyResult(out elements, out fromWildcards);
		}
		else
		{
			GetEmptyResult(out elements, out fromWildcards);
		}
	}

	private static IList<XmlSchemaParticle> GetElementsAndAnys(XmlSchemaParticle particle)
	{
		if (particle is XmlSchemaElement item)
		{
			IList<XmlSchemaParticle> list = new List<XmlSchemaParticle>(1);
			list.Add(item);
			return list;
		}
		if (particle.GetType() == typeof(XmlSchemaSequence) || particle.GetType() == typeof(XmlSchemaChoice) || particle.GetType() == typeof(XmlSchemaAll))
		{
			IList<XmlSchemaParticle> list = new List<XmlSchemaParticle>();
			{
				foreach (XmlSchemaParticle item3 in ((XmlSchemaGroupBase)particle).Items)
				{
					foreach (XmlSchemaParticle elementsAndAny in GetElementsAndAnys(item3))
					{
						list.Add(elementsAndAny);
					}
				}
				return list;
			}
		}
		if (particle is XmlSchemaGroupRef xmlSchemaGroupRef)
		{
			return GetElementsAndAnys(xmlSchemaGroupRef.Particle);
		}
		if (particle is XmlSchemaAny item2)
		{
			IList<XmlSchemaParticle> list = new List<XmlSchemaParticle>(1);
			list.Add(item2);
			return list;
		}
		return _emptyParticleList;
	}

	internal static void GetAttributes(XmlSchemaSet schemas, XmlSchemaElement element, out IList<XmlSchemaAttribute> attributesAndWildcard, out IList<bool> fromWildcards)
	{
		if (!(element.ElementSchemaType is XmlSchemaComplexType complexType))
		{
			attributesAndWildcard = _emptyAttributeList;
			fromWildcards = _emptyBoolList;
			return;
		}
		attributesAndWildcard = new List<XmlSchemaAttribute>();
		fromWildcards = new List<bool>();
		Dictionary<XmlSchemaAttribute, int> dictionary = new Dictionary<XmlSchemaAttribute, int>();
		List<XmlSchemaAnyAttribute> list = new List<XmlSchemaAnyAttribute>();
		foreach (XmlSchemaObject attributeRelatedConstruct in GetAttributeRelatedConstructs(complexType, schemas))
		{
			if (attributeRelatedConstruct is XmlSchemaAttribute xmlSchemaAttribute)
			{
				if (xmlSchemaAttribute.Use != XmlSchemaUse.Prohibited)
				{
					attributesAndWildcard.Add(xmlSchemaAttribute);
					fromWildcards.Add(item: false);
					dictionary.Add(xmlSchemaAttribute, 1);
				}
				continue;
			}
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup = ((!(attributeRelatedConstruct is XmlSchemaAttributeGroupRef attributeGroupRef)) ? (attributeRelatedConstruct as XmlSchemaAttributeGroup) : LookUpAttributeGroup(schemas, attributeGroupRef));
			if (xmlSchemaAttributeGroup != null)
			{
				foreach (XmlSchemaAttribute item2 in ExpandAttributeGroup(schemas, xmlSchemaAttributeGroup))
				{
					attributesAndWildcard.Add(item2);
					fromWildcards.Add(item: false);
					dictionary.Add(item2, 1);
				}
				foreach (XmlSchemaAnyAttribute item3 in GetAnyAttributesInGroup(schemas, xmlSchemaAttributeGroup))
				{
					list.Add(item3);
				}
			}
			else
			{
				if (!(attributeRelatedConstruct is XmlSchemaAnyAttribute item))
				{
					throw new InvalidOperationException();
				}
				list.Add(item);
			}
		}
		foreach (XmlSchemaAnyAttribute item4 in list)
		{
			string[] namespaceList = GetNamespaceList(item4.Namespace);
			foreach (DictionaryEntry globalAttribute in schemas.GlobalAttributes)
			{
				XmlSchemaAttribute xmlSchemaAttribute2 = (XmlSchemaAttribute)globalAttribute.Value;
				if (xmlSchemaAttribute2.Use != XmlSchemaUse.Prohibited && !dictionary.ContainsKey(xmlSchemaAttribute2) && DoesMatchWildcard(namespaceList, element.QualifiedName, xmlSchemaAttribute2.QualifiedName))
				{
					attributesAndWildcard.Add(xmlSchemaAttribute2);
					fromWildcards.Add(item: true);
					dictionary.Add(xmlSchemaAttribute2, 2);
				}
			}
		}
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaType type, XmlSchemaSet schemas)
	{
		if (type is XmlSchemaComplexType complexType)
		{
			return GetAttributeRelatedConstructs(complexType, schemas);
		}
		return new List<XmlSchemaObject>();
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaComplexType complexType, XmlSchemaSet schemas)
	{
		List<XmlSchemaObject> list = ((complexType.ContentModel == null) ? new List<XmlSchemaObject>() : GetAttributeRelatedConstructs(complexType.ContentModel, schemas));
		foreach (XmlSchemaObject attribute in complexType.Attributes)
		{
			list.Add(attribute);
		}
		if (complexType.AnyAttribute != null)
		{
			list.Add(complexType.AnyAttribute);
		}
		return list;
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaContentModel contentModel, XmlSchemaSet schemas)
	{
		if (contentModel is XmlSchemaComplexContent complexContent)
		{
			return GetAttributeRelatedConstructs(complexContent, schemas);
		}
		return GetAttributeRelatedConstructs((XmlSchemaSimpleContent)contentModel, schemas);
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaComplexContent complexContent, XmlSchemaSet schemas)
	{
		if (complexContent.Content is XmlSchemaComplexContentExtension complexContentExtension)
		{
			return GetAttributeRelatedConstructs(complexContentExtension, schemas);
		}
		return GetAttributeRelatedConstructs((XmlSchemaComplexContentRestriction)complexContent.Content, schemas);
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaComplexContentExtension complexContentExtension, XmlSchemaSet schemas)
	{
		List<XmlSchemaObject> list = new List<XmlSchemaObject>();
		foreach (XmlSchemaObject attribute in complexContentExtension.Attributes)
		{
			list.Add(attribute);
		}
		if (complexContentExtension.AnyAttribute != null)
		{
			list.Add(complexContentExtension.AnyAttribute);
		}
		XmlQualifiedName baseTypeName = complexContentExtension.BaseTypeName;
		if (baseTypeName != null)
		{
			XmlSchemaType typeFromSchemas = GetTypeFromSchemas(schemas, baseTypeName);
			if (typeFromSchemas != null)
			{
				AddInheritedAttributeRelatedConstructs(schemas, list, typeFromSchemas);
			}
		}
		return list;
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaComplexContentRestriction complexContentRestriction, XmlSchemaSet schemas)
	{
		List<XmlSchemaObject> list = new List<XmlSchemaObject>();
		foreach (XmlSchemaObject attribute in complexContentRestriction.Attributes)
		{
			list.Add(attribute);
		}
		if (complexContentRestriction.AnyAttribute != null)
		{
			list.Add(complexContentRestriction.AnyAttribute);
		}
		XmlQualifiedName baseTypeName = complexContentRestriction.BaseTypeName;
		if (baseTypeName != null)
		{
			XmlSchemaType typeFromSchemas = GetTypeFromSchemas(schemas, baseTypeName);
			if (typeFromSchemas != null)
			{
				AddInheritedAttributeRelatedConstructs(schemas, list, typeFromSchemas);
			}
		}
		return list;
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaSimpleContent simpleContent, XmlSchemaSet schemas)
	{
		if (simpleContent.Content is XmlSchemaSimpleContentExtension simpleContentExtension)
		{
			return GetAttributeRelatedConstructs(simpleContentExtension, schemas);
		}
		return GetAttributeRelatedConstructs((XmlSchemaSimpleContentRestriction)simpleContent.Content, schemas);
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaSimpleContentExtension simpleContentExtension, XmlSchemaSet schemas)
	{
		List<XmlSchemaObject> list = new List<XmlSchemaObject>();
		foreach (XmlSchemaObject attribute in simpleContentExtension.Attributes)
		{
			list.Add(attribute);
		}
		if (simpleContentExtension.AnyAttribute != null)
		{
			list.Add(simpleContentExtension.AnyAttribute);
		}
		XmlQualifiedName baseTypeName = simpleContentExtension.BaseTypeName;
		if (baseTypeName != null)
		{
			XmlSchemaType typeFromSchemas = GetTypeFromSchemas(schemas, baseTypeName);
			if (typeFromSchemas != null)
			{
				AddInheritedAttributeRelatedConstructs(schemas, list, typeFromSchemas);
			}
		}
		return list;
	}

	private static List<XmlSchemaObject> GetAttributeRelatedConstructs(XmlSchemaSimpleContentRestriction simpleContentRestriction, XmlSchemaSet schemas)
	{
		List<XmlSchemaObject> list = new List<XmlSchemaObject>();
		foreach (XmlSchemaObject attribute in simpleContentRestriction.Attributes)
		{
			list.Add(attribute);
		}
		if (simpleContentRestriction.AnyAttribute != null)
		{
			list.Add(simpleContentRestriction.AnyAttribute);
		}
		XmlQualifiedName baseTypeName = simpleContentRestriction.BaseTypeName;
		if (baseTypeName != null)
		{
			XmlSchemaType typeFromSchemas = GetTypeFromSchemas(schemas, baseTypeName);
			if (typeFromSchemas != null)
			{
				AddInheritedAttributeRelatedConstructs(schemas, list, typeFromSchemas);
			}
		}
		return list;
	}

	private static List<XmlSchemaAttribute> ExpandAttributeGroup(XmlSchemaSet schemas, XmlSchemaAttributeGroupRef attributeGroupRef)
	{
		return ExpandAttributeGroup(schemas, LookUpAttributeGroup(schemas, attributeGroupRef));
	}

	private static List<XmlSchemaAttribute> ExpandAttributeGroup(XmlSchemaSet schemas, XmlSchemaAttributeGroup attributeGroup)
	{
		List<XmlSchemaAttribute> list = new List<XmlSchemaAttribute>();
		foreach (XmlSchemaObject attribute in attributeGroup.Attributes)
		{
			if (attribute is XmlSchemaAttribute item)
			{
				list.Add(item);
			}
			else
			{
				list.AddRange(ExpandAttributeGroup(schemas, (XmlSchemaAttributeGroupRef)attribute));
			}
		}
		return list;
	}

	private static List<XmlSchemaAnyAttribute> GetAnyAttributesInGroup(XmlSchemaSet schemas, XmlSchemaAttributeGroupRef attributeGroupRef)
	{
		return GetAnyAttributesInGroup(schemas, LookUpAttributeGroup(schemas, attributeGroupRef));
	}

	private static List<XmlSchemaAnyAttribute> GetAnyAttributesInGroup(XmlSchemaSet schemas, XmlSchemaAttributeGroup attributeGroup)
	{
		List<XmlSchemaAnyAttribute> list = new List<XmlSchemaAnyAttribute>();
		foreach (XmlSchemaObject attribute in attributeGroup.Attributes)
		{
			if (!(attribute is XmlSchemaAttribute))
			{
				list.AddRange(GetAnyAttributesInGroup(schemas, (XmlSchemaAttributeGroupRef)attribute));
			}
		}
		if (attributeGroup.AnyAttribute != null)
		{
			list.Add(attributeGroup.AnyAttribute);
		}
		return list;
	}

	private static XmlSchemaAttributeGroup LookUpAttributeGroup(XmlSchemaSet schemas, XmlSchemaAttributeGroupRef attributeGroupRef)
	{
		foreach (XmlSchema item in schemas.Schemas(attributeGroupRef.RefName.Namespace))
		{
			foreach (XmlSchemaObject value in item.AttributeGroups.Values)
			{
				XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)value;
				if (xmlSchemaAttributeGroup.Name == attributeGroupRef.RefName.Name)
				{
					return xmlSchemaAttributeGroup;
				}
			}
		}
		return null;
	}

	internal static bool IsXHtml(XmlSchemaComplexType complexType)
	{
		if (complexType.ContentTypeParticle is XmlSchemaSequence xmlSchemaSequence && xmlSchemaSequence.Items.Count == 1 && xmlSchemaSequence.Items[0] is XmlSchemaAny { Namespace: "http://www.w3.org/1999/xhtml" })
		{
			return true;
		}
		return false;
	}

	internal static bool IsUntyped(XmlSchemaComplexType complexType)
	{
		if (complexType.ContentTypeParticle is XmlSchemaSequence xmlSchemaSequence && xmlSchemaSequence.Items.Count == 1 && xmlSchemaSequence.Items[0] is XmlSchemaAny { Namespace: null })
		{
			return true;
		}
		return false;
	}

	private static void AddInheritedAttributeRelatedConstructs(XmlSchemaSet schemas, List<XmlSchemaObject> attributeRelatedConstructs, XmlSchemaType baseType)
	{
		List<XmlSchemaObject> attributeRelatedConstructs2 = GetAttributeRelatedConstructs(baseType, schemas);
		foreach (XmlSchemaObject item in attributeRelatedConstructs2)
		{
			if (!(item is XmlSchemaAttribute xmlSchemaAttribute))
			{
				continue;
			}
			bool flag = false;
			foreach (XmlSchemaObject attributeRelatedConstruct in attributeRelatedConstructs)
			{
				if (attributeRelatedConstruct is XmlSchemaAttribute xmlSchemaAttribute2 && xmlSchemaAttribute2.QualifiedName != null && xmlSchemaAttribute2.QualifiedName.Equals(xmlSchemaAttribute.QualifiedName))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				attributeRelatedConstructs.Add(item);
			}
		}
	}

	internal static XmlSchemaType GetTypeFromSchemas(XmlSchemaSet schemas, XmlQualifiedName typeName)
	{
		if (schemas == null || typeName == null)
		{
			return null;
		}
		foreach (XmlSchema item in schemas.Schemas(typeName.Namespace))
		{
			if (item.SchemaTypes[typeName] is XmlSchemaType result)
			{
				return result;
			}
		}
		return null;
	}
}
