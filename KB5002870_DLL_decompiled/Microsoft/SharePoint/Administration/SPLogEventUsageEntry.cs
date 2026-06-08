using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public sealed class SPLogEventUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private const string EmptyPropertyValue = "\t";

	private Dictionary<string, object> eventCustomProperties;

	public Dictionary<string, object> CustomProperties => eventCustomProperties;

	public override Type ParentType => typeof(SPSimpleUsageEventLog);

	public SPLogEventUsageEntry(string eventName)
	{
		Initialize(eventName, isServer: true);
	}

	public SPLogEventUsageEntry(string eventName, Dictionary<string, object> customProperties)
	{
		Initialize(eventName, isServer: true, customProperties);
	}

	public SPLogEventUsageEntry(string eventName, Dictionary<string, object> customProperties, Guid correlationId)
	{
		Initialize(eventName, isServer: false, customProperties);
		base.PersistEmptyCorrelationId = true;
		CorrelationId = correlationId;
	}

	public SPLogEventUsageEntry(object[] values)
		: base(values)
	{
	}

	public SPLogEventUsageEntry(string eventName, bool validateData, object[] values, IList<SPColumnDefinition> columns)
		: base(values)
	{
		Initialize(eventName, validateData, values, SPUsageEntry.CommonColumnCount, columns);
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		if (info == null)
		{
			string text = "GetObjectData has no info to serialize";
			ULS.SendTraceTag(3539545u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			throw new ArgumentException(text, "info");
		}
		if (CustomProperties == null)
		{
			return;
		}
		foreach (string key in CustomProperties.Keys)
		{
			info.AddValue(key, CustomProperties[key]);
		}
	}

	private void Initialize(string eventName, bool isServer, Dictionary<string, object> properties = null)
	{
		ParentInstanceName = eventName;
		base.PersistEmptyCorrelationId = false;
		string errorMessage = string.Empty;
		using (new SPMonitoredScope("SPSimpleUsageEventLog.Initialize"))
		{
			if (!ValidateAndUpdateCustomProperties(eventName, properties, isServer, out errorMessage))
			{
				ULS.SendTraceTag(3539546u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, errorMessage);
			}
		}
	}

	private bool ValidateAndUpdateCustomProperties(string eventName, Dictionary<string, object> properties, bool isServer, out string errorMessage)
	{
		object obj = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		errorMessage = string.Empty;
		if (!SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition.ContainsKey(eventName))
		{
			errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Event Name: {0}", new object[1] { eventName });
			return false;
		}
		if (properties != null)
		{
			Dictionary<string, SPPersistedColumnDefinition> dictionary2 = SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition[eventName];
			foreach (string key in dictionary2.Keys)
			{
				if (isServer)
				{
					if (!properties.ContainsKey(key))
					{
						errorMessage = string.Format(CultureInfo.InvariantCulture, "Not all event properties are defined. Missing property name: {0}", new object[1] { key });
						return false;
					}
					obj = properties[key];
					if (obj == null || string.IsNullOrEmpty(obj.ToString()))
					{
						dictionary.Add(key, "\t");
						continue;
					}
					if (!IsValidPropertyTypeServerValidation(obj, key, dictionary2, out errorMessage))
					{
						return false;
					}
				}
				else
				{
					if (!properties.ContainsKey(key))
					{
						continue;
					}
					obj = properties[key];
					if (!IsValidPropertyTypeClientValidation(ref obj, key, dictionary2, out errorMessage))
					{
						return false;
					}
				}
				dictionary.Add(key, obj);
			}
			eventCustomProperties = dictionary;
		}
		return true;
	}

	private bool IsValidPropertyTypeClientValidation(ref object propertyValue, string property, Dictionary<string, SPPersistedColumnDefinition> eventSchema, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (propertyValue != null)
		{
			try
			{
				if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(double) && propertyValue.GetType().Equals(typeof(decimal)))
				{
					propertyValue = (double)(decimal)propertyValue;
				}
				else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(long) && propertyValue.GetType().Equals(typeof(int)))
				{
					propertyValue = (long)(int)propertyValue;
				}
				else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(DateTime) && propertyValue.GetType().Equals(typeof(long)))
				{
					DateTime dateTime = new DateTime(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks + (long)propertyValue * 10000, DateTimeKind.Utc);
					propertyValue = dateTime;
				}
				else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(Guid) && propertyValue.GetType().Equals(typeof(string)))
				{
					propertyValue = new Guid((string)propertyValue);
				}
				else if (!IsValidPropertyTypeServerValidation(propertyValue, property, eventSchema, out errorMessage))
				{
					return false;
				}
			}
			catch (Exception)
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Data Type for property {0}", new object[1] { property });
				return false;
			}
		}
		return true;
	}

	private bool IsValidPropertyTypeServerValidation(object propertyValue, string property, Dictionary<string, SPPersistedColumnDefinition> eventSchema, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (propertyValue.GetType() != SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type))
		{
			errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Data Type for property {0}", new object[1] { property });
			return false;
		}
		if (eventSchema[property].MaxValue > -1)
		{
			if (propertyValue.GetType() != typeof(int))
			{
				errorMessage = "Enum property type should be integer";
				return false;
			}
			if ((int)propertyValue < 0 || (int)propertyValue > eventSchema[property].MaxValue)
			{
				errorMessage = "Property value is either less than zero or more than maxrange for the enum";
				return false;
			}
		}
		return true;
	}

	private void Initialize(string eventName, bool validateData, object[] values, int offset, IList<SPColumnDefinition> columns)
	{
		eventCustomProperties = ParseCustomProperties(values, offset, columns);
		if (validateData)
		{
			Initialize(eventName, isServer: true, eventCustomProperties);
		}
	}

	private static Dictionary<string, object> ParseCustomProperties(object[] values, int startIndex, IList<SPColumnDefinition> columns)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			for (int i = 0; i < columns.Count; i++)
			{
				dictionary.Add(columns[i].Name, values[startIndex + i]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7659848u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPLogEventUsageEntry : Failed to extract columns : {0}", ex.ToString());
		}
		return dictionary;
	}
}
