using System;
using System.Collections.Generic;

namespace Microsoft.OData.Evaluation;

internal abstract class ODataUriBuilder
{
	internal virtual Uri BuildBaseUri()
	{
		return null;
	}

	internal virtual Uri BuildEntitySetUri(Uri baseUri, string entitySetName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
		return null;
	}

	internal virtual Uri BuildEntityInstanceUri(Uri baseUri, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
	{
		ExceptionUtils.CheckArgumentNotNull(keyProperties, "keyProperties");
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entityTypeName, "entityTypeName");
		return null;
	}

	internal virtual Uri BuildStreamEditLinkUri(Uri baseUri, string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return null;
	}

	internal virtual Uri BuildStreamReadLinkUri(Uri baseUri, string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		return null;
	}

	internal virtual Uri BuildNavigationLinkUri(Uri baseUri, string navigationPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		return null;
	}

	internal virtual Uri BuildAssociationLinkUri(Uri baseUri, string navigationPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		return null;
	}

	internal virtual Uri BuildOperationTargetUri(Uri baseUri, string operationName, string bindingParameterTypeName, string parameterNames)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		return null;
	}

	internal virtual Uri AppendTypeSegment(Uri baseUri, string typeName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(typeName, "typeName");
		return null;
	}
}
