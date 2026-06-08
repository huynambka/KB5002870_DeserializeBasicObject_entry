using System;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class CommandParameters
{
	private SerializableDictionary<string, object> parameterList;

	public CommandParameters()
	{
		parameterList = new SerializableDictionary<string, object>(StringComparer.OrdinalIgnoreCase);
	}

	public string AddParameter(object value)
	{
		foreach (string key in parameterList.Keys)
		{
			if (object.Equals(parameterList[key], value))
			{
				return key;
			}
		}
		string text = GenerateParameterName();
		parameterList.Add(text, value);
		return text;
	}

	public void AddRange(CommandParameters parameters)
	{
		if (parameters == null)
		{
			return;
		}
		foreach (string key in parameters.parameterList.Keys)
		{
			parameterList.Add(key, parameters.parameterList[key]);
		}
	}

	public void SetCommandParameters(AdomdCommand command)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		foreach (string key in parameterList.Keys)
		{
			command.Parameters.Add(key, parameterList[key]);
		}
	}

	public bool IsCompatibleWithDataType(OleDbType type)
	{
		if (parameterList.Count != 0)
		{
			return parameterList.Values.All((object value) => IsValueCompatibleWithDataType(value, type));
		}
		return true;
	}

	internal static bool IsValueCompatibleWithDataType(object value, OleDbType type)
	{
		BasicDataType basicDataType = DataModelingColumn.OleDbTypeToBasicDataType(type);
		if (value == null)
		{
			return true;
		}
		TypeCode typeCode = Type.GetTypeCode(value.GetType());
		switch (basicDataType)
		{
		case BasicDataType.NumberDecimal:
		case BasicDataType.NumberNatural:
		case BasicDataType.Currency:
			return IsNumericTypeCode(typeCode);
		case BasicDataType.Boolean:
			return typeCode == TypeCode.Boolean;
		case BasicDataType.DateTime:
			return typeCode == TypeCode.DateTime;
		case BasicDataType.Text:
			return typeCode == TypeCode.String;
		default:
			return false;
		}
	}

	private static bool IsNumericTypeCode(TypeCode typeCode)
	{
		if (typeCode != TypeCode.Single && typeCode != TypeCode.Double && typeCode != TypeCode.Decimal && typeCode != TypeCode.SByte && typeCode != TypeCode.Byte && typeCode != TypeCode.Int16 && typeCode != TypeCode.UInt16 && typeCode != TypeCode.Int32 && typeCode != TypeCode.UInt32 && typeCode != TypeCode.Int64)
		{
			return typeCode == TypeCode.UInt64;
		}
		return true;
	}

	private string GenerateParameterName()
	{
		string text = Guid.NewGuid().ToString();
		return string.Format(CultureInfo.InvariantCulture, "P{0}", text.Replace("-", string.Empty));
	}
}
