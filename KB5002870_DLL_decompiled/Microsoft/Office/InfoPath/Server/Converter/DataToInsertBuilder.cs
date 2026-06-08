using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class DataToInsertBuilder
{
	private const string DataToInsertVarDeclarationFormat = "var {0}_dataToInsert = ";

	private StringBuilder _stringBuilder;

	private uint _depth;

	private bool _newContext;

	private bool _complete;

	internal DataToInsertBuilder(string name)
	{
		_newContext = true;
		string value = string.Format(CultureInfo.InvariantCulture, "var {0}_dataToInsert = ", new object[1] { name });
		_stringBuilder = new StringBuilder(value);
	}

	internal static string GenerateEmptyDataToInsert(string xmlToEditName)
	{
		return string.Format(CultureInfo.InvariantCulture, "var {0}_dataToInsert = ", new object[1] { xmlToEditName }) + "[[]];";
	}

	internal void StartDataList()
	{
		if (!_complete)
		{
			if (!_newContext)
			{
				_stringBuilder.Append(",");
			}
			_stringBuilder.Append("[");
			_depth++;
			_newContext = true;
		}
	}

	internal void EndDataList()
	{
		if (_depth != 0)
		{
			_stringBuilder.Append("]");
			_depth--;
			_newContext = false;
			if (_depth == 0)
			{
				_complete = true;
				_stringBuilder.Append(";");
			}
		}
	}

	internal void AddData(string data)
	{
		if (_depth != 0)
		{
			if (!_newContext)
			{
				_stringBuilder.Append(",");
			}
			_stringBuilder.Append("[\"");
			if (data != null && data.Length > 0)
			{
				string value = SPHttpUtility.EcmaScriptStringLiteralEncode(data);
				_stringBuilder.Append(value);
			}
			_stringBuilder.Append("\"]");
			_newContext = false;
		}
	}

	public override string ToString()
	{
		return _stringBuilder.ToString();
	}
}
