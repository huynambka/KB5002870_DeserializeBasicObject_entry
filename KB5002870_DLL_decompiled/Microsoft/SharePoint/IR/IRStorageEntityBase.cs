using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR;

internal class IRStorageEntityBase : IIRStorageEntity
{
	private static Dictionary<Type, PropertyInfo[]> dict = new Dictionary<Type, PropertyInfo[]>();

	private static BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

	private static object syncRoot = new object();

	protected HashSet<string> ChangedFields { get; set; }

	public IRStorageEntityBase()
	{
		ResetChangedFields();
	}

	public void ResetChangedFields()
	{
		ChangedFields = new HashSet<string>();
	}

	private PropertyInfo[] GetPropertyInfos()
	{
		Type type = GetType();
		if (!dict.ContainsKey(type))
		{
			lock (syncRoot)
			{
				if (!dict.ContainsKey(type))
				{
					dict.Add(type, (from prop in type.GetProperties(Flags)
						where Attribute.IsDefined(prop, typeof(DataMemberAttribute))
						select prop).ToArray());
				}
			}
		}
		return dict[type];
	}

	public IRStorageEntityBase InitFromDictionary(Dictionary<string, object> fieldValuesDict)
	{
		if (fieldValuesDict != null && fieldValuesDict.Count != 0)
		{
			PropertyInfo[] propertyInfos = GetPropertyInfos();
			foreach (PropertyInfo propertyInfo in propertyInfos)
			{
				string name = propertyInfo.Name;
				if (fieldValuesDict.ContainsKey(name))
				{
					object value = fieldValuesDict[name];
					GetType().GetProperty(name, Flags).SetValue(this, value, null);
				}
			}
		}
		return this;
	}

	public Dictionary<string, object> GetAsDictionary()
	{
		return GetAsDictionary(onlyChangedFields: true);
	}

	internal Dictionary<string, object> GetAsDictionary(bool onlyChangedFields)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		PropertyInfo[] propertyInfos = GetPropertyInfos();
		if (propertyInfos == null || propertyInfos.Length == 0)
		{
			return dictionary;
		}
		PropertyInfo[] array = propertyInfos;
		foreach (PropertyInfo propertyInfo in array)
		{
			string name = propertyInfo.Name;
			if (!onlyChangedFields || ChangedFields.Contains(name))
			{
				object value = GetType().GetProperty(name, Flags).GetValue(this, null);
				dictionary[name] = value;
			}
		}
		return dictionary;
	}

	public virtual Guid GetUinqueId()
	{
		return Guid.Empty;
	}
}
