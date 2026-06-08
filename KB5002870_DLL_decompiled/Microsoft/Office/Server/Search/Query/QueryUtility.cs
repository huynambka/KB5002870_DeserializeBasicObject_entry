using System;

namespace Microsoft.Office.Server.Search.Query;

public static class QueryUtility
{
	private static readonly Type[] acceptedQueryPropertyValueTypes = new Type[5]
	{
		null,
		typeof(string),
		typeof(int),
		typeof(bool),
		typeof(string[])
	};

	public static QueryPropertyValue Create(string name, object val)
	{
		if (!string.IsNullOrEmpty(name))
		{
			QueryPropertyValue queryPropertyValue = new QueryPropertyValue();
			if (val != null)
			{
				Type type = val.GetType();
				switch ((QueryPropertyValueType)Array.IndexOf(acceptedQueryPropertyValueTypes, type))
				{
				case QueryPropertyValueType.StringType:
					queryPropertyValue.StrVal = (string)val;
					queryPropertyValue.QueryPropertyValueTypeIndex = 1;
					break;
				case QueryPropertyValueType.Int32TYpe:
					queryPropertyValue.IntVal = (int)val;
					queryPropertyValue.QueryPropertyValueTypeIndex = 2;
					break;
				case QueryPropertyValueType.BooleanType:
					queryPropertyValue.BoolVal = (bool)val;
					queryPropertyValue.QueryPropertyValueTypeIndex = 3;
					break;
				case QueryPropertyValueType.StringArrayType:
					queryPropertyValue.StrArray = (string[])val;
					queryPropertyValue.QueryPropertyValueTypeIndex = 4;
					break;
				default:
					throw new ArgumentException("Type {0} is not valid. Only String, Int32, Boolean and String[] are supported.", type.ToString());
				}
			}
			return queryPropertyValue;
		}
		throw new ArgumentNullException("name");
	}

	public static object QueryPropertyValueToObject(QueryPropertyValue val)
	{
		if (val != null && val.QueryPropertyValueTypeIndex != 0)
		{
			return (QueryPropertyValueType)val.QueryPropertyValueTypeIndex switch
			{
				QueryPropertyValueType.StringType => val.StrVal, 
				QueryPropertyValueType.Int32TYpe => val.IntVal, 
				QueryPropertyValueType.BooleanType => val.BoolVal, 
				QueryPropertyValueType.StringArrayType => val.StrArray, 
				_ => throw new ArgumentException("The Payload type is not valid. Only String, Int32, Boolean and String[] are supported."), 
			};
		}
		return null;
	}

	public static QueryPropertyValueType GetQueryPropertyValueType(QueryPropertyValue val)
	{
		return (QueryPropertyValueType)(val?.QueryPropertyValueTypeIndex ?? 0);
	}
}
