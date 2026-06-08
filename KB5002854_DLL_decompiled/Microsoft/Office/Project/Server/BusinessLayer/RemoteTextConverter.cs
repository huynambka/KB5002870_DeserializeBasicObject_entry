using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.JScript;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RemoteTextConverter : BusinessObject
{
	public enum FieldOperator
	{
		Equal,
		NotEqual,
		LessThan,
		LessThanEqual,
		GreaterThan,
		GreaterThanEqual,
		LikeBeginsWith,
		LikeContains,
		Contain,
		NotContain
	}

	internal class FilterRow
	{
		public int CustomFieldEnum { get; set; }

		public string FieldName { get; set; }

		public string FieldOperator { get; set; }

		public int FormatType { get; set; }

		public bool IsIntrinsicMultiValue { get; set; }

		public bool IsLastFilterRow { get; set; }

		public bool IsMultiValue { get; set; }

		public bool IsNewLocalizedValue { get; set; }

		public bool IsServerFilter { get; set; }

		public string JsonDateValue { get; set; }

		public string LogicalOperator { get; set; }

		public string LookupTableUID { get; set; }

		public string Operand { get; set; }

		public string TextBoxID { get; set; }

		public ConversionType TextConvType { get; set; }
	}

	internal class NormalizedFilter
	{
		public string ErrorMessage { get; set; }

		public int FormatType { get; set; }

		public bool IsServerFilter { get; set; }

		public bool IsValid { get; set; }

		public string JsonDateValue { get; set; }

		public string LookupTableStructUID { get; set; }

		public string LookupTableValueFull { get; set; }

		public string OperandLocalizedValue { get; set; }

		public string OperandNormalizedValue { get; set; }

		public string TextBoxID { get; set; }

		public ConversionType TextConvType { get; set; }

		public NormalizedFilter(FilterRow filterRow)
		{
			FormatType = filterRow.FormatType;
			IsServerFilter = filterRow.IsServerFilter;
			OperandLocalizedValue = filterRow.Operand;
			OperandNormalizedValue = filterRow.Operand;
			TextBoxID = filterRow.TextBoxID;
			TextConvType = filterRow.TextConvType;
		}
	}

	internal class LocalTextConverterResult
	{
		public bool Success { get; set; }

		public object Data { get; set; }

		public string Localized { get; set; }

		public int FormatType { get; set; }
	}

	internal class LookupTableData
	{
		public string LookupTableValueFull { get; set; }

		public string LookupTableStructUID { get; set; }

		public string DurationFormat { get; set; }
	}

	protected const string LOGICAL_OPERATOR_NOP = "Nop";

	private TextConverter _textConverter;

	public string ValidateAndNormalizeFilter(string filterRow, long utcOffsetTicks)
	{
		if (filterRow == null)
		{
			throw new ArgumentNullException("filterRow");
		}
		FilterRow filterRow2 = new JavaScriptSerializer().Deserialize<FilterRow>(filterRow);
		TextConverter textConverter = GetTextConverter();
		SetLookupTableUIDOnFilterRow(filterRow2);
		NormalizedFilter normalizedFilter = ((!IsLookupTableBasedField(filterRow2)) ? ProcessField(filterRow2, textConverter) : ProcessLookupTableBasedFieldCore(filterRow2, textConverter));
		return Serializer.Shared.SerializeToJson((object)normalizedFilter);
	}

	private static bool IsTextBasedField(ConversionType conversionType)
	{
		bool flag = false;
		switch (conversionType)
		{
		case ConversionType.String:
		case ConversionType.HyperlinkFriendlyName:
		case ConversionType.HyperlinkTarget:
		case ConversionType.HyperlinkLocation:
		case ConversionType.HyperlinkHRef:
			return true;
		default:
			return false;
		}
	}

	private static bool IsFlagBasedField(ConversionType conversionType)
	{
		bool flag = false;
		if (conversionType == ConversionType.YesNo)
		{
			return true;
		}
		return false;
	}

	private static bool IsLookupTableBasedField(FilterRow filterRow)
	{
		return !string.IsNullOrEmpty(filterRow.LookupTableUID);
	}

	private static bool IsMultiValueLookTableBasedField(FilterRow filterRow)
	{
		if (IsLookupTableBasedField(filterRow))
		{
			return filterRow.IsMultiValue;
		}
		return false;
	}

	private static bool IsSingleValueLookupTableBasedField(FilterRow filterRow)
	{
		if (IsLookupTableBasedField(filterRow))
		{
			return !filterRow.IsMultiValue;
		}
		return false;
	}

	private bool LogicalOperatorIsValid(FilterRow filterRow, NormalizedFilter normalizedFilter)
	{
		bool result = true;
		if (!filterRow.IsLastFilterRow && filterRow.LogicalOperator == "Nop")
		{
			result = false;
			normalizedFilter.IsValid = false;
			normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_EMPTY_LOGICAL_OPERATOR", _context.LanguageCulture);
		}
		return result;
	}

	private bool FieldNameIsEmpty(FilterRow filterRow, NormalizedFilter normalizedFilter)
	{
		bool result = false;
		if (string.IsNullOrEmpty(filterRow.FieldName))
		{
			result = true;
			normalizedFilter.IsValid = false;
			normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_EMPTY_FIELDNAME", _context.LanguageCulture);
		}
		return result;
	}

	private NormalizedFilter ProcessField(FilterRow filterRow, TextConverter textConv)
	{
		NormalizedFilter normalizedFilter = new NormalizedFilter(filterRow);
		if (!FieldNameIsEmpty(filterRow, normalizedFilter) && LogicalOperatorIsValid(filterRow, normalizedFilter) && OperatorIsValid(filterRow, normalizedFilter))
		{
			switch (filterRow.TextConvType)
			{
			case ConversionType.String:
			case ConversionType.HyperlinkFriendlyName:
			case ConversionType.HyperlinkTarget:
			case ConversionType.HyperlinkLocation:
			case ConversionType.HyperlinkHRef:
				normalizedFilter.IsValid = true;
				normalizedFilter.OperandNormalizedValue = filterRow.Operand;
				normalizedFilter.OperandLocalizedValue = filterRow.Operand;
				break;
			case ConversionType.ConstraintType:
			case ConversionType.Accrual:
			case ConversionType.TaskType:
			case ConversionType.ResourceType:
			case ConversionType.ProjectType:
			case ConversionType.EVMETH:
			case ConversionType.BookingType:
			case ConversionType.CoreResourceType:
			{
				LocalTextConverterResult localTextConverterResult2 = LocalTextConverter(filterRow, textConv);
				if (localTextConverterResult2.Success)
				{
					normalizedFilter.IsValid = true;
					normalizedFilter.OperandNormalizedValue = localTextConverterResult2.Data.ToString();
					normalizedFilter.OperandLocalizedValue = localTextConverterResult2.Localized;
				}
				else
				{
					normalizedFilter.IsValid = false;
					normalizedFilter.OperandLocalizedValue = string.Empty;
					normalizedFilter.OperandNormalizedValue = string.Empty;
					SetFilterClauseInvalid(normalizedFilter, textConv);
				}
				break;
			}
			default:
			{
				LocalTextConverterResult localTextConverterResult = LocalTextConverter(filterRow, textConv);
				normalizedFilter.IsValid = localTextConverterResult.Success;
				if (normalizedFilter.IsValid)
				{
					normalizedFilter.OperandNormalizedValue = localTextConverterResult.Data.ToString();
					normalizedFilter.OperandLocalizedValue = localTextConverterResult.Localized;
					if (filterRow.TextConvType == ConversionType.Duration)
					{
						normalizedFilter.FormatType = localTextConverterResult.FormatType;
					}
					DoPostValidation(normalizedFilter, textConv);
				}
				else
				{
					SetFilterClauseInvalid(normalizedFilter, textConv);
				}
				break;
			}
			}
		}
		return normalizedFilter;
	}

	private bool OperatorIsValidCore(FilterRow filterRow, NormalizedFilter normalizedFilter, bool isLookupTableOperator)
	{
		bool result = true;
		if (string.IsNullOrEmpty(filterRow.FieldOperator))
		{
			result = false;
			normalizedFilter.IsValid = false;
			string errorMessage = (normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_EMPTY_OPERATOR", _context.LanguageCulture));
			normalizedFilter.ErrorMessage = errorMessage;
		}
		else if (isLookupTableOperator)
		{
			if (IsSingleValueLookupTableBasedField(filterRow) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.Equal) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.NotEqual))
			{
				result = false;
				normalizedFilter.IsValid = false;
				normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_LT_COMPARISON", _context.LanguageCulture);
			}
			else if (IsMultiValueLookTableBasedField(filterRow) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.Contain) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.LikeContains))
			{
				result = false;
				normalizedFilter.IsValid = false;
				normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_MVLT_COMPARISON", _context.LanguageCulture);
			}
		}
		else if (IsFlagBasedField(filterRow.TextConvType) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.Equal) && filterRow.FieldOperator != Enum.GetName(typeof(FieldOperator), FieldOperator.NotEqual))
		{
			result = false;
			normalizedFilter.IsValid = false;
			normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_FLAG_COMPARISON", _context.LanguageCulture);
		}
		else if (!IsTextBasedField(filterRow.TextConvType))
		{
			if (filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LikeBeginsWith) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LikeContains) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.NotContain))
			{
				result = false;
				normalizedFilter.IsValid = false;
				string text2 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_CONTAIN", _context.LanguageCulture);
				string text3 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_BEGINSWITH", _context.LanguageCulture);
				string.Format(Thread.CurrentThread.CurrentCulture, PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_STRING_COMPARISON", _context.LanguageCulture), new object[2] { text2, text3 });
			}
		}
		else if (filterRow.IsIntrinsicMultiValue)
		{
			if (filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.Equal) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.NotEqual) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LikeBeginsWith) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LessThan) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LessThanEqual) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.GreaterThan) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.GreaterThanEqual))
			{
				result = false;
				normalizedFilter.IsValid = false;
				normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_INVALID_INTRINSIC_FIELD_OPERATOR", _context.LanguageCulture);
			}
		}
		else if (IsTextBasedField(filterRow.TextConvType) && (filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.GreaterThan) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.GreaterThanEqual) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LessThan) || filterRow.FieldOperator == Enum.GetName(typeof(FieldOperator), FieldOperator.LessThanEqual)))
		{
			result = false;
			normalizedFilter.IsValid = false;
			string text4 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_EQUAL", _context.LanguageCulture);
			string text5 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_NOTEQUAL", _context.LanguageCulture);
			string text6 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_BEGINSWITH", _context.LanguageCulture);
			string text7 = PSResourceManager.PSI.GetString("CUSTOMFILTER_FIELD_OP_TYPE_CONTAIN", _context.LanguageCulture);
			normalizedFilter.ErrorMessage = string.Format(Thread.CurrentThread.CurrentCulture, PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_TEXT_COMPARISON", _context.LanguageCulture), text4, text5, text6, text7);
		}
		return result;
	}

	private bool OperatorIsValid(FilterRow filterRow, NormalizedFilter normalizedFilter)
	{
		return OperatorIsValidCore(filterRow, normalizedFilter, isLookupTableOperator: false);
	}

	private bool LookupTableOperatorIsValid(FilterRow filterRow, NormalizedFilter normalizedFilter)
	{
		return OperatorIsValidCore(filterRow, normalizedFilter, isLookupTableOperator: true);
	}

	private NormalizedFilter ProcessLookupTableBasedFieldCore(FilterRow filterRow, TextConverter textConv)
	{
		NormalizedFilter normalizedFilter = new NormalizedFilter(filterRow);
		if (LogicalOperatorIsValid(filterRow, normalizedFilter) && LookupTableOperatorIsValid(filterRow, normalizedFilter))
		{
			bool bValueMatched = false;
			string allowableLookupTableValues = string.Empty;
			if (string.IsNullOrEmpty(filterRow.Operand.Trim()) && (!filterRow.IsServerFilter || IsSingleValueLookupTableBasedField(filterRow)))
			{
				normalizedFilter.IsValid = true;
				normalizedFilter.OperandLocalizedValue = string.Empty;
				normalizedFilter.OperandNormalizedValue = string.Empty;
			}
			else
			{
				LookupTableData lookupTableData = ProcessLookupTableOperands(filterRow, textConv, ref bValueMatched, ref allowableLookupTableValues);
				if (!bValueMatched)
				{
					normalizedFilter.IsValid = false;
					if (!string.IsNullOrEmpty(allowableLookupTableValues))
					{
						normalizedFilter.ErrorMessage = string.Format(Thread.CurrentThread.CurrentCulture, PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_INVALID_LOOKUP_VALUE_TEXT", _context.LanguageCulture), new object[1] { allowableLookupTableValues });
					}
					else
					{
						normalizedFilter.ErrorMessage = PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_EMPTY_LOOKUP_TABLE", _context.LanguageCulture);
					}
				}
				else
				{
					normalizedFilter.IsValid = true;
					normalizedFilter.OperandLocalizedValue = lookupTableData.LookupTableValueFull;
					normalizedFilter.OperandNormalizedValue = lookupTableData.LookupTableValueFull;
					normalizedFilter.LookupTableStructUID = lookupTableData.LookupTableStructUID;
				}
			}
		}
		return normalizedFilter;
	}

	private LookupTableData ProcessLookupTableOperands(FilterRow filterRow, TextConverter textConv, ref bool bValueMatched, ref string allowableLookupTableValues)
	{
		char c = new Project(_context).ReadServerListSeparator();
		LookupTableData lookupTableData = new LookupTableData();
		List<LookupTableDataSet.LookupTableTreesRow> lookupTableTreeRows = GetLookupTableTreeRows(filterRow);
		string[] array = (filterRow.IsMultiValue ? filterRow.Operand.Split(new char[1] { c }, StringSplitOptions.None) : new string[1] { filterRow.Operand });
		string[] array2 = array;
		foreach (string text in array2)
		{
			bValueMatched = false;
			allowableLookupTableValues = string.Empty;
			string text2 = text.Trim();
			LocalTextConverterResult localTextConverterResult = LocalTextConverter(filterRow.TextConvType, filterRow.FormatType, filterRow.IsServerFilter, text2, textConv);
			foreach (LookupTableDataSet.LookupTableTreesRow item in lookupTableTreeRows)
			{
				LocalTextConverterResult localTextConverterResult2 = new LocalTextConverterResult();
				switch (filterRow.TextConvType)
				{
				case ConversionType.Date:
				case ConversionType.FinishDate:
				case ConversionType.StartDate:
					if (localTextConverterResult.Data != null)
					{
						DateTime date = ((DateTime)localTextConverterResult.Data).Date;
						DateTime date2 = item.LT_VALUE_DATE.Date;
						if (date == date2)
						{
							bValueMatched = true;
						}
					}
					localTextConverterResult2 = LocalTextConverter(filterRow.TextConvType, filterRow.FormatType, filterRow.IsServerFilter, textConv.Date.ToString(item.LT_VALUE_DATE), textConv);
					break;
				case ConversionType.Duration:
				{
					DurationFormatType formatType = DurationFormatType.Days;
					if (!item.IsLT_VALUE_DUR_FMTNull())
					{
						formatType = (DurationFormatType)item.LT_VALUE_DUR_FMT;
					}
					if (localTextConverterResult.Data != null && (int)localTextConverterResult.Data == item.LT_VALUE_DUR)
					{
						bValueMatched = true;
					}
					localTextConverterResult2 = LocalTextConverter(filterRow.TextConvType, (int)formatType, isNewLocalizedValue: false, filterRow.IsServerFilter, item.LT_VALUE_DUR.ToString(CultureInfo.InvariantCulture), textConv);
					break;
				}
				case ConversionType.Cost:
				case ConversionType.Number:
				{
					decimal lT_VALUE_NUM = item.LT_VALUE_NUM;
					if (filterRow.TextConvType == ConversionType.Cost)
					{
						lT_VALUE_NUM /= 100m;
					}
					if (localTextConverterResult.Data != null)
					{
						decimal num = System.Convert.ToDecimal(localTextConverterResult.Data, CultureInfo.InvariantCulture);
						if (num == lT_VALUE_NUM)
						{
							bValueMatched = true;
						}
					}
					localTextConverterResult2 = LocalTextConverter(filterRow.TextConvType, filterRow.FormatType, filterRow.IsServerFilter, lT_VALUE_NUM.ToString(CultureInfo.InvariantCulture), textConv);
					break;
				}
				default:
					if (localTextConverterResult.Data != null && string.Compare(item.LT_VALUE_FULL, localTextConverterResult.Data.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						bValueMatched = true;
					}
					localTextConverterResult2 = LocalTextConverter(filterRow.TextConvType, filterRow.FormatType, filterRow.IsServerFilter, item.LT_VALUE_FULL, textConv);
					break;
				}
				if (!filterRow.IsNewLocalizedValue)
				{
					Guid guid = new Guid(text2);
					if (guid == item.LT_STRUCT_UID)
					{
						bValueMatched = true;
					}
				}
				if (bValueMatched)
				{
					if (!string.IsNullOrEmpty(lookupTableData.LookupTableValueFull))
					{
						lookupTableData.LookupTableValueFull = lookupTableData.LookupTableValueFull + c + localTextConverterResult2.Localized;
					}
					else
					{
						lookupTableData.LookupTableValueFull = localTextConverterResult2.Localized;
					}
					if (!string.IsNullOrEmpty(lookupTableData.LookupTableStructUID))
					{
						lookupTableData.LookupTableStructUID = lookupTableData.LookupTableStructUID + ',' + item.LT_STRUCT_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
					}
					else
					{
						lookupTableData.LookupTableStructUID = item.LT_STRUCT_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
					}
					if (string.IsNullOrEmpty(lookupTableData.DurationFormat))
					{
						lookupTableData.DurationFormat = localTextConverterResult.FormatType.ToString(CultureInfo.InvariantCulture);
					}
				}
				if (!string.IsNullOrEmpty(allowableLookupTableValues))
				{
					allowableLookupTableValues = allowableLookupTableValues + c + " ";
				}
				allowableLookupTableValues += localTextConverterResult2.Localized;
				if (bValueMatched)
				{
					break;
				}
			}
		}
		return lookupTableData;
	}

	private void SetLookupTableUIDOnFilterRow(FilterRow filterRow)
	{
		if (filterRow.IsServerFilter)
		{
			return;
		}
		string[] array = filterRow.Operand.Split(",".ToCharArray());
		if (!PSUtility.TryParseGuid(filterRow.FieldName, out var _) || !PSUtility.TryParseGuid(array[0], out var guid2))
		{
			return;
		}
		LookupTableDataSet lookupTableDataSet = new LookupTable(_context).ReadLookupTables(string.Empty, autoCheckOut: false, _context.LanguageCulture.LCID);
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in lookupTableDataSet.LookupTableTrees)
		{
			if (guid2.Equals(lookupTableTree.LT_STRUCT_UID))
			{
				filterRow.LookupTableUID = lookupTableTree.LT_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
				break;
			}
		}
	}

	private TextConverter GetTextConverter()
	{
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Configuration.CostMultiplierEnabled = false;
		textConverter.Configuration.CostRateMultiplierEnabled = false;
		textConverter.Configuration.PercentValidateRange = true;
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		textConverter.Date.DefaultFormat = DateFormatType.ShortDate;
		return textConverter;
	}

	private static LocalTextConverterResult LocalTextConverterCore(ConversionType textConvType, int formatType, bool isNewLocalizedValue, bool isServerFilter, string operand, TextConverter textConv)
	{
		object createdObject = null;
		string text = null;
		if (textConvType == ConversionType.Duration)
		{
			bool flag;
			if (isNewLocalizedValue)
			{
				flag = textConv.Duration.TryParse(operand, out var result, out var _, out var type);
				formatType = (int)type;
				createdObject = result;
			}
			else
			{
				flag = ObjectDeserializer.Deserialize(textConvType, operand, out createdObject);
			}
			if (flag)
			{
				text = textConv.ToString(textConvType, formatType, createdObject);
				LocalTextConverterResult localTextConverterResult = new LocalTextConverterResult();
				localTextConverterResult.Success = flag;
				localTextConverterResult.Data = createdObject;
				localTextConverterResult.Localized = text;
				localTextConverterResult.FormatType = formatType;
				return localTextConverterResult;
			}
		}
		else
		{
			bool flag2 = false;
			if (isNewLocalizedValue)
			{
				flag2 = textConv.TryParse(textConvType, operand, out createdObject);
			}
			else if (isServerFilter && IsDateBasedConvType(textConvType))
			{
				if (uint.TryParse(operand, out var result2))
				{
					createdObject = GeneralConvert.DateTimeFromWinProjDate(result2);
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				flag2 = ObjectDeserializer.Deserialize(textConvType, operand, out createdObject);
			}
			if (flag2)
			{
				text = ((textConvType == ConversionType.Link) ? textConv.Link.Format((ITaskLink)createdObject, omitTaskId: true) : textConv.ToString(textConvType, formatType, createdObject));
				LocalTextConverterResult localTextConverterResult2 = new LocalTextConverterResult();
				localTextConverterResult2.Success = true;
				localTextConverterResult2.Data = createdObject;
				localTextConverterResult2.Localized = text;
				return localTextConverterResult2;
			}
		}
		LocalTextConverterResult localTextConverterResult3 = new LocalTextConverterResult();
		localTextConverterResult3.Success = false;
		return localTextConverterResult3;
	}

	private static bool IsDateBasedConvType(ConversionType conversionType)
	{
		switch (conversionType)
		{
		case ConversionType.Date:
		case ConversionType.FinishDate:
		case ConversionType.StartDate:
		case ConversionType.UTCDate:
			return true;
		default:
			return false;
		}
	}

	private static LocalTextConverterResult LocalTextConverter(FilterRow filterRow, TextConverter textConv)
	{
		return LocalTextConverterCore(filterRow.TextConvType, filterRow.FormatType, filterRow.IsNewLocalizedValue, filterRow.IsServerFilter, filterRow.Operand, textConv);
	}

	private static LocalTextConverterResult LocalTextConverter(ConversionType textConvType, int formatType, bool isServerFilter, string operand, TextConverter textConv)
	{
		return LocalTextConverterCore(textConvType, formatType, isNewLocalizedValue: true, isServerFilter, operand, textConv);
	}

	private static LocalTextConverterResult LocalTextConverter(ConversionType textConvType, int formatType, bool isNewLocalizedValue, bool isServerFilter, string operand, TextConverter textConv)
	{
		return LocalTextConverterCore(textConvType, formatType, isNewLocalizedValue, isServerFilter, operand, textConv);
	}

	private List<LookupTableDataSet.LookupTableTreesRow> GetLookupTableTreeRows(FilterRow filterRow)
	{
		Guid[] ltUidList = new Guid[1]
		{
			new Guid(filterRow.LookupTableUID)
		};
		bool autoCheckOut = false;
		LookupTableDataSet lookupTableDataSet = new LookupTable(_context).ReadLookupTablesByUids(ltUidList, autoCheckOut, _context.LanguageCulture.LCID);
		List<LookupTableDataSet.LookupTableTreesRow> list = new List<LookupTableDataSet.LookupTableTreesRow>();
		Guid guid = new Guid(filterRow.LookupTableUID);
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in lookupTableDataSet.LookupTableTrees)
		{
			if (lookupTableTree.LT_UID == guid)
			{
				list.Add(lookupTableTree);
			}
		}
		return list;
	}

	private void DoPostValidation(NormalizedFilter normalizedFilter, TextConverter textConv)
	{
		switch (normalizedFilter.TextConvType)
		{
		case ConversionType.Date:
		case ConversionType.FinishDate:
		case ConversionType.StartDate:
		case ConversionType.FinishDateRoundedDown:
		case ConversionType.UTCDate:
			PostValidateDate(normalizedFilter, textConv);
			break;
		case ConversionType.Work:
			PostValidateWork(normalizedFilter, textConv);
			break;
		case ConversionType.Cost:
			PostValidateCost(normalizedFilter);
			break;
		case ConversionType.YesNo:
			PostValidateYesNo(normalizedFilter);
			break;
		}
	}

	private static void PostValidateYesNo(NormalizedFilter normalizedFilter)
	{
		if (normalizedFilter.OperandNormalizedValue == true.ToString(CultureInfo.InvariantCulture))
		{
			normalizedFilter.OperandNormalizedValue = "1";
		}
		else
		{
			normalizedFilter.OperandNormalizedValue = "0";
		}
	}

	private static void PostValidateCost(NormalizedFilter normalizedFilter)
	{
		if (double.TryParse(normalizedFilter.OperandNormalizedValue, out var result))
		{
			if (normalizedFilter.IsServerFilter)
			{
				result *= 100.0;
			}
			normalizedFilter.OperandNormalizedValue = result.ToString(CultureInfo.InvariantCulture);
		}
	}

	private void PostValidateWork(NormalizedFilter normalizedFilter, TextConverter textConv)
	{
		if (double.TryParse(normalizedFilter.OperandNormalizedValue, out var result) && result > ValidationConst.MaxProjectWork)
		{
			SetFilterClauseInvalid(normalizedFilter, textConv);
		}
	}

	private void PostValidateDate(NormalizedFilter normalizedFilter, TextConverter textConv)
	{
		normalizedFilter.FormatType = 1;
		if (textConv.TryParse(normalizedFilter.TextConvType, normalizedFilter.OperandLocalizedValue, out var result))
		{
			DateTime dateTime = (DateTime)result;
			if (DateTime.Compare(dateTime, ValidationConst.MinProjectDate) < 0 || DateTime.Compare(dateTime, ValidationConst.MaxProjectDate) > 0)
			{
				SetFilterClauseInvalid(normalizedFilter, textConv);
				return;
			}
			normalizedFilter.OperandNormalizedValue = GeneralConvert.WinProjDateFromDateTime(dateTime).ToString(CultureInfo.InvariantCulture);
			if (uint.TryParse(normalizedFilter.OperandNormalizedValue, out var result2))
			{
				DateTime dateTime2 = GeneralConvert.DateTimeFromWinProjDate(result2);
				normalizedFilter.JsonDateValue = JsonUtility.SerializeDateTime(dateTime2);
			}
		}
		else
		{
			SetFilterClauseInvalid(normalizedFilter, textConv);
		}
	}

	private void SetFilterClauseInvalid(NormalizedFilter normalizedFilter, TextConverter textConv)
	{
		normalizedFilter.IsValid = false;
		normalizedFilter.ErrorMessage = GetInvalidFilterErrorMessage(normalizedFilter.TextConvType, textConv);
	}

	private string GetInvalidFilterErrorMessage(ConversionType conversionType, TextConverter textConv)
	{
		string empty = string.Empty;
		switch (conversionType)
		{
		case ConversionType.Date:
		case ConversionType.FinishDate:
		case ConversionType.StartDate:
		{
			string arg = textConv.Date.ToString(ValidationConst.MinProjectDate, DateFormatType.ShortDate);
			string arg2 = textConv.Date.ToString(ValidationConst.MaxProjectDate, DateFormatType.ShortDate);
			string arg3 = textConv.Date.ToString(PlatformContextUtility.GetTodaysDate(_context), DateFormatType.ShortDate);
			return string.Format(PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_DATE", _context.LanguageCulture), arg, arg2, arg3);
		}
		case ConversionType.Percent:
		case ConversionType.Units:
		case ConversionType.PercentWithDecimals:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_PERCENTAGE", _context.LanguageCulture);
		case ConversionType.Duration:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_DURATION", _context.LanguageCulture);
		case ConversionType.Work:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_WORK", _context.LanguageCulture);
		case ConversionType.Cost:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_COST", _context.LanguageCulture);
		case ConversionType.Number:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_NUMBER", _context.LanguageCulture);
		case ConversionType.YesNo:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_FLAG", _context.LanguageCulture);
		case ConversionType.ConstraintType:
		case ConversionType.Accrual:
		case ConversionType.TaskType:
		case ConversionType.ResourceType:
		case ConversionType.ProjectType:
		case ConversionType.EVMETH:
		case ConversionType.BookingType:
		case ConversionType.CoreResourceType:
			return string.Format(Thread.CurrentThread.CurrentCulture, PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_INVALID_ENUM_VALUE", _context.LanguageCulture), new object[1] { GetAllowableLookupTableEnumValues(conversionType, textConv) });
		default:
			return PSResourceManager.PSI.GetString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_GENERIC", _context.LanguageCulture);
		}
	}

	private string GetAllowableLookupTableEnumValues(ConversionType conversionType, TextConverter textConv)
	{
		string text = string.Empty;
		Dictionary<int, string> dictionary = (Dictionary<int, string>)textConv.GetLookupTableEntries(conversionType);
		foreach (string item in dictionary.Values.OrderBy((string str) => str, StringComparer.Create(_context.LocaleCulture, ignoreCase: true)))
		{
			text = text + item + Environment.NewLine;
		}
		return text;
	}

	public RemoteTextConverter(IPlatformContext context)
		: base(context)
	{
		_textConverter = new TextConverter(context);
	}

	public RemoteTextConverter(TextConverter textConverter)
		: base(null)
	{
		_textConverter = textConverter;
	}

	public string ConvertGroup(int[] conversionTypes, string[] newValues, bool[] newValuesLocalized, int[] formatTypes, string[] serializedTextConverterConfigurations)
	{
		ValidateParallelArrays(conversionTypes, newValues, newValuesLocalized, formatTypes, serializedTextConverterConfigurations);
		if (conversionTypes.Length > 1000)
		{
			throw new InvalidOperationException("Request too large");
		}
		List<RemoteTextConverterResult> list = new List<RemoteTextConverterResult>();
		for (int i = 0; i < conversionTypes.Length; i++)
		{
			RemoteTextConverterResult remoteTextConverterResult = new RemoteTextConverterResult();
			string serializedConfig = ((serializedTextConverterConfigurations != null) ? serializedTextConverterConfigurations[i] : null);
			_textConverter.Configuration.ApplySerialized(serializedConfig);
			remoteTextConverterResult = RemoteTextConverterCore(conversionTypes[i], GlobalObject.unescape(newValues[i]), newValuesLocalized[i], formatTypes[i]);
			list.Add(remoteTextConverterResult);
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	public string Convert(int conversionType, string newValue, bool newValueLocalized, int formatType, string serializedTextConverterConfiguration)
	{
		RemoteTextConverterResult remoteTextConverterResult = new RemoteTextConverterResult();
		_textConverter.Configuration.ApplySerialized(serializedTextConverterConfiguration);
		remoteTextConverterResult = RemoteTextConverterCore(conversionType, GlobalObject.unescape(newValue), newValueLocalized, formatType);
		return Serializer.Shared.SerializeToJson((object)remoteTextConverterResult);
	}

	internal RemoteTextConverterResult RemoteTextConverterCore(int convType, string newValue, bool newValueLocalized, int formatType)
	{
		object result = null;
		string text = null;
		if (convType == 6)
		{
			bool flag;
			if (newValueLocalized)
			{
				flag = _textConverter.Duration.TryParse(newValue, out var result2, out var _, out var type);
				formatType = (int)type;
				result = result2;
			}
			else
			{
				flag = ObjectDeserializer.Deserialize((ConversionType)convType, newValue, out result);
				if (!flag)
				{
					flag = PSUtility.DeserializeObjectFromJson<GridDuration>(newValue, new Type[1] { typeof(GridDuration) }, out var createdObject);
					if (flag)
					{
						formatType = (int)createdObject.Format;
						result = createdObject.Value;
					}
				}
			}
			if (flag)
			{
				text = _textConverter.ToString((ConversionType)convType, formatType, result);
				RemoteTextConverterResult remoteTextConverterResult = new RemoteTextConverterResult();
				remoteTextConverterResult.Success = flag;
				remoteTextConverterResult.Data = result;
				remoteTextConverterResult.Localized = text;
				remoteTextConverterResult.FormatType = formatType;
				return remoteTextConverterResult;
			}
		}
		else if (newValueLocalized ? _textConverter.TryParse((ConversionType)convType, newValue, out result) : ObjectDeserializer.Deserialize((ConversionType)convType, newValue, out result))
		{
			text = ((convType == 25) ? _textConverter.Link.Format((ITaskLink)result, omitTaskId: true) : _textConverter.ToString((ConversionType)convType, formatType, result));
			RemoteTextConverterResult remoteTextConverterResult2 = new RemoteTextConverterResult();
			remoteTextConverterResult2.Success = true;
			remoteTextConverterResult2.Data = result;
			remoteTextConverterResult2.Localized = text;
			return remoteTextConverterResult2;
		}
		RemoteTextConverterResult remoteTextConverterResult3 = new RemoteTextConverterResult();
		remoteTextConverterResult3.Success = false;
		return remoteTextConverterResult3;
	}

	private void ValidateParallelArrays(params object[] arrays)
	{
		if (arrays.Length < 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < arrays.Length; i++)
		{
			Array array = (Array)arrays[i];
			if (array == null)
			{
				throw new ArgumentNullException("arrays", "One of the array in the passed in arrays is null");
			}
			if (num == -1)
			{
				num = array.Length;
			}
			if (num != array.Length)
			{
				throw new ArgumentException("One of the array in the arrays does not match the size of the first array, hence the arrays are not parallel", "arrays");
			}
		}
	}
}
