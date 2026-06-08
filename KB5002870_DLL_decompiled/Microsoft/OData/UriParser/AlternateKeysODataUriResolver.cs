using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class AlternateKeysODataUriResolver : ODataUriResolver
{
	private readonly IEdmModel model;

	public AlternateKeysODataUriResolver(IEdmModel model)
	{
		this.model = model;
	}

	public override IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IDictionary<string, string> namedValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		IEnumerable<KeyValuePair<string, object>> convertedPairs;
		try
		{
			convertedPairs = base.ResolveKeys(type, namedValues, convertFunc);
			return convertedPairs;
		}
		catch (ODataException)
		{
			if (!TryResolveAlternateKeys(type, namedValues, convertFunc, out convertedPairs))
			{
				throw;
			}
		}
		return convertedPairs;
	}

	private bool TryResolveAlternateKeys(IEdmEntityType type, IDictionary<string, string> namedValues, Func<IEdmTypeReference, string, object> convertFunc, out IEnumerable<KeyValuePair<string, object>> convertedPairs)
	{
		IEnumerable<IDictionary<string, IEdmProperty>> alternateKeysAnnotation = ExtensionMethods.GetAlternateKeysAnnotation(model, type);
		foreach (IDictionary<string, IEdmProperty> item in alternateKeysAnnotation)
		{
			if (TryResolveKeys(type, namedValues, item, convertFunc, out convertedPairs))
			{
				return true;
			}
		}
		convertedPairs = null;
		return false;
	}

	private bool TryResolveKeys(IEdmEntityType type, IDictionary<string, string> namedValues, IDictionary<string, IEdmProperty> keyProperties, Func<IEdmTypeReference, string, object> convertFunc, out IEnumerable<KeyValuePair<string, object>> convertedPairs)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, IEdmProperty> kvp in keyProperties)
		{
			string value;
			if (EnableCaseInsensitive)
			{
				List<string> list = namedValues.Keys.Where(delegate(string key)
				{
					KeyValuePair<string, IEdmProperty> keyValuePair5 = kvp;
					return string.Equals(keyValuePair5.Key, key, StringComparison.OrdinalIgnoreCase);
				}).ToList();
				if (list.Count > 1)
				{
					KeyValuePair<string, IEdmProperty> keyValuePair = kvp;
					throw new ODataException(Strings.UriParserMetadata_MultipleMatchingKeysFound(keyValuePair.Key));
				}
				if (list.Count == 0)
				{
					convertedPairs = null;
					return false;
				}
				value = namedValues[list.Single()];
			}
			else
			{
				KeyValuePair<string, IEdmProperty> keyValuePair2 = kvp;
				if (!namedValues.TryGetValue(keyValuePair2.Key, out value))
				{
					convertedPairs = null;
					return false;
				}
			}
			KeyValuePair<string, IEdmProperty> keyValuePair3 = kvp;
			object obj = convertFunc(keyValuePair3.Value.Type, value);
			if (obj == null)
			{
				convertedPairs = null;
				return false;
			}
			KeyValuePair<string, IEdmProperty> keyValuePair4 = kvp;
			dictionary[keyValuePair4.Key] = obj;
		}
		convertedPairs = dictionary;
		return true;
	}
}
