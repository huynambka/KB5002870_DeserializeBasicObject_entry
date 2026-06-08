using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class PropertyBag : ICloneable, IDiffable
{
	private List<string> keys = new List<string>();

	private List<object> values = new List<object>();

	private Dictionary<string, object> dictionary;

	[XmlArray]
	public List<string> Keys => keys;

	[XmlArrayItem(typeof(DateTime))]
	[XmlArrayItem(typeof(Guid))]
	[XmlArrayItem(typeof(List<MemberTransform>))]
	[XmlArrayItem(typeof(List<string>))]
	[XmlArrayItem(typeof(MemberCollection))]
	[XmlArrayItem(typeof(char))]
	[XmlArrayItem(typeof(decimal))]
	[XmlArrayItem(typeof(double))]
	[XmlArrayItem(typeof(int))]
	[XmlArrayItem(typeof(string))]
	[XmlArray]
	public List<object> Values => values;

	[XmlIgnore]
	private Dictionary<string, object> Dictionary
	{
		get
		{
			if (this.dictionary == null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				for (int i = 0; i < keys.Count; i++)
				{
					dictionary[keys[i]] = values[i];
				}
				this.dictionary = dictionary;
				return dictionary;
			}
			return this.dictionary;
		}
	}

	[XmlIgnore]
	public object this[string key]
	{
		get
		{
			return Dictionary[key];
		}
		set
		{
			if (value is string || value is int || value is double || value is decimal || value is DateTime || value is Guid || value is char || value is MemberCollection || value is List<MemberTransform> || value is List<string>)
			{
				Dictionary[key] = value;
				int num = keys.IndexOf(key);
				if (num >= 0)
				{
					values[num] = value;
					return;
				}
				keys.Add(key);
				values.Add(value);
				return;
			}
			throw new ArgumentException(ClientResources.GetString("PropertyBagNotSupportedType"));
		}
	}

	public PropertyBag()
	{
	}

	public PropertyBag(PropertyBag template)
	{
		keys = new List<string>(template.keys);
		CollectionUtils.DeepCopyList(template.values, values);
	}

	public bool TryGetValue(string key, out object value)
	{
		return Dictionary.TryGetValue(key, out value);
	}

	public object Clone()
	{
		return new PropertyBag(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is PropertyBag propertyBag))
		{
			throw new ArgumentException("Expecting object of type PropertyBag", "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		foreach (string key in Dictionary.Keys)
		{
			object obj = Dictionary[key];
			if (!Dictionary.TryGetValue(key, out var value))
			{
				value = null;
			}
			if (value == null)
			{
				diffCollection.Add(new Diff(key, ClientResources.GetString("OldValueMissing"), (obj == null) ? "" : obj.ToString()));
			}
			else if (obj != value)
			{
				diffCollection.Add(new Diff(key, (value == null) ? "" : value.ToString(), (obj == null) ? "" : obj.ToString()));
			}
		}
		foreach (string key2 in propertyBag.Dictionary.Keys)
		{
			if (!Dictionary.ContainsKey(key2))
			{
				object obj2 = propertyBag.Dictionary[key2];
				diffCollection.Add(new Diff(key2, (obj2 == null) ? "" : obj2.ToString(), ClientResources.GetString("NewValueMissing")));
			}
		}
		return diffCollection;
	}
}
