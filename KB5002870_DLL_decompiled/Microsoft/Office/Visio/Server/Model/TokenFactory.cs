using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class TokenFactory
{
	public static ILValueToken CreateDefaultToken(MetaProperty property)
	{
		if (property.IsComposite)
		{
			return MetaType.FromTypeId(property.MetaTypeId);
		}
		return Type.GetTypeCode(property.SystemType) switch
		{
			TypeCode.Object => property.SystemType.Name switch
			{
				"Color" => TColor.Empty, 
				"Point" => Point.Null, 
				"Polyline" => Polyline.Null, 
				"Nurbs" => Nurbs.Null, 
				"Object" => VariantToken.Null, 
				_ => throw new ArgumentException(null, "property"), 
			}, 
			TypeCode.Boolean => TBoolean.False, 
			TypeCode.Byte => TByte.Zero, 
			TypeCode.Int16 => TInt16.Zero, 
			TypeCode.UInt16 => TUInt16.Zero, 
			TypeCode.Int32 => TInt32.Zero, 
			TypeCode.UInt32 => TUInt32.Zero, 
			TypeCode.Double => Numeric.Zero, 
			TypeCode.DateTime => TDateTime.Zero, 
			TypeCode.String => TString.Null, 
			_ => throw new ArgumentException(null, "property"), 
		};
	}

	public static FormulaToken TokenFromValue(object value)
	{
		if (value != null)
		{
			Type type = value.GetType();
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Empty:
			case TypeCode.DBNull:
				return null;
			case TypeCode.Object:
				if (type == typeof(Color))
				{
					return new TColor((Color)value);
				}
				if (value is FormulaToken result)
				{
					return result;
				}
				throw new ArgumentException(null, "value");
			case TypeCode.Boolean:
				return TBoolean.FromBoolean((bool)value);
			case TypeCode.Char:
				return new TUInt16(Convert.ToUInt16((char)value));
			case TypeCode.SByte:
				return new TByte((byte)(sbyte)value);
			case TypeCode.Byte:
				return new TByte((byte)value);
			case TypeCode.Int16:
				return new TInt16((short)value);
			case TypeCode.UInt16:
				return new TUInt16((ushort)value);
			case TypeCode.Int32:
				return new TInt32((int)value);
			case TypeCode.UInt32:
				return new TUInt32((uint)value);
			case TypeCode.Int64:
				return new TDouble(Convert.ToDouble((long)value));
			case TypeCode.UInt64:
				return new TDouble(Convert.ToDouble((ulong)value));
			case TypeCode.Single:
				return new TDouble(Convert.ToDouble((float)value));
			case TypeCode.Double:
				return new TDouble((double)value);
			case TypeCode.Decimal:
				return new TDouble(Convert.ToDouble((decimal)value));
			case TypeCode.DateTime:
				return new TDateTime((DateTime)value);
			case TypeCode.String:
				return new TString((string)value);
			default:
				throw new ArgumentException(null, "value");
			}
		}
		return null;
	}

	public static ValueToken TokenFromValueBuffer(TokenType tokenType, BasicBuffer buffer, BufferPosition position)
	{
		return tokenType switch
		{
			TokenType.Boolean => TBoolean.FromBoolean(TBoolean.FromBuffer(buffer, position).Value), 
			TokenType.Byte => TByte.FromBuffer(buffer, position), 
			TokenType.Int16 => TInt16.FromBuffer(buffer, position), 
			TokenType.UInt16 => TUInt16.FromBuffer(buffer, position), 
			TokenType.Int32 => TInt32.FromBuffer(buffer, position), 
			TokenType.UInt32 => TUInt32.FromBuffer(buffer, position), 
			TokenType.Double => TDouble.FromBuffer(buffer, position), 
			TokenType.DateTime => TDateTime.FromBuffer(buffer, position), 
			TokenType.Currency => Currency.FromBuffer(buffer, position), 
			TokenType.Numeric => Numeric.FromBuffer(buffer, position), 
			TokenType.String => TString.FromBuffer(buffer, position), 
			TokenType.Color => TColor.FromBuffer(buffer, position), 
			TokenType.Point => Point.FromBuffer(buffer, position), 
			TokenType.Polyline => Polyline.FromBuffer(buffer, position), 
			TokenType.Nurbs => Nurbs.FromBuffer(buffer, position), 
			TokenType.Variant => VariantToken.FromBuffer(buffer, position), 
			TokenType.Composite => ValueNode.FromBuffer(buffer, position), 
			_ => throw new ArgumentException(null, "tokenType"), 
		};
	}

	public static ISerializableToken TokenFromFormulaBuffer(TokenType tokenType, BasicBuffer buffer, BufferPosition position)
	{
		switch (tokenType)
		{
		case TokenType.Empty:
			return EmptyValue.Instance;
		case TokenType.Boolean:
			return (ISerializableToken)TBoolean.FromBoolean(TBoolean.FromBuffer(buffer, position).Value);
		case TokenType.Int32:
			return TInt32.FromBuffer(buffer, position);
		case TokenType.Double:
			return TDouble.FromBuffer(buffer, position);
		case TokenType.DateTime:
			return TDateTime.FromBuffer(buffer, position);
		case TokenType.Currency:
			return Currency.FromBuffer(buffer, position);
		case TokenType.Numeric:
			return Numeric.FromBuffer(buffer, position);
		case TokenType.String:
			return TString.FromBuffer(buffer, position);
		case TokenType.Guid:
			return TGuid.FromBuffer(buffer, position);
		case TokenType.Color:
			return TColor.FromBuffer(buffer, position);
		case TokenType.Point:
			return Point.FromBuffer(buffer, position);
		case TokenType.Polyline:
			return Polyline.FromBuffer(buffer, position);
		case TokenType.Nurbs:
			return Nurbs.FromBuffer(buffer, position);
		case TokenType.CellRef:
			return CellRefToken.FromBuffer(buffer, position);
		case TokenType.Function:
			return FunctionToken.FromBuffer(buffer, position);
		case TokenType.FunctionRefs:
			return FunctionRefToken.FromBuffer(buffer, position);
		default:
			if ((int)tokenType >= 24 && (int)tokenType < 60)
			{
				return new Token(tokenType);
			}
			throw new ArgumentException(null, "tokenType");
		}
	}

	public static FormulaToken ParseValueToken(string unitString, string valueString, EntryContext context)
	{
		TokenQualifier qualifier = ParseTokenQualifier(unitString, valueString);
		return ParseValueToken(qualifier, valueString, context);
	}

	public static FormulaToken ParseValueToken(TokenQualifier qualifier, string valueString, EntryContext context)
	{
		switch (qualifier.TokenType)
		{
		case TokenType.Themed:
			return ThemedValue.Instance;
		case TokenType.Boolean:
			return TBoolean.FromString(valueString, context);
		case TokenType.String:
			return new TString(valueString);
		case TokenType.Byte:
			return TByte.FromString(valueString, context);
		case TokenType.Int16:
			return TInt16.FromString(valueString, context);
		case TokenType.UInt16:
			return TUInt16.FromString(valueString, context);
		case TokenType.Int32:
			return TInt32.FromString(valueString, context);
		case TokenType.UInt32:
			return TUInt16.FromString(valueString, context);
		case TokenType.Double:
			return TDouble.FromString(valueString, context);
		case TokenType.Numeric:
		{
			FormulaToken formulaToken = Numeric.FromString(valueString, context);
			if (formulaToken.IsError() || qualifier.IsMultiDim)
			{
				return formulaToken;
			}
			ILValueToken iLValueToken = Numeric.Create(0.0, qualifier.UnitCode);
			return iLValueToken.CoerceValueToken((ValueToken)formulaToken, context);
		}
		case TokenType.DateTime:
			return TDateTime.FromString(valueString, context);
		case TokenType.Currency:
			return Currency.FromString(valueString, context);
		case TokenType.Color:
			return TColor.FromString(valueString, context);
		case TokenType.Point:
			return Point.FromString(valueString);
		case TokenType.Polyline:
			return Polyline.FromString(valueString);
		case TokenType.Nurbs:
			return Nurbs.FromString(valueString);
		case TokenType.Variant:
			return new TString(valueString);
		default:
			throw new ArgumentException(null, "qualifier");
		}
	}

	public static TokenQualifier ParseTokenQualifier(string unitString, string valueString)
	{
		switch (unitString)
		{
		case "THEMED":
			return new TokenQualifier(TokenType.Themed);
		case "BOOL":
			return new TokenQualifier(TokenType.Boolean);
		case "STR":
			return new TokenQualifier(TokenType.String);
		case "NUM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Num);
		case "PER":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Percent);
		case "AC":
			return new TokenQualifier(TokenType.Numeric, UnitCode.UnitTypeFirst);
		case "HA":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Hectare);
		case "DE":
			return new TokenQualifier(TokenType.Numeric, UnitCode.DurDFT);
		case "EW":
			return new TokenQualifier(TokenType.Numeric, UnitCode.EWeek);
		case "ED":
			return new TokenQualifier(TokenType.Numeric, UnitCode.EDay);
		case "EH":
			return new TokenQualifier(TokenType.Numeric, UnitCode.EHour);
		case "EM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.EMin);
		case "ES":
			return new TokenQualifier(TokenType.Numeric, UnitCode.ESec);
		case "DT":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypDFT);
		case "P_PT":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypPP);
		case "PT":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypPT);
		case "P":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypPI);
		case "C_D":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypCD);
		case "D":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypDI);
		case "C":
			return new TokenQualifier(TokenType.Numeric, UnitCode.TypCI);
		case "DP":
			return new TokenQualifier(TokenType.Numeric, UnitCode.PageDFT);
		case "DL":
			return new TokenQualifier(TokenType.Numeric, UnitCode.NumDFT);
		case "IN":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Inches);
		case "FT":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Feet);
		case "IN_F":
			return new TokenQualifier(TokenType.Numeric, UnitCode.InchFrac);
		case "MI":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Miles);
		case "CM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Centimeters);
		case "MM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Millimeters);
		case "M":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Meters);
		case "KM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Kilometers);
		case "F_I":
			return new TokenQualifier(TokenType.Numeric, UnitCode.FeetInches);
		case "MI_F":
			return new TokenQualifier(TokenType.Numeric, UnitCode.MileFrac);
		case "YD":
			return new TokenQualifier(TokenType.Numeric, UnitCode.Yards);
		case "NM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.NMiles);
		case "DA":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngDFT);
		case "DEG":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngDD);
		case "AD":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngDMS);
		case "AM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngMin);
		case "AS":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngSec);
		case "RAD":
			return new TokenQualifier(TokenType.Numeric, UnitCode.AngRad);
		case "MULTIDIM":
			return new TokenQualifier(TokenType.Numeric, UnitCode.None, multiDimFlag: true);
		case "DATE":
			return new TokenQualifier(TokenType.DateTime, UnitCode.Date);
		case "CY":
			return new TokenQualifier(TokenType.Currency, UnitCode.Cy);
		case "COLOR":
			return new TokenQualifier(TokenType.Color);
		case "PNT":
			return new TokenQualifier(TokenType.Point);
		case "POLYLINE":
			return new TokenQualifier(TokenType.Polyline);
		case "NURBS":
			return new TokenQualifier(TokenType.Nurbs);
		default:
		{
			if ("Themed".Equals(valueString, StringComparison.Ordinal))
			{
				return new TokenQualifier(TokenType.Themed);
			}
			if (double.TryParse(valueString, out var _))
			{
				return new TokenQualifier(TokenType.Numeric, UnitCode.Num);
			}
			return new TokenQualifier(TokenType.String);
		}
		}
	}
}
