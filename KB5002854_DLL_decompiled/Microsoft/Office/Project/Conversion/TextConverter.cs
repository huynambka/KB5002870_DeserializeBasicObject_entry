using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

public sealed class TextConverter : ITextConvCultureProvider
{
	private class ConverterCollection
	{
		private static readonly IEnumerable<IConverterFactory> _factories = new IConverterFactory[17]
		{
			new AccrualConverterFactory(),
			new BookingTypeConverterFactory(),
			new CommittedDecisionResultConverterFactory(),
			new ConstraintTypeConverterFactory(),
			new ContourTypeConverterFactory(),
			new CostRateTableNameConverterFactory(),
			new EarnedValueMethodConverterFactory(),
			new LinkConverterFactory(),
			new ProjectTypeConverterFactory(),
			new ResourceTypeConverterFactory(),
			new CoreResourceTypeConverterFactory(),
			new StatusUpdateTypeConverterFactory(),
			new TaskModeConverterFactory(),
			new TaskStatusConverterFactory(),
			new TaskTypeConverterFactory(),
			new WorkflowStageStatusConverterFactory(),
			new ResourceEngagementStatusConverterFactory()
		};

		private static readonly IDictionary<ConversionType, IConverterFactory> _factoryMap = _factories.ToDictionary((IConverterFactory factory) => factory.ConvType);

		private IDictionary<ConversionType, IConverter> _converters = new Dictionary<ConversionType, IConverter>();

		private TextConverter _conv;

		private ResourceCache _rc;

		public static Type GetSystemType(ConversionType type)
		{
			if (!_factoryMap.TryGetValue(type, out var value))
			{
				return null;
			}
			return value.SystemType;
		}

		public ConverterCollection(TextConverter conv, ResourceCache rc)
		{
			_conv = conv;
			_rc = rc;
		}

		public IConverter GetConverter(ConversionType convType)
		{
			IConverter value = null;
			if (!_converters.TryGetValue(convType, out value) && _factoryMap.TryGetValue(convType, out var value2))
			{
				IConverter converter = (_converters[convType] = value2.CreateConverter(_conv, _rc));
				value = converter;
			}
			return value;
		}
	}

	public const int MonthsPerQuarter = 3;

	public const int WeeksPerYear = 52;

	public bool DiscardZeroWorkValue;

	private static readonly string resourceAssemblyName = "Microsoft.Office.Project.Shared.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static ResourceCache rc;

	private static Calendar gregorianCalendar = new GregorianCalendar();

	private ConverterCollection converters;

	private readonly DurationLabelsTable durationLabelsTable;

	private readonly CostConverter costConverter;

	private readonly CostRateConverter costRateConverter;

	private readonly DateConverter dateConverter;

	private readonly DateRangeConverter dateRangeConverter;

	private readonly DurationConverter durationConverter;

	private readonly LinkConverter linkConverter;

	private readonly NumberConverter numberConverter;

	private readonly PercentConverter percentConverter;

	private readonly ResourceNamesConverter resourceNamesConverter;

	private readonly StringConverter stringConverter;

	private readonly TimeConverter timeConverter;

	private readonly UnitsConverter unitsConverter;

	private readonly WorkConverter workConverter;

	private readonly WorkRateConverter workRateConverter;

	private readonly YesNoConverter yesNoConverter;

	private NumberFormatInfo numberFormat;

	private DateTimeFormatInfo dateTimeFormat;

	private string errorText = "";

	private string estimatedSymbol = "?";

	private string estimatedSymbolAlt = "?";

	private bool zeroIsPlural = true;

	private bool zeroPointOneIsPlural = true;

	private bool zeroPointBlahIsPlural = true;

	private bool blahPointBlahIsPlural = true;

	private char rateSeparator = '/';

	private bool spaceBeforeLabel = true;

	private string weekSymbol = "W";

	private string invalidDate = "NA";

	private static string lastCurrencyCode = "xxx";

	private static string lastCurrencySymbol = null;

	private string lcidNotSupported = "The specified LCID is not supported.";

	private TextConverterConfiguration _configuration;

	internal string LCIDNotSupported => lcidNotSupported;

	public TextConverterConfiguration Configuration
	{
		get
		{
			return _configuration;
		}
		set
		{
			if (_configuration != null)
			{
				_configuration.CurrencyChanged -= NotifyCurrencyChanged;
			}
			_configuration = value;
			_configuration.CurrencyChanged += NotifyCurrencyChanged;
			if (!string.IsNullOrEmpty(_configuration.CurrencyCode))
			{
				NotifyCurrencyChanged();
			}
		}
	}

	public CultureInfo LanguageCulture { get; private set; }

	public CultureInfo LocaleCulture { get; private set; }

	public string UnitsFormat => rc.GetString("TEXTCONV_UNITS_FORMAT", this);

	public bool LossOfPrecisionIsError
	{
		get
		{
			return Configuration.LossOfPrecisionIsError;
		}
		set
		{
			Configuration.LossOfPrecisionIsError = value;
		}
	}

	public TextConversionStatus Status { get; private set; }

	public CostConverter Cost
	{
		get
		{
			if (string.IsNullOrEmpty(Configuration.CurrencyCode))
			{
				throw new FormatException("Currency has not been set for CostConverter");
			}
			return costConverter;
		}
	}

	public CostRateConverter CostRate
	{
		get
		{
			if (string.IsNullOrEmpty(Configuration.CurrencyCode))
			{
				throw new FormatException("Currency has not been set for CostRateConverter");
			}
			return costRateConverter;
		}
	}

	public DateConverter Date => dateConverter;

	public DateRangeConverter DateRange => dateRangeConverter;

	public DurationConverter Duration => durationConverter;

	public LinkConverter Link => linkConverter;

	public NumberConverter Number => numberConverter;

	public PercentConverter Percent => percentConverter;

	public ResourceNamesConverter ResourceNames => resourceNamesConverter;

	public StringConverter String => stringConverter;

	public TimeConverter Time => timeConverter;

	public UnitsConverter Units => unitsConverter;

	public WorkConverter Work => workConverter;

	public WorkRateConverter WorkRate => workRateConverter;

	public YesNoConverter YesNo => yesNoConverter;

	public DurationLabelsTable DurationLabelsTable => durationLabelsTable;

	public char RateSeparator => rateSeparator;

	public string EstimatedSymbol => estimatedSymbol;

	public string EstimatedSymbolAlternate => estimatedSymbolAlt;

	public string WeekSymbol => weekSymbol;

	public string InvalidDate => invalidDate;

	public NumberFormatInfo NumberFormat => numberFormat ?? LocaleCulture.NumberFormat;

	public DateTimeFormatInfo DateFormat
	{
		get
		{
			if (dateTimeFormat == null)
			{
				dateTimeFormat = (DateTimeFormatInfo)LocaleCulture.DateTimeFormat.Clone();
				dateTimeFormat.Calendar = gregorianCalendar;
			}
			return dateTimeFormat;
		}
	}

	public int MinutesPerDay
	{
		get
		{
			return Configuration.MinutesPerDay;
		}
		set
		{
			if (!IsMinutesPerDayValid(value))
			{
				throw new InvalidDataException();
			}
			Configuration.MinutesPerDay = value;
		}
	}

	public int MinutesPerWeek
	{
		get
		{
			return Configuration.MinutesPerWeek;
		}
		set
		{
			if (!IsMinutesPerWeekValid(value))
			{
				throw new InvalidDataException();
			}
			Configuration.MinutesPerWeek = value;
		}
	}

	public int DaysPerMonth
	{
		get
		{
			return Configuration.DaysPerMonth;
		}
		set
		{
			if (!IsDaysPerMonthValid(value))
			{
				throw new InvalidDataException();
			}
			Configuration.DaysPerMonth = value;
		}
	}

	public bool SpaceBeforeLabel => spaceBeforeLabel;

	public string ErrorText => errorText;

	public TextConverter(ITextConvCultureProvider cultureProvider)
	{
		if (cultureProvider == null || cultureProvider.LanguageCulture == null || cultureProvider.LocaleCulture == null)
		{
			throw new ArgumentNullException("cultureProvider");
		}
		LanguageCulture = cultureProvider.LanguageCulture;
		LocaleCulture = cultureProvider.LocaleCulture;
		Configuration = new TextConverterConfiguration();
		EnsureResourceCacheLoaded();
		converters = new ConverterCollection(this, rc);
		durationLabelsTable = new DurationLabelsTable(this, rc);
		costConverter = new CostConverter(this);
		costRateConverter = new CostRateConverter(this);
		dateConverter = new DateConverter(this);
		dateRangeConverter = new DateRangeConverter(this);
		durationConverter = new DurationConverter(this);
		linkConverter = new LinkConverter(this, rc);
		numberConverter = new NumberConverter(this);
		percentConverter = new PercentConverter(this);
		resourceNamesConverter = new ResourceNamesConverter(this);
		stringConverter = new StringConverter(this);
		timeConverter = new TimeConverter(this);
		unitsConverter = new UnitsConverter(this);
		workConverter = new WorkConverter(this);
		workRateConverter = new WorkRateConverter(this);
		yesNoConverter = new YesNoConverter(this, rc);
		LoadResources();
	}

	public void SetCurrency(string currencyCode)
	{
		Configuration.CurrencyCode = currencyCode;
	}

	private void NotifyCurrencyChanged()
	{
		if (!IsCurrencyCodeValid(Configuration.CurrencyCode))
		{
			throw new InvalidOperationException("Invalid Currency Code.");
		}
		if (numberFormat == null)
		{
			numberFormat = (NumberFormatInfo)LocaleCulture.NumberFormat.Clone();
		}
		numberFormat.CurrencySymbol = CurrencySymbolFromCurrencyCode(Configuration.CurrencyCode);
	}

	public static string CurrencySymbolFromCurrencyCode(string currencyCode)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(currencyCode))
		{
			if (currencyCode.Equals(lastCurrencyCode, StringComparison.OrdinalIgnoreCase))
			{
				return lastCurrencySymbol;
			}
			text = CurrencySymbolFromCurrencyCodeViaDotNet(currencyCode);
			if (!string.IsNullOrEmpty(text))
			{
				lastCurrencySymbol = text;
				lastCurrencyCode = currencyCode;
			}
		}
		return text;
	}

	private static string CurrencySymbolFromCurrencyCodeViaDotNet(string currencyCode)
	{
		if (RegionInfo.CurrentRegion.ISOCurrencySymbol.Equals(currencyCode, StringComparison.OrdinalIgnoreCase))
		{
			return RegionInfo.CurrentRegion.CurrencySymbol.Normalize(NormalizationForm.FormKD);
		}
		CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
		foreach (CultureInfo cultureInfo in cultures)
		{
			RegionInfo regionInfo = new RegionInfo(cultureInfo.Name);
			if (regionInfo.ISOCurrencySymbol.Equals(currencyCode, StringComparison.OrdinalIgnoreCase))
			{
				return regionInfo.CurrencySymbol.Normalize(NormalizationForm.FormKD);
			}
		}
		return string.Empty;
	}

	public static string CurrencyCodeFromCurrencySymbol(string currencySymbol)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(currencySymbol))
		{
			if (currencySymbol.Equals(lastCurrencySymbol, StringComparison.OrdinalIgnoreCase))
			{
				return lastCurrencySymbol;
			}
			text = CurrencyCodeFromCurrencySymbolViaDotNet(currencySymbol);
			if (!string.IsNullOrEmpty(text))
			{
				lastCurrencySymbol = text;
				lastCurrencyCode = currencySymbol;
			}
		}
		return text;
	}

	private static string CurrencyCodeFromCurrencySymbolViaDotNet(string currencySymbol)
	{
		CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
		foreach (CultureInfo cultureInfo in cultures)
		{
			RegionInfo regionInfo = new RegionInfo(cultureInfo.Name);
			if (regionInfo.CurrencySymbol.Equals(currencySymbol, StringComparison.OrdinalIgnoreCase))
			{
				return regionInfo.ISOCurrencySymbol.Normalize(NormalizationForm.FormKD);
			}
		}
		return string.Empty;
	}

	public IDictionary<int, string> GetLookupTableEntries(ConversionType convType)
	{
		if (!(converters.GetConverter(convType) is LookupTableConverter lookupTableConverter))
		{
			return null;
		}
		return lookupTableConverter.LookupTable;
	}

	public static bool IsMinutesPerDayValid(int value)
	{
		if (value > 0)
		{
			return value <= DurationConverter.MinutesPerDay;
		}
		return false;
	}

	public static bool IsMinutesPerWeekValid(int value)
	{
		if (value > 0)
		{
			return value <= 7 * DurationConverter.MinutesPerDay;
		}
		return false;
	}

	public static bool IsDaysPerMonthValid(int value)
	{
		if (value > 0)
		{
			return value <= 31;
		}
		return false;
	}

	public bool IsCurrencyCodeValid(string value)
	{
		return !string.IsNullOrEmpty(CurrencySymbolFromCurrencyCode(value));
	}

	public bool IsCurrencySymbolValid(string value)
	{
		return !string.IsNullOrEmpty(CurrencyCodeFromCurrencySymbol(value));
	}

	public object Parse(ConversionType type, string s)
	{
		return ParseCore(type, s);
	}

	private object ParseCore(ConversionType type, string s)
	{
		Status = TextConversionStatus.Success;
		IConverter converter = converters.GetConverter(type);
		if (converter != null)
		{
			return converter.Parse(s);
		}
		switch (type)
		{
		case ConversionType.Cost:
			return Cost.Parse(s);
		case ConversionType.CostRate:
			return CostRate.Parse(s);
		case ConversionType.Date:
			return dateConverter.Parse(s, MissingTimeAction.DefaultStart);
		case ConversionType.UTCDate:
		{
			DateTime dateTime = dateConverter.Parse(s, MissingTimeAction.DefaultStart);
			return dateTime - TimeSpan.FromTicks(Configuration.UtcOffsetTicks);
		}
		case ConversionType.Duration:
		case ConversionType.ElapsedDuration:
			return durationConverter.Parse(s);
		case ConversionType.FinishDate:
			return dateConverter.Parse(s, MissingTimeAction.DefaultFinish);
		case ConversionType.Priority:
		case ConversionType.Number:
		case ConversionType.Double:
		case ConversionType.Long:
			return numberConverter.Parse(s);
		case ConversionType.Percent:
		case ConversionType.PercentWithDecimals:
			return percentConverter.Parse(s);
		case ConversionType.StartDate:
			return dateConverter.Parse(s, MissingTimeAction.DefaultStart);
		case ConversionType.String:
			return stringConverter.Parse(s);
		case ConversionType.Time:
			return timeConverter.Parse(s);
		case ConversionType.Units:
			return unitsConverter.Parse(s);
		case ConversionType.Work:
			return workConverter.Parse(s);
		case ConversionType.WorkRate:
			return workRateConverter.Parse(s);
		case ConversionType.BOOL:
		case ConversionType.YesNo:
			return yesNoConverter.Parse(s);
		default:
			throw new ArgumentException("Invalid ConversionType.", "type");
		}
	}

	public bool TryParse(ConversionType type, string s, out object result)
	{
		return IsSuccess(TryParseCore(type, s, out result));
	}

	public bool TryParse(ConversionType type, string s, out object result, out string localizedErrorMessage)
	{
		bool flag = IsSuccess(TryParseCore(type, s, out result));
		if (!flag)
		{
			EnsureResourceCacheLoaded();
			switch (type)
			{
			case ConversionType.String:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_STRING", this);
				break;
			case ConversionType.Percent:
			case ConversionType.PercentWithDecimals:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_PERCENT", this);
				break;
			case ConversionType.Date:
			case ConversionType.FinishDate:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_DATE", this);
				break;
			case ConversionType.Duration:
			case ConversionType.Work:
			case ConversionType.ElapsedDuration:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_DURATION", this);
				break;
			case ConversionType.Cost:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_COST", this);
				break;
			case ConversionType.Number:
			case ConversionType.Double:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_NUMBER", this);
				break;
			case ConversionType.BOOL:
			case ConversionType.YesNo:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_YESNO", this);
				break;
			case ConversionType.WorkRate:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_WORKRATE", this);
				break;
			case ConversionType.CostRate:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_COSTRATE", this);
				break;
			case ConversionType.Units:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_UNIT", this);
				break;
			case ConversionType.Time:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_TIME", this);
				break;
			default:
				localizedErrorMessage = rc.GetString("TEXTCONV_ERR_INVALID_VALUE", this);
				break;
			}
		}
		else
		{
			localizedErrorMessage = "";
		}
		return flag;
	}

	public TextConversionStatus TryParseReturnStatus(ConversionType type, string s, out object result)
	{
		return TryParseCore(type, s, out result);
	}

	private TextConversionStatus TryParseCore(ConversionType type, string s, out object result)
	{
		Status = TextConversionStatus.Success;
		IConverter converter = converters.GetConverter(type);
		if (converter != null)
		{
			Status = converter.TryParseReturnStatus(s, out result);
		}
		else
		{
			switch (type)
			{
			case ConversionType.Cost:
			{
				Status = Cost.TryParseReturnStatus(s, out var result15);
				result = result15;
				break;
			}
			case ConversionType.CostRate:
			{
				Status = CostRate.TryParseReturnStatus(s, out var result14);
				result = result14;
				break;
			}
			case ConversionType.Date:
			case ConversionType.StartDate:
			{
				Status = dateConverter.TryParseReturnStatus(s, MissingTimeAction.DefaultStart, out var result13);
				result = result13;
				break;
			}
			case ConversionType.FinishDate:
			{
				Status = dateConverter.TryParseReturnStatus(s, MissingTimeAction.DefaultFinish, out var result12);
				result = result12;
				break;
			}
			case ConversionType.UTCDate:
			{
				Status = dateConverter.TryParseReturnStatus(s, MissingTimeAction.None, out var result11);
				result = result11 - TimeSpan.FromTicks(Configuration.UtcOffsetTicks);
				break;
			}
			case ConversionType.Duration:
			case ConversionType.ElapsedDuration:
			{
				Status = durationConverter.TryParseReturnStatus(s, out var result10);
				result = result10;
				break;
			}
			case ConversionType.Priority:
			case ConversionType.Number:
			case ConversionType.Double:
			case ConversionType.Long:
			{
				Status = numberConverter.TryParseReturnStatus(s, out var result9);
				result = result9;
				break;
			}
			case ConversionType.Percent:
			case ConversionType.PercentWithDecimals:
			{
				Status = percentConverter.TryParseReturnStatus(s, out var result8);
				result = result8;
				break;
			}
			case ConversionType.String:
			{
				Status = stringConverter.TryParseReturnStatus(s, out var result7);
				result = result7;
				break;
			}
			case ConversionType.Time:
			{
				Status = timeConverter.TryParseReturnStatus(s, out var result6);
				result = result6;
				break;
			}
			case ConversionType.Units:
			{
				Status = unitsConverter.TryParseReturnStatus(s, out var result5);
				result = result5;
				break;
			}
			case ConversionType.Work:
			{
				Status = workConverter.TryParseReturnStatus(s, out var result4);
				result = result4;
				break;
			}
			case ConversionType.WorkRate:
			{
				Status = workRateConverter.TryParseReturnStatus(s, out var result3);
				result = result3;
				break;
			}
			case ConversionType.BOOL:
			case ConversionType.YesNo:
			{
				Status = yesNoConverter.TryParseReturnStatus(s, out var result2);
				result = result2;
				break;
			}
			default:
				result = null;
				Status = TextConversionStatus.InvalidConversionType;
				SetStatus(Status, throwOnFatalError: false);
				break;
			}
		}
		return Status;
	}

	public string ToString(ConversionType type, int formatType, object value)
	{
		return ToStringCore(type, formatType, value);
	}

	public string ToString(ConversionType type, object value)
	{
		return ToStringCore(type, -1, value);
	}

	private string ToStringCore(ConversionType type, int formatType, object value)
	{
		Status = TextConversionStatus.Success;
		bool flag = formatType != -1;
		EnsureValidFormatType(type, ref formatType);
		if (value == null)
		{
			return string.Empty;
		}
		IConverter converter = converters.GetConverter(type);
		if (converter != null)
		{
			return converter.Format(value, formatType);
		}
		switch (type)
		{
		case ConversionType.Cost:
			return Cost.ToString(value);
		case ConversionType.CostRate:
			if (!flag)
			{
				return CostRate.ToString(value);
			}
			return CostRate.ToString(value, (WorkFormatType)formatType);
		case ConversionType.Date:
		case ConversionType.FinishDate:
		case ConversionType.StartDate:
			if (!flag)
			{
				return dateConverter.ToString(value);
			}
			return dateConverter.ToString(value, (DateFormatType)formatType);
		case ConversionType.FinishDateRoundedDown:
		{
			DateFormatType dateFormatType = (flag ? ((DateFormatType)formatType) : dateConverter.DefaultFormat);
			DateTime dateTime = dateConverter.ParseOrConvertDateTimeValue(value);
			if (dateFormatType == DateFormatType.LongDate || dateFormatType == DateFormatType.MonthDay || dateFormatType == DateFormatType.ShortDate || dateFormatType == DateFormatType.WeekdayDayMonth || dateFormatType == DateFormatType.YearMonth)
			{
				dateTime = ((dateTime == dateTime.Date) ? dateTime.Date.AddDays(-1.0) : dateTime);
			}
			return dateConverter.ToString(dateTime, dateFormatType);
		}
		case ConversionType.UTCDate:
		{
			DateTime dateTime2 = dateConverter.ParseOrConvertDateTimeValue(value).Add(TimeSpan.FromTicks(Configuration.UtcOffsetTicks));
			if (!flag)
			{
				return dateConverter.ToString(dateTime2);
			}
			return dateConverter.ToString(dateTime2, (DateFormatType)formatType);
		}
		case ConversionType.Duration:
		case ConversionType.ElapsedDuration:
			if (!flag)
			{
				return durationConverter.ToString(value);
			}
			return durationConverter.ToString(value, (DurationFormatType)formatType);
		case ConversionType.Priority:
		case ConversionType.Number:
		case ConversionType.Double:
		case ConversionType.Long:
			return numberConverter.ToString(value);
		case ConversionType.Percent:
		case ConversionType.PercentWithDecimals:
			return percentConverter.ToString(value);
		case ConversionType.String:
			return stringConverter.ToString(value);
		case ConversionType.Time:
			return timeConverter.ToString(value);
		case ConversionType.Units:
			if (!flag)
			{
				return unitsConverter.ToString(value);
			}
			return unitsConverter.ToString(value, (DurationFormatType)formatType);
		case ConversionType.Work:
			if (!flag)
			{
				return workConverter.ToString(value);
			}
			return workConverter.ToString(value, (WorkFormatType)formatType);
		case ConversionType.WorkRate:
			if (!flag)
			{
				return workRateConverter.ToString(value);
			}
			return workRateConverter.ToString(value, (WorkRateFormatType)formatType);
		case ConversionType.BOOL:
		case ConversionType.YesNo:
			return yesNoConverter.ToString(value);
		default:
			throw new ArgumentException("Invalid ConversionType.", "type");
		}
	}

	public static bool IsConvTypeSupported(ConversionType type)
	{
		switch (type)
		{
		case ConversionType.Priority:
		case ConversionType.ConstraintType:
		case ConversionType.Date:
		case ConversionType.Percent:
		case ConversionType.Duration:
		case ConversionType.Work:
		case ConversionType.Cost:
		case ConversionType.WorkRate:
		case ConversionType.CostRate:
		case ConversionType.Units:
		case ConversionType.Accrual:
		case ConversionType.ContourType:
		case ConversionType.Number:
		case ConversionType.BOOL:
		case ConversionType.YesNo:
		case ConversionType.Double:
		case ConversionType.String:
		case ConversionType.Time:
		case ConversionType.Long:
		case ConversionType.Link:
		case ConversionType.FinishDate:
		case ConversionType.ElapsedDuration:
		case ConversionType.TaskType:
		case ConversionType.ResourceType:
		case ConversionType.ProjectType:
		case ConversionType.StatusUpdateType:
		case ConversionType.TaskStatus:
		case ConversionType.EVMETH:
		case ConversionType.BookingType:
		case ConversionType.StartDate:
		case ConversionType.TaskMode:
		case ConversionType.WorflowStageStatus:
		case ConversionType.CommittedDecisionResult:
		case ConversionType.CostRateTable:
		case ConversionType.PercentWithDecimals:
		case ConversionType.CoreResourceType:
		case ConversionType.EngagementStatus:
		case ConversionType.FinishDateRoundedDown:
		case ConversionType.UTCDate:
			return true;
		default:
			return false;
		}
	}

	public bool AppendUnits(double value, WorkRateFormatType type, bool omitSpace, ref string result)
	{
		bool flag = true;
		DurationFormatType type2 = DurationFormatType.Days;
		switch (type)
		{
		case WorkRateFormatType.DaysPerWeek:
			type2 = DurationFormatType.Days;
			break;
		case WorkRateFormatType.HoursPerDay:
			type2 = DurationFormatType.Hours;
			break;
		case WorkRateFormatType.HoursPerWeek:
			type2 = DurationFormatType.Hours;
			break;
		default:
			flag = false;
			break;
		}
		flag = AppendUnits(value, type2, omitSpace, ref result);
		result += rateSeparator;
		switch (type)
		{
		case WorkRateFormatType.DaysPerWeek:
			type2 = DurationFormatType.Weeks;
			break;
		case WorkRateFormatType.HoursPerDay:
			type2 = DurationFormatType.Days;
			break;
		case WorkRateFormatType.HoursPerWeek:
			type2 = DurationFormatType.Weeks;
			break;
		default:
			flag = false;
			break;
		}
		return flag & AppendUnits(1.0, type2, omitSpace, ref result);
	}

	public bool AppendUnits(double value, DurationFormatType type, bool omitSpace, ref string result)
	{
		if (type != DurationFormatType.None)
		{
			bool flag = false;
			bool pluralLabel = IsPlural(value, result);
			if (flag && spaceBeforeLabel && !omitSpace)
			{
				result += ' ';
			}
			DurationLabels durationLabels = durationLabelsTable.Find(initializeIfNotFound: true);
			if (durationLabels == null)
			{
				return false;
			}
			result += durationLabels.FindDurationSymbol(type, pluralLabel, flag);
		}
		return true;
	}

	public bool IsPlural(double value, string s)
	{
		bool plural = false;
		if (IsPluralReal(value, out plural))
		{
			return plural;
		}
		IsPluralString(s, out plural);
		return plural;
	}

	public static Type GetSystemType(ConversionType convType)
	{
		Type type = ConverterCollection.GetSystemType(convType);
		if (type == null)
		{
			switch (convType)
			{
			case ConversionType.UID:
			case ConversionType.Guid:
				type = typeof(Guid);
				break;
			case ConversionType.Priority:
			case ConversionType.ConstraintType:
			case ConversionType.Percent:
			case ConversionType.Duration:
			case ConversionType.Time:
			case ConversionType.Long:
			case ConversionType.ExternalID:
				type = typeof(int);
				break;
			case ConversionType.Date:
			case ConversionType.FinishDate:
			case ConversionType.StartDate:
			case ConversionType.FinishDateRoundedDown:
			case ConversionType.UTCDate:
				type = typeof(DateTime);
				break;
			case ConversionType.DurationOffset:
			case ConversionType.Work:
			case ConversionType.Cost:
			case ConversionType.WorkRate:
			case ConversionType.CostRate:
			case ConversionType.Units:
			case ConversionType.Number:
			case ConversionType.Double:
			case ConversionType.Word:
			case ConversionType.ElapsedDuration:
			case ConversionType.PercentWithDecimals:
				type = typeof(double);
				break;
			case ConversionType.Accrual:
			case ConversionType.ContourType:
			case ConversionType.ResourceType:
			case ConversionType.ProjectType:
			case ConversionType.StatusUpdateType:
			case ConversionType.TaskStatus:
			case ConversionType.EVMETH:
			case ConversionType.TaskMode:
			case ConversionType.WorflowStageStatus:
			case ConversionType.CommittedDecisionResult:
				type = typeof(short);
				break;
			case ConversionType.BOOL:
			case ConversionType.YesNo:
				type = typeof(bool);
				break;
			case ConversionType.String:
			case ConversionType.TimeLabel:
			case ConversionType.Rtf:
			case ConversionType.HyperlinkFriendlyName:
			case ConversionType.HyperlinkLocation:
			case ConversionType.HyperlinkHRef:
				type = typeof(string);
				break;
			case ConversionType.Link:
				type = typeof(ITaskLink);
				break;
			}
		}
		return type;
	}

	public static bool ConversionTypeUsesLocaleCulture(ConversionType convType)
	{
		switch (convType)
		{
		case ConversionType.Priority:
		case ConversionType.Date:
		case ConversionType.Percent:
		case ConversionType.Duration:
		case ConversionType.Work:
		case ConversionType.Cost:
		case ConversionType.WorkRate:
		case ConversionType.CostRate:
		case ConversionType.Units:
		case ConversionType.Number:
		case ConversionType.Double:
		case ConversionType.Word:
		case ConversionType.Time:
		case ConversionType.Long:
		case ConversionType.FinishDate:
		case ConversionType.ElapsedDuration:
		case ConversionType.StartDate:
		case ConversionType.PercentWithDecimals:
			return true;
		default:
			return false;
		}
	}

	internal void SetStatus(TextConversionStatus status, bool throwOnFatalError)
	{
		Status = status;
		if (throwOnFatalError && IsFatalError(status))
		{
			throw new FormatException("Fatal text conversion error: " + status);
		}
	}

	public bool IsSuccess(TextConversionStatus status)
	{
		return status switch
		{
			TextConversionStatus.Success => true, 
			TextConversionStatus.LossOfPrecision => !Configuration.LossOfPrecisionIsError, 
			_ => false, 
		};
	}

	private static bool IsFatalError(TextConversionStatus status)
	{
		switch (status)
		{
		case TextConversionStatus.LCIDNotSupported:
		case TextConversionStatus.ParseFailure:
		case TextConversionStatus.InvalidConversionType:
			return true;
		default:
			return false;
		}
	}

	private bool IsPluralReal(double value, out bool plural)
	{
		plural = false;
		if (value == 1.0)
		{
			plural = false;
		}
		else if (value == 0.0)
		{
			plural = zeroIsPlural;
		}
		else if (Math.Truncate(value) == value)
		{
			plural = true;
		}
		else if (value == 0.1)
		{
			plural = zeroPointOneIsPlural;
		}
		else if (value < 1.0)
		{
			plural = zeroPointBlahIsPlural;
		}
		else
		{
			plural = blahPointBlahIsPlural;
		}
		return true;
	}

	private void IsPluralString(string s, out bool plural)
	{
		if (double.TryParse(s, NumberStyles.Number, numberFormat, out var result))
		{
			IsPluralReal(result, out plural);
		}
		else
		{
			plural = false;
		}
	}

	private void EnsureValidFormatType(ConversionType type, ref int formatType)
	{
		if (formatType == -1)
		{
			switch (type)
			{
			case ConversionType.CostRate:
				formatType = (int)costRateConverter.DefaultFormat;
				break;
			case ConversionType.Date:
			case ConversionType.Time:
			case ConversionType.FinishDate:
			case ConversionType.StartDate:
			case ConversionType.FinishDateRoundedDown:
			case ConversionType.UTCDate:
				formatType = (int)dateConverter.DefaultFormat;
				break;
			case ConversionType.Duration:
			case ConversionType.ElapsedDuration:
				formatType = (int)durationConverter.DefaultFormat;
				break;
			case ConversionType.Units:
				formatType = (int)unitsConverter.DefaultFormat;
				break;
			case ConversionType.Work:
				formatType = (int)workConverter.DefaultFormat;
				break;
			case ConversionType.WorkRate:
				formatType = (int)workRateConverter.DefaultFormat;
				break;
			}
		}
	}

	private ResourceCache EnsureResourceCacheLoaded()
	{
		if (rc == null)
		{
			rc = new ResourceCache(new ResourceManager("Microsoft.Office.Project.Conversion.TextConverterResources", Assembly.Load(new AssemblyName(resourceAssemblyName))));
		}
		return rc;
	}

	private void LoadResources()
	{
		EnsureResourceCacheLoaded();
		if (bool.TryParse(rc.GetString("IDS_SPACEBEFORELABEL", this), out spaceBeforeLabel) && bool.TryParse(rc.GetString("IDS_ISZEROPLURAL", this), out zeroIsPlural) && bool.TryParse(rc.GetString("IDS_ISZEROPOINTONEPLURAL", this), out zeroPointOneIsPlural) && bool.TryParse(rc.GetString("IDS_ISZEROPOINTBLAHPLURAL", this), out zeroPointBlahIsPlural) && bool.TryParse(rc.GetString("IDS_ISBLAHPOINTBLAHPLURAL", this), out blahPointBlahIsPlural) && bool.TryParse(rc.GetString("IDS_DURATIONBEFOREESTIMATED", this), out var result))
		{
			durationConverter.ShowDurationBeforeEstimated = result;
			if (bool.TryParse(rc.GetString("IDS_SPACEBETWEENDURANDEST", this), out result))
			{
				durationConverter.SpaceBetweenDurationAndEstimated = result;
				estimatedSymbol = rc.GetString("IDS_DURESTIMATED", this);
				estimatedSymbolAlt = rc.GetString("IDS_DURESTIMATEDALT", this);
				rateSeparator = rc.GetString("IDS_RATESEPARATOR", this)[0];
				dateRangeConverter.Separator = rc.GetString("IDS_DATERANGESEPARATOR", this);
			}
		}
	}
}
