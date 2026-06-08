using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData.Evaluation;

internal class ODataConventionalResourceMetadataBuilder : ODataResourceMetadataBuilder
{
	public readonly IODataResourceMetadataContext ResourceMetadataContext;

	protected readonly ODataUriBuilder UriBuilder;

	protected readonly IODataMetadataContext MetadataContext;

	protected readonly HashSet<string> ProcessedNestedResourceInfos;

	private IEnumerator<ODataJsonLightReaderNestedResourceInfo> unprocessedNavigationLinks;

	private Uri readUrl;

	private Uri editUrl;

	private Uri canonicalUrl;

	private ODataResource resource;

	internal ODataUri ODataUri { get; set; }

	internal ODataConventionalResourceMetadataBuilder(IODataResourceMetadataContext resourceMetadataContext, IODataMetadataContext metadataContext, ODataUriBuilder uriBuilder)
	{
		ResourceMetadataContext = resourceMetadataContext;
		UriBuilder = uriBuilder;
		MetadataContext = metadataContext;
		ProcessedNestedResourceInfos = new HashSet<string>(StringComparer.Ordinal);
		resource = resourceMetadataContext.Resource;
	}

	public virtual Uri GetEditUrl()
	{
		if (editUrl != null)
		{
			return editUrl;
		}
		if (resource.HasNonComputedEditLink)
		{
			return editUrl = resource.NonComputedEditLink;
		}
		Uri uri = GetCanonicalUrl();
		if (uri != null)
		{
			editUrl = uri;
		}
		else
		{
			ODataConventionalResourceMetadataBuilder oDataConventionalResourceMetadataBuilder = base.ParentMetadataBuilder as ODataConventionalResourceMetadataBuilder;
			if (base.NameAsProperty != null && oDataConventionalResourceMetadataBuilder != null && oDataConventionalResourceMetadataBuilder.GetEditUrl() != null)
			{
				if (oDataConventionalResourceMetadataBuilder.IsFromCollection && !(oDataConventionalResourceMetadataBuilder is ODataConventionalEntityMetadataBuilder))
				{
					return editUrl = null;
				}
				editUrl = new Uri(string.Concat(oDataConventionalResourceMetadataBuilder.GetEditUrl(), "/", base.NameAsProperty), UriKind.RelativeOrAbsolute);
			}
		}
		if (editUrl != null && ResourceMetadataContext.ActualResourceTypeName != ResourceMetadataContext.TypeContext.ExpectedResourceTypeName)
		{
			editUrl = UriBuilder.AppendTypeSegment(editUrl, ResourceMetadataContext.ActualResourceTypeName);
		}
		return editUrl;
	}

	public virtual Uri GetReadUrl()
	{
		if (readUrl != null)
		{
			return readUrl;
		}
		if (resource.HasNonComputedReadLink)
		{
			return readUrl = resource.NonComputedReadLink;
		}
		Uri uri = GetEditUrl();
		if (uri != null)
		{
			return readUrl = uri;
		}
		ODataConventionalResourceMetadataBuilder oDataConventionalResourceMetadataBuilder = base.ParentMetadataBuilder as ODataConventionalResourceMetadataBuilder;
		if (base.NameAsProperty != null && oDataConventionalResourceMetadataBuilder != null && oDataConventionalResourceMetadataBuilder.GetReadUrl() != null)
		{
			if (oDataConventionalResourceMetadataBuilder.IsFromCollection && !(oDataConventionalResourceMetadataBuilder is ODataConventionalEntityMetadataBuilder))
			{
				return readUrl = null;
			}
			readUrl = new Uri(string.Concat(oDataConventionalResourceMetadataBuilder.GetReadUrl(), "/", base.NameAsProperty), UriKind.RelativeOrAbsolute);
			if (ResourceMetadataContext.ActualResourceTypeName != ResourceMetadataContext.TypeContext.ExpectedResourceTypeName)
			{
				readUrl = UriBuilder.AppendTypeSegment(readUrl, ResourceMetadataContext.ActualResourceTypeName);
			}
		}
		return readUrl;
	}

	public virtual Uri GetCanonicalUrl()
	{
		if (canonicalUrl != null)
		{
			return canonicalUrl;
		}
		if (resource.HasNonComputedId)
		{
			return canonicalUrl = resource.NonComputedId;
		}
		ODataConventionalResourceMetadataBuilder oDataConventionalResourceMetadataBuilder = base.ParentMetadataBuilder as ODataConventionalResourceMetadataBuilder;
		if (base.NameAsProperty != null && oDataConventionalResourceMetadataBuilder != null && oDataConventionalResourceMetadataBuilder.GetCanonicalUrl() != null)
		{
			if (oDataConventionalResourceMetadataBuilder.IsFromCollection && !(oDataConventionalResourceMetadataBuilder is ODataConventionalEntityMetadataBuilder))
			{
				return canonicalUrl = null;
			}
			canonicalUrl = oDataConventionalResourceMetadataBuilder.GetCanonicalUrl();
			IODataResourceTypeContext typeContext = oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.TypeContext;
			if (oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.ActualResourceTypeName != typeContext.ExpectedResourceTypeName && (!(typeContext is ODataResourceTypeContext.ODataResourceTypeContextWithModel oDataResourceTypeContextWithModel) || oDataResourceTypeContextWithModel.ExpectedResourceType.FindProperty(base.NameAsProperty) == null))
			{
				canonicalUrl = UriBuilder.AppendTypeSegment(canonicalUrl, oDataConventionalResourceMetadataBuilder.ResourceMetadataContext.ActualResourceTypeName);
			}
			canonicalUrl = new Uri(string.Concat(canonicalUrl, "/", base.NameAsProperty), UriKind.RelativeOrAbsolute);
		}
		else if (ODataUri != null && ODataUri.Path.Count != 0)
		{
			canonicalUrl = ODataUri.BuildUri(ODataUrlKeyDelimiter.Parentheses);
		}
		return canonicalUrl;
	}

	internal virtual void StartResource()
	{
	}

	internal virtual void EndResource()
	{
	}

	internal override Uri GetEditLink()
	{
		return resource.NonComputedEditLink;
	}

	internal override Uri GetReadLink()
	{
		return resource.NonComputedReadLink;
	}

	internal override Uri GetId()
	{
		if (!resource.IsTransient)
		{
			return resource.NonComputedId;
		}
		return null;
	}

	internal override bool TryGetIdForSerialization(out Uri id)
	{
		if (resource.IsTransient)
		{
			id = null;
			return true;
		}
		id = GetId();
		return id != null;
	}

	internal override string GetETag()
	{
		return resource.NonComputedETag;
	}

	internal override IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
	{
		return nonComputedProperties;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override IEnumerable<ODataAction> GetActions()
	{
		return resource.NonComputedActions;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override IEnumerable<ODataFunction> GetFunctions()
	{
		return resource.NonComputedFunctions;
	}

	internal override void MarkNestedResourceInfoProcessed(string navigationPropertyName)
	{
		ProcessedNestedResourceInfos.Add(navigationPropertyName);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal override ODataJsonLightReaderNestedResourceInfo GetNextUnprocessedNavigationLink()
	{
		if (unprocessedNavigationLinks == null)
		{
			unprocessedNavigationLinks = ResourceMetadataContext.SelectedNavigationProperties.Where((IEdmNavigationProperty p) => !ProcessedNestedResourceInfos.Contains(((IEdmNamedElement)p).Name)).Select(ODataJsonLightReaderNestedResourceInfo.CreateProjectedNestedResourceInfo).GetEnumerator();
		}
		if (unprocessedNavigationLinks.MoveNext())
		{
			return unprocessedNavigationLinks.Current;
		}
		return null;
	}

	internal override Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNestedResourceInfoUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		Uri uri = GetReadUrl();
		if (uri == null || base.IsFromCollection)
		{
			return null;
		}
		if (!hasNestedResourceInfoUrl)
		{
			return UriBuilder.BuildNavigationLinkUri(uri, navigationPropertyName);
		}
		return navigationLinkUrl;
	}

	internal override Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		Uri uri = GetReadUrl();
		if (uri == null || base.IsFromCollection)
		{
			return null;
		}
		if (!hasAssociationLinkUrl)
		{
			return UriBuilder.BuildAssociationLinkUri(uri, navigationPropertyName);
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
}
