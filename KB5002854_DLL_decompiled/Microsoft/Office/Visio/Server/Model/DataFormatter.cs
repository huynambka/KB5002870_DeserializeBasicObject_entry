using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Model;

internal class DataFormatter
{
	private readonly EntryContext context;

	public DataFormatter(EntryContext context)
	{
		this.context = context;
	}

	public string Format(FormulaToken token, string format)
	{
		CultureInfo cultureInfoForDocument = Helper.GetCultureInfoForDocument(context);
		return Format(token, format, Unit.None, Unit.None, cultureInfoForDocument, 0);
	}

	public string FormatShapeData(DataItem dataItem)
	{
		Entry entryAtPosition = dataItem.ValueEntry.GetEntryAtPosition(DataItem.ValueProperty.Position);
		FormulaToken formulaToken = entryAtPosition.ValueToken;
		string text = dataItem.Format;
		switch ((DataItemType)dataItem.DataType)
		{
		case DataItemType.Bool:
			if (!TBoolean.ValueFromToken(formulaToken, context).Value)
			{
				formulaToken = TBoolean.False;
			}
			return TString.ValueFromToken(formulaToken, context);
		case DataItemType.String:
			if (!StringFormatter.IsStringFormat(formulaToken, text))
			{
				text = '@'.ToString();
			}
			break;
		case DataItemType.Date:
			if (!DateTimeFormatter.IsDateTimeFormat(text))
			{
				text = "ddddd";
			}
			break;
		case DataItemType.Duration:
			if (!DateTimeFormatter.IsDateTimeFormat(text))
			{
				text = "[d] 'ed.";
			}
			break;
		case DataItemType.Currency:
			if (NumberFormatter.IsNumberFormatString(text))
			{
				break;
			}
			if (formulaToken.TokenType != TokenType.Currency)
			{
				Result<double> result = TDouble.ValueFromToken(formulaToken, context);
				if (result.ErrorCode == ErrorCode.NoError)
				{
					return CurrencyUtility.TokenToString(new Currency(result.Value), context);
				}
			}
			return formulaToken.ToString(context);
		case DataItemType.Number:
			if (!NumberFormatter.IsNumberFormatString(text))
			{
				FormulaToken formulaToken2 = Numeric.FromToken(formulaToken, context);
				if (!formulaToken2.IsError())
				{
					return formulaToken2.ToString(context);
				}
				return formulaToken.ToString(context);
			}
			break;
		default:
			return TString.ValueFromToken(formulaToken, context);
		}
		if (dataItem.LangID == 0 || !Helper.TryGetCultureInfoFromLCID(dataItem.LangID, out var cultureInfo))
		{
			cultureInfo = Helper.GetCultureInfoForDocument(context);
		}
		return Format(formulaToken, text, Unit.None, Unit.None, cultureInfo, dataItem.Calendar);
	}

	public string Format(FormulaToken token, string format, int languageID, int calendarID)
	{
		if (languageID == 0 || !Helper.TryGetCultureInfoFromLCID(languageID, out var cultureInfo))
		{
			cultureInfo = Helper.GetCultureInfoForDocument(context);
		}
		return Format(token, format, new Unit(UnitCode.None), new Unit(UnitCode.None), cultureInfo, calendarID);
	}

	public string Format(FormulaToken token, string format, Unit srcUnit, Unit dstUnit, CultureInfo culture, int calendarID)
	{
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		if (string.IsNullOrEmpty(format))
		{
			return string.Empty;
		}
		if (token.TokenType == TokenType.CellRef)
		{
			token = ((CellRefToken)token).DerefToken(context);
		}
		DataFormatUtil.ResolvePrimitiveFormat(ref format, culture.LCID, calendarID);
		if (StringFormatter.IsStringFormat(token, format))
		{
			return StringFormatter.Format(token, format, culture, context);
		}
		if (StringFormatter.IsEscZeroFormat(format) && (!token.IsNumber() || token.IsDateTime() || token.IsCurrency()))
		{
			return token.ToString(context);
		}
		bool isEscFmt = DataFormatUtil.TryResolveEscFormat(ref format, token);
		GetScaleFmt(ref format, ref srcUnit, ref dstUnit);
		if (srcUnit.IsDefaultUnit)
		{
			ConvertDefaultUnit(ref srcUnit);
		}
		if (dstUnit.IsDefaultUnit)
		{
			ConvertDefaultUnit(ref dstUnit);
		}
		FormulaToken formulaToken = Numeric.FromToken(token, context);
		if (!formulaToken.IsError())
		{
			token = formulaToken;
			double num = ((INumericToken)token).NumericValue;
			if (!token.IsCurrency())
			{
				if (srcUnit.IsUnitType && !token.IsUnitType())
				{
					num = UnitUtility.ConvertToInternalUnits(num, srcUnit);
					token = Numeric.Create(num, srcUnit);
				}
				if (dstUnit.IsUnitType)
				{
					if (((INumericToken)token).Unit.Dimension > 1)
					{
						dstUnit.Dimension = ((INumericToken)token).Unit.Dimension;
					}
					token = Numeric.Create(UnitUtility.ConvertFromInternalUnits(num, dstUnit), dstUnit);
				}
				else if (token.IsUnitType())
				{
					Unit unit = token.Unit;
					ConvertDefaultUnit(ref unit);
					token = Numeric.Create(UnitUtility.ConvertFromInternalUnits(num, unit), unit);
				}
			}
			token = ConvertCurrencyToken(token, ref srcUnit, ref dstUnit, context);
			string empty = string.Empty;
			if (format.StartsWith("{{", StringComparison.OrdinalIgnoreCase) && format.EndsWith("}}", StringComparison.OrdinalIgnoreCase))
			{
				MDataFormatHelper val = new MDataFormatHelper();
				try
				{
					val.GetDateTimeFormattedString(calendarID, culture.LCID, num, format.Substring(2, checked(format.Length - 4)), ref empty);
					return empty;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (DateTimeFormatter.IsDateTimeFormat(format))
			{
				Calendar calendar = DataFormatUtil.GetCalendar(culture, (VisioCalendar)calendarID);
				CultureInfo cultureInfo = (CultureInfo)culture.Clone();
				cultureInfo.DateTimeFormat.Calendar = calendar;
				return DateTimeFormatter.Format(token, format, cultureInfo, context);
			}
			return NumberFormatter.Format(token, format, dstUnit, culture, isEscFmt, context);
		}
		return StringFormatter.Format(token, format, culture, context);
	}

	private void ConvertDefaultUnit(ref Unit unit)
	{
		unit = UnitUtility.ConvertDefaultUnit(unit, context.VObject);
	}

	private static FormulaToken ConvertCurrencyToken(FormulaToken token, ref Unit srcUnit, ref Unit dstUnit, EntryContext context)
	{
		if ((dstUnit.UnitCode == UnitCode.None && (token.IsCurrency() || (!token.IsUnitType() && srcUnit.UnitCode == UnitCode.Cy))) || (dstUnit.UnitCode == UnitCode.Cy && (token.IsCurrency() || token.IsUnitType() || dstUnit.UnitCode == UnitCode.None)))
		{
			if (!token.IsCurrency())
			{
				return new Currency(TDouble.ValueFromToken(token, context).Value, CurrencyUtility.GetDefault(context));
			}
			return token;
		}
		if (dstUnit.UnitCode == UnitCode.Cy && !token.IsCurrency() && !token.IsUnitType() && srcUnit.UnitCode != UnitCode.None)
		{
			double value = UnitUtility.ConvertUnitValue(token, srcUnit, dstUnit, context);
			return new Currency(value, token.IsCurrency() ? ((Currency)(object)token).CurrencyID : CurrencyUtility.GetDefault(context));
		}
		return token;
	}

	internal static void GetScaleFmt(ref string formatString, ref Unit scaleUnit, ref Unit fmtUnit)
	{
		int index = 0;
		index = SkipWhiteSpaces(formatString, index);
		if (index >= formatString.Length || formatString[index] != '<')
		{
			return;
		}
		checked
		{
			index++;
			index = SkipWhiteSpaces(formatString, index);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			while (index < formatString.Length && formatString[index] != ',')
			{
				stringBuilder.Append(formatString[index++]);
			}
			if (index < formatString.Length)
			{
				index++;
				index = SkipWhiteSpaces(formatString, index);
				while (index < formatString.Length && formatString[index] != '>')
				{
					stringBuilder2.Append(formatString[index++]);
				}
			}
			if (formatString[index] == '>')
			{
				index++;
				scaleUnit = UnitUtility.ParseUnitString(stringBuilder.ToString().Trim());
				fmtUnit = UnitUtility.ParseUnitString(stringBuilder2.ToString().Trim());
				formatString = formatString.Substring(index, formatString.Length - index);
			}
		}
	}

	private static int SkipWhiteSpaces(string formatString, int index)
	{
		while (index < formatString.Length && char.IsWhiteSpace(formatString[index]))
		{
			index = checked(index + 1);
		}
		return index;
	}
}
