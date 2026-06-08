using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData;

internal sealed class PropertyAndAnnotationCollector
{
	private enum PropertyState
	{
		AnnotationSeen,
		SimpleProperty,
		NavigationProperty
	}

	private sealed class PropertyData
	{
		internal PropertyState State { get; set; }

		internal ODataNestedResourceInfo NestedResourceInfo { get; set; }

		internal Uri AssociationLinkUrl { get; set; }

		internal IDictionary<string, object> ODataAnnotations { get; private set; }

		internal IList<KeyValuePair<string, object>> CustomAnnotations { get; private set; }

		internal bool Processed { get; set; }

		internal PropertyData(PropertyState propertyState)
		{
			State = propertyState;
			ODataAnnotations = new Dictionary<string, object>();
			CustomAnnotations = new List<KeyValuePair<string, object>>();
		}
	}

	private static readonly IDictionary<string, object> emptyDictionary = new Dictionary<string, object>();

	private readonly bool throwOnDuplicateProperty;

	private IDictionary<string, object> odataScopeAnnotations = new Dictionary<string, object>();

	private IList<KeyValuePair<string, object>> customScopeAnnotations = new List<KeyValuePair<string, object>>();

	private IDictionary<string, PropertyData> propertyData = new Dictionary<string, PropertyData>();

	internal PropertyAndAnnotationCollector(bool throwOnDuplicateProperty)
	{
		this.throwOnDuplicateProperty = throwOnDuplicateProperty;
	}

	internal void CheckForDuplicatePropertyNames(ODataProperty property)
	{
		if (!throwOnDuplicateProperty)
		{
			return;
		}
		string name = property.Name;
		if (!propertyData.TryGetValue(name, out var value))
		{
			propertyData[name] = new PropertyData(PropertyState.SimpleProperty);
			return;
		}
		if (value.State == PropertyState.AnnotationSeen)
		{
			value.State = PropertyState.SimpleProperty;
			return;
		}
		throw new ODataException(Strings.DuplicatePropertyNamesNotAllowed(name));
	}

	internal void ValidatePropertyUniquenessOnNestedResourceInfoStart(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (throwOnDuplicateProperty)
		{
			string name = nestedResourceInfo.Name;
			if (propertyData.TryGetValue(name, out var value))
			{
				CheckNestedResourceInfoDuplicateNameForExistingDuplicationRecord(name, value);
			}
		}
	}

	internal Uri ValidatePropertyUniquenessAndGetAssociationLink(ODataNestedResourceInfo nestedResourceInfo)
	{
		string name = nestedResourceInfo.Name;
		if (!propertyData.TryGetValue(name, out var value))
		{
			propertyData[name] = new PropertyData(PropertyState.NavigationProperty)
			{
				NestedResourceInfo = nestedResourceInfo
			};
			return null;
		}
		if (throwOnDuplicateProperty)
		{
			CheckNestedResourceInfoDuplicateNameForExistingDuplicationRecord(name, value);
		}
		value.State = PropertyState.NavigationProperty;
		value.NestedResourceInfo = nestedResourceInfo;
		return value.AssociationLinkUrl;
	}

	internal ODataNestedResourceInfo ValidatePropertyOpenForAssociationLinkAndGetNestedResourceInfo(string propertyName, Uri associationLinkUrl)
	{
		if (!propertyData.TryGetValue(propertyName, out var value))
		{
			propertyData[propertyName] = new PropertyData(PropertyState.NavigationProperty)
			{
				AssociationLinkUrl = associationLinkUrl
			};
			return null;
		}
		if (value.State == PropertyState.AnnotationSeen || (value.State == PropertyState.NavigationProperty && value.AssociationLinkUrl == null))
		{
			value.State = PropertyState.NavigationProperty;
			value.AssociationLinkUrl = associationLinkUrl;
			return value.NestedResourceInfo;
		}
		throw new ODataException(Strings.DuplicateAnnotationNotAllowed("odata.associationLink"));
	}

	internal void Reset()
	{
		propertyData.Clear();
	}

	internal void AddODataScopeAnnotation(string annotationName, object annotationValue)
	{
		if (annotationValue == null)
		{
			return;
		}
		try
		{
			odataScopeAnnotations.Add(annotationName, annotationValue);
		}
		catch (ArgumentException)
		{
			throw new ODataException(Strings.DuplicateAnnotationNotAllowed(annotationName));
		}
	}

	internal void AddCustomScopeAnnotation(string annotationName, object annotationValue)
	{
		if (annotationValue != null)
		{
			customScopeAnnotations.Add(new KeyValuePair<string, object>(annotationName, annotationValue));
		}
	}

	internal IDictionary<string, object> GetODataScopeAnnotation()
	{
		return odataScopeAnnotations;
	}

	internal IEnumerable<KeyValuePair<string, object>> GetCustomScopeAnnotation()
	{
		return customScopeAnnotations;
	}

	internal void AddODataPropertyAnnotation(string propertyName, string annotationName, object annotationValue)
	{
		if (annotationValue == null)
		{
			return;
		}
		if (!this.propertyData.TryGetValue(propertyName, out var value))
		{
			value = (this.propertyData[propertyName] = new PropertyData(PropertyState.AnnotationSeen));
		}
		else if (value.Processed)
		{
			throw new ODataException(Strings.PropertyAnnotationAfterTheProperty(annotationName, propertyName));
		}
		try
		{
			value.ODataAnnotations.Add(annotationName, annotationValue);
		}
		catch (ArgumentException)
		{
			throw new ODataException(ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName) ? Strings.DuplicateAnnotationForInstanceAnnotationNotAllowed(annotationName, propertyName) : Strings.DuplicateAnnotationForPropertyNotAllowed(annotationName, propertyName));
		}
	}

	internal void AddCustomPropertyAnnotation(string propertyName, string annotationName, object annotationValue)
	{
		if (annotationValue != null)
		{
			if (!this.propertyData.TryGetValue(propertyName, out var value))
			{
				value = (this.propertyData[propertyName] = new PropertyData(PropertyState.AnnotationSeen));
			}
			else if (value.Processed)
			{
				throw new ODataException(Strings.PropertyAnnotationAfterTheProperty(annotationName, propertyName));
			}
			value.CustomAnnotations.Add(new KeyValuePair<string, object>(annotationName, annotationValue));
		}
	}

	internal IDictionary<string, object> GetODataPropertyAnnotations(string propertyName)
	{
		if (!propertyData.TryGetValue(propertyName, out var value))
		{
			return emptyDictionary;
		}
		return value.ODataAnnotations;
	}

	internal IEnumerable<KeyValuePair<string, object>> GetCustomPropertyAnnotations(string propertyName)
	{
		if (!propertyData.TryGetValue(propertyName, out var value))
		{
			return Enumerable.Empty<KeyValuePair<string, object>>();
		}
		return value.CustomAnnotations;
	}

	internal void MarkPropertyAsProcessed(string propertyName)
	{
		if (!this.propertyData.TryGetValue(propertyName, out var value))
		{
			value = (this.propertyData[propertyName] = new PropertyData(PropertyState.AnnotationSeen));
		}
		if (value.Processed)
		{
			throw new ODataException((ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName) && !ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName)) ? Strings.DuplicateAnnotationNotAllowed(propertyName) : Strings.DuplicatePropertyNamesNotAllowed(propertyName));
		}
		value.Processed = true;
	}

	internal void CheckIfPropertyOpenForAnnotations(string propertyName, string annotationName)
	{
		if (propertyData.TryGetValue(propertyName, out var value) && value.Processed)
		{
			throw new ODataException(Strings.PropertyAnnotationAfterTheProperty(annotationName, propertyName));
		}
	}

	private static void CheckNestedResourceInfoDuplicateNameForExistingDuplicationRecord(string propertyName, PropertyData propertyData)
	{
		if ((propertyData.State != PropertyState.NavigationProperty || !(propertyData.AssociationLinkUrl != null) || propertyData.NestedResourceInfo != null) && propertyData.State != PropertyState.AnnotationSeen)
		{
			throw new ODataException(Strings.DuplicatePropertyNamesNotAllowed(propertyName));
		}
	}
}
