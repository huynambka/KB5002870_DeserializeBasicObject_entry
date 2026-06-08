using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal class ActivityDataPointSerialization
{
	private readonly IDictionary<string, string> _fields = new Dictionary<string, string>();

	private readonly int _defaultMaxStringLength;

	private const string SystemHealthTypeVersionKey = "SHTV";

	private ActivityDataPointSerialization(int systemHealthTypeCurrentVersion, int defaultMaxStringLength)
	{
		_defaultMaxStringLength = defaultMaxStringLength;
		_fields["SHTV"] = systemHealthTypeCurrentVersion.ToString(CultureInfo.InvariantCulture);
	}

	private ActivityDataPointSerialization(IDictionary<string, string> serializedDataPoint, int oldestSupportedDeserializableVersion)
	{
		if (!serializedDataPoint.TryGetValue("SHTV", out var value))
		{
			throw new KeyNotFoundException("The given serialized data is missing version information");
		}
		if (!int.TryParse(value, out var result))
		{
			throw new SerializationException("The given serialized data has invalid version information");
		}
		if (result < oldestSupportedDeserializableVersion)
		{
			throw new SerializationException("The serialized data's version is incompatible with the current runtime ActivityDataPoint");
		}
		_fields = new Dictionary<string, string>(serializedDataPoint);
	}

	internal static ActivityDataPointSerialization CreateForSerializing(int systemHealthTypeCurrentVersion, int defaultMaxStringLength)
	{
		return new ActivityDataPointSerialization(systemHealthTypeCurrentVersion, defaultMaxStringLength);
	}

	internal static ActivityDataPointSerialization CreateForDeserializing(IDictionary<string, string> serializedDataPoint, int oldestSupportedDeserializableVersion)
	{
		return new ActivityDataPointSerialization(serializedDataPoint, oldestSupportedDeserializableVersion);
	}

	public Dictionary<string, string> ExportData()
	{
		return new Dictionary<string, string>(_fields);
	}

	internal void SetField(string key, DateTime value)
	{
		SetField(key, value.ToString("o", CultureInfo.InvariantCulture));
	}

	internal DateTime ReadField(string key, DateTime defaultValue)
	{
		if (_fields.TryGetValue(key, out var value) && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, Guid value)
	{
		SetField(key, value.ToString());
	}

	internal Guid ReadField(string key, Guid defaultValue)
	{
		if (_fields.TryGetValue(key, out var value) && Guid.TryParse(value, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, bool value)
	{
		SetField(key, value.ToString());
	}

	internal bool ReadField(string key, bool defaultValue)
	{
		if (_fields.TryGetValue(key, out var value) && bool.TryParse(value, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, int? value)
	{
		if (value.HasValue)
		{
			SetField(key, value.ToString());
		}
	}

	internal int? ReadField(string key, int? defaultValue)
	{
		if (_fields.TryGetValue(key, out var value) && int.TryParse(value, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, Enum value)
	{
		if (value != null)
		{
			SetField(key, value.ToString());
		}
	}

	internal T ReadEnumField<T>(string key, T defaultValue) where T : struct
	{
		if (_fields.TryGetValue(key, out var value) && Enum.TryParse<T>(value, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, TimeSpan value)
	{
		SetField(key, value.ToString("c", CultureInfo.InvariantCulture));
	}

	internal TimeSpan ReadField(string key, TimeSpan defaultValue)
	{
		if (_fields.TryGetValue(key, out var value) && TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	internal void SetField(string key, string value, int? maxFieldLength = null)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (!maxFieldLength.HasValue || maxFieldLength <= 0)
			{
				maxFieldLength = _defaultMaxStringLength;
			}
			if (value.Length > maxFieldLength)
			{
				value = string.Format(CultureInfo.InvariantCulture, "{0}...[{1}]", new object[2]
				{
					value.Substring(0, maxFieldLength.Value),
					value.Length
				});
				Log.TraceTag(6039361u, (LogCategory)392, Log.Level.Warning, "System health field {0} truncated from {1} to {2} chars.", key, value.Length, maxFieldLength);
			}
			_fields[key] = value;
		}
	}

	internal string ReadField(string key, string defaultValue)
	{
		if (_fields.TryGetValue(key, out var value))
		{
			return value;
		}
		return defaultValue;
	}
}
