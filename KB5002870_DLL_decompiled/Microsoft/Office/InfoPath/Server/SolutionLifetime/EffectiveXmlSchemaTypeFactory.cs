using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EffectiveXmlSchemaTypeFactory
{
	private const string UnboundedValue = "unbounded";

	private XmlSchemaSet _schemas;

	private bool _expectStructuralTypes;

	private EffectiveXmlSchemaTypeFactory(XmlSchemaSet schemas, bool expectStructuralTypes)
	{
		_expectStructuralTypes = expectStructuralTypes;
		_schemas = schemas;
	}

	internal static EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSet schemas, XmlSchemaElement element, bool expectStructuralTypes)
	{
		EffectiveXmlSchemaTypeFactory effectiveXmlSchemaTypeFactory = new EffectiveXmlSchemaTypeFactory(schemas, expectStructuralTypes);
		try
		{
			return effectiveXmlSchemaTypeFactory.ParseDatatype(element);
		}
		catch (ArgumentException ae)
		{
			throw new InfoPathEffectiveXmlSchemaTypeException(ae);
		}
	}

	internal static EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSet schemas, XmlSchemaAttribute attribute, bool expectStructuralTypes)
	{
		EffectiveXmlSchemaTypeFactory effectiveXmlSchemaTypeFactory = new EffectiveXmlSchemaTypeFactory(schemas, expectStructuralTypes);
		try
		{
			return effectiveXmlSchemaTypeFactory.ParseDatatype(attribute);
		}
		catch (ArgumentException ae)
		{
			throw new InfoPathEffectiveXmlSchemaTypeException(ae);
		}
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaElement element)
	{
		EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = ParseDatatype(element.ElementSchemaType);
		if (effectiveXmlSchemaDatatype != null)
		{
			XmlSchemaElement xmlSchemaElement = (element.RefName.IsEmpty ? element : ((XmlSchemaElement)_schemas.GlobalElements[element.RefName]));
			effectiveXmlSchemaDatatype.IsNillable = xmlSchemaElement.IsNillable;
			effectiveXmlSchemaDatatype.DefaultValue = xmlSchemaElement.DefaultValue;
		}
		return effectiveXmlSchemaDatatype;
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaAttribute attribute)
	{
		EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = ParseDatatype(attribute.AttributeSchemaType);
		effectiveXmlSchemaDatatype.IsNillable = false;
		return effectiveXmlSchemaDatatype;
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlQualifiedName qname)
	{
		if (XmlSchemaUtility.IsXmlSchemaNamespace(qname))
		{
			return ParseDatatype(XmlSchemaUtility.ParseDatatype(qname));
		}
		return ParseDatatype((XmlSchemaType)_schemas.GlobalTypes[qname]);
	}

	private static EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaBuiltInDatatype builtInDatatype)
	{
		switch (builtInDatatype)
		{
		case XmlSchemaBuiltInDatatype.Uninitialized:
			ULS.ShipAssertTag(1831955512u, ULSCat.msoulscat_formservices_runtime, false, "A datatype must be specified.");
			throw new ArgumentException(string.Empty, "builtInDatatype");
		case XmlSchemaBuiltInDatatype.Invalid:
			ULS.ShipAssertTag(1831955513u, ULSCat.msoulscat_formservices_runtime, false, "A valid datatype must be specified.");
			throw new ArgumentException(string.Empty, "builtInDatatype");
		case XmlSchemaBuiltInDatatype.UserDerived:
			ULS.ShipAssertTag(1831955553u, ULSCat.msoulscat_formservices_runtime, false, "A built-in datatype must be specified.");
			throw new ArgumentException(string.Empty, "builtInDatatype");
		case XmlSchemaBuiltInDatatype.AnyType:
			ULS.ShipAssertTag(1831955554u, ULSCat.msoulscat_formservices_runtime, false, "The datatype must be simple.");
			throw new ArgumentException(string.Empty, "builtInDatatype");
		default:
		{
			if (XmlSchemaUtility.IsListDatatype(builtInDatatype))
			{
				ListEffectiveXmlSchemaDatatype listEffectiveXmlSchemaDatatype = new ListEffectiveXmlSchemaDatatype();
				listEffectiveXmlSchemaDatatype.ItemDatatype = ParseDatatype(XmlSchemaUtility.LookUpItemDatatype(builtInDatatype));
				return listEffectiveXmlSchemaDatatype;
			}
			AtomicEffectiveXmlSchemaDatatype atomicEffectiveXmlSchemaDatatype = new AtomicEffectiveXmlSchemaDatatype();
			atomicEffectiveXmlSchemaDatatype.UnderlyingDatatype = builtInDatatype;
			return atomicEffectiveXmlSchemaDatatype;
		}
		}
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaType type)
	{
		if (type is XmlSchemaSimpleType simpleType)
		{
			return ParseDatatype(simpleType);
		}
		return ParseDatatype((XmlSchemaComplexType)type);
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleType simpleType)
	{
		if (XmlSchemaUtility.IsXmlSchemaNamespace(simpleType.QualifiedName))
		{
			return ParseDatatype(simpleType.QualifiedName);
		}
		switch (simpleType.DerivedBy)
		{
		case XmlSchemaDerivationMethod.List:
			return ParseDatatype((XmlSchemaSimpleTypeList)simpleType.Content);
		case XmlSchemaDerivationMethod.Union:
			return ParseDatatype((XmlSchemaSimpleTypeUnion)simpleType.Content);
		case XmlSchemaDerivationMethod.Restriction:
		{
			EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = ParseDatatype(simpleType.BaseXmlSchemaType);
			XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = (XmlSchemaSimpleTypeRestriction)simpleType.Content;
			ParseFacets(effectiveXmlSchemaDatatype, xmlSchemaSimpleTypeRestriction.Facets);
			return effectiveXmlSchemaDatatype;
		}
		default:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported derivation method, {0}, for simple type, {1}.", new object[2] { simpleType.DerivedBy, simpleType.QualifiedName }), "simpleType");
		}
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleTypeList list)
	{
		EffectiveXmlSchemaDatatype itemDatatype = ParseDatatype(list.BaseItemType);
		ListEffectiveXmlSchemaDatatype listEffectiveXmlSchemaDatatype = new ListEffectiveXmlSchemaDatatype();
		listEffectiveXmlSchemaDatatype.ItemDatatype = itemDatatype;
		return listEffectiveXmlSchemaDatatype;
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleTypeUnion union)
	{
		UnionEffectiveXmlSchemaDatatype unionEffectiveXmlSchemaDatatype = new UnionEffectiveXmlSchemaDatatype();
		XmlSchemaSimpleType[] baseMemberTypes = union.BaseMemberTypes;
		foreach (XmlSchemaSimpleType simpleType in baseMemberTypes)
		{
			unionEffectiveXmlSchemaDatatype.Datatypes.Add(ParseDatatype(simpleType));
		}
		return unionEffectiveXmlSchemaDatatype;
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaComplexType complexType)
	{
		if (complexType.ContentModel is XmlSchemaSimpleContent simpleContent)
		{
			return ParseDatatype(simpleContent);
		}
		if (XmlSchemaUtility.IsXHtml(complexType) || XmlSchemaUtility.IsUntyped(complexType))
		{
			return null;
		}
		if (_expectStructuralTypes)
		{
			return null;
		}
		if (complexType.ContentModel is XmlSchemaComplexContent complexContent)
		{
			return ParseDatatype(complexContent);
		}
		ULS.ShipAssertTag(1831955557u, ULSCat.msoulscat_formservices_runtime, false, "Unsupported content type.");
		throw new ArgumentException(string.Empty, "complexType");
	}

	private static EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaComplexContent complexContent)
	{
		if (complexContent.IsMixed)
		{
			if (complexContent.Content == null)
			{
				AtomicEffectiveXmlSchemaDatatype atomicEffectiveXmlSchemaDatatype = new AtomicEffectiveXmlSchemaDatatype();
				atomicEffectiveXmlSchemaDatatype.UnderlyingDatatype = XmlSchemaBuiltInDatatype.String;
				return atomicEffectiveXmlSchemaDatatype;
			}
			if (complexContent.Content is XmlSchemaComplexContentRestriction { Particle: XmlSchemaSequence particle } && particle.Items.Count == 1 && particle.Items[0] is XmlSchemaAny { MaxOccurs: 0m })
			{
				AtomicEffectiveXmlSchemaDatatype atomicEffectiveXmlSchemaDatatype2 = new AtomicEffectiveXmlSchemaDatatype();
				atomicEffectiveXmlSchemaDatatype2.UnderlyingDatatype = XmlSchemaBuiltInDatatype.String;
				return atomicEffectiveXmlSchemaDatatype2;
			}
		}
		ULS.ShipAssertTag(1831955558u, ULSCat.msoulscat_formservices_runtime, false, "Only mixed complex conent with maxOccures=0 supported.");
		throw new ArgumentException(string.Empty, "complexContent");
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleContent simpleContent)
	{
		if (simpleContent.Content is XmlSchemaSimpleContentExtension extension)
		{
			return ParseDatatype(extension);
		}
		return ParseDatatype((XmlSchemaSimpleContentRestriction)simpleContent.Content);
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleContentRestriction restriction)
	{
		EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = ((restriction.BaseType == null) ? ParseDatatype(restriction.BaseTypeName) : ParseDatatype(restriction.BaseType));
		ParseFacets(effectiveXmlSchemaDatatype, restriction.Facets);
		return effectiveXmlSchemaDatatype;
	}

	private EffectiveXmlSchemaDatatype ParseDatatype(XmlSchemaSimpleContentExtension extension)
	{
		return ParseDatatype(extension.BaseTypeName);
	}

	private static void ParseFacets(EffectiveXmlSchemaDatatype datatype, XmlSchemaObjectCollection facets)
	{
		EffectiveXmlSchemaFacets facets2 = new EffectiveXmlSchemaFacets();
		foreach (XmlSchemaFacet facet in facets)
		{
			ParseFacet(facets2, facet);
		}
		datatype.Facets.Add(facets2);
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaFacet facet)
	{
		if (facet.GetType() == typeof(XmlSchemaMinLengthFacet))
		{
			ParseFacet(facets, (XmlSchemaMinLengthFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaMaxLengthFacet))
		{
			ParseFacet(facets, (XmlSchemaMaxLengthFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaLengthFacet))
		{
			ParseFacet(facets, (XmlSchemaLengthFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaEnumerationFacet))
		{
			ParseFacet(facets, (XmlSchemaEnumerationFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaPatternFacet))
		{
			ParseFacet(facets, (XmlSchemaPatternFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaMaxInclusiveFacet))
		{
			ParseFacet(facets, (XmlSchemaMaxInclusiveFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaMaxExclusiveFacet))
		{
			ParseFacet(facets, (XmlSchemaMaxExclusiveFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaMinExclusiveFacet))
		{
			ParseFacet(facets, (XmlSchemaMinExclusiveFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaMinInclusiveFacet))
		{
			ParseFacet(facets, (XmlSchemaMinInclusiveFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaFractionDigitsFacet))
		{
			ParseFacet(facets, (XmlSchemaFractionDigitsFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaTotalDigitsFacet))
		{
			ParseFacet(facets, (XmlSchemaTotalDigitsFacet)facet);
			return;
		}
		if (facet.GetType() == typeof(XmlSchemaWhiteSpaceFacet))
		{
			ParseFacet(facets, (XmlSchemaWhiteSpaceFacet)facet);
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Unknown facet type: {0}", new object[1] { facet.GetType() }), "facet");
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMinLengthFacet facet)
	{
		facets.MinLength = new MinLengthEffectiveXmlSchemaFacet();
		facets.MinLength.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMaxLengthFacet facet)
	{
		facets.MaxLength = new MaxLengthEffectiveXmlSchemaFacet();
		facets.MaxLength.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaLengthFacet facet)
	{
		facets.Length = new LengthEffectiveXmlSchemaFacet();
		facets.Length.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaEnumerationFacet facet)
	{
		if (facets.Enumeration == null)
		{
			facets.Enumeration = new EnumerationEffectiveXmlSchemaFacet();
		}
		facets.Enumeration.Values.Add(facet.Value);
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaPatternFacet facet)
	{
		if (facets.Pattern == null)
		{
			facets.Pattern = new PatternEffectiveXmlSchemaFacet();
			facets.Pattern.Values.Add(new PatternEffectiveXmlSchemaFacet.OredItems<string>());
		}
		facets.Pattern.Values[0].Add(facet.Value);
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMaxInclusiveFacet facet)
	{
		facets.MaxInclusive = new MaxInclusiveEffectiveXmlSchemaFacet();
		facets.MaxInclusive.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMaxExclusiveFacet facet)
	{
		facets.MaxExclusive = new MaxExclusiveEffectiveXmlSchemaFacet();
		facets.MaxExclusive.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMinExclusiveFacet facet)
	{
		facets.MinExclusive = new MinExclusiveEffectiveXmlSchemaFacet();
		facets.MinExclusive.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaMinInclusiveFacet facet)
	{
		facets.MinInclusive = new MinInclusiveEffectiveXmlSchemaFacet();
		facets.MinInclusive.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaFractionDigitsFacet facet)
	{
		facets.FractionDigits = new FractionDigitsEffectiveXmlSchemaFacet();
		facets.FractionDigits.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaTotalDigitsFacet facet)
	{
		facets.TotalDigits = new TotalDigitsEffectiveXmlSchemaFacet();
		facets.TotalDigits.Value = facet.Value;
	}

	private static void ParseFacet(EffectiveXmlSchemaFacets facets, XmlSchemaWhiteSpaceFacet facet)
	{
		facets.WhiteSpace = new WhiteSpaceEffectiveXmlSchemaFacet();
		facets.WhiteSpace.Value = facet.Value;
	}

	internal static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaSet schemas, XmlSchemaElement element)
	{
		EffectiveXmlSchemaTypeFactory effectiveXmlSchemaTypeFactory = new EffectiveXmlSchemaTypeFactory(schemas, expectStructuralTypes: false);
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = effectiveXmlSchemaTypeFactory.ParseStructure(element.ElementSchemaType);
		effectiveXmlSchemaStructure.QualifiedName = element.QualifiedName;
		return effectiveXmlSchemaStructure;
	}

	private EffectiveXmlSchemaStructure ParseStructure(XmlSchemaType type)
	{
		if (type is XmlSchemaComplexType complexType)
		{
			return ParseStructure(complexType);
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Only complex types are supported; {0} was specified.", new object[1] { type.GetType() }), "type");
	}

	private EffectiveXmlSchemaStructure ParseStructure(XmlSchemaComplexType complexType)
	{
		if (complexType.Particle != null)
		{
			return ParseStructure(complexType.Particle);
		}
		if (complexType.ContentModel != null)
		{
			return ParseStructure(complexType.ContentModel);
		}
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Sequence, EffectiveXmlSchemaStructure.CardinalityOfOne);
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaParticle particle)
	{
		if (particle is XmlSchemaGroupBase groupBase)
		{
			return ParseStructure(groupBase);
		}
		if (particle is XmlSchemaGroupRef groupRef)
		{
			return ParseStructure(groupRef);
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Only group bases (i.e. sequence, choice, all) or group references are supported; {0} was specified.", new object[1] { particle.GetType() }), "type");
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaGroupBase groupBase)
	{
		if (groupBase is XmlSchemaSequence sequence)
		{
			return ParseStructure(sequence);
		}
		if (groupBase is XmlSchemaChoice choice)
		{
			return ParseStructure(choice);
		}
		return ParseStructure((XmlSchemaAll)groupBase);
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaSequence sequence)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Sequence, GetCardinality(sequence));
		foreach (XmlSchemaParticle item in sequence.Items)
		{
			AddItemToStructure(effectiveXmlSchemaStructure, item);
		}
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaChoice choice)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Choice, GetCardinality(choice));
		foreach (XmlSchemaParticle item in choice.Items)
		{
			AddItemToStructure(effectiveXmlSchemaStructure, item);
		}
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaAll all)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.All, GetCardinality(all));
		foreach (XmlSchemaParticle item in all.Items)
		{
			AddItemToStructure(effectiveXmlSchemaStructure, item);
		}
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaGroupRef groupRef)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Group, GetCardinality(groupRef));
		effectiveXmlSchemaStructure.AddSubstructure(ParseStructure(groupRef.Particle));
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private EffectiveXmlSchemaStructure ParseStructure(XmlSchemaContentModel contentModel)
	{
		if (contentModel is XmlSchemaComplexContent complexContent)
		{
			return ParseStructure(complexContent);
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Only complex content is supported; {0} was specified.", new object[1] { contentModel.GetType() }), "complexType");
	}

	private EffectiveXmlSchemaStructure ParseStructure(XmlSchemaComplexContent complexContent)
	{
		if (complexContent.Content is XmlSchemaComplexContentExtension extension)
		{
			return ParseStructure(extension);
		}
		return ParseStructure((XmlSchemaComplexContentRestriction)complexContent.Content);
	}

	private EffectiveXmlSchemaStructure ParseStructure(XmlSchemaComplexContentExtension extension)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Sequence, EffectiveXmlSchemaStructure.CardinalityOfOne);
		effectiveXmlSchemaStructure.AddSubstructure(ParseStructure((XmlSchemaType)_schemas.GlobalTypes[extension.BaseTypeName]));
		if (extension.Particle != null)
		{
			effectiveXmlSchemaStructure.AddSubstructure(ParseStructure(extension.Particle));
		}
		effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		return effectiveXmlSchemaStructure;
	}

	private static EffectiveXmlSchemaStructure ParseStructure(XmlSchemaComplexContentRestriction restriction)
	{
		EffectiveXmlSchemaStructure effectiveXmlSchemaStructure;
		if (restriction.Particle != null)
		{
			effectiveXmlSchemaStructure = ParseStructure(restriction.Particle);
		}
		else
		{
			effectiveXmlSchemaStructure = new EffectiveXmlSchemaStructure(EffectiveXmlSchemaStructure.CollectionSemantics.Sequence, EffectiveXmlSchemaStructure.CardinalityOfOne);
			effectiveXmlSchemaStructure.MarkAsConstructionCompleted();
		}
		return effectiveXmlSchemaStructure;
	}

	private static void AddItemToStructure(EffectiveXmlSchemaStructure structure, XmlSchemaParticle item)
	{
		if (item is XmlSchemaElement xmlSchemaElement)
		{
			structure.AddElement(xmlSchemaElement.QualifiedName, GetCardinality(xmlSchemaElement));
		}
		else if (item is XmlSchemaAny xmlSchemaAny)
		{
			structure.AddAny(xmlSchemaAny.Namespace, GetCardinality(xmlSchemaAny));
		}
		else
		{
			structure.AddSubstructure(ParseStructure(item));
		}
	}

	private static EffectiveXmlSchemaStructure.Cardinality GetCardinality(XmlSchemaParticle particle)
	{
		EffectiveXmlSchemaStructure.OccurrenceCount maxOccurs = ((!(particle.MaxOccursString != "unbounded")) ? EffectiveXmlSchemaStructure.OccurrenceCount.CreateUnboundedCount() : EffectiveXmlSchemaStructure.OccurrenceCount.CreateNumericCount((int)particle.MaxOccurs));
		EffectiveXmlSchemaStructure.OccurrenceCount minOccurs = EffectiveXmlSchemaStructure.OccurrenceCount.CreateNumericCount((int)particle.MinOccurs);
		return new EffectiveXmlSchemaStructure.Cardinality(minOccurs, maxOccurs);
	}
}
