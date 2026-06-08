using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmStructuredValue : EdmValue, IEdmStructuredValue, IEdmValue, IEdmElement
{
	private readonly IEnumerable<IEdmPropertyValue> propertyValues;

	private readonly Cache<EdmStructuredValue, Dictionary<string, IEdmPropertyValue>> propertiesDictionaryCache;

	private static readonly Func<EdmStructuredValue, Dictionary<string, IEdmPropertyValue>> ComputePropertiesDictionaryFunc = (EdmStructuredValue me) => me.ComputePropertiesDictionary();

	public IEnumerable<IEdmPropertyValue> PropertyValues => propertyValues;

	public override EdmValueKind ValueKind => EdmValueKind.Structured;

	private Dictionary<string, IEdmPropertyValue> PropertiesDictionary
	{
		get
		{
			if (propertiesDictionaryCache != null)
			{
				return propertiesDictionaryCache.GetValue(this, ComputePropertiesDictionaryFunc, null);
			}
			return null;
		}
	}

	public EdmStructuredValue(IEdmStructuredTypeReference type, IEnumerable<IEdmPropertyValue> propertyValues)
		: base(type)
	{
		EdmUtil.CheckArgumentNull(propertyValues, "propertyValues");
		this.propertyValues = propertyValues;
		if (propertyValues == null)
		{
			return;
		}
		int num = 0;
		foreach (IEdmPropertyValue propertyValue in propertyValues)
		{
			_ = propertyValue;
			num++;
			if (num > 5)
			{
				propertiesDictionaryCache = new Cache<EdmStructuredValue, Dictionary<string, IEdmPropertyValue>>();
				break;
			}
		}
	}

	public IEdmPropertyValue FindPropertyValue(string propertyName)
	{
		Dictionary<string, IEdmPropertyValue> propertiesDictionary = PropertiesDictionary;
		if (propertiesDictionary != null)
		{
			propertiesDictionary.TryGetValue(propertyName, out var value);
			return value;
		}
		foreach (IEdmPropertyValue propertyValue in propertyValues)
		{
			if (propertyValue.Name == propertyName)
			{
				return propertyValue;
			}
		}
		return null;
	}

	private Dictionary<string, IEdmPropertyValue> ComputePropertiesDictionary()
	{
		Dictionary<string, IEdmPropertyValue> dictionary = new Dictionary<string, IEdmPropertyValue>();
		foreach (IEdmPropertyValue propertyValue in propertyValues)
		{
			dictionary[propertyValue.Name] = propertyValue;
		}
		return dictionary;
	}
}
