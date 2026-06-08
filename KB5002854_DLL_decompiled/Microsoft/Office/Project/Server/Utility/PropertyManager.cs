using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.Utility;

internal class PropertyManager : IJsonSerializable
{
	private class PWAPropertyInfo : IJsonSerializable
	{
		public PropertyInfo Info { get; set; }

		public PersistenceType Type { get; set; }

		public object InitalValue { get; set; }

		public object CurrentValue { get; set; }

		public bool PersistedValuePresent { get; set; }

		public bool IsDirty => !ObjectsEqual(InitalValue, CurrentValue);

		private static bool ObjectsEqual(object o1, object o2)
		{
			if (o1 != null || o2 != null)
			{
				if (o1 != null && o2 != null)
				{
					return o1.Equals(o2);
				}
				return false;
			}
			return true;
		}

		public string ToJson(Serializer s)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["value"] = CurrentValue;
			if ((Type == PersistenceType.IfChanged && IsDirty) || (Type == PersistenceType.Always && !PersistedValuePresent))
			{
				dictionary["bDirty"] = true;
			}
			dictionary["persistenceType"] = (int)((Type == PersistenceType.Always) ? PersistenceType.IfChanged : Type);
			return s.SerializeToJson((object)dictionary);
		}
	}

	private IDictionary<string, PWAPropertyInfo> _properties;

	private IPropertyGroup _targetGroup;

	private string _persistenceKey;

	private static HashSet<string> s_ForceAssignPropertySet = new HashSet<string>(new string[3] { "GroupBy0", "GroupBy1", "GroupBy2" });

	public ShouldLoadPersistedValues CheckPersistedValuesCallback { get; set; }

	public void Init(object sourcePropertyCollection, IPropertyGroup targetGroup, Microsoft.Office.Project.Server.BusinessLayer.Admin admin, string persistenceKey)
	{
		Init(sourcePropertyCollection, targetGroup, admin.GetUserWebpartProperties(persistenceKey), persistenceKey, clearPersistedProperties: false);
	}

	public void Init(object sourcePropertyCollection, IPropertyGroup targetGroup, Microsoft.Office.Project.Server.BusinessLayer.Admin admin, string persistenceKey, bool clearPersistedProperties)
	{
		Init(sourcePropertyCollection, targetGroup, admin.GetUserWebpartProperties(persistenceKey), persistenceKey, clearPersistedProperties);
	}

	public void Init(object sourcePropertyCollection, IPropertyGroup targetGroup, DataSet persistedValues, string persistenceKey)
	{
		Init(sourcePropertyCollection, targetGroup, persistedValues, persistenceKey, clearPersistedProperties: false);
	}

	public void Init(object sourcePropertyCollection, IPropertyGroup targetGroup, DataSet persistedValues, string persistenceKey, bool clearPersistedProperties)
	{
		_targetGroup = targetGroup;
		_persistenceKey = persistenceKey;
		PopulateTargetGroup(sourcePropertyCollection, persistedValues, clearPersistedProperties);
	}

	private void PopulateTargetGroup(object sourcePropertyCollection, DataSet persistedValues, bool clearPersistedProperties)
	{
		_properties = new Dictionary<string, PWAPropertyInfo>();
		PropertyInfo[] properties = _targetGroup.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object[] customAttributes = propertyInfo.GetCustomAttributes(inherit: true);
			foreach (object obj in customAttributes)
			{
				if (obj is PWAPropertyAttribute pWAPropertyAttribute)
				{
					_properties[propertyInfo.Name] = new PWAPropertyInfo();
					_properties[propertyInfo.Name].Info = propertyInfo;
					_properties[propertyInfo.Name].Type = pWAPropertyAttribute.Type;
				}
			}
		}
		if (sourcePropertyCollection != null)
		{
			PropertyInfo[] properties2 = sourcePropertyCollection.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				PropertyInfo propertyInfo3 = (_properties.ContainsKey(propertyInfo2.Name) ? _properties[propertyInfo2.Name].Info : null);
				if (propertyInfo3 != null && propertyInfo2.CanRead && propertyInfo3.CanWrite && (propertyInfo3.PropertyType == propertyInfo2.PropertyType || propertyInfo3.PropertyType.IsAssignableFrom(propertyInfo2.PropertyType)))
				{
					propertyInfo3.SetValue(_targetGroup, propertyInfo2.GetValue(sourcePropertyCollection, null), null);
				}
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (persistedValues != null && ShouldLoadPersisted(persistedValues))
		{
			foreach (DataRow row in persistedValues.Tables[0].Rows)
			{
				string text = (string)row["NAME"];
				if (_properties.ContainsKey(text) && _properties[text].Type != PersistenceType.Never)
				{
					PropertyInfo info = _properties[text].Info;
					string text2 = ((!row.IsNull("STRING_VALUE")) ? ((string)row["STRING_VALUE"]) : string.Empty);
					if ((!string.IsNullOrEmpty(text2) || s_ForceAssignPropertySet.Contains(text)) && PSUtility.DeserializeObjectFromJson<object>(text2, null, out var createdObject, info.PropertyType))
					{
						dictionary.Add(text, _properties[text].Info.GetValue(_targetGroup, null));
						_properties[text].Info.SetValue(_targetGroup, createdObject, null);
						_properties[text].PersistedValuePresent = true;
					}
				}
			}
		}
		foreach (PWAPropertyInfo value in _properties.Values)
		{
			value.InitalValue = value.Info.GetValue(_targetGroup, null);
		}
		if (!clearPersistedProperties)
		{
			return;
		}
		foreach (string key in dictionary.Keys)
		{
			_properties[key].Info.SetValue(_targetGroup, dictionary[key], null);
		}
	}

	public IDictionary<string, string> GetPropertiesToPersist()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, PWAPropertyInfo> property in _properties)
		{
			string key = property.Key;
			PWAPropertyInfo value = property.Value;
			value.CurrentValue = value.Info.GetValue(_targetGroup, null);
			if ((value.Type == PersistenceType.IfChanged && value.IsDirty) || value.Type == PersistenceType.Always)
			{
				dictionary.Add(key, Serializer.Shared.SerializeToJson(value.CurrentValue));
			}
		}
		return dictionary;
	}

	private bool ShouldLoadPersisted(DataSet persistedValues)
	{
		if (_targetGroup is ViewPropertyGroup viewPropertyGroup)
		{
			foreach (DataRow row in persistedValues.Tables[0].Rows)
			{
				if ((string)row["NAME"] == "TimeStampUID" && PSUtility.DeserializeObjectFromJson<string>((string)row["STRING_VALUE"], null, out var createdObject))
				{
					return viewPropertyGroup.TimeStampUID.ToString(string.Empty, CultureInfo.InvariantCulture).Equals(createdObject, StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		if (CheckPersistedValuesCallback != null)
		{
			return CheckPersistedValuesCallback(_targetGroup, persistedValues);
		}
		return true;
	}

	public string ToJson(Serializer s)
	{
		foreach (PWAPropertyInfo value in _properties.Values)
		{
			value.CurrentValue = value.Info.GetValue(_targetGroup, null);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["persistenceKey"] = _persistenceKey;
		dictionary["properties"] = _properties;
		return s.SerializeToJson((object)dictionary);
	}
}
