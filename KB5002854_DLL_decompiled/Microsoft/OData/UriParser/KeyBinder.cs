using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class KeyBinder
{
	private readonly MetadataBinder.QueryTokenVisitor keyValueBindMethod;

	internal KeyBinder(MetadataBinder.QueryTokenVisitor keyValueBindMethod)
	{
		this.keyValueBindMethod = keyValueBindMethod;
	}

	internal QueryNode BindKeyValues(CollectionResourceNode collectionNode, IEnumerable<NamedValue> namedValues, IEdmModel model)
	{
		IEdmStructuredTypeReference itemStructuredType = collectionNode.ItemStructuredType;
		IEdmEntityTypeReference val = (IEdmEntityTypeReference)(object)((itemStructuredType is IEdmEntityTypeReference) ? itemStructuredType : null);
		IEdmEntityType collectionItemEntityType = ExtensionMethods.EntityDefinition(val);
		if (TryBindToDeclaredKey(collectionNode, namedValues, model, collectionItemEntityType, out var keyLookupNode))
		{
			return keyLookupNode;
		}
		if (TryBindToDeclaredAlternateKey(collectionNode, namedValues, model, collectionItemEntityType, out keyLookupNode))
		{
			return keyLookupNode;
		}
		throw new ODataException(Strings.MetadataBinder_NotAllKeyPropertiesSpecifiedInKeyValues(ExtensionMethods.FullName((IEdmTypeReference)(object)collectionNode.ItemStructuredType)));
	}

	private bool TryBindToDeclaredAlternateKey(CollectionResourceNode collectionNode, IEnumerable<NamedValue> namedValues, IEdmModel model, IEdmEntityType collectionItemEntityType, out QueryNode keyLookupNode)
	{
		IEnumerable<IDictionary<string, IEdmProperty>> alternateKeysAnnotation = ExtensionMethods.GetAlternateKeysAnnotation(model, collectionItemEntityType);
		foreach (IDictionary<string, IEdmProperty> item in alternateKeysAnnotation)
		{
			if (TryBindToKeys(collectionNode, namedValues, model, collectionItemEntityType, item, out keyLookupNode))
			{
				return true;
			}
		}
		keyLookupNode = null;
		return false;
	}

	private bool TryBindToDeclaredKey(CollectionResourceNode collectionNode, IEnumerable<NamedValue> namedValues, IEdmModel model, IEdmEntityType collectionItemEntityType, out QueryNode keyLookupNode)
	{
		Dictionary<string, IEdmProperty> dictionary = new Dictionary<string, IEdmProperty>(StringComparer.Ordinal);
		foreach (IEdmStructuralProperty item in ExtensionMethods.Key(collectionItemEntityType))
		{
			dictionary[((IEdmNamedElement)item).Name] = (IEdmProperty)(object)item;
		}
		return TryBindToKeys(collectionNode, namedValues, model, collectionItemEntityType, dictionary, out keyLookupNode);
	}

	private bool TryBindToKeys(CollectionResourceNode collectionNode, IEnumerable<NamedValue> namedValues, IEdmModel model, IEdmEntityType collectionItemEntityType, IDictionary<string, IEdmProperty> keys, out QueryNode keyLookupNode)
	{
		List<KeyPropertyValue> list = new List<KeyPropertyValue>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (NamedValue namedValue in namedValues)
		{
			if (!TryBindKeyPropertyValue(namedValue, collectionItemEntityType, keys, out var keyPropertyValue))
			{
				keyLookupNode = null;
				return false;
			}
			if (!hashSet.Add(((IEdmNamedElement)keyPropertyValue.KeyProperty).Name))
			{
				throw new ODataException(Strings.MetadataBinder_DuplicitKeyPropertyInKeyValues(((IEdmNamedElement)keyPropertyValue.KeyProperty).Name));
			}
			list.Add(keyPropertyValue);
		}
		if (list.Count == 0)
		{
			keyLookupNode = collectionNode;
			return true;
		}
		if (list.Count != ExtensionMethods.Key(collectionItemEntityType).Count())
		{
			keyLookupNode = null;
			return false;
		}
		keyLookupNode = new KeyLookupNode(collectionNode, new ReadOnlyCollection<KeyPropertyValue>(list));
		return true;
	}

	private bool TryBindKeyPropertyValue(NamedValue namedValue, IEdmEntityType collectionItemEntityType, IDictionary<string, IEdmProperty> keys, out KeyPropertyValue keyPropertyValue)
	{
		ExceptionUtils.CheckArgumentNotNull(namedValue, "namedValue");
		ExceptionUtils.CheckArgumentNotNull(namedValue.Value, "namedValue.Value");
		IEdmProperty val = null;
		if (namedValue.Name == null)
		{
			foreach (IEdmProperty value in keys.Values)
			{
				if (val == null)
				{
					val = value;
					continue;
				}
				throw new ODataException(Strings.MetadataBinder_UnnamedKeyValueOnTypeWithMultipleKeyProperties(ExtensionMethods.FullTypeName((IEdmType)(object)collectionItemEntityType)));
			}
		}
		else
		{
			val = keys.SingleOrDefault((KeyValuePair<string, IEdmProperty> k) => string.CompareOrdinal(k.Key, namedValue.Name) == 0).Value;
			if (val == null)
			{
				keyPropertyValue = null;
				return false;
			}
		}
		IEdmTypeReference type = val.Type;
		SingleValueNode source = (SingleValueNode)keyValueBindMethod(namedValue.Value);
		source = MetadataBindingUtils.ConvertToTypeIfNeeded(source, type);
		keyPropertyValue = new KeyPropertyValue
		{
			KeyProperty = val,
			KeyValue = source
		};
		return true;
	}
}
