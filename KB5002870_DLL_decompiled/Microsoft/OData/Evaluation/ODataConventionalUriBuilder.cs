using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace Microsoft.OData.Evaluation;

internal sealed class ODataConventionalUriBuilder : ODataUriBuilder
{
	private readonly Uri serviceBaseUri;

	private readonly KeySerializer keySerializer;

	internal ODataConventionalUriBuilder(Uri serviceBaseUri, ODataUrlKeyDelimiter urlKeyDelimiter)
	{
		this.serviceBaseUri = serviceBaseUri;
		keySerializer = KeySerializer.Create(urlKeyDelimiter.EnableKeyAsSegment);
	}

	internal override Uri BuildBaseUri()
	{
		return serviceBaseUri;
	}

	internal override Uri BuildEntitySetUri(Uri baseUri, string entitySetName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
		return AppendSegment(baseUri, entitySetName, escapeSegment: true);
	}

	internal override Uri BuildEntityInstanceUri(Uri baseUri, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
	{
		StringBuilder stringBuilder = new StringBuilder(UriUtils.UriToString(baseUri));
		AppendKeyExpression(stringBuilder, keyProperties, entityTypeName);
		return new Uri(stringBuilder.ToString(), UriKind.Absolute);
	}

	internal override Uri BuildStreamEditLinkUri(Uri baseUri, string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		if (streamPropertyName == null)
		{
			return AppendSegment(baseUri, "$value", escapeSegment: false);
		}
		return AppendSegment(baseUri, streamPropertyName, escapeSegment: true);
	}

	internal override Uri BuildStreamReadLinkUri(Uri baseUri, string streamPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
		if (streamPropertyName == null)
		{
			return AppendSegment(baseUri, "$value", escapeSegment: false);
		}
		return AppendSegment(baseUri, streamPropertyName, escapeSegment: true);
	}

	internal override Uri BuildNavigationLinkUri(Uri baseUri, string navigationPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		return AppendSegment(baseUri, navigationPropertyName, escapeSegment: true);
	}

	internal override Uri BuildAssociationLinkUri(Uri baseUri, string navigationPropertyName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
		Uri baseUri2 = AppendSegment(baseUri, navigationPropertyName, escapeSegment: true);
		return AppendSegment(baseUri2, "$ref", escapeSegment: false);
	}

	internal override Uri BuildOperationTargetUri(Uri baseUri, string operationName, string bindingParameterTypeName, string parameterNames)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
		Uri baseUri2 = baseUri;
		if (!string.IsNullOrEmpty(bindingParameterTypeName))
		{
			baseUri2 = AppendSegment(baseUri, bindingParameterTypeName, escapeSegment: true);
		}
		if (!string.IsNullOrEmpty(parameterNames))
		{
			operationName += '(';
			operationName += string.Join(",", (from p in parameterNames.Split(',')
				select p + "=@" + p).ToArray());
			operationName += ')';
		}
		return AppendSegment(baseUri2, operationName, escapeSegment: false);
	}

	internal override Uri AppendTypeSegment(Uri baseUri, string typeName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(typeName, "typeName");
		return AppendSegment(baseUri, typeName, escapeSegment: true);
	}

	[Conditional("DEBUG")]
	private static void ValidateBaseUri(Uri baseUri)
	{
	}

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values passed to this method are model elements like property names or keywords.")]
	private static Uri AppendSegment(Uri baseUri, string segment, bool escapeSegment)
	{
		string text = UriUtils.UriToString(baseUri);
		if (escapeSegment)
		{
			segment = Uri.EscapeDataString(segment);
		}
		if (text[text.Length - 1] != '/')
		{
			return new Uri(text + "/" + segment, UriKind.RelativeOrAbsolute);
		}
		return new Uri(baseUri, segment);
	}

	private static object ValidateKeyValue(string keyPropertyName, object keyPropertyValue, string entityTypeName)
	{
		if (keyPropertyValue == null)
		{
			throw new ODataException(Strings.ODataConventionalUriBuilder_NullKeyValue(keyPropertyName, entityTypeName));
		}
		return keyPropertyValue;
	}

	private void AppendKeyExpression(StringBuilder builder, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
	{
		if (!keyProperties.Any())
		{
			throw new ODataException(Strings.ODataConventionalUriBuilder_EntityTypeWithNoKeyProperties(entityTypeName));
		}
		keySerializer.AppendKeyExpression(builder, keyProperties, (KeyValuePair<string, object> p) => p.Key, (KeyValuePair<string, object> p) => ValidateKeyValue(p.Key, p.Value, entityTypeName));
	}
}
