using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Vocabularies;

namespace System.Web.OData.Builder;

internal static class CapabilitiesVocabularyExtensionMethods
{
	private static readonly IEnumerable<IEdmStructuralProperty> EmptyStructuralProperties = Enumerable.Empty<IEdmStructuralProperty>();

	private static readonly IEnumerable<IEdmNavigationProperty> EmptyNavigationProperties = Enumerable.Empty<IEdmNavigationProperty>();

	private static IEdmEnumType _navigationType;

	public static void SetCountRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, bool isCountable, IEnumerable<IEdmProperty> nonCountableProperties, IEnumerable<IEdmNavigationProperty> nonCountableNavigationProperties)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (target == null)
		{
			throw Error.ArgumentNull("target");
		}
		nonCountableProperties = nonCountableProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		nonCountableNavigationProperties = nonCountableNavigationProperties ?? EmptyNavigationProperties;
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("Countable", (IEdmExpression)new EdmBooleanConstant(isCountable)));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("NonCountableProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)nonCountableProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("NonCountableNavigationProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)nonCountableNavigationProperties.Select((Func<IEdmNavigationProperty, EdmNavigationPropertyPathExpression>)((IEdmNavigationProperty p) => new EdmNavigationPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		IList<IEdmPropertyConstructor> properties = list;
		model.SetVocabularyAnnotation((IEdmVocabularyAnnotatable)(object)target, properties, "Org.OData.Capabilities.V1.CountRestrictions");
	}

	public static void SetNavigationRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, CapabilitiesNavigationType navigability, IEnumerable<Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>> restrictedProperties)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (target == null)
		{
			throw Error.ArgumentNull("target");
		}
		IEdmEnumType navigationType = model.GetCapabilitiesNavigationType();
		if (navigationType == null)
		{
			return;
		}
		restrictedProperties = restrictedProperties ?? ((IEnumerable<Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>>)new Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>[0]);
		string type = EnumHelper.ToStringLiteral((IEdmEnumTypeReference)new EdmEnumTypeReference(navigationType, false), (long)navigability);
		IEnumerable<EdmRecordExpression> enumerable = restrictedProperties.Select((Func<Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>, EdmRecordExpression>)delegate(Tuple<IEdmNavigationProperty, CapabilitiesNavigationType> p)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected O, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected O, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			string name = EnumHelper.ToStringLiteral((IEdmEnumTypeReference)new EdmEnumTypeReference(navigationType, false), (long)p.Item2);
			return new EdmRecordExpression((IEdmPropertyConstructor[])(object)new IEdmPropertyConstructor[2]
			{
				(IEdmPropertyConstructor)new EdmPropertyConstructor("NavigationProperty", (IEdmExpression)new EdmNavigationPropertyPathExpression(((IEdmNamedElement)p.Item1).Name)),
				(IEdmPropertyConstructor)new EdmPropertyConstructor("Navigability", (IEdmExpression)new EdmEnumMemberExpression((IEdmEnumMember[])(object)new IEdmEnumMember[1] { navigationType.Members.Single((IEdmEnumMember m) => ((IEdmNamedElement)m).Name == name) }))
			});
		});
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("Navigability", (IEdmExpression)new EdmEnumMemberExpression((IEdmEnumMember[])(object)new IEdmEnumMember[1] { navigationType.Members.Single((IEdmEnumMember m) => ((IEdmNamedElement)m).Name == type) })));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("RestrictedProperties", (IEdmExpression)new EdmCollectionExpression((IEnumerable<IEdmExpression>)enumerable)));
		IList<IEdmPropertyConstructor> properties = list;
		model.SetVocabularyAnnotation((IEdmVocabularyAnnotatable)(object)target, properties, "Org.OData.Capabilities.V1.NavigationRestrictions");
	}

	public static void SetFilterRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, bool isFilterable, bool isRequiresFilter, IEnumerable<IEdmProperty> requiredProperties, IEnumerable<IEdmProperty> nonFilterableProperties)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (target == null)
		{
			throw Error.ArgumentNull("target");
		}
		requiredProperties = requiredProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		nonFilterableProperties = nonFilterableProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("Filterable", (IEdmExpression)new EdmBooleanConstant(isFilterable)));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("RequiresFilter", (IEdmExpression)new EdmBooleanConstant(isRequiresFilter)));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("RequiredProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)requiredProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("NonFilterableProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)nonFilterableProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		IList<IEdmPropertyConstructor> properties = list;
		model.SetVocabularyAnnotation((IEdmVocabularyAnnotatable)(object)target, properties, "Org.OData.Capabilities.V1.FilterRestrictions");
	}

	public static void SetSortRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, bool isSortable, IEnumerable<IEdmProperty> ascendingOnlyProperties, IEnumerable<IEdmProperty> descendingOnlyProperties, IEnumerable<IEdmProperty> nonSortableProperties)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (target == null)
		{
			throw Error.ArgumentNull("target");
		}
		ascendingOnlyProperties = ascendingOnlyProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		descendingOnlyProperties = descendingOnlyProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		nonSortableProperties = nonSortableProperties ?? ((IEnumerable<IEdmProperty>)EmptyStructuralProperties);
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("Sortable", (IEdmExpression)new EdmBooleanConstant(isSortable)));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("AscendingOnlyProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)ascendingOnlyProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("DescendingOnlyProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)descendingOnlyProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("NonSortableProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)nonSortableProperties.Select((Func<IEdmProperty, EdmPropertyPathExpression>)((IEdmProperty p) => new EdmPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		IList<IEdmPropertyConstructor> properties = list;
		model.SetVocabularyAnnotation((IEdmVocabularyAnnotatable)(object)target, properties, "Org.OData.Capabilities.V1.SortRestrictions");
	}

	public static void SetExpandRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, bool isExpandable, IEnumerable<IEdmNavigationProperty> nonExpandableProperties)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (target == null)
		{
			throw Error.ArgumentNull("target");
		}
		nonExpandableProperties = nonExpandableProperties ?? EmptyNavigationProperties;
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("Expandable", (IEdmExpression)new EdmBooleanConstant(isExpandable)));
		list.Add((IEdmPropertyConstructor)new EdmPropertyConstructor("NonExpandableProperties", (IEdmExpression)new EdmCollectionExpression((IEdmExpression[])(object)nonExpandableProperties.Select((Func<IEdmNavigationProperty, EdmNavigationPropertyPathExpression>)((IEdmNavigationProperty p) => new EdmNavigationPropertyPathExpression(((IEdmNamedElement)p).Name))).ToArray())));
		IList<IEdmPropertyConstructor> properties = list;
		model.SetVocabularyAnnotation((IEdmVocabularyAnnotatable)(object)target, properties, "Org.OData.Capabilities.V1.ExpandRestrictions");
	}

	private static void SetVocabularyAnnotation(this EdmModel model, IEdmVocabularyAnnotatable target, IList<IEdmPropertyConstructor> properties, string qualifiedName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		IEdmTerm val = ExtensionMethods.FindTerm((IEdmModel)(object)model, qualifiedName);
		if (val != null)
		{
			IEdmRecordExpression val2 = (IEdmRecordExpression)new EdmRecordExpression((IEnumerable<IEdmPropertyConstructor>)properties);
			EdmVocabularyAnnotation val3 = new EdmVocabularyAnnotation(target, val, (IEdmExpression)(object)val2);
			SerializationExtensionMethods.SetSerializationLocation((IEdmVocabularyAnnotation)(object)val3, (IEdmModel)(object)model, (EdmVocabularyAnnotationSerializationLocation?)(EdmVocabularyAnnotationSerializationLocation)0);
			model.SetVocabularyAnnotation((IEdmVocabularyAnnotation)(object)val3);
		}
	}

	private static IEdmEnumType GetCapabilitiesNavigationType(this EdmModel model)
	{
		return _navigationType ?? (_navigationType = (IEdmEnumType)/*isinst with value type is only supported in some contexts*/);
	}
}
