using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RegionalSettings", ServerTypeId = "84c424a9-a1d6-46ba-8398-c46257ecd25b", SampleUrl = "{apiroot}/web/RegionalSettings")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPRegionalSettings
{
	private static SPVolatileCache<uint, SPLanguage> s_serverLanguageCache = new SPVolatileCache<uint, SPLanguage>();

	private static SPReaderWriterLock s_tzKeyNameLock = new SPReaderWriterLock("TimeZoneKeyNameToTzid");

	private static Dictionary<string, ushort> s_timeZoneConversionCache;

	private static readonly Guid TimeAdjustmentKillSwitch = new Guid("1703371C-FF07-47CE-B5D8-F570D91433B0");

	private static readonly Guid s_guidSupportNewTimeSeparator = new Guid("A47C03AF-0A2E-41A3-8612-3C5391B14F0A");

	private static readonly Guid s_guidLimitToLocale = new Guid("A47C03AF-0A2E-41A3-8612-3C5391B14F0A");

	private SPWeb m_web;

	private int m_lcid;

	private ushort m_nTimeZoneID;

	private SPTimeZone m_TimeZone;

	private DateOptions m_DateOptions;

	private DateOptions m_UIDateOptions;

	private bool m_bTime24;

	private short m_nCalendarType;

	private short m_nAdjustHijriDays;

	private short m_nCollation;

	private uint m_lcidCollation;

	private CultureInfo m_ciCollation;

	private short m_nAltCalendarType;

	private bool m_bShowWeeks;

	private short m_nFirstWeekOfYear;

	private uint m_nFirstDayOfWeek;

	private short m_nWorkDays;

	private short m_nWorkDayStartHour = 8;

	private short m_nWorkDayEndHour = 17;

	private object[,] m_LocaleInfoObj;

	private int m_nLangAttributes;

	private int m_nUILangAttributes;

	private bool m_bIsRTL;

	private bool m_bIsUIRTL;

	private bool m_bIsEastAsia;

	private bool m_bLangAttribsInited;

	private bool m_bIsDirty;

	private bool m_bIsUserRegionalSetting;

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint LocaleId
	{
		get
		{
			return (uint)m_lcid;
		}
		set
		{
			if (IsValidLcid((int)value))
			{
				m_bIsDirty = true;
				m_lcid = (int)value;
				if (m_web != null && !m_bIsUserRegionalSetting)
				{
					m_web.SetWebLocaleId(m_lcid);
				}
			}
		}
	}

	[ClientCallableProperty]
	public SPTimeZone TimeZone
	{
		get
		{
			if (m_TimeZone == null)
			{
				m_TimeZone = new SPTimeZone(m_nTimeZoneID);
			}
			return m_TimeZone;
		}
		internal set
		{
			if (value == null)
			{
				m_nTimeZoneID = 0;
			}
			else
			{
				m_nTimeZoneID = value.ID;
			}
			m_bIsDirty = true;
		}
	}

	internal DateOptions DateOptions
	{
		get
		{
			if (m_DateOptions == null)
			{
				m_DateOptions = new DateOptions(LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)CalendarType, null, null, AdjustHijriDays.ToString(CultureInfo.InvariantCulture), null, null);
			}
			return m_DateOptions;
		}
	}

	internal DateOptions UIDateOptions
	{
		get
		{
			if (m_UIDateOptions == null)
			{
				m_UIDateOptions = new DateOptions(CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)CalendarType, null, null, AdjustHijriDays.ToString(CultureInfo.InvariantCulture), null, null);
			}
			return m_UIDateOptions;
		}
	}

	[ClientCallableProperty]
	public short CalendarType
	{
		get
		{
			return m_nCalendarType;
		}
		set
		{
			m_bIsDirty = true;
			m_nCalendarType = value;
		}
	}

	[ClientCallableProperty]
	public bool Time24
	{
		get
		{
			return m_bTime24;
		}
		set
		{
			m_bIsDirty = true;
			m_bTime24 = value;
		}
	}

	[ClientCallableProperty]
	public short AdjustHijriDays
	{
		get
		{
			return m_nAdjustHijriDays;
		}
		set
		{
			m_bIsDirty = true;
			m_nAdjustHijriDays = value;
		}
	}

	[ClientCallableProperty]
	public short Collation
	{
		get
		{
			return m_nCollation;
		}
		set
		{
			m_bIsDirty = true;
			m_nCollation = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
	public uint CollationLCID => m_lcidCollation;

	internal CultureInfo CollationCultureInfo
	{
		get
		{
			if (m_ciCollation == null)
			{
				m_ciCollation = new CultureInfo((int)m_lcidCollation);
			}
			return m_ciCollation;
		}
	}

	[ClientCallableProperty]
	public short AlternateCalendarType
	{
		get
		{
			return m_nAltCalendarType;
		}
		set
		{
			m_bIsDirty = true;
			m_nAltCalendarType = value;
		}
	}

	[ClientCallableProperty]
	public bool ShowWeeks
	{
		get
		{
			return m_bShowWeeks;
		}
		set
		{
			m_bIsDirty = true;
			m_bShowWeeks = value;
		}
	}

	[ClientCallableProperty]
	public short FirstWeekOfYear
	{
		get
		{
			return m_nFirstWeekOfYear;
		}
		set
		{
			if (value >= 0 && value <= 2)
			{
				m_bIsDirty = true;
				m_nFirstWeekOfYear = value;
				return;
			}
			throw new ArgumentException("FirstWeekOfYearOutOfRange");
		}
	}

	[ClientCallableProperty]
	public short WorkDays
	{
		get
		{
			return m_nWorkDays;
		}
		set
		{
			m_bIsDirty = true;
			m_nWorkDays = value;
		}
	}

	[ClientCallableProperty]
	public short WorkDayStartHour
	{
		get
		{
			return CheckConvertWorkDayHour(m_nWorkDayStartHour);
		}
		set
		{
			m_bIsDirty = true;
			m_nWorkDayStartHour = CheckConvertWorkDayHour(value);
		}
	}

	[ClientCallableProperty]
	public short WorkDayEndHour
	{
		get
		{
			return CheckConvertWorkDayHour(m_nWorkDayEndHour);
		}
		set
		{
			m_bIsDirty = true;
			m_nWorkDayEndHour = CheckConvertWorkDayHour(value);
		}
	}

	[ClientCallableProperty]
	public string AM => GetLocaleInfo(40);

	[ClientCallableProperty]
	public string PM => GetLocaleInfo(41);

	[ClientCallableProperty]
	public string DateSeparator => GetLocaleInfo(29);

	[ClientCallableProperty]
	public string TimeSeparator
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_guidSupportNewTimeSeparator, "09/26/2018", "Support new TimeSeparator ."))
			{
				string text = GetLocaleInfo(30);
				if ((SPKillSwitch.IsActivated(s_guidLimitToLocale, "09/26/2018", "Support new TimeSeparator .") || m_lcid == 1035 || m_lcid == 1044 || m_lcid == 6170 || m_lcid == 9242 || m_lcid == 11290) && text == "." && text == DateSeparator)
				{
					text = ":";
				}
				return text;
			}
			return GetLocaleInfo(30);
		}
	}

	[ClientCallableProperty]
	public string DecimalSeparator => GetLocaleInfo(14);

	[ClientCallableProperty]
	public string ThousandSeparator => GetLocaleInfo(15);

	[ClientCallableProperty]
	public string ListSeparator => GetLocaleInfo(12);

	[ClientCallableProperty]
	public string DigitGrouping => GetLocaleInfo(16);

	[ClientCallableProperty]
	public string PositiveSign => GetLocaleInfo(80);

	[ClientCallableProperty]
	public string NegativeSign => GetLocaleInfo(81);

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint NegNumberMode => Convert.ToUInt16(GetLocaleInfo(4112));

	[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
	public uint DateFormat => Convert.ToUInt16(GetLocaleInfo(33));

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint FirstDayOfWeek
	{
		get
		{
			if (m_nFirstDayOfWeek < 0 || m_nFirstDayOfWeek > 6)
			{
				m_nFirstDayOfWeek = (uint)((Convert.ToInt16(GetLocaleInfo(4108), CultureInfo.InvariantCulture) + 1) % 7);
			}
			return m_nFirstDayOfWeek;
		}
		set
		{
			if (value >= 0 && value <= 6)
			{
				m_bIsDirty = true;
				m_nFirstDayOfWeek = value;
				return;
			}
			throw new ArgumentException("FirstDayOfWeekOutOfRange");
		}
	}

	[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
	public uint TimeMarkerPosition => Convert.ToUInt16(GetLocaleInfo(4101));

	[ClientCallableProperty]
	public SPLanguageCollection InstalledLanguages => SPLanguageSettings.GetInstalledLanguages(m_web.Request, m_web.Url, m_web.Site.CompatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);

	[Obsolete("Use SPLanguageSettings::GetGlobalInstalledLanguages instead")]
	[SubsetCallableIncludeObsoleteMember]
	public static SPLanguageCollection GlobalInstalledLanguages => SPLanguageSettings.GetGlobalInstalledLanguages(SPUtility.ContextCompatibilityLevel);

	public static SPLanguage GlobalServerLanguage
	{
		get
		{
			using SPRequestAny sPRequestAny = SPFarm.RequestAny;
			return GetServerLanguage(sPRequestAny.Request, null, 0u);
		}
	}

	public static SPTimeZoneCollection GlobalTimeZones
	{
		get
		{
			object[,] regionalOptions;
			using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
			{
				regionalOptions = GetRegionalOptions(sPRequestAny.Request, null, SPRegionalSettingsType.TimeZones, 0u);
			}
			return new SPTimeZoneCollection(regionalOptions);
		}
	}

	public SPLanguage ServerLanguage => GetServerLanguage(m_web.Request, m_web.Url, m_web.Language);

	[ClientCallableProperty]
	public SPTimeZoneCollection TimeZones
	{
		get
		{
			object[,] regionalOptions = GetRegionalOptions(m_web, SPRegionalSettingsType.TimeZones, 0u);
			return new SPTimeZoneCollection(regionalOptions);
		}
	}

	public SPLocaleCollection Locales
	{
		get
		{
			object[,] regionalOptions = GetRegionalOptions(m_web, SPRegionalSettingsType.Locales, 0u);
			return new SPLocaleCollection(regionalOptions);
		}
	}

	[ClientCallableProperty]
	public bool IsRightToLeft
	{
		get
		{
			InitLanguageAttributes();
			return m_bIsRTL;
		}
	}

	[ClientCallableProperty]
	public bool IsUIRightToLeft
	{
		get
		{
			InitLanguageAttributes();
			return m_bIsUIRTL;
		}
	}

	[ClientCallableProperty]
	public bool IsEastAsia
	{
		get
		{
			InitLanguageAttributes();
			return m_bIsEastAsia;
		}
	}

	internal bool IsDirty
	{
		get
		{
			if (!m_bIsDirty)
			{
				if (m_TimeZone != null)
				{
					return m_TimeZone.ID != m_nTimeZoneID;
				}
				return false;
			}
			return true;
		}
		set
		{
			m_bIsDirty = value;
			if (!value && m_TimeZone != null)
			{
				m_nTimeZoneID = m_TimeZone.ID;
			}
		}
	}

	internal bool IsUserRegionalSetting
	{
		get
		{
			return m_bIsUserRegionalSetting;
		}
		set
		{
			m_bIsUserRegionalSetting = value;
		}
	}

	internal SPRegionalSettings(SPWeb web, int lcid, ushort nTimeZoneID, bool bTime24, short nCalType, short nAdjHijriDays, short nCollation, uint lcidCollation, short nAltCalType, bool nShowWeeks, short nFirstWeekOfYear, uint nFirstDayOfWeek, short nWorkDays, short nWorkDayStartHour, short nWorkDayEndHour, bool bIsUserRegionalSetting)
	{
		m_web = web;
		m_lcid = lcid;
		m_nTimeZoneID = nTimeZoneID;
		m_bTime24 = bTime24;
		m_nCalendarType = nCalType;
		m_nAdjustHijriDays = nAdjHijriDays;
		m_nCollation = nCollation;
		m_lcidCollation = lcidCollation;
		m_nAltCalendarType = nAltCalType;
		m_bShowWeeks = nShowWeeks;
		m_nFirstWeekOfYear = nFirstWeekOfYear;
		m_nFirstDayOfWeek = nFirstDayOfWeek;
		m_nWorkDays = nWorkDays;
		m_nWorkDayStartHour = nWorkDayStartHour;
		m_nWorkDayEndHour = nWorkDayEndHour;
		m_bIsUserRegionalSetting = bIsUserRegionalSetting;
	}

	public SPRegionalSettings(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		m_web = web;
		m_lcid = (int)web.RegionalSettings.LocaleId;
		m_nTimeZoneID = web.RegionalSettings.TimeZone.ID;
		m_bTime24 = web.RegionalSettings.Time24;
		m_nCalendarType = web.RegionalSettings.CalendarType;
		m_nAdjustHijriDays = web.RegionalSettings.AdjustHijriDays;
		m_nCollation = web.RegionalSettings.Collation;
		m_lcidCollation = web.RegionalSettings.CollationLCID;
		m_nAltCalendarType = web.RegionalSettings.AlternateCalendarType;
		m_bShowWeeks = web.RegionalSettings.ShowWeeks;
		m_nFirstWeekOfYear = web.RegionalSettings.FirstWeekOfYear;
		m_nFirstDayOfWeek = web.RegionalSettings.FirstDayOfWeek;
		m_nWorkDays = web.RegionalSettings.WorkDays;
		m_nWorkDayStartHour = web.RegionalSettings.WorkDayStartHour;
		m_nWorkDayEndHour = web.RegionalSettings.WorkDayEndHour;
		m_bIsDirty = true;
	}

	public SPRegionalSettings(SPWeb web, bool bIsUserRegionalSetting)
		: this(web)
	{
		m_bIsUserRegionalSetting = bIsUserRegionalSetting;
	}

	[ClientCallable]
	internal void Update()
	{
		m_web.Update();
	}

	private static bool IsValidLcid(int lcid)
	{
		CultureInfo cultureInfo = null;
		try
		{
			cultureInfo = CultureInfo.GetCultureInfo(lcid);
		}
		catch
		{
			ULS.SendTraceTag(22369434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LCID value is invalid and should be ignored: {0}", lcid);
		}
		return cultureInfo != null;
	}

	private short CheckConvertWorkDayHour(short nWorkDayHour)
	{
		if (!SPKillSwitch.IsActivated(TimeAdjustmentKillSwitch, "3/15/2016", "TimeAdjustmentKillSitch") && nWorkDayHour > 0 && nWorkDayHour < 24)
		{
			ULS.SendTraceTag(18404429u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WorkDayStartHour value is invalid and will be converted to minutes: {0}.", nWorkDayHour);
			nWorkDayHour *= 60;
		}
		return nWorkDayHour;
	}

	internal void SetCollationLCID(uint lcidCollation)
	{
		m_lcidCollation = lcidCollation;
	}

	private string GetLocaleInfo(ushort LCType)
	{
		if (m_LocaleInfoObj == null)
		{
			m_LocaleInfoObj = (object[,])m_web.Request.ListRegionalOptions(3u, 50u, m_web.Site.CompatibilityLevel, m_web.Url);
		}
		int length = m_LocaleInfoObj.GetLength(1);
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			if (Convert.ToUInt16(m_LocaleInfoObj[0, i], CultureInfo.InvariantCulture) == LCType)
			{
				num = i;
				break;
			}
		}
		return (string)m_LocaleInfoObj[1, num];
	}

	internal object[,] GetCurrencyList()
	{
		return (object[,])m_web.Request.ListRegionalOptions(4u, 0u, m_web.Site.CompatibilityLevel, m_web.Url);
	}

	internal static SPLanguage GetServerLanguage(SPRequest req, string url, uint language)
	{
		SPLanguage sPLanguage = s_serverLanguageCache[language];
		if (sPLanguage == null)
		{
			object[,] array = (object[,])req.ListRegionalOptions(2u, 3u, 15, url);
			int lcid = Convert.ToInt32(array[0, 0], CultureInfo.InvariantCulture);
			string name = Convert.ToString(array[1, 0], CultureInfo.InvariantCulture);
			string pbstrLanguageTag = null;
			req.GetLanguageTag((uint)lcid, out pbstrLanguageTag);
			sPLanguage = new SPLanguage(lcid, name, pbstrLanguageTag);
			s_serverLanguageCache[language] = sPLanguage;
		}
		return sPLanguage;
	}

	public int GetDefaultCollation(int lcid)
	{
		object[,] regionalOptions = GetRegionalOptions(m_web, SPRegionalSettingsType.Collations, (uint)lcid);
		return Convert.ToInt32(regionalOptions[0, 0], CultureInfo.InvariantCulture);
	}

	public bool GetDefaultTime24(uint lcid)
	{
		m_web.Request.GetLanguageAttributes(lcid, out var plValue);
		if ((plValue & 1) == 0)
		{
			return false;
		}
		return true;
	}

	internal static bool GetDefaultTime24Static(uint lcid)
	{
		int plValue;
		using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
		{
			sPRequestAny.Request.GetLanguageAttributes(lcid, out plValue);
		}
		if ((plValue & 1) == 0)
		{
			return false;
		}
		return true;
	}

	public int GetDefaultCalendarType(int localeId)
	{
		object[,] regionalOptions = GetRegionalOptions(m_web, SPRegionalSettingsType.CalendarType, (uint)localeId);
		return Convert.ToInt32(regionalOptions[0, 0], CultureInfo.InvariantCulture);
	}

	public static ushort GetTimeZoneIDByKeyName(string keyName)
	{
		if (s_timeZoneConversionCache == null)
		{
			using (s_tzKeyNameLock.AcquireWriterLock())
			{
				if (s_timeZoneConversionCache == null)
				{
					SPTimeZoneCollection globalTimeZones = GlobalTimeZones;
					Dictionary<string, ushort> dictionary = new Dictionary<string, ushort>(globalTimeZones.Count);
					foreach (SPTimeZone item in globalTimeZones)
					{
						if (!string.IsNullOrEmpty(item.KeyName))
						{
							dictionary[item.KeyName] = item.ID;
						}
					}
					s_timeZoneConversionCache = dictionary;
				}
			}
		}
		return s_timeZoneConversionCache[keyName];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
	public ushort GetTimeZoneID(SPTimeZoneInformation tzi)
	{
		int[] array = new int[3];
		ushort[] array2 = new ushort[8];
		ushort[] array3 = new ushort[8];
		array[0] = tzi.Bias;
		array[1] = tzi.StandardBias;
		array[2] = tzi.DaylightBias;
		array2[0] = tzi.StandardDate.Year;
		array2[1] = tzi.StandardDate.Month;
		array2[2] = tzi.StandardDate.DayOfWeek;
		array2[3] = tzi.StandardDate.Day;
		array2[4] = tzi.StandardDate.Hour;
		array2[5] = tzi.StandardDate.Minute;
		array2[6] = tzi.StandardDate.Second;
		array2[7] = tzi.StandardDate.Milliseconds;
		array3[0] = tzi.DaylightDate.Year;
		array3[1] = tzi.DaylightDate.Month;
		array3[2] = tzi.DaylightDate.DayOfWeek;
		array3[3] = tzi.DaylightDate.Day;
		array3[4] = tzi.DaylightDate.Hour;
		array3[5] = tzi.DaylightDate.Minute;
		array3[6] = tzi.DaylightDate.Second;
		array3[7] = tzi.DaylightDate.Milliseconds;
		ushort pwTimeZoneID = ushort.MaxValue;
		object pvarBias = array;
		object pvarStandardDate = array2;
		object pvarDaylightDate = array3;
		string pbstrDescription = null;
		m_web.Request.GetTimeZoneInfo((int)m_web.Language, ref pwTimeZoneID, ref pvarBias, ref pvarStandardDate, ref pvarDaylightDate, out pbstrDescription, out pbstrDescription);
		return pwTimeZoneID;
	}

	internal static object[,] GetLocaleInfo(SPWeb web)
	{
		return GetRegionalOptions(web, SPRegionalSettingsType.Locales, 50u);
	}

	private int GetLanguageAttributes(uint lcid)
	{
		m_web.Request.GetLanguageAttributes(lcid, out var plValue);
		return plValue;
	}

	private void InitLanguageAttributes()
	{
		if (!m_bLangAttribsInited)
		{
			m_nLangAttributes = GetLanguageAttributes((uint)m_web.Locale.LCID);
			m_bIsRTL = (((m_nLangAttributes & 2) != 0) ? true : false);
			m_bIsEastAsia = (((m_nLangAttributes & 4) != 0) ? true : false);
			m_nUILangAttributes = ((m_web.Language == (uint)m_web.Locale.LCID) ? m_nLangAttributes : GetLanguageAttributes(m_web.Language));
			m_bIsUIRTL = (((m_nUILangAttributes & 2) != 0) ? true : false);
			m_bLangAttribsInited = true;
		}
	}

	private static object[,] GetRegionalOptions(SPWeb web, SPRegionalSettingsType dwType, uint dwOption)
	{
		return (object[,])web.Request.ListRegionalOptions((uint)dwType, dwOption, web.Site.CompatibilityLevel, web.Url);
	}

	internal static object[,] GetRegionalOptions(SPRequest req, string url, SPRegionalSettingsType dwType, uint dwOption)
	{
		return (object[,])req.ListRegionalOptions((uint)dwType, dwOption, 0, url);
	}

	public static bool IsRightToLeftLocale(int LocaleId)
	{
		if (LocaleId != 1025)
		{
			return LocaleId == 1037;
		}
		return true;
	}
}
