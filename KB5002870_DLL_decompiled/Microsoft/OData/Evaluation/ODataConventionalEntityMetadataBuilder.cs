using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData.Evaluation;

internal sealed class ODataConventionalEntityMetadataBuilder : ODataConventionalResourceMetadataBuilder
{
	private Uri computedEditLink;

	private Uri computedReadLink;

	private string computedETag;

	private bool etagComputed;

	private Uri computedId;

	private ODataStreamReferenceValue computedMediaResource;

	private List<ODataProperty> computedStreamProperties;

	private bool isResourceEnd;

	private IEnumerator<ODataJsonLightReaderNestedResourceInfo> unprocessedNestedResourceInfos;

	private ODataMissingOperationGenerator missingOperationGenerator;

	private ICollection<KeyValuePair<string, object>> computedKeyProperties;

	private Uri ComputedId
	{
		get
		{
			ComputeAndCacheId();
			return computedId;
		}
	}

	private ODataMissingOperationGenerator MissingOperationGenerator => missingOperationGenerator ?? (missingOperationGenerator = new ODataMissingOperationGenerator(ResourceMetadataContext, MetadataContext));

	private ICollection<KeyValuePair<string, object>> ComputedKeyProperties
	{
		get
		{
			if (computedKeyProperties == null)
			{
				computedKeyProperties = new List<KeyValuePair<string, object>>();
				foreach (KeyValuePair<string, object> keyProperty in ResourceMetadataContext.KeyProperties)
				{
					object value = MetadataContext.Model.ConvertToUnderlyingTypeIfUIntValue(keyProperty.Value);
					computedKeyProperties.Add(new KeyValuePair<string, object>(keyProperty.Key, value));
				}
			}
			return computedKeyProperties;
		}
	}

	internal ODataConventionalEntityMetadataBuilder(IODataResourceMetadataContext resourceMetadataContext, IODataMetadataContext metadataContext, ODataUriBuilder uriBuilder)
		: base(resourceMetadataContext, metadataContext, uriBuilder)
	{
		isResourceEnd = true;
	}

	public override Uri GetCanonicalUrl()
	{
		return GetId();
	}

	public override Uri GetEditUrl()
	{
		return GetEditLink();
	}

	public override Uri GetReadUrl()
	{
		return GetReadLink();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override Uri GetEditLink()
	{
		if (ResourceMetadataContext.Resource.HasNonComputedEditLink)
		{
			return ResourceMetadataContext.Resource.NonComputedEditLink;
		}
		if (ResourceMetadataContext.Resource.IsTransient || ResourceMetadataContext.Resource.HasNonComputedReadLink)
		{
			return null;
		}
		if (computedEditLink != null)
		{
			return computedEditLink;
		}
		return computedEditLink = ComputeEditLink();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override Uri GetReadLink()
	{
		if (ResourceMetadataContext.Resource.HasNonComputedReadLink)
		{
			return ResourceMetadataContext.Resource.NonComputedReadLink;
		}
		if (computedReadLink != null)
		{
			return computedReadLink;
		}
		return computedReadLink = GetEditLink();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override Uri GetId()
	{
		if (!ResourceMetadataContext.Resource.HasNonComputedId)
		{
			if (!ResourceMetadataContext.Resource.IsTransient)
			{
				return ComputedId;
			}
			return null;
		}
		return ResourceMetadataContext.Resource.NonComputedId;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override string GetETag()
	{
		if (ResourceMetadataContext.Resource.HasNonComputedETag)
		{
			return ResourceMetadataContext.Resource.NonComputedETag;
		}
		if (!etagComputed)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, object> eTagProperty in ResourceMetadataContext.ETagProperties)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				else
				{
					stringBuilder.Append("W/\"");
				}
				string value = ((eTagProperty.Value != null) ? LiteralFormatter.ForConstants.Format(eTagProperty.Value) : "null");
				stringBuilder.Append(value);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('"');
				computedETag = stringBuilder.ToString();
			}
			etagComputed = true;
		}
		return computedETag;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override ODataStreamReferenceValue GetMediaResource()
	{
		if (ResourceMetadataContext.Resource.NonComputedMediaResource != null)
		{
			return ResourceMetadataContext.Resource.NonComputedMediaResource;
		}
		if (computedMediaResource == null && ResourceMetadataContext.TypeContext.IsMediaLinkEntry)
		{
			computedMediaResource = new ODataStreamReferenceValue();
			computedMediaResource.SetMetadataBuilder(this, null);
		}
		return computedMediaResource;
	}

	internal override IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
	{
		if (!isResourceEnd)
		{
			return nonComputedProperties;
		}
		return ODataUtilsInternal.ConcatEnumerables(nonComputedProperties, GetComputedStreamProperties(nonComputedProperties));
	}

	internal override void StartResource()
	{
		isResourceEnd = false;
	}

	internal override void EndResource()
	{
		isResourceEnd = true;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override IEnumerable<ODataAction> GetActions()
	{
		return ODataUtilsInternal.ConcatEnumerables(ResourceMetadataContext.Resource.NonComputedActions, MissingOperationGenerator.GetComputedActions());
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override IEnumerable<ODataFunction> GetFunctions()
	{
		return ODataUtilsInternal.ConcatEnumerables(ResourceMetadataContext.Resource.NonComputedFunctions, MissingOperationGenerator.GetComputedFunctions());
	}

	internal override void MarkNestedResourceInfoProcessed(string navigationPropertyName)
	{
		ProcessedNestedResourceInfos.Add(navigationPropertyName);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override ODataJsonLightReaderNestedResourceInfo GetNextUnprocessedNavigationLink()
	{
		if (unprocessedNestedResourceInfos == null)
		{
			unprocessedNestedResourceInfos = ResourceMetadataContext.SelectedNavigationProperties.Where((IEdmNavigationProperty p) => !ProcessedNestedResourceInfos.Contains(((IEdmNamedElement)p).Name)).Select(ODataJsonLightReaderNestedResourceInfo.CreateProjectedNestedResourceInfo).GetEnumerator();
		}
		if (unprocessedNestedResourceInfos.MoveNext())
		{
			return unprocessedNestedResourceInfos.Current;
		}
		return null;
	}

	internal override Uri GetStreamEditLink(string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return UriBuilder.BuildStreamEditLinkUri(GetEditLink(), streamPropertyName);
	}

	internal override Uri GetStreamReadLink(string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return UriBuilder.BuildStreamReadLinkUri(GetReadLink(), streamPropertyName);
	}

	internal override Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNestedResourceInfoUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		if (!hasNestedResourceInfoUrl)
		{
			return UriBuilder.BuildNavigationLinkUri(GetReadLink(), navigationPropertyName);
		}
		return navigationLinkUrl;
	}

	internal override Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		if (!hasAssociationLinkUrl)
		{
			return UriBuilder.BuildAssociationLinkUri(GetReadLink(), navigationPropertyName);
		}
		return associationLinkUrl;
	}

	internal override Uri GetOperationTargetUri(string operationName, string bindingParameterTypeName, string parameterNames)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		Uri baseUri = ((!string.IsNullOrEmpty(bindingParameterTypeName) && !(ResourceMetadataContext.Resource.NonComputedEditLink != null)) ? GetId() : GetEditLink());
		return UriBuilder.BuildOperationTargetUri(baseUri, operationName, bindingParameterTypeName, parameterNames);
	}

	internal override string GetOperationTitle(string operationName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		return operationName;
	}

	internal override bool TryGetIdForSerialization(out Uri id)
	{
		id = (ResourceMetadataContext.Resource.IsTransient ? null : GetId());
		return true;
	}

	private Uri ComputeEditLink()
	{
		Uri uri = (ResourceMetadataContext.Resource.HasNonComputedId ? ResourceMetadataContext.Resource.NonComputedId : ComputedId);
		if (ResourceMetadataContext.ActualResourceTypeName != ResourceMetadataContext.TypeContext.NavigationSourceEntityTypeName)
		{
			uri = UriBuilder.AppendTypeSegment(uri, ResourceMetadataContext.ActualResourceTypeName);
		}
		return uri;
	}

	private void ComputeAndCacheId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		if (!(computedId != null))
		{
			EdmNavigationSourceKind navigationSourceKind = ResourceMetadataContext.TypeContext.NavigationSourceKind;
			computedId = (navigationSourceKind - 2) switch
			{
				0 => ComputeIdForSingleton(), 
				1 => ComputeIdForContainment(), 
				2 => throw new ODataException(Strings.ODataMetadataBuilder_UnknownEntitySet(ResourceMetadataContext.TypeContext.NavigationSourceName)), 
				_ => ComputeId(), 
			};
		}
	}

	private Uri ComputeId()
	{
		Uri baseUri = UriBuilder.BuildBaseUri();
		baseUri = UriBuilder.BuildEntitySetUri(baseUri, ResourceMetadataContext.TypeContext.NavigationSourceName);
		return UriBuilder.BuildEntityInstanceUri(baseUri, ComputedKeyProperties, ResourceMetadataContext.ActualResourceTypeName);
	}

	private Uri ComputeIdForContainment()
	{
		if (!TryComputeIdFromParent(out var uri))
		{
			uri = UriBuilder.BuildBaseUri();
			ODataUri oDataUri = base.ODataUri ?? MetadataContext.ODataUri;
			if (oDataUri == null || oDataUri.Path == null || oDataUri.Path.Count == 0)
			{
				throw new ODataException(Strings.ODataMetadataBuilder_MissingParentIdOrContextUrl);
			}
			uri = GetContainingEntitySetUri(uri, oDataUri);
		}
		uri = UriBuilder.BuildEntitySetUri(uri, ResourceMetadataContext.TypeContext.NavigationSourceName);
		if (ResourceMetadataContext.TypeContext.IsFromCollection)
		{
			uri = UriBuilder.BuildEntityInstanceUri(uri, ComputedKeyProperties, ResourceMetadataContext.ActualResourceTypeName);
		}
		return uri;
	}

	private bool TryComputeIdFromParent(out Uri uri)
	{
		try
		{
			if (base.ParentMetadataBuilder is ODataConventionalResourceMetadataBuilder oDataConventionalResourceMetadataBuilder && oDataConventionalResourceMetadataBuilder != this)
			{
				uri = oDataConventionalResourceMetadataBuilder.GetCanonicalUrl();
				if (uri != null)
				{
					IODataResourceTypeContext typeContext = oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.TypeContext;
					if (oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.ActualResourceTypeName != typeContext.ExpectedResourceTypeName && (!(typeContext is ODataResourceTypeContext.ODataResourceTypeContextWithModel oDataResourceTypeContextWithModel) || oDataResourceTypeContextWithModel.ExpectedResourceType.FindProperty(ResourceMetadataContext.TypeContext.NavigationSourceName) == null))
					{
						uri = new Uri(UriUtils.EnsureTaillingSlash(uri), oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.ActualResourceTypeName);
					}
					return true;
				}
			}
		}
		catch (ODataException)
		{
		}
		uri = null;
		return false;
	}

	private Uri ComputeIdForSingleton()
	{
		Uri baseUri = UriBuilder.BuildBaseUri();
		return UriBuilder.BuildEntitySetUri(baseUri, ResourceMetadataContext.TypeContext.NavigationSourceName);
	}

	private IEnumerable<ODataProperty> GetComputedStreamProperties(IEnumerable<ODataProperty> nonComputedProperties)
	{
		if (computedStreamProperties == null)
		{
			IDictionary<string, IEdmStructuralProperty> selectedStreamProperties = ResourceMetadataContext.SelectedStreamProperties;
			if (nonComputedProperties != null)
			{
				foreach (ODataProperty nonComputedProperty in nonComputedProperties)
				{
					selectedStreamProperties.Remove(nonComputedProperty.Name);
				}
			}
			computedStreamProperties = new List<ODataProperty>();
			if (selectedStreamProperties.Count > 0)
			{
				foreach (string key in selectedStreamProperties.Keys)
				{
					ODataStreamReferenceValue oDataStreamReferenceValue = new ODataStreamReferenceValue();
					oDataStreamReferenceValue.SetMetadataBuilder(this, key);
					computedStreamProperties.Add(new ODataProperty
					{
						Name = key,
						Value = oDataStreamReferenceValue
					});
				}
			}
		}
		return computedStreamProperties;
	}

	private Uri GetContainingEntitySetUri(Uri baseUri, ODataUri odataUri)
	{
		ODataPath path = odataUri.Path;
		List<ODataPathSegment> list = path.ToList();
		ODataPathSegment oDataPathSegment = list.Last();
		while (!(oDataPathSegment is NavigationPropertySegment))
		{
			list.Remove(oDataPathSegment);
			oDataPathSegment = list.Last();
		}
		list.Remove(oDataPathSegment);
		ODataPathSegment oDataPathSegment2 = list.Last();
		while (oDataPathSegment2 is TypeSegment)
		{
			ODataPathSegment oDataPathSegment3 = list[list.Count - 2];
			IEdmType targetEdmType = oDataPathSegment3.TargetEdmType;
			IEdmStructuredType val = (IEdmStructuredType)(object)((targetEdmType is IEdmStructuredType) ? targetEdmType : null);
			if (val == null || val.FindProperty(oDataPathSegment.Identifier) == null)
			{
				break;
			}
			list.Remove(oDataPathSegment2);
			oDataPathSegment2 = list.Last();
		}
		Uri uri = baseUri;
		foreach (ODataPathSegment item in list)
		{
			uri = ((item is KeySegment keySegment) ? UriBuilder.BuildEntityInstanceUri(uri, keySegment.Keys.ToList(), ExtensionMethods.FullTypeName(keySegment.EdmType)) : UriBuilder.BuildEntitySetUri(uri, item.Identifier));
		}
		return uri;
	}
}
