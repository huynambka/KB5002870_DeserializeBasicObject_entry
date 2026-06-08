using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Evaluation;

internal abstract class ODataResourceMetadataContext : IODataResourceMetadataContext
{
	private sealed class ODataResourceMetadataContextWithoutModel : ODataResourceMetadataContext
	{
		private static readonly IEdmNavigationProperty[] EmptyNavigationProperties = (IEdmNavigationProperty[])(object)new IEdmNavigationProperty[0];

		private static readonly Dictionary<string, IEdmStructuralProperty> EmptyStreamProperties = new Dictionary<string, IEdmStructuralProperty>(StringComparer.Ordinal);

		private static readonly IEdmOperation[] EmptyOperations = (IEdmOperation[])(object)new IEdmOperation[0];

		private readonly ODataResourceSerializationInfo serializationInfo;

		public override ICollection<KeyValuePair<string, object>> KeyProperties
		{
			get
			{
				if (keyProperties == null)
				{
					keyProperties = GetPropertiesBySerializationInfoPropertyKind(resource, ODataPropertyKind.Key, ActualResourceTypeName);
					ValidateEntityTypeHasKeyProperties(keyProperties, ActualResourceTypeName);
				}
				return keyProperties;
			}
		}

		public override IEnumerable<KeyValuePair<string, object>> ETagProperties => etagProperties ?? (etagProperties = GetPropertiesBySerializationInfoPropertyKind(resource, ODataPropertyKind.ETag, ActualResourceTypeName));

		public override string ActualResourceTypeName
		{
			get
			{
				if (string.IsNullOrEmpty(base.Resource.TypeName))
				{
					throw new ODataException(Strings.ODataResourceTypeContext_ODataResourceTypeNameMissing);
				}
				return base.Resource.TypeName;
			}
		}

		public override IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties => EmptyNavigationProperties;

		public override IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties => EmptyStreamProperties;

		public override IEnumerable<IEdmOperation> SelectedBindableOperations => EmptyOperations;

		internal ODataResourceMetadataContextWithoutModel(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo)
			: base(resource, typeContext)
		{
			this.serializationInfo = serializationInfo;
		}
	}

	private sealed class ODataResourceMetadataContextWithModel : ODataResourceMetadataContext
	{
		private readonly IEdmStructuredType actualResourceType;

		private readonly IODataMetadataContext metadataContext;

		private readonly SelectedPropertiesNode selectedProperties;

		public override ICollection<KeyValuePair<string, object>> KeyProperties
		{
			get
			{
				if (keyProperties == null)
				{
					IEdmStructuredType obj = actualResourceType;
					IEdmEntityType val = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
					if (val != null)
					{
						IEnumerable<IEdmStructuralProperty> enumerable = ExtensionMethods.Key(val);
						if (enumerable != null)
						{
							keyProperties = enumerable.Select((IEdmStructuralProperty p) => new KeyValuePair<string, object>(((IEdmNamedElement)p).Name, GetPrimitiveOrEnumPropertyValue(resource, ((IEdmNamedElement)p).Name, ActualResourceTypeName, isKeyProperty: true))).ToArray();
						}
						ValidateEntityTypeHasKeyProperties(keyProperties, ActualResourceTypeName);
					}
					else
					{
						keyProperties = Enumerable.Empty<KeyValuePair<string, object>>().ToArray();
					}
				}
				return keyProperties;
			}
		}

		public override IEnumerable<KeyValuePair<string, object>> ETagProperties
		{
			get
			{
				if (etagProperties == null)
				{
					IEnumerable<IEdmStructuralProperty> source = ComputeETagPropertiesFromAnnotation();
					etagProperties = (source.Any() ? source.Select((IEdmStructuralProperty p) => new KeyValuePair<string, object>(((IEdmNamedElement)p).Name, GetPrimitiveOrEnumPropertyValue(resource, ((IEdmNamedElement)p).Name, ActualResourceTypeName, isKeyProperty: false))).ToArray() : EmptyProperties);
				}
				return etagProperties;
			}
		}

		public override string ActualResourceTypeName => ExtensionMethods.FullTypeName((IEdmType)(object)actualResourceType);

		public override IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties => selectedNavigationProperties ?? (selectedNavigationProperties = selectedProperties.GetSelectedNavigationProperties(actualResourceType));

		public override IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties => selectedStreamProperties ?? (selectedStreamProperties = selectedProperties.GetSelectedStreamProperties((IEdmEntityType)/*isinst with value type is only supported in some contexts*/));

		public override IEnumerable<IEdmOperation> SelectedBindableOperations
		{
			get
			{
				if (selectedBindableOperations == null)
				{
					bool mustBeContainerQualified = metadataContext.OperationsBoundToStructuredTypeMustBeContainerQualified(actualResourceType);
					selectedBindableOperations = (from operation in metadataContext.GetBindableOperationsForType((IEdmType)(object)actualResourceType)
						where selectedProperties.IsOperationSelected(actualResourceType, operation, mustBeContainerQualified)
						select operation).ToArray();
				}
				return selectedBindableOperations;
			}
		}

		internal ODataResourceMetadataContextWithModel(ODataResource resource, IODataResourceTypeContext typeContext, IEdmStructuredType actualResourceType, IODataMetadataContext metadataContext, SelectedPropertiesNode selectedProperties)
			: base(resource, typeContext)
		{
			this.actualResourceType = actualResourceType;
			this.metadataContext = metadataContext;
			this.selectedProperties = selectedProperties;
		}

		private IEnumerable<IEdmStructuralProperty> ComputeETagPropertiesFromAnnotation()
		{
			IEdmModel model = metadataContext.Model;
			IEdmEntitySet entitySet = ExtensionMethods.FindDeclaredEntitySet(model, typeContext.NavigationSourceName);
			if (entitySet == null)
			{
				yield break;
			}
			IEdmVocabularyAnnotation annotation = model.FindDeclaredVocabularyAnnotations((IEdmVocabularyAnnotatable)(object)entitySet).SingleOrDefault((IEdmVocabularyAnnotation t) => ExtensionMethods.FullName((IEdmSchemaElement)(object)t.Term).Equals("Org.OData.Core.V1.OptimisticConcurrency", StringComparison.Ordinal));
			if (annotation == null)
			{
				yield break;
			}
			IEdmExpression collectionExpression = annotation.Value;
			if (!(collectionExpression is IEdmCollectionExpression))
			{
				yield break;
			}
			IEnumerable<IEdmExpression> pathExpressions = ((IEdmCollectionExpression)((collectionExpression is IEdmCollectionExpression) ? collectionExpression : null)).Elements.Where((IEdmExpression p) => p is IEdmPathExpression);
			foreach (IEdmPathExpression item in pathExpressions)
			{
				IEdmPathExpression pathExpression = item;
				IEnumerable<IEdmStructuralProperty> source = ExtensionMethods.StructuralProperties(actualResourceType);
				Func<IEdmStructuralProperty, bool> predicate = (IEdmStructuralProperty p) => ((IEdmNamedElement)p).Name == pathExpression.PathSegments.LastOrDefault();
				IEdmStructuralProperty property = source.FirstOrDefault(predicate);
				if (property == null)
				{
					throw new ODataException(Strings.EdmValueUtils_PropertyDoesntExist(ActualResourceTypeName, pathExpression.PathSegments.LastOrDefault()));
				}
				yield return property;
			}
		}
	}

	private static readonly KeyValuePair<string, object>[] EmptyProperties = new KeyValuePair<string, object>[0];

	private readonly ODataResource resource;

	private readonly IODataResourceTypeContext typeContext;

	private KeyValuePair<string, object>[] keyProperties;

	private IEnumerable<KeyValuePair<string, object>> etagProperties;

	private IEnumerable<IEdmNavigationProperty> selectedNavigationProperties;

	private IDictionary<string, IEdmStructuralProperty> selectedStreamProperties;

	private IEnumerable<IEdmOperation> selectedBindableOperations;

	public ODataResource Resource => resource;

	public IODataResourceTypeContext TypeContext => typeContext;

	public abstract string ActualResourceTypeName { get; }

	public abstract ICollection<KeyValuePair<string, object>> KeyProperties { get; }

	public abstract IEnumerable<KeyValuePair<string, object>> ETagProperties { get; }

	public abstract IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties { get; }

	public abstract IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties { get; }

	public abstract IEnumerable<IEdmOperation> SelectedBindableOperations { get; }

	protected ODataResourceMetadataContext(ODataResource resource, IODataResourceTypeContext typeContext)
	{
		this.resource = resource;
		this.typeContext = typeContext;
	}

	internal static ODataResourceMetadataContext Create(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo, IEdmStructuredType actualResourceType, IODataMetadataContext metadataContext, SelectedPropertiesNode selectedProperties)
	{
		if (serializationInfo != null)
		{
			return new ODataResourceMetadataContextWithoutModel(resource, typeContext, serializationInfo);
		}
		return new ODataResourceMetadataContextWithModel(resource, typeContext, actualResourceType, metadataContext, selectedProperties);
	}

	internal static KeyValuePair<string, object>[] GetKeyProperties(ODataResource resource, ODataResourceSerializationInfo serializationInfo, IEdmEntityType actualEntityType)
	{
		KeyValuePair<string, object>[] result = null;
		string actualEntityTypeName = null;
		if (serializationInfo != null)
		{
			if (string.IsNullOrEmpty(resource.TypeName))
			{
				throw new ODataException(Strings.ODataResourceTypeContext_ODataResourceTypeNameMissing);
			}
			actualEntityTypeName = resource.TypeName;
			result = GetPropertiesBySerializationInfoPropertyKind(resource, ODataPropertyKind.Key, actualEntityTypeName);
		}
		else
		{
			actualEntityTypeName = ExtensionMethods.FullName((IEdmSchemaElement)(object)actualEntityType);
			IEnumerable<IEdmStructuralProperty> enumerable = ExtensionMethods.Key(actualEntityType);
			if (enumerable != null)
			{
				result = enumerable.Select((IEdmStructuralProperty p) => new KeyValuePair<string, object>(((IEdmNamedElement)p).Name, GetPrimitiveOrEnumPropertyValue(resource, ((IEdmNamedElement)p).Name, actualEntityTypeName, isKeyProperty: false))).ToArray();
			}
		}
		ValidateEntityTypeHasKeyProperties(result, actualEntityTypeName);
		return result;
	}

	private static object GetPrimitiveOrEnumPropertyValue(ODataResource resource, string propertyName, string entityTypeName, bool isKeyProperty)
	{
		ODataProperty oDataProperty = ((resource.NonComputedProperties == null) ? null : resource.NonComputedProperties.SingleOrDefault((ODataProperty p) => p.Name == propertyName));
		if (oDataProperty == null)
		{
			throw new ODataException(Strings.EdmValueUtils_PropertyDoesntExist(entityTypeName, propertyName));
		}
		return GetPrimitiveOrEnumPropertyValue(entityTypeName, oDataProperty, isKeyProperty);
	}

	private static object GetPrimitiveOrEnumPropertyValue(string entityTypeName, ODataProperty property, bool isKeyProperty)
	{
		object value = property.Value;
		if (value == null && isKeyProperty)
		{
			throw new ODataException(Strings.ODataResourceMetadataContext_NullKeyValue(property.Name, entityTypeName));
		}
		if (value is ODataValue && !(value is ODataEnumValue))
		{
			throw new ODataException(Strings.ODataResourceMetadataContext_KeyOrETagValuesMustBePrimitiveValues(property.Name, entityTypeName));
		}
		return value;
	}

	private static void ValidateEntityTypeHasKeyProperties(KeyValuePair<string, object>[] keyProperties, string actualEntityTypeName)
	{
		if (keyProperties == null || keyProperties.Length == 0)
		{
			throw new ODataException(Strings.ODataResourceMetadataContext_EntityTypeWithNoKeyProperties(actualEntityTypeName));
		}
	}

	private static KeyValuePair<string, object>[] GetPropertiesBySerializationInfoPropertyKind(ODataResource resource, ODataPropertyKind propertyKind, string actualEntityTypeName)
	{
		KeyValuePair<string, object>[] result = EmptyProperties;
		if (resource.NonComputedProperties != null)
		{
			result = (from p in resource.NonComputedProperties
				where p.SerializationInfo != null && p.SerializationInfo.PropertyKind == propertyKind
				select new KeyValuePair<string, object>(p.Name, GetPrimitiveOrEnumPropertyValue(actualEntityTypeName, p, propertyKind == ODataPropertyKind.Key))).ToArray();
		}
		return result;
	}
}
