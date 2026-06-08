using System;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Column
{
	private string name;

	private string displayName;

	private VisioDataType type;

	private bool isPrimaryKey;

	private ColumnState state;

	internal string Name => name;

	internal string DisplayName => displayName;

	internal VisioDataType Type => type;

	internal bool IsPrimaryKey => isPrimaryKey;

	internal ColumnState State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	internal Column(string name, string displayName, VisioDataType type, bool isPrimaryKey)
	{
		this.name = name;
		this.displayName = displayName;
		this.type = type;
		this.isPrimaryKey = isPrimaryKey;
		state = ColumnState.NotChanged;
	}

	internal static bool TryConvert(Type type, out VisioDataType visioDataType)
	{
		bool result = true;
		if (typeof(bool) == type)
		{
			visioDataType = VisioDataType.Boolean;
		}
		else if (typeof(byte) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(char) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(DateTime) == type)
		{
			visioDataType = VisioDataType.Date;
		}
		else if (typeof(decimal) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(double) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(short) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(int) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(long) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(sbyte) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(float) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(string) == type)
		{
			visioDataType = VisioDataType.String;
		}
		else if (typeof(TimeSpan) == type)
		{
			visioDataType = VisioDataType.Duration;
		}
		else if (typeof(ushort) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(uint) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(ulong) == type)
		{
			visioDataType = VisioDataType.Number;
		}
		else if (typeof(Guid) == type)
		{
			visioDataType = VisioDataType.String;
		}
		else
		{
			visioDataType = VisioDataType.VariableList;
			result = false;
		}
		return result;
	}

	internal static bool TryConvert(AdoDataType adoDataType, out VisioDataType visioDataType)
	{
		bool result = true;
		switch (adoDataType)
		{
		case AdoDataType.adCurrency:
			visioDataType = VisioDataType.Currency;
			break;
		case AdoDataType.adBoolean:
			visioDataType = VisioDataType.Boolean;
			break;
		case AdoDataType.adDate:
		case AdoDataType.adDBTime:
		case AdoDataType.adDBTimeStamp:
			visioDataType = VisioDataType.Date;
			break;
		case AdoDataType.adSmallInt:
		case AdoDataType.adInteger:
		case AdoDataType.adSingle:
		case AdoDataType.adDouble:
		case AdoDataType.adError:
		case AdoDataType.adDecimal:
		case AdoDataType.adTinyInt:
		case AdoDataType.adUnsignedTinyInt:
		case AdoDataType.adUnsignedSmallInt:
		case AdoDataType.adUnsignedInt:
		case AdoDataType.adBigInt:
		case AdoDataType.adUnsignedBigInt:
		case AdoDataType.adNumeric:
		case AdoDataType.adVarNumeric:
			visioDataType = VisioDataType.Number;
			break;
		case AdoDataType.adBSTR:
		case AdoDataType.adVariant:
		case AdoDataType.adFileTime:
		case AdoDataType.adGUID:
		case AdoDataType.adChar:
		case AdoDataType.adWChar:
		case AdoDataType.adUserDefined:
		case AdoDataType.adDBDate:
		case AdoDataType.adPropVariant:
		case AdoDataType.adVarChar:
		case AdoDataType.adLongVarChar:
		case AdoDataType.adVarWChar:
		case AdoDataType.adLongVarWChar:
		case AdoDataType.adArray:
			visioDataType = VisioDataType.String;
			break;
		default:
			visioDataType = VisioDataType.VariableList;
			result = false;
			break;
		}
		return result;
	}

	internal bool IsCompatible(Type dataType)
	{
		if (TryConvert(dataType, out var visioDataType))
		{
			if (type != visioDataType && type != VisioDataType.String)
			{
				switch (visioDataType)
				{
				case VisioDataType.String:
					break;
				case VisioDataType.Number:
					if (type != VisioDataType.Currency && type != VisioDataType.Date && type != VisioDataType.Boolean)
					{
						return type == VisioDataType.Duration;
					}
					return true;
				case VisioDataType.Currency:
					if (type != VisioDataType.Boolean)
					{
						return type == VisioDataType.Number;
					}
					return true;
				case VisioDataType.Date:
					if (type != VisioDataType.Boolean && type != VisioDataType.Duration)
					{
						return type == VisioDataType.Number;
					}
					return true;
				case VisioDataType.Boolean:
					return type == VisioDataType.Number;
				default:
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
