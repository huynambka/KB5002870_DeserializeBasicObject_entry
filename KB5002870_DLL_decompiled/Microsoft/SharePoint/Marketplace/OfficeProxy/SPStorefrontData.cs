using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class SPStorefrontData : IJsonSerializable
{
	private Dictionary<string, object> propertyDictionary;

	protected Dictionary<string, object> properties
	{
		get
		{
			if (propertyDictionary == null)
			{
				propertyDictionary = new Dictionary<string, object>();
			}
			return propertyDictionary;
		}
		set
		{
			propertyDictionary = value;
		}
	}

	public SPStorefrontData(Dictionary<string, object> elementProperties)
	{
		properties = elementProperties;
	}

	public SPStorefrontData()
	{
	}

	public Dictionary<string, object> GetPropertyDictionary()
	{
		return properties;
	}

	public bool HasData()
	{
		if (properties != null)
		{
			return properties.Count > 0;
		}
		return false;
	}

	public static int ToIntIfNotNull(object numObject)
	{
		return ToIntIfNotNullWithDefault(numObject, 0);
	}

	public static int ToIntIfNotNullWithDefault(object numObject, int defaultValue)
	{
		if (numObject != null && numObject is int)
		{
			return (int)numObject;
		}
		return defaultValue;
	}

	public static string ToStringIfNotNull(object strObject)
	{
		if (strObject == null)
		{
			return string.Empty;
		}
		return strObject.ToString();
	}

	public static bool ToBool(object strObject)
	{
		return ToBoolWithDefault(strObject, defaultValue: false);
	}

	public static bool ToBoolWithDefault(object strObject, bool defaultValue)
	{
		bool result = defaultValue;
		string value = ToStringIfNotNull(strObject);
		return bool.TryParse(value, out result) ? result : defaultValue;
	}

	public static TEnum ToEnum<TEnum>(object strObject) where TEnum : struct
	{
		string value = ToStringIfNotNull(strObject);
		TEnum result;
		return Enum.TryParse<TEnum>(value, ignoreCase: true, out result) ? result : default(TEnum);
	}

	public static int ToInt(object strObject)
	{
		string text = ToStringIfNotNull(strObject);
		int result = 0;
		if (!string.IsNullOrEmpty(text))
		{
			result = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0);
		}
		return result;
	}

	public static Guid ToGuid(object strObject)
	{
		Guid result = Guid.Empty;
		string input = ToStringIfNotNull(strObject);
		return Guid.TryParse(input, out result) ? result : Guid.Empty;
	}

	public static TSDATA ToSPStorefrontData<TSDATA>(object dataObject) where TSDATA : SPStorefrontData, new()
	{
		return dataObject as TSDATA;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string ToJson(Serializer serializer)
	{
		if (serializer != null)
		{
			return serializer.SerializeToJson(properties);
		}
		return Serializer.Shared.SerializeToJson(properties);
	}

	public static bool ObjectIsNull(object obj)
	{
		return null == obj;
	}

	protected object GetPropertyValue(string name)
	{
		object value = null;
		properties.TryGetValue(name, out value);
		return value;
	}

	protected void SetBoolPropertyValue(string name, bool value)
	{
		SetPropertyValue(name, value.ToString(CultureInfo.InvariantCulture));
	}

	protected void SetGuidPropertyValue(string name, Guid value)
	{
		SetPropertyValue(name, value.ToString("B", CultureInfo.InvariantCulture));
	}

	protected void SetPropertyValue(string name, object value)
	{
		if (!properties.ContainsKey(name))
		{
			properties.Add(name, value);
		}
		else
		{
			properties[name] = value;
		}
	}
}
