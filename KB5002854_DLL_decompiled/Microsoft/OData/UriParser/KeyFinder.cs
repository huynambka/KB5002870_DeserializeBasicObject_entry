using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class KeyFinder
{
	public static SegmentArgumentParser FindAndUseKeysFromRelatedSegment(SegmentArgumentParser rawKeyValuesFromUri, IEnumerable<IEdmStructuralProperty> targetEntityKeyProperties, IEdmNavigationProperty currentNavigationProperty, KeySegment keySegmentOfParentEntity)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(currentNavigationProperty, "currentNavigationProperty");
		ExceptionUtils.CheckArgumentNotNull(rawKeyValuesFromUri, "rawKeyValuesFromUri");
		ReadOnlyCollection<IEdmStructuralProperty> readOnlyCollection = ((targetEntityKeyProperties != null) ? new ReadOnlyCollection<IEdmStructuralProperty>(targetEntityKeyProperties.ToList()) : new ReadOnlyCollection<IEdmStructuralProperty>(new List<IEdmStructuralProperty>()));
		bool flag = !rawKeyValuesFromUri.AreValuesNamed;
		if (flag && rawKeyValuesFromUri.ValueCount > 1)
		{
			return rawKeyValuesFromUri;
		}
		if (keySegmentOfParentEntity == null)
		{
			return rawKeyValuesFromUri;
		}
		List<EdmReferentialConstraintPropertyPair> list = ExtractMatchingPropertyPairsFromNavProp(currentNavigationProperty, readOnlyCollection).ToList();
		foreach (EdmReferentialConstraintPropertyPair keyFromReferentialIntegrityConstraint in list)
		{
			IEnumerable<KeyValuePair<string, object>> keys = keySegmentOfParentEntity.Keys;
			Func<KeyValuePair<string, object>, bool> predicate = (KeyValuePair<string, object> x) => x.Key == ((IEdmNamedElement)keyFromReferentialIntegrityConstraint.DependentProperty).Name;
			KeyValuePair<string, object> keyValuePair = keys.SingleOrDefault(predicate);
			if (keyValuePair.Key != null && readOnlyCollection.Any((IEdmStructuralProperty x) => ((IEdmNamedElement)x).Name == ((IEdmNamedElement)keyFromReferentialIntegrityConstraint.PrincipalProperty).Name))
			{
				rawKeyValuesFromUri.AddNamedValue(((IEdmNamedElement)keyFromReferentialIntegrityConstraint.PrincipalProperty).Name, ConvertKeyValueToUriLiteral(keyValuePair.Value, rawKeyValuesFromUri.KeyAsSegment));
			}
		}
		list.Clear();
		IEdmNavigationProperty partner = currentNavigationProperty.Partner;
		if (partner != null)
		{
			list.AddRange(ExtractMatchingPropertyPairsFromReversedNavProp(partner, readOnlyCollection));
		}
		foreach (EdmReferentialConstraintPropertyPair keyFromReferentialIntegrityConstraint2 in list)
		{
			IEnumerable<KeyValuePair<string, object>> keys2 = keySegmentOfParentEntity.Keys;
			Func<KeyValuePair<string, object>, bool> predicate2 = (KeyValuePair<string, object> x) => x.Key == ((IEdmNamedElement)keyFromReferentialIntegrityConstraint2.PrincipalProperty).Name;
			KeyValuePair<string, object> keyValuePair2 = keys2.SingleOrDefault(predicate2);
			if (keyValuePair2.Key != null && readOnlyCollection.Any((IEdmStructuralProperty x) => ((IEdmNamedElement)x).Name == ((IEdmNamedElement)keyFromReferentialIntegrityConstraint2.DependentProperty).Name))
			{
				rawKeyValuesFromUri.AddNamedValue(((IEdmNamedElement)keyFromReferentialIntegrityConstraint2.DependentProperty).Name, ConvertKeyValueToUriLiteral(keyValuePair2.Value, rawKeyValuesFromUri.KeyAsSegment));
			}
		}
		if (flag)
		{
			if (rawKeyValuesFromUri.NamedValues == null)
			{
				return rawKeyValuesFromUri;
			}
			List<IEdmStructuralProperty> list2 = readOnlyCollection.Where((IEdmStructuralProperty x) => !rawKeyValuesFromUri.NamedValues.ContainsKey(((IEdmNamedElement)x).Name)).ToList();
			if (list2.Count != 1)
			{
				return rawKeyValuesFromUri;
			}
			rawKeyValuesFromUri.AddNamedValue(((IEdmNamedElement)list2[0]).Name, rawKeyValuesFromUri.PositionalValues[0]);
			rawKeyValuesFromUri.PositionalValues.Clear();
		}
		return rawKeyValuesFromUri;
	}

	private static IEnumerable<EdmReferentialConstraintPropertyPair> ExtractMatchingPropertyPairsFromNavProp(IEdmNavigationProperty currentNavigationProperty, IEnumerable<IEdmStructuralProperty> targetKeyPropertyList)
	{
		if (currentNavigationProperty != null && currentNavigationProperty.ReferentialConstraint != null)
		{
			return currentNavigationProperty.ReferentialConstraint.PropertyPairs.Where((EdmReferentialConstraintPropertyPair x) => targetKeyPropertyList.Any((IEdmStructuralProperty y) => y == x.PrincipalProperty));
		}
		return new List<EdmReferentialConstraintPropertyPair>();
	}

	private static IEnumerable<EdmReferentialConstraintPropertyPair> ExtractMatchingPropertyPairsFromReversedNavProp(IEdmNavigationProperty currentNavigationProperty, IEnumerable<IEdmStructuralProperty> targetKeyPropertyList)
	{
		if (currentNavigationProperty != null && currentNavigationProperty.ReferentialConstraint != null)
		{
			return currentNavigationProperty.ReferentialConstraint.PropertyPairs.Where((EdmReferentialConstraintPropertyPair x) => targetKeyPropertyList.Any((IEdmStructuralProperty y) => y == x.DependentProperty));
		}
		return new List<EdmReferentialConstraintPropertyPair>();
	}

	private static string ConvertKeyValueToUriLiteral(object value, bool keyAsSegment)
	{
		string text = value as string;
		if (keyAsSegment && text != null)
		{
			return text;
		}
		return ODataUriConversionUtils.ConvertToUriPrimitiveLiteral(value, ODataVersion.V4);
	}
}
