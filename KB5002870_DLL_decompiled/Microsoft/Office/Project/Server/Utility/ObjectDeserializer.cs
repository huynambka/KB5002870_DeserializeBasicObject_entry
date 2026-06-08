using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.Utility;

internal static class ObjectDeserializer
{
	private delegate bool Deserializer(string serializedValue, out object createdObject);

	private static readonly IDictionary<ConversionType, Deserializer> _deserializers;

	static ObjectDeserializer()
	{
		_deserializers = new Dictionary<ConversionType, Deserializer>();
		Dictionary<Type, Deserializer> dictionary = new Dictionary<Type, Deserializer>
		{
			{
				typeof(DateTime),
				DeserializeDate
			},
			{
				typeof(int),
				DeserializeInt32
			},
			{
				typeof(short),
				DeserializeInt16
			},
			{
				typeof(TimeSpan),
				DeserializeInt32
			},
			{
				typeof(decimal),
				DeserializeDecimal
			},
			{
				typeof(double),
				DeserializeDouble
			},
			{
				typeof(Guid),
				DeserializeGuid
			},
			{
				typeof(string),
				DeserializeString
			},
			{
				typeof(bool),
				DeserializeBoolean
			},
			{
				typeof(ITaskLink),
				DeserializeLink
			}
		};
		foreach (ConversionType value in Enum.GetValues(typeof(ConversionType)))
		{
			Type systemType = TextConverter.GetSystemType(value);
			if (systemType != null)
			{
				_deserializers[value] = dictionary[systemType];
			}
		}
	}

	public static bool Deserialize(ConversionType convType, string serializedValue, out object createdObject)
	{
		return _deserializers[convType](serializedValue, out createdObject);
	}

	private static bool DeserializeDate(string serializedValue, out object createdObject)
	{
		DateTime? dateTime = JsonUtility.DeserializeDateTime(serializedValue);
		if (dateTime.HasValue)
		{
			createdObject = dateTime.Value;
			return true;
		}
		createdObject = null;
		return false;
	}

	private static bool DeserializeInt16(string serializedValue, out object createdObject)
	{
		short result2;
		bool result = short.TryParse(serializedValue, out result2);
		createdObject = result2;
		return result;
	}

	private static bool DeserializeInt32(string serializedValue, out object createdObject)
	{
		int result2;
		bool result = int.TryParse(serializedValue, out result2);
		createdObject = result2;
		return result;
	}

	private static bool DeserializeDecimal(string serializedValue, out object createdObject)
	{
		decimal result2;
		bool result = decimal.TryParse(serializedValue, out result2);
		createdObject = result2;
		return result;
	}

	private static bool DeserializeDouble(string serializedValue, out object createdObject)
	{
		double result2;
		bool result = double.TryParse(serializedValue, out result2);
		createdObject = result2;
		return result;
	}

	private static bool DeserializeGuid(string serializedValue, out object createdObject)
	{
		if (PSUtility.TryParseGuid(serializedValue, out var guid))
		{
			createdObject = guid;
			return true;
		}
		createdObject = Guid.Empty;
		return false;
	}

	private static bool DeserializeString(string serializedValue, out object createdObject)
	{
		createdObject = (string.IsNullOrEmpty(serializedValue) ? null : serializedValue.Trim('"'));
		return true;
	}

	private static bool DeserializeBoolean(string serializedValue, out object createdObject)
	{
		if (bool.TryParse(serializedValue, out var result))
		{
			createdObject = result;
			return true;
		}
		if (int.TryParse(serializedValue, out var result2) && (result2 == 0 || result2 == 1))
		{
			createdObject = result2 == 1;
			return true;
		}
		createdObject = false;
		return false;
	}

	private static bool DeserializeLink(string serializedValue, out object createdObject)
	{
		createdObject = null;
		TaskLink createdObject3;
		if (!string.IsNullOrEmpty(serializedValue) && serializedValue.StartsWith("[", StringComparison.Ordinal))
		{
			if (PSUtility.DeserializeObjectFromJson<List<TaskLink>>(serializedValue, new Type[2]
			{
				typeof(TaskLink),
				typeof(GridDuration)
			}, out var createdObject2))
			{
				createdObject = createdObject2.OfType<ITaskLink>().ToArray();
				return true;
			}
		}
		else if (PSUtility.DeserializeObjectFromJson<TaskLink>(serializedValue, new Type[2]
		{
			typeof(TaskLink),
			typeof(GridDuration)
		}, out createdObject3))
		{
			createdObject = createdObject3;
			return true;
		}
		return false;
	}
}
