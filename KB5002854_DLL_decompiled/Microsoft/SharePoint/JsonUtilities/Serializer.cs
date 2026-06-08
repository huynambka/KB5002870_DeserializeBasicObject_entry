using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JsonUtilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Serializer
{
	private IDictionary<Type, JsonEncoder> _encoders;

	private Serializer _baseSerializer;

	private static Serializer _shared;

	public Serializer BaseSerializer
	{
		get
		{
			return _baseSerializer;
		}
		set
		{
			_baseSerializer = value;
		}
	}

	public static Serializer Shared
	{
		get
		{
			if (_shared == null)
			{
				_shared = new Serializer();
			}
			return _shared;
		}
	}

	public Serializer()
	{
		_encoders = new Dictionary<Type, JsonEncoder>(0);
	}

	public Serializer(IDictionary<Type, JsonEncoder> encoders)
	{
		_encoders = encoders;
	}

	public Serializer(IDictionary<Type, JsonEncoder> encoders, Serializer baseSerializer)
		: this(encoders)
	{
		_baseSerializer = baseSerializer;
	}

	public JsonEncoder GetEncoderForType(Type t)
	{
		JsonEncoder jsonEncoder = null;
		if (_encoders.ContainsKey(t))
		{
			jsonEncoder = _encoders[t];
		}
		if (jsonEncoder == null)
		{
			if (BaseSerializer == null)
			{
				return null;
			}
			return BaseSerializer.GetEncoderForType(t);
		}
		return jsonEncoder;
	}

	private string WriteKeyValuePair<T, U>(T key, U value)
	{
		string text = SerializeToJson(value);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return SerializeToJson(key, isKey: true) + ":" + text;
	}

	private string SerializeToJson(IEnumerable enmbl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (enmbl != null)
		{
			stringBuilder.Append("[");
			bool flag = false;
			foreach (object item in enmbl)
			{
				if (flag)
				{
					stringBuilder.Append(",");
				}
				string value = SerializeToJson(item);
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.Append(value);
				}
				flag = true;
			}
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	private string SerializeToJson(IDictionary dict)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (dict != null)
		{
			stringBuilder.Append("{");
			bool flag = false;
			foreach (DictionaryEntry item in dict)
			{
				if (item.Key == null || item.Value == null)
				{
					continue;
				}
				string value = WriteKeyValuePair(item.Key, item.Value);
				if (!string.IsNullOrEmpty(value))
				{
					if (flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(value);
					flag = true;
				}
			}
			stringBuilder.Append("}");
		}
		return stringBuilder.ToString();
	}

	private string SerializeToJson(DataSet ds)
	{
		if (ds != null && ds.Tables != null)
		{
			Dictionary<string, DataTable> dictionary = new Dictionary<string, DataTable>();
			foreach (DataTable table in ds.Tables)
			{
				dictionary[table.TableName] = table;
			}
			return SerializeToJson(dictionary);
		}
		return null;
	}

	private string SerializeToJson(DataTable dt)
	{
		return SerializeToJson(dt.Rows);
	}

	private string SerializeToJson(DataRow dr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (dr != null && dr.Table != null && dr.Table.Columns != null)
		{
			stringBuilder.Append("{");
			bool flag = false;
			foreach (DataColumn column in dr.Table.Columns)
			{
				string value = WriteKeyValuePair(column.ColumnName, dr[column]);
				if (!string.IsNullOrEmpty(value))
				{
					if (flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(value);
					flag = true;
				}
			}
			stringBuilder.Append("}");
		}
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string SerializeToJson(object o)
	{
		return SerializeToJson(o, isKey: false);
	}

	internal string SerializeToJson(object o, bool isKey)
	{
		if (o == null || o == DBNull.Value)
		{
			return null;
		}
		JsonEncoder encoderForType = GetEncoderForType(o.GetType());
		if (encoderForType != null)
		{
			return encoderForType(this, o);
		}
		if (o is JsonGenerator jsonGenerator)
		{
			string text = jsonGenerator(this);
			if (!isKey)
			{
				return text;
			}
			return JsonUtility.QuoteAndJsonEncode(text);
		}
		if (o is IJsonSerializable jsonSerializable)
		{
			string text2 = jsonSerializable.ToJson(this);
			if (!isKey)
			{
				return text2;
			}
			return JsonUtility.QuoteAndJsonEncode(text2);
		}
		bool? flag = o as bool?;
		if (flag.HasValue)
		{
			string text3 = flag.Value.ToString(CultureInfo.InvariantCulture).ToLowerInvariant();
			if (!isKey)
			{
				return text3;
			}
			return JsonUtility.QuoteAndJsonEncode(text3);
		}
		decimal? num = o as decimal?;
		if (num.HasValue)
		{
			string text4 = num.Value.ToString(CultureInfo.InvariantCulture);
			if (!isKey)
			{
				return text4;
			}
			return JsonUtility.QuoteAndJsonEncode(text4);
		}
		DateTime? dateTime = o as DateTime?;
		if (dateTime.HasValue)
		{
			string text5 = JsonUtility.SerializeDateTime(dateTime.Value);
			if (!isKey)
			{
				return text5;
			}
			return JsonUtility.QuoteAndJsonEncode(text5);
		}
		if (o is float || o is double)
		{
			string text6 = ((double)o).ToString(CultureInfo.InvariantCulture);
			if (!isKey)
			{
				return text6;
			}
			return JsonUtility.QuoteAndJsonEncode(text6);
		}
		if (o is char || o is string || o is Guid)
		{
			return JsonUtility.QuoteAndJsonEncode(o.ToString());
		}
		if (o is Enum || o is sbyte || o is short || o is int || o is long)
		{
			string text7 = ((long)Convert.ChangeType(o, typeof(long), CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
			if (!isKey)
			{
				return text7;
			}
			return JsonUtility.QuoteAndJsonEncode(text7.ToString());
		}
		if (o is byte || o is ushort || o is uint || o is ulong)
		{
			string text8 = ((ulong)Convert.ChangeType(o, typeof(ulong), CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
			if (!isKey)
			{
				return text8;
			}
			return JsonUtility.QuoteAndJsonEncode(text8.ToString());
		}
		if (o is DataSet ds)
		{
			return SerializeToJson(ds);
		}
		if (o is DataTable dt)
		{
			return SerializeToJson(dt);
		}
		if (o is DataRow dr)
		{
			return SerializeToJson(dr);
		}
		if (o is IDictionary dict)
		{
			return SerializeToJson(dict);
		}
		if (o is IEnumerable enmbl)
		{
			return SerializeToJson(enmbl);
		}
		return JsonUtility.SerializeToJsonFromProperties(this, o);
	}
}
