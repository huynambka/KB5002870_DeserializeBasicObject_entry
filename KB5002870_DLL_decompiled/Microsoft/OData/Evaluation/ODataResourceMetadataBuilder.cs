using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData.Evaluation;

internal abstract class ODataResourceMetadataBuilder
{
	private sealed class NullResourceMetadataBuilder : ODataResourceMetadataBuilder
	{
		internal static readonly NullResourceMetadataBuilder Instance = new NullResourceMetadataBuilder();

		private NullResourceMetadataBuilder()
		{
		}

		internal override Uri GetEditLink()
		{
			return null;
		}

		internal override Uri GetReadLink()
		{
			return null;
		}

		internal override Uri GetId()
		{
			return null;
		}

		internal override string GetETag()
		{
			return null;
		}

		internal override bool TryGetIdForSerialization(out Uri id)
		{
			id = null;
			return false;
		}
	}

	internal static ODataResourceMetadataBuilder Null => NullResourceMetadataBuilder.Instance;

	internal ODataResourceMetadataBuilder ParentMetadataBuilder { get; set; }

	internal bool IsFromCollection { get; set; }

	internal string NameAsProperty { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal abstract Uri GetEditLink();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal abstract Uri GetReadLink();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal abstract Uri GetId();

	internal abstract bool TryGetIdForSerialization(out Uri id);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal abstract string GetETag();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal virtual ODataStreamReferenceValue GetMediaResource()
	{
		return null;
	}

	internal virtual IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
	{
		return nonComputedProperties?.Where((ODataProperty p) => !(p.ODataValue is ODataStreamReferenceValue));
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal virtual IEnumerable<ODataAction> GetActions()
	{
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal virtual IEnumerable<ODataFunction> GetFunctions()
	{
		return null;
	}

	internal virtual void MarkNestedResourceInfoProcessed(string navigationPropertyName)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "A method for consistency with the rest of the API.")]
	internal virtual ODataJsonLightReaderNestedResourceInfo GetNextUnprocessedNavigationLink()
	{
		return null;
	}

	internal virtual Uri GetStreamEditLink(string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return null;
	}

	internal virtual Uri GetStreamReadLink(string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return null;
	}

	internal virtual Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNestedResourceInfoUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		return null;
	}

	internal virtual Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		return null;
	}

	internal virtual Uri GetOperationTargetUri(string operationName, string bindingParameterTypeName, string parameterNames)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		return null;
	}

	internal virtual string GetOperationTitle(string operationName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		return null;
	}
}
