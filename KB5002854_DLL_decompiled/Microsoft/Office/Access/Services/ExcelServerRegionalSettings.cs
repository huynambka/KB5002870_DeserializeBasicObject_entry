using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class ExcelServerRegionalSettings : ICloneable
{
	private const int PartCount = 3;

	private const int UICulturePartIndex = 0;

	private const int DataCulturePartIndex = 1;

	private const int TimeZonePartIndex = 2;

	private const int DatePartCount = 4;

	private const int TimePartCount = 4;

	private const int DatePartRequiredLength = 13;

	private const int TimePartRequiredLength = 13;

	private const int SystemTimeRequiredLength = 27;

	private const string SystemTimeFormatSpecification = "{0:0000}-{1:00}-{2:00}-{3:00}T{4:00}:{5:00}:{6:00}:{7:0000}";

	private const string TimeZoneDelimiter = "#";

	private const int TimeZonePartCount = 5;

	private const string BiasFormatSpecification = "+0000;-0000;+0000";

	private const string TimeZoneFormatSpecification = "{0:+0000;-0000;+0000}#{1}#{2:+0000;-0000;+0000}#{3}#{4:+0000;-0000;+0000}";

	private const int TimeZoneRequiredLength = 73;

	private const string BlankTemplateFileName = "excel12.xlsx";

	internal static readonly TimeZoneInformation UtcTimeZone = default(TimeZoneInformation);

	private static SortedList<string, int> s_installedUICultures;

	private static LocalDataStoreSlot s_threadSlot = Thread.AllocateDataSlot();

	private CultureInfo m_uiCulture;

	private CultureInfo m_dataCulture;

	private TimeZoneInformation m_timeZone;

	internal static ExcelServerRegionalSettings Current
	{
		get
		{
			ExcelServerRegionalSettings excelServerRegionalSettings = CurrentTlsSettings;
			if (excelServerRegionalSettings == null)
			{
				excelServerRegionalSettings = (Current = new ExcelServerRegionalSettings(Thread.CurrentThread.CurrentUICulture, Thread.CurrentThread.CurrentCulture, UtcTimeZone));
			}
			return excelServerRegionalSettings;
		}
		set
		{
			ExceptionHelper.VerifyArgumentNonNull(value, "Current");
			ExceptionHelper.VerifyArgumentNonNull(value.DataCulture, "Current.DataCulture");
			ExceptionHelper.VerifyArgumentNonNull(value.UICulture, "Current.UICulture");
			ExceptionHelper.VerifyArgumentNonNull(value.TimeZone, "Current.TimeZone");
			CurrentTlsSettings = value;
		}
	}

	internal static CultureInfo CurrentDataCulture
	{
		get
		{
			return Current.DataCulture;
		}
		set
		{
			ExceptionHelper.VerifyArgumentNonNull(value, "CurrentDataCulture");
			if (!Current.DataCulture.Equals(value) || !Thread.CurrentThread.CurrentCulture.Equals(value))
			{
				Current.DataCulture = value;
				Thread.CurrentThread.CurrentCulture = value;
				SafeNativeMethods.SetThreadLocale((uint)value.LCID);
				try
				{
					ULS.SendTraceTag(75996u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.CurrentDataCulture: Set the current thread's data culture to LCID {0} '{1}' ({2}).", value.LCID, value.Name, value.EnglishName);
				}
				catch (OutOfMemoryException)
				{
				}
			}
		}
	}

	internal static TimeZoneInformation CurrentTimeZone
	{
		get
		{
			return Current.TimeZone;
		}
		set
		{
			ExceptionHelper.VerifyArgumentNonNull(value, "CurrentTimeZone");
			if (!CurrentTimeZone.Equals(value))
			{
				Current.TimeZone = value;
				try
				{
					ULS.SendTraceTag(75997u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.CurrentTimeZone: Set the current thread's time zone to {0}.", TimeZoneInformationToString(value));
				}
				catch (OutOfMemoryException)
				{
				}
			}
		}
	}

	internal static CultureInfo CurrentUICulture
	{
		get
		{
			return Current.UICulture;
		}
		set
		{
			ExceptionHelper.VerifyArgumentNonNull(value, "CurrentUICulture");
			if (!Current.UICulture.Equals(value) || !Thread.CurrentThread.CurrentUICulture.Equals(value))
			{
				Current.UICulture = value;
				Thread.CurrentThread.CurrentUICulture = value;
				try
				{
					ULS.SendTraceTag(75998u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.CurrentUICulture: Set the current thread's UI culture to LCID {0} '{1}' ({2}).", value.LCID, value.Name, value.EnglishName);
				}
				catch (OutOfMemoryException)
				{
				}
			}
		}
	}

	internal CultureInfo DataCulture
	{
		get
		{
			return m_dataCulture;
		}
		private set
		{
			m_dataCulture = value;
		}
	}

	internal TimeZoneInformation TimeZone
	{
		get
		{
			return m_timeZone;
		}
		private set
		{
			m_timeZone = value;
		}
	}

	internal CultureInfo UICulture
	{
		get
		{
			return m_uiCulture;
		}
		private set
		{
			m_uiCulture = value;
		}
	}

	private static SortedList<string, int> InstalledUICultures
	{
		get
		{
			if (s_installedUICultures == null)
			{
				s_installedUICultures = ApplicationHost.SessionHost.GetInstalledUICultures();
			}
			return s_installedUICultures;
		}
	}

	private static ExcelServerRegionalSettings CurrentTlsSettings
	{
		get
		{
			object data = Thread.GetData(s_threadSlot);
			ExcelServerRegionalSettings excelServerRegionalSettings = data as ExcelServerRegionalSettings;
			if (data != null)
			{
				try
				{
					HelperMethods.SendWatsonOnInvalidAssertionTag(0u, UlsInformation.CalculationServer, excelServerRegionalSettings != null, "ExcelServerRegionalSettings.get_Current: The thread's slot contents is not an ExcelServerRegionalSettings object. It is of type " + data.GetType().AssemblyQualifiedName);
				}
				catch (OutOfMemoryException)
				{
				}
			}
			return excelServerRegionalSettings;
		}
		set
		{
			Thread.SetData(s_threadSlot, value);
			if (value != null)
			{
				CurrentUICulture = value.UICulture;
				CurrentDataCulture = value.DataCulture;
				CurrentTimeZone = value.TimeZone;
			}
		}
	}

	internal ExcelServerRegionalSettings(CultureInfo uiCulture, CultureInfo dataCulture, TimeZoneInformation timeZone)
	{
		m_uiCulture = uiCulture;
		m_dataCulture = dataCulture;
		m_timeZone = timeZone;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is ExcelServerRegionalSettings excelServerRegionalSettings))
		{
			return false;
		}
		if (UICulture.Equals(excelServerRegionalSettings.UICulture) && DataCulture.Equals(excelServerRegionalSettings.DataCulture))
		{
			return TimeZone.Equals(excelServerRegionalSettings.TimeZone);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = UICulture.GetHashCode();
		if (!UICulture.Equals(DataCulture))
		{
			num ^= DataCulture.GetHashCode();
		}
		return num ^ TimeZone.GetHashCode();
	}

	public override string ToString()
	{
		string[] elementsToEncode = new string[3]
		{
			UICulture.Name,
			DataCulture.Name,
			TimeZoneInformationToString(TimeZone)
		};
		return HelperMethods.LengthEncodeStrings(elementsToEncode);
	}

	internal static CultureLogState SafeSetCurrentCultures(string uiCultureTag, string dataCultureTag)
	{
		if (string.IsNullOrEmpty(uiCultureTag))
		{
			throw new ArgumentException("invalid culture name", "uiCultureTag");
		}
		if (string.IsNullOrEmpty(dataCultureTag))
		{
			throw new ArgumentException("invalid culture name", "dataCultureTag");
		}
		CultureLogState result = new CultureLogState();
		CurrentUICulture = new CultureInfo(uiCultureTag);
		CurrentDataCulture = new CultureInfo(dataCultureTag);
		return result;
	}

	internal static CultureLogState SafeSetCurrentCulturesAndTimeZone(string uiCultureTag, string dataCultureTag, string timeZoneSerialization)
	{
		CultureLogState result = SafeSetCurrentCultures(uiCultureTag, dataCultureTag);
		if (!TryParseTimeZoneInformation(timeZoneSerialization, out var result2))
		{
			throw ExceptionHelper.NewArgumentException("The time zone was not serialized correctly.", "timeZoneSerialization");
		}
		CurrentTimeZone = result2;
		return result;
	}

	internal static CultureLogState SafeSetCurrentCulturesFromFrontEnd(string uiCultureTag, string dataCultureTag)
	{
		ExceptionHelper.VerifyStringArgumentValid(dataCultureTag, "dataCultureTag");
		CultureLogState cultureLogState = SafeSetCurrentUICultureFromFrontEnd(uiCultureTag);
		if (TryGetCultureInfo(dataCultureTag, out var cultureInfo))
		{
			CurrentDataCulture = cultureInfo;
		}
		else
		{
			CultureMessageItem item = new CultureMessageItem(dataCultureTag, CurrentDataCulture.Name, ULSEvent.eventAccSrvUnsupportedDataCulture_ssss, AccessServerMessageId.InternalError);
			cultureLogState.AddItem(item);
		}
		return cultureLogState;
	}

	internal static CultureLogState SafeSetCurrentUICultureFromFrontEnd(string uiCultureTag)
	{
		ExceptionHelper.VerifyStringArgumentValid(uiCultureTag, "uiCultureTag");
		CultureMessageItem cultureMessageItem = SafeSetCurrentUICulture(uiCultureTag, useOleo: false);
		CultureLogState cultureLogState = new CultureLogState();
		if (cultureMessageItem != null)
		{
			cultureLogState.AddItem(cultureMessageItem);
		}
		return cultureLogState;
	}

	internal static string TimeZoneInformationToString(TimeZoneInformation timeZoneInformation)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:+0000;-0000;+0000}#{1}#{2:+0000;-0000;+0000}#{3}#{4:+0000;-0000;+0000}", timeZoneInformation.Bias, SystemTimeToString(timeZoneInformation.StandardDate), timeZoneInformation.StandardBias, SystemTimeToString(timeZoneInformation.DaylightDate), timeZoneInformation.DaylightBias);
	}

	internal static void SynchronizeThreadCulturesToCurrent()
	{
		Current = Current;
	}

	internal static bool TryParse(string s, out ExcelServerRegionalSettings result)
	{
		result = null;
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		if (!HelperMethods.TryDecodeLengthEncodedString(s, allowEmpty: false, 3, out var decodedElements))
		{
			return false;
		}
		if (!TryGetCultureInfo(decodedElements[0], out var cultureInfo) || !TryGetCultureInfo(decodedElements[1], out var cultureInfo2))
		{
			return false;
		}
		if (!TryParseTimeZoneInformation(decodedElements[2], out var result2))
		{
			return false;
		}
		result = new ExcelServerRegionalSettings(cultureInfo, cultureInfo2, result2);
		return true;
	}

	internal static bool TryParseTimeZoneInformation(string s, out TimeZoneInformation result)
	{
		result = UtcTimeZone;
		ExceptionHelper.VerifyStringArgumentValid(s, "s");
		if (s.Length != 73)
		{
			return false;
		}
		string[] array = s.Split(new string[1] { "#" }, StringSplitOptions.None);
		if (array.Length != 5)
		{
			return false;
		}
		if (!int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			return false;
		}
		if (!TryParseSystemTime(array[1], out var result3))
		{
			return false;
		}
		if (!int.TryParse(array[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4))
		{
			return false;
		}
		if (!TryParseSystemTime(array[3], out var result5))
		{
			return false;
		}
		if (!int.TryParse(array[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result6))
		{
			return false;
		}
		result = new TimeZoneInformation(result2, result3, result4, result5, result6);
		return true;
	}

	internal static void VerifyThreadCultures(string expectedUICultureTag, string expectedDataCultureTag)
	{
		ExceptionHelper.VerifyStringArgumentValid(expectedUICultureTag, "expectedUICultureTag");
		ExceptionHelper.VerifyStringArgumentValid(expectedDataCultureTag, "expectedDataCultureTag");
		string name = Thread.CurrentThread.CurrentUICulture.Name;
		string name2 = Thread.CurrentThread.CurrentCulture.Name;
		string name3 = CurrentUICulture.Name;
		string name4 = CurrentDataCulture.Name;
		bool flag = CurrentUICulture.Equals(Thread.CurrentThread.CurrentUICulture) && CurrentDataCulture.Equals(Thread.CurrentThread.CurrentCulture);
		if (!name3.Equals(expectedUICultureTag, StringComparison.OrdinalIgnoreCase) || !name4.Equals(expectedDataCultureTag, StringComparison.OrdinalIgnoreCase))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "One or more of the thread cultures has not been set properly: (CurrentUICulture={0} and should be {1}; CurrentCulture={2} and should be {3}).", name3, expectedUICultureTag, name4, expectedDataCultureTag);
			HelperMethods.SendWatsonOnInvalidAssertionTag(0u, UlsInformation.CalculationServer, assertion: false, "ExcelServerRegionalSettings.VerifyThreadCultures: " + text);
			throw new InvalidOperationException(text);
		}
		if (!flag)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "One or more of the thread cultures has been changed by an external call: (Thread.CurrentThread.CurrentUICulture={0} and should be {1}; Thread.CurrentThread.CurrentCulture={2} and should be {3}). This usually indicates that a call on the ECS to the SharePoint OM changed the thread cultures. The cultures will be restored to their expected values.", name, name3, name2, name4);
			ULS.SendTraceTag(75999u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerRegionalSettings.VerifyThreadCultures: {0}", text2);
			SynchronizeThreadCulturesToCurrent();
		}
	}

	internal static void WriteToLogs(CultureLogState logState, string sessionId, string userName)
	{
		ExceptionHelper.VerifyArgumentNonNull(logState, "logState");
		ExceptionHelper.VerifyStringArgumentValid(userName, "userName");
		foreach (CultureMessageItem item in logState)
		{
			if (item.UlsEventId.Id == ULSEvent.eventAccSrvUnsupportedUICulture_ssss.Id)
			{
				ULSEvent.eventAccSrvUnsupportedUICulture_ssss.Send(item.UnsupportedCultureTag, item.FallbackCultureTag, sessionId, userName);
			}
			else if (item.UlsEventId.Id == ULSEvent.eventAccSrvUnsupportedDataCulture_ssss.Id)
			{
				ULSEvent.eventAccSrvUnsupportedDataCulture_ssss.Send(item.UnsupportedCultureTag, item.FallbackCultureTag, sessionId, userName);
			}
			else if (item.UlsEventId.Id == ULSEvent.eventAccSrvPartiallySupportedDataCulture_s.Id)
			{
				ULSEvent.eventAccSrvPartiallySupportedDataCulture_s.Send(item.UnsupportedCultureTag);
			}
		}
	}

	internal static ExcelServerRegionalSettings Detach()
	{
		ExcelServerRegionalSettings currentTlsSettings = CurrentTlsSettings;
		CurrentTlsSettings = null;
		return currentTlsSettings;
	}

	internal static void Attach(ExcelServerRegionalSettings settings)
	{
		CurrentTlsSettings = settings;
	}

	internal static bool TryGetCultureInfo(int lcid, out CultureInfo cultureInfo)
	{
		cultureInfo = null;
		try
		{
			cultureInfo = CultureInfo.GetCultureInfo(lcid);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(76001u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.TryGetCultureInfo: {0} is not an acceptable .NET LCID.", lcid);
		}
		return cultureInfo != null;
	}

	internal static bool IsDataCulturePartiallySupported(out CultureInfo cultureInfo, out string oleoCultureTag)
	{
		oleoCultureTag = "en-US";
		cultureInfo = new CultureInfo(oleoCultureTag);
		return false;
	}

	internal static bool TryGetCultureInfo(string cultureTag, out CultureInfo cultureInfo)
	{
		cultureInfo = null;
		try
		{
			cultureInfo = PseudoCultureInfo.GetCultureInfo(cultureTag);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(76002u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.TryGetCultureInfo: Culture tag '{0}' is not an acceptable .NET culture tag.", cultureTag);
		}
		return cultureInfo != null;
	}

	internal ExcelServerRegionalSettings Clone()
	{
		return new ExcelServerRegionalSettings(UICulture, DataCulture, TimeZone);
	}

	internal CultureLogState UnsafeSetUiCulture(string uiCultureTag)
	{
		CultureLogState cultureLogState = new CultureLogState();
		if (!TryGetCultureInfo(uiCultureTag, out var cultureInfo))
		{
			CultureMessageItem item = new CultureMessageItem(uiCultureTag, string.Empty, ULSEvent.eventAccSrvUnsupportedUICulture_ssss, AccessServerMessageId.InternalError);
			cultureLogState.AddItem(item);
		}
		else
		{
			UICulture = cultureInfo;
		}
		return cultureLogState;
	}

	private static string SystemTimeToString(SystemTime systemTime)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}-{2:00}-{3:00}T{4:00}:{5:00}:{6:00}:{7:0000}", systemTime.Year, systemTime.Month, systemTime.DayOfWeek, systemTime.Day, systemTime.Hour, systemTime.Minute, systemTime.Second, systemTime.Milliseconds);
	}

	private static bool TryParseSystemTime(string s, out SystemTime result)
	{
		result = default(SystemTime);
		ExceptionHelper.VerifyStringArgumentValid(s, "s");
		if (s.Length != 27)
		{
			return false;
		}
		int num = s.IndexOf('T');
		if (num < 0 || num != 13)
		{
			return false;
		}
		string text = s.Substring(0, 13);
		string text2 = s.Substring(num + 1);
		string[] array = text.Split('-');
		string[] array2 = text2.Split(':');
		if (array.Length != 4 || array2.Length != 4)
		{
			return false;
		}
		ushort[] array3 = new ushort[array.Length];
		ushort[] array4 = new ushort[array2.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (!ushort.TryParse(array[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out array3[i]))
			{
				return false;
			}
		}
		for (int j = 0; j < array2.Length; j++)
		{
			if (!ushort.TryParse(array2[j], NumberStyles.Integer, CultureInfo.InvariantCulture, out array4[j]))
			{
				return false;
			}
		}
		result = default(SystemTime);
		result.Year = array3[0];
		result.Month = array3[1];
		result.DayOfWeek = array3[2];
		result.Day = array3[3];
		result.Hour = array4[0];
		result.Minute = array4[1];
		result.Second = array4[2];
		result.Milliseconds = array4[3];
		return true;
	}

	private static CultureMessageItem SafeSetCurrentUICulture(string cultureTag, bool useOleo)
	{
		CultureInfo cultureInfo = null;
		CultureMessageItem result = null;
		bool flag = false;
		if (!IsUICultureSupported(cultureTag, out cultureInfo) && useOleo)
		{
			flag = true;
		}
		if (cultureInfo == null)
		{
			flag = true;
			SortedList<string, int> installedUICultures = InstalledUICultures;
			string text = ((installedUICultures == null || installedUICultures.Count == 0) ? Thread.CurrentThread.CurrentUICulture.Name : installedUICultures.Keys[0]);
			if (!TryGetCultureInfo(text, out cultureInfo))
			{
				cultureInfo = Thread.CurrentThread.CurrentUICulture;
				ULS.SendTraceTag(77831u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerRegionalSettings.SafeSetCurrentUICulture: Culture '{0}' is not a .NET culture, but it's in our list of supported UI cultures. Falling back to the current thread culture '{1}'.", text, cultureInfo.Name);
			}
			ULS.SendTraceTag(77832u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerRegionalSettings.SafeSetCurrentUICulture: Performed our own fallback outside of OLEO. Requested culture = {0}; Fallback culture = {1}", cultureTag, cultureInfo.Name);
		}
		if (flag)
		{
			result = new CultureMessageItem(cultureTag, cultureInfo.Name, ULSEvent.eventAccSrvUnsupportedUICulture_ssss, AccessServerMessageId.InternalError);
		}
		CurrentUICulture = cultureInfo;
		return result;
	}

	private static bool IsUICultureSupported(string cultureTag, out CultureInfo cultureInfo)
	{
		ExceptionHelper.VerifyStringArgumentValid(cultureTag, "cultureTag");
		if (TryGetCultureInfo(cultureTag, out var cultureInfo2))
		{
			foreach (string key in InstalledUICultures.Keys)
			{
				if (TryGetCultureInfo(key, out var cultureInfo3) && (cultureInfo2.Name.Equals(cultureInfo3.Name, StringComparison.OrdinalIgnoreCase) || (cultureInfo2.Parent != null && cultureInfo2.Parent.Equals(cultureInfo3))))
				{
					cultureInfo = cultureInfo2;
					return true;
				}
			}
		}
		ULS.SendTraceTag(77834u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerRegionalSettings.IsUICultureSupported: Culture '{0}' is not supported", cultureTag);
		cultureInfo = null;
		return false;
	}
}
