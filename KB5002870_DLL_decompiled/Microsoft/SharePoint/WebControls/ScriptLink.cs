using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:ScriptLink runat=\"server\" />")]
public sealed class ScriptLink : SPControl
{
	private class OpenScriptReference : ScriptReference
	{
		public OpenScriptReference(ScriptReference reference)
		{
			base.Assembly = reference.Assembly;
			base.Name = reference.Name;
			base.Path = reference.Path;
			base.ResourceUICultures = reference.ResourceUICultures;
			base.ScriptMode = reference.ScriptMode;
		}

		public string GetUrl(ScriptManager scriptManager)
		{
			if (string.IsNullOrEmpty(base.Path))
			{
				return GetUrl(scriptManager, zip: true);
			}
			return scriptManager.ResolveClientUrl(base.Path);
		}
	}

	private enum LoadTimeLevel
	{
		Level1 = 0,
		Level2 = 1,
		Level3 = 2,
		Level4 = 3,
		Level5 = 4,
		Level6 = 5,
		Level7 = 8,
		Level8 = 9
	}

	internal class ScriptLinkInfo
	{
		private Control m_control;

		private string m_filename;

		private string m_sideBySideToken;

		private IEnumerable<string> m_sections;

		private bool m_localizable;

		private string m_language;

		private bool m_defer;

		private bool m_loadAfterUI;

		private string m_clientTag;

		private bool m_ignoreFileNotFound;

		private bool m_loadInlineLast;

		private bool m_onDemand;

		private string m_onDemandKey = string.Empty;

		private static Regex NonASCII = new Regex("[^\\u0000-\\u007F]", RegexOptions.Compiled);

		internal static readonly HashSet<string> MigratedCoreJSFiles = new HashSet<string>
		{
			"bform.js", "bpstd.js", "commonvalidation.js", "core.js", "ctp.js", "cvtp.js", "form.js", "groupboard.js", "ie50up.js", "ie55up.js",
			"imglib.js", "init.js", "menu.js", "non_ie.js", "ows.js", "owsbrows.js", "timecard.js", "xtp.js"
		};

		private static SPVolatileCache<string, string> s_debugJsFiles = new SPVolatileCache<string, string>("Debug JS File Cache");

		public Control Control => m_control;

		public string Key => GetKeyName(m_filename, m_localizable);

		public string Filename => m_filename;

		internal string SideBySideToken => m_sideBySideToken;

		public IEnumerable<string> Sections
		{
			get
			{
				if (m_sections != null)
				{
					return m_sections;
				}
				return new string[0];
			}
		}

		public bool Localizable => m_localizable;

		public string Language => m_language;

		public bool Defer
		{
			get
			{
				return m_defer;
			}
			set
			{
				m_defer = value;
			}
		}

		public bool LoadAfterUI
		{
			get
			{
				if (m_defer)
				{
					return true;
				}
				return m_loadAfterUI;
			}
			set
			{
				m_loadAfterUI = value;
			}
		}

		public string ClientTag
		{
			get
			{
				return m_clientTag;
			}
			set
			{
				m_clientTag = value;
			}
		}

		public bool IgnoreFileNotFound
		{
			get
			{
				return m_ignoreFileNotFound;
			}
			set
			{
				m_ignoreFileNotFound = value;
			}
		}

		public bool LoadInlineLast
		{
			get
			{
				return m_loadInlineLast;
			}
			set
			{
				m_loadInlineLast = value;
			}
		}

		public bool OnDemand
		{
			get
			{
				return m_onDemand;
			}
			set
			{
				m_onDemand = value;
			}
		}

		public string OnDemandKey
		{
			get
			{
				return m_onDemandKey;
			}
			set
			{
				m_onDemandKey = value;
			}
		}

		internal string AlternateName { get; set; }

		internal bool IncludedForExpFeature { get; set; }

		internal string ExpFeatureIdStr { get; set; }

		public ScriptLinkInfo(Control control, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool loadInlineLast = false, bool ignoreFileNotFound = false, string alternateName = null, bool includedForExpFeature = false, string expFeatureIdStr = null)
		{
			m_control = control;
			m_filename = ExtractFilename(name);
			m_sideBySideToken = SPUtility.SideBySideToken;
			m_localizable = localizable;
			m_defer = defer;
			m_loadAfterUI = loadAfterUI;
			m_language = language;
			m_loadInlineLast = loadInlineLast;
			m_ignoreFileNotFound = ignoreFileNotFound;
			AlternateName = ExtractFilename(alternateName);
			IncludedForExpFeature = includedForExpFeature;
			ExpFeatureIdStr = expFeatureIdStr;
			if (SPUtility.IsScriptResourceReference(name))
			{
				AddSections(ExtractSections(name));
			}
			AssertLocalizableCompatibility(name, localizable);
		}

		internal static string GetKeyName(string filename, bool localizable)
		{
			return filename.ToUpperInvariant() + localizable;
		}

		public void AddSections(IEnumerable<string> additionalSections)
		{
			if (SPUtility.IsScriptResourceReference(Filename) && additionalSections != null && additionalSections.Count() != 0)
			{
				m_sections = (Sections.Any() ? Sections.Union(additionalSections) : additionalSections.Distinct()).ToArray();
			}
		}

		public string ToScriptUrl(Page page)
		{
			bool useDebugJs = false;
			ScriptManager current = ScriptManager.GetCurrent(page);
			if (current != null && current.IsDebuggingEnabled && !string.Equals(Filename, "blank.js"))
			{
				useDebugJs = true;
			}
			return ToScriptUrl(useDebugJs);
		}

		public string ToScriptUrl(bool useDebugJs)
		{
			string text = Filename;
			if (!string.IsNullOrEmpty(AlternateName) && !string.IsNullOrEmpty(ExpFeatureIdStr) && ((!IncludedForExpFeature && !IsExpFeatureEnabled(ExpFeatureIdStr)) || (IncludedForExpFeature && IsExpFeatureEnabled(ExpFeatureIdStr))))
			{
				text = AlternateName;
			}
			string text2;
			if (SPUtility.IsScriptResourceReference(text))
			{
				text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeScriptResourceUrl(text + ((!Sections.Any()) ? string.Empty : ("?" + SPUtility.EnumerableToString(Sections, ","))), m_sideBySideToken), allowHashParameter: true);
				m_language = "javascript";
				if (!string.IsNullOrEmpty(text2) && -1 == text2.IndexOf("SCRIPTRESX.ASHX", StringComparison.OrdinalIgnoreCase))
				{
					text2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text2);
				}
			}
			else
			{
				bool localizable = Localizable;
				if (MigratedCoreJSFiles.Contains(text))
				{
					localizable = !SPUtility.IsCompatibilityLevel15Up;
				}
				if (useDebugJs)
				{
					text = GetDebugJsFileName(text, m_sideBySideToken, localizable);
					if (string.IsNullOrEmpty(text))
					{
						text = Filename;
					}
				}
				if (!SPUtility.IsAxdReference(text) && !text.Contains("?") && !NonASCII.IsMatch(text))
				{
					text = text.ToLowerInvariant();
				}
				if (text.StartsWith("~", StringComparison.OrdinalIgnoreCase))
				{
					text2 = SPHttpUtility.UrlPathEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text), allowHashParameter: false);
				}
				else
				{
					if (!IgnoreFileNotFound)
					{
						text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, SideBySideToken, localizable), allowHashParameter: true);
					}
					else
					{
						try
						{
							text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, SideBySideToken, localizable), allowHashParameter: true);
						}
						catch (SPException)
						{
							text2 = string.Empty;
						}
					}
					text2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text2);
				}
			}
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(ClientTag))
			{
				char value = ((text2.IndexOf('?') == -1) ? '?' : '&');
				StringBuilder stringBuilder = new StringBuilder(text2);
				stringBuilder.Append(value);
				stringBuilder.Append("ctag=");
				stringBuilder.Append(ClientTag);
				text2 = stringBuilder.ToString();
			}
			return text2;
		}

		public string ToScriptBlock(Page page)
		{
			string text = SPHttpUtility.HtmlUrlAttributeEncode(ToScriptUrl(page));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (OnDemand)
			{
				if (DeltaPage.IsStartPage)
				{
					return string.Empty;
				}
				return ToOnDemandBlock(page, bAddScriptTag: true);
			}
			string text2;
			if (!string.IsNullOrEmpty(Language))
			{
				text2 = "<script type=\"text/javascript\" src=\"" + text + "\"";
				return text2 + "></script>";
			}
			text2 = "<script src=\"" + text + "\"";
			return text2 + "></script>";
		}

		internal string ToOnDemandBlock(Page page, bool bAddScriptTag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (bAddScriptTag)
			{
				stringBuilder.Append("<script type=\"text/javascript\">");
			}
			string format = "RegisterSod(\"{0}\", \"{1}\");";
			stringBuilder.AppendFormat(format, OnDemandKey, SPHttpUtility.EcmaScriptStringLiteralEncode(ToScriptUrl(page)));
			RenderOnDemandDependency(page, stringBuilder, this);
			if (bAddScriptTag)
			{
				stringBuilder.Append("</script>");
			}
			return stringBuilder.ToString();
		}

		internal static string GetDebugJsFileName(string name, string sideBySideToken, bool localizable)
		{
			name = name.ToLowerInvariant();
			if (!name.EndsWith(".js"))
			{
				return null;
			}
			if (name.EndsWith(".debug.js"))
			{
				return null;
			}
			int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
			string key = contextCompatibilityLevel.ToString(CultureInfo.InvariantCulture) + "|" + name;
			string text = s_debugJsFiles[key];
			if (text == null)
			{
				text = CheckForDebugJsFile(name, sideBySideToken, localizable, contextCompatibilityLevel);
				if (text == null)
				{
					text = string.Empty;
				}
				s_debugJsFiles[key] = text;
			}
			return text;
		}

		private static string CheckForDebugJsFile(string name, string sideBySideToken, bool localizable, int contextCompatibilityLevel)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			string text = name.Substring(0, name.Length - 3) + ".debug.js";
			string text2 = SPUtility.GetVersionedGenericSetupPath("Template\\layouts", contextCompatibilityLevel) + "\\";
			if (!string.IsNullOrEmpty(sideBySideToken))
			{
				text2 = text2 + sideBySideToken + "\\";
			}
			if (localizable)
			{
				uint lCID = (uint)Thread.CurrentThread.CurrentUICulture.LCID;
				string fileFullName = text2 + lCID.ToString(CultureInfo.InvariantCulture) + "\\" + text;
				if (DoesFileExist(fileFullName))
				{
					return text;
				}
				if (contextWeb != null && (int)contextWeb.Language != lCID)
				{
					fileFullName = text2 + contextWeb.Language.ToString(CultureInfo.InvariantCulture) + "\\" + text;
					if (DoesFileExist(fileFullName))
					{
						return text;
					}
				}
			}
			else
			{
				string fileFullName = text2 + text;
				if (DoesFileExist(fileFullName))
				{
					return text;
				}
			}
			return null;
		}

		private static bool DoesFileExist(string fileFullName)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					return File.Exists(fileFullName);
				}
			}
			catch
			{
				throw;
			}
		}
	}

	private class ScriptDependentFile
	{
		public string Name;

		public bool Localized;

		public bool LoadDependency;

		internal bool IncludedForExpFeature;

		internal string ExpFeatureIdStr;

		public ScriptDependentFile(string name, bool localized, bool loadDependency)
		{
			Name = name;
			Localized = localized;
			LoadDependency = loadDependency;
		}

		internal ScriptDependentFile(string name, bool localized, bool loadDependency, bool includedForExpFeature, string expFeatureIdStr)
		{
			Name = name;
			Localized = localized;
			LoadDependency = loadDependency;
			IncludedForExpFeature = includedForExpFeature;
			ExpFeatureIdStr = expFeatureIdStr;
		}
	}

	private class ScriptDependency
	{
		public List<ScriptDependentFile> DependentFiles;

		public string OnDemandKey { get; set; }

		internal string AlternateName { get; set; }

		internal bool IncludedForExpFeature { get; set; }

		internal string ExpFeatureIdStr { get; set; }

		public ScriptDependency(List<ScriptDependentFile> depFiles)
		{
			DependentFiles = depFiles;
		}
	}

	[DataContract]
	private class SPClientGlobalizationCultureInfo
	{
		[DataContract]
		private class AjaxDotNetNumberFormat
		{
			[DataMember]
			public int CurrencyDecimalDigits;

			[DataMember]
			public string CurrencyDecimalSeparator;

			[DataMember]
			public bool IsReadOnly;

			[DataMember]
			public int[] CurrencyGroupSizes;

			[DataMember]
			public int[] NumberGroupSizes;

			[DataMember]
			public int[] PercentGroupSizes;

			[DataMember]
			public string CurrencyGroupSeparator;

			[DataMember]
			public string CurrencySymbol;

			[DataMember]
			public string NaNSymbol;

			[DataMember]
			public int CurrencyNegativePattern;

			[DataMember]
			public int NumberNegativePattern;

			[DataMember]
			public int PercentPositivePattern;

			[DataMember]
			public int PercentNegativePattern;

			[DataMember]
			public string NegativeInfinitySymbol;

			[DataMember]
			public string NegativeSign;

			[DataMember]
			public int NumberDecimalDigits;

			[DataMember]
			public string NumberDecimalSeparator;

			[DataMember]
			public string NumberGroupSeparator;

			[DataMember]
			public int CurrencyPositivePattern;

			[DataMember]
			public string PositiveInfinitySymbol;

			[DataMember]
			public string PositiveSign;

			[DataMember]
			public int PercentDecimalDigits;

			[DataMember]
			public string PercentDecimalSeparator;

			[DataMember]
			public string PercentGroupSeparator;

			[DataMember]
			public string PercentSymbol;

			[DataMember]
			public string PerMilleSymbol;

			[DataMember]
			public string[] NativeDigits;

			[DataMember]
			public int DigitSubstitution;

			public AjaxDotNetNumberFormat(NumberFormatInfo nfi)
			{
				CurrencyDecimalDigits = nfi.CurrencyDecimalDigits;
				CurrencyDecimalSeparator = nfi.CurrencyDecimalSeparator;
				IsReadOnly = nfi.IsReadOnly;
				CurrencyGroupSizes = nfi.CurrencyGroupSizes;
				NumberGroupSizes = nfi.NumberGroupSizes;
				PercentGroupSizes = nfi.PercentGroupSizes;
				CurrencyGroupSeparator = nfi.CurrencyGroupSeparator;
				CurrencySymbol = nfi.CurrencySymbol;
				NaNSymbol = nfi.NaNSymbol;
				CurrencyNegativePattern = nfi.CurrencyNegativePattern;
				NumberNegativePattern = nfi.NumberNegativePattern;
				PercentPositivePattern = nfi.PercentPositivePattern;
				PercentNegativePattern = nfi.PercentNegativePattern;
				NegativeInfinitySymbol = nfi.NegativeInfinitySymbol;
				NegativeSign = nfi.NegativeSign;
				NumberDecimalDigits = nfi.NumberDecimalDigits;
				NumberDecimalSeparator = nfi.NumberDecimalSeparator;
				NumberGroupSeparator = nfi.NumberGroupSeparator;
				CurrencyPositivePattern = nfi.CurrencyPositivePattern;
				PositiveInfinitySymbol = nfi.PositiveInfinitySymbol;
				PositiveSign = nfi.PositiveSign;
				PercentDecimalDigits = nfi.PercentDecimalDigits;
				PercentDecimalSeparator = nfi.PercentDecimalSeparator;
				PercentGroupSeparator = nfi.PercentGroupSeparator;
				PercentSymbol = nfi.PercentSymbol;
				PerMilleSymbol = nfi.PerMilleSymbol;
				NativeDigits = nfi.NativeDigits;
				DigitSubstitution = (int)nfi.DigitSubstitution;
			}
		}

		[DataContract]
		private class AjaxDotNetDateTimeFormat
		{
			[DataMember]
			public string AMDesignator;

			[DataMember]
			public AjaxDotNetCalendar Calendar;

			[DataMember]
			public string DateSeparator;

			[DataMember]
			public int FirstDayOfWeek;

			[DataMember]
			public int CalendarWeekRule;

			[DataMember]
			public string FullDateTimePattern;

			[DataMember]
			public string LongDatePattern;

			[DataMember]
			public string LongTimePattern;

			[DataMember]
			public string MonthDayPattern;

			[DataMember]
			public string PMDesignator;

			[DataMember]
			public string RFC1123Pattern;

			[DataMember]
			public string ShortDatePattern;

			[DataMember]
			public string ShortTimePattern;

			[DataMember]
			public string SortableDateTimePattern;

			[DataMember]
			public string TimeSeparator;

			[DataMember]
			public string UniversalSortableDateTimePattern;

			[DataMember]
			public string YearMonthPattern;

			[DataMember]
			public string[] AbbreviatedDayNames;

			[DataMember]
			public string[] ShortestDayNames;

			[DataMember]
			public string[] DayNames;

			[DataMember]
			public string[] AbbreviatedMonthNames;

			[DataMember]
			public string[] MonthNames;

			[DataMember]
			public bool IsReadOnly;

			[DataMember]
			public string NativeCalendarName;

			[DataMember]
			public string[] AbbreviatedMonthGenitiveNames;

			[DataMember]
			public string[] MonthGenitiveNames;

			[DataMember]
			public ArrayList eras;

			[DataMember]
			public string[] AbbreviatedLeapMonthNames;

			[DataMember]
			public string[] LeapMonthNames;

			public AjaxDotNetDateTimeFormat(SPRegionalSettings rs)
			{
				DateOptions dateOptions = rs.DateOptions;
				AMDesignator = dateOptions.AMDesignator;
				Calendar = new AjaxDotNetCalendar(dateOptions.Calendar);
				DateSeparator = dateOptions.DateSeparator;
				FirstDayOfWeek = dateOptions.FirstDayOfWeek;
				CalendarWeekRule = (int)dateOptions.DateTimeFormat.CalendarWeekRule;
				FullDateTimePattern = dateOptions.LongDatePattern + " " + dateOptions.GetLongTimePattern(rs.Time24);
				LongDatePattern = dateOptions.LongDatePattern;
				LongTimePattern = dateOptions.GetLongTimePattern(rs.Time24);
				MonthDayPattern = dateOptions.MonthDayPattern;
				PMDesignator = dateOptions.PMDesignator;
				RFC1123Pattern = dateOptions.DateTimeFormat.RFC1123Pattern;
				ShortDatePattern = dateOptions.ShortDatePattern;
				ShortTimePattern = dateOptions.GetShortTimePattern(rs.Time24);
				SortableDateTimePattern = dateOptions.DateTimeFormat.SortableDateTimePattern;
				TimeSeparator = dateOptions.TimeSeparator;
				UniversalSortableDateTimePattern = dateOptions.DateTimeFormat.UniversalSortableDateTimePattern;
				YearMonthPattern = dateOptions.DateTimeFormat.YearMonthPattern;
				AbbreviatedDayNames = dateOptions.GetDaysAbbreviation();
				ShortestDayNames = dateOptions.GetDaysSuperShortAbbreviation();
				DayNames = dateOptions.DayNames;
				AbbreviatedMonthNames = dateOptions.GetMonthNamesAbbreviation();
				MonthNames = dateOptions.GetMonthNames();
				IsReadOnly = true;
				NativeCalendarName = dateOptions.DateTimeFormat.NativeCalendarName;
				AbbreviatedMonthGenitiveNames = dateOptions.DateTimeFormat.AbbreviatedMonthGenitiveNames;
				MonthGenitiveNames = dateOptions.DateTimeFormat.MonthGenitiveNames;
				AbbreviatedLeapMonthNames = dateOptions.GetLeapMonthNamesAbbreviation();
				LeapMonthNames = dateOptions.GetLeapMonthNames();
				eras = dateOptions.JsonEraList;
			}
		}

		[DataContract]
		private class AjaxDotNetCalendar
		{
			[DataMember]
			public DateTime MinSupportedDateTime;

			[DataMember]
			public DateTime MaxSupportedDateTime;

			[DataMember]
			public int AlgorithmType;

			[DataMember]
			public int CalendarType;

			[DataMember]
			public int[] Eras;

			[DataMember]
			public int TwoDigitYearMax;

			[DataMember]
			public bool IsReadOnly;

			public AjaxDotNetCalendar(Calendar cal)
			{
				GregorianCalendar gregorianCalendar = cal as GregorianCalendar;
				MinSupportedDateTime = new DateTime(cal.MinSupportedDateTime.Ticks, DateTimeKind.Utc);
				MaxSupportedDateTime = new DateTime(cal.MaxSupportedDateTime.Ticks, DateTimeKind.Utc);
				AlgorithmType = (int)cal.AlgorithmType;
				CalendarType = (int)(gregorianCalendar?.CalendarType ?? ((GregorianCalendarTypes)(-1)));
				Eras = cal.Eras;
				TwoDigitYearMax = cal.TwoDigitYearMax;
				IsReadOnly = cal.IsReadOnly;
			}
		}

		[DataMember]
		private string name;

		[DataMember]
		private AjaxDotNetNumberFormat numberFormat;

		[DataMember]
		private AjaxDotNetDateTimeFormat dateTimeFormat;

		private SPClientGlobalizationCultureInfo()
		{
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)regionalSettings.LocaleId);
			name = cultureInfo.Name;
			numberFormat = new AjaxDotNetNumberFormat(cultureInfo.NumberFormat);
			dateTimeFormat = new AjaxDotNetDateTimeFormat(regionalSettings);
		}

		public static string GetScriptBlock()
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPClientGlobalizationCultureInfo), new Type[3]
			{
				typeof(AjaxDotNetCalendar),
				typeof(AjaxDotNetDateTimeFormat),
				typeof(AjaxDotNetNumberFormat)
			});
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, new SPClientGlobalizationCultureInfo());
				text = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return string.Format(CultureInfo.InvariantCulture, "Sys.CultureInfo.CurrentCulture = (function(a){{return new Sys.CultureInfo(a.name,a.numberFormat,a.dateTimeFormat)}})({0});", new object[1] { text });
		}
	}

	[DataContract]
	internal class JapaneseEra
	{
		[DataMember]
		internal string eraName;

		[DataMember]
		internal int year;

		[DataMember]
		internal int month;

		[DataMember]
		internal int day;

		internal JapaneseEra(string eraName, int year, int month, int day)
		{
			this.eraName = eraName;
			this.year = year;
			this.month = month;
			this.day = day;
		}

		internal static string SerializeJapaneseEras(JapaneseEra[] eras)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(JapaneseEra[]));
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, eras);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
	}

	private const string ContextControlRegistered = "sp-ScriptLinkControlRegistered";

	private const string ContextRendered = "sp-ScriptLinkRendered";

	private const string MinimalContextKey = "sp-MinimalScriptKey";

	private const string IsMinimal = "MinimalScriptMode";

	private const string KeyScriptLinks = "sp-scriptlinks";

	private const string KeyScriptLinkDict = "sp-scriptlinkdict";

	private const string KeyProcScriptLinkList = "sp-procscriptlinkdict";

	private const string KeyScriptLinkGlobalization = "sp-scriptlinkglobalization";

	private const string KeyAxdRefs = "sp-axdreferences";

	internal const string BlankJsName = "blank.js";

	internal const string MsAjaxBundle = "msajaxbundle.js";

	internal const string MsAjaxBundleDebug = "msajaxbundle.debug.js";

	internal const string MsFormBundle = "msformbundle.js";

	private string m_strName;

	private string m_language;

	private bool m_localizable = true;

	private bool m_manageAxdScripts = true;

	private bool m_defer;

	private bool m_ondemand;

	private bool m_deferSet;

	private bool m_loadAfterUI;

	private string m_UIVersion;

	private bool m_enableCustomActions = true;

	private ScriptManager _scriptManager;

	private bool m_LocalizableCompatibilityCheckDelayed;

	private static readonly object EmptyObject = new object();

	private static readonly Guid RegisterUpdateUrlWhenServerRedirectsKillSwitch = new Guid("DC0DFB52-4F4C-479D-9D07-43DE94F3123F");

	private static readonly Guid ServerReidrectUrlFallBackBugFixKillSwitch = new Guid("CE7CBB08-9E7A-47ED-927D-444C5ED7D589");

	private static readonly Guid ServerReidrectUrlLiteralEncodingKillSwitch = new Guid("04B8A7E8-120C-402E-84F2-0FC15A80645A");

	private static readonly LoadTimeLevel[] LoadTimeLevels = (LoadTimeLevel[])Enum.GetValues(typeof(LoadTimeLevel));

	private static readonly LoadTimeLevel[] LoadTimeLevelsByFlags = new LoadTimeLevel[16]
	{
		LoadTimeLevel.Level1,
		LoadTimeLevel.Level2,
		LoadTimeLevel.Level3,
		LoadTimeLevel.Level4,
		LoadTimeLevel.Level5,
		LoadTimeLevel.Level6,
		LoadTimeLevel.Level5,
		LoadTimeLevel.Level6,
		LoadTimeLevel.Level7,
		LoadTimeLevel.Level8,
		LoadTimeLevel.Level7,
		LoadTimeLevel.Level8,
		LoadTimeLevel.Level7,
		LoadTimeLevel.Level8,
		LoadTimeLevel.Level7,
		LoadTimeLevel.Level8
	};

	private static SPVolatileCache<string, ScriptDependency> s_scriptDependencies = new SPVolatileCache<string, ScriptDependency>("Script Dependency Cache");

	internal static readonly Guid UseSPPageContextInfoKillSwitch = new Guid("6EB69E36-B2A0-4705-BC95-4A35A7A53AD7");

	private static JapaneseEra[] _japaneseEraCollection;

	internal bool NoRenderAxdScripts { get; set; }

	internal bool RenderJSLinkScript { get; set; }

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
			if (m_LocalizableCompatibilityCheckDelayed)
			{
				AssertLocalizableCompatibility(m_strName, Localizable);
			}
		}
	}

	public bool Localizable
	{
		get
		{
			return m_localizable;
		}
		set
		{
			m_localizable = value;
			if (string.IsNullOrEmpty(Name))
			{
				m_LocalizableCompatibilityCheckDelayed = true;
			}
			else
			{
				AssertLocalizableCompatibility(Name, value);
			}
		}
	}

	public bool ManageAxdScripts
	{
		get
		{
			if (m_manageAxdScripts && SPContext.Current != null && SPContext.Current.Site != null)
			{
				return SPContext.Current.Site.WebApplication.WebService.ManageAxdScripts;
			}
			return false;
		}
		set
		{
			m_manageAxdScripts = value;
		}
	}

	public bool LoadAfterUI
	{
		get
		{
			return m_loadAfterUI;
		}
		set
		{
			m_loadAfterUI = value;
		}
	}

	public bool Defer
	{
		get
		{
			return m_defer;
		}
		set
		{
			m_defer = value;
			m_deferSet = true;
		}
	}

	public bool OnDemand
	{
		get
		{
			return m_ondemand;
		}
		set
		{
			m_ondemand = value;
		}
	}

	public string Language
	{
		get
		{
			return m_language;
		}
		set
		{
			m_language = value;
		}
	}

	public string UIVersion
	{
		get
		{
			return m_UIVersion;
		}
		set
		{
			m_UIVersion = value;
		}
	}

	public bool EnableCustomActions
	{
		get
		{
			return m_enableCustomActions;
		}
		set
		{
			m_enableCustomActions = value;
		}
	}

	public static bool EnableScriptGlobalization
	{
		get
		{
			bool? flag = HttpContext.Current.Items["sp-scriptlinkglobalization"] as bool?;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			return false;
		}
		set
		{
			HttpContext.Current.Items["sp-scriptlinkglobalization"] = value;
		}
	}

	internal static bool IsMinimalMode
	{
		get
		{
			return HttpContext.Current.Items["sp-MinimalScriptKey"] as string == "MinimalScriptMode";
		}
		set
		{
			string value2 = (value ? "MinimalScriptMode" : string.Empty);
			HttpContext.Current.Items["sp-MinimalScriptKey"] = value2;
		}
	}

	private string GlobalizationScript
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			SPContext current = SPContext.Current;
			if (current == null)
			{
				return null;
			}
			SPRegionalSettings regionalSettings = current.RegionalSettings;
			stringBuilder.Append("var _spRegionalSettings={");
			stringBuilder.AppendFormat("adjustHijriDays:{0},", regionalSettings.AdjustHijriDays);
			stringBuilder.AppendFormat("calendarType:{0},", regionalSettings.CalendarType);
			stringBuilder.AppendFormat("firstDayOfWeek:{0},", regionalSettings.FirstDayOfWeek);
			stringBuilder.AppendFormat("firstWeekOfYear:{0},", regionalSettings.FirstWeekOfYear);
			stringBuilder.AppendFormat("localeId:{0},", regionalSettings.LocaleId);
			SPTimeZone timeZone = regionalSettings.TimeZone;
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = timeZone.UTCToLocalTime(utcNow);
			TimeSpan timeSpan = dateTime.Subtract(utcNow);
			IntlDate intlDate = new IntlDate(dateTime.Year, dateTime.Month, dateTime.Day);
			intlDate.CalendarType = (SPCalendarType)regionalSettings.CalendarType;
			int year = intlDate.Year;
			ISPCalendar localCalendar = SPIntlCal.GetLocalCalendar(intlDate.CalendarType);
			year += localCalendar.GetEraOffset(intlDate.Era);
			try
			{
				if (regionalSettings.DateOptions.CalendarType == SPCalendarType.Japan)
				{
					JapaneseEra[] japaneseEras = GetJapaneseEras();
					if (japaneseEras != null && japaneseEras.Length > 0)
					{
						stringBuilder.AppendFormat("japaneseEras:{0},", JapaneseEra.SerializeJapaneseEras(japaneseEras));
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(0u, ULSCat.msoulscat_WSS_General, ex, "There was an error trying to aquire the Japanese Eras");
			}
			try
			{
				stringBuilder.AppendFormat("currentDateInLocalCalendar: new Date({0}, {1}, {2}),", year, intlDate.Month - 1, intlDate.Day);
			}
			catch (ArgumentException)
			{
			}
			stringBuilder.AppendFormat("showWeeks:{0},", regionalSettings.ShowWeeks ? "1" : "0");
			stringBuilder.AppendFormat("timeZone:'{0}',", timeSpan.ToString());
			stringBuilder.AppendFormat("timeZoneInHours:{0},", Math.Round(timeSpan.TotalHours, 2).ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("workDayEnd:{0},", regionalSettings.WorkDayEndHour);
			stringBuilder.AppendFormat("workDayStart:{0},", regionalSettings.WorkDayStartHour);
			stringBuilder.AppendFormat("workDays:'{0}',", SPUtility.BitsToString(regionalSettings.WorkDays, 7));
			stringBuilder.AppendFormat("time24:{0}", regionalSettings.Time24 ? "1" : "0");
			stringBuilder.Append("};");
			stringBuilder.Append(SPClientGlobalizationCultureInfo.GetScriptBlock());
			return stringBuilder.ToString();
		}
	}

	public static void Register(Page page, string name, bool localizable)
	{
		Register(null, null, page, name, localizable, defer: false);
	}

	public static void Register(Control ctrl, Page page, string name, bool localizable)
	{
		Register(null, ctrl, page, name, localizable, defer: false);
	}

	public static void Register(Page page, string name, bool localizable, bool defer)
	{
		Register(null, null, page, name, localizable, defer);
	}

	public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer)
	{
		Register(null, ctrl, page, name, localizable, defer);
	}

	public static void Register(string uiVersion, Page page, string name, bool localizable)
	{
		Register(null, page, name, localizable, defer: false, "javascript", uiVersion);
	}

	public static void Register(string uiVersion, Control ctrl, Page page, string name, bool localizable)
	{
		Register(ctrl, page, name, localizable, defer: false, "javascript", uiVersion);
	}

	public static void Register(string uiVersion, Page page, string name, bool localizable, bool defer)
	{
		Register(null, page, name, localizable, defer, "javascript", uiVersion);
	}

	public static void Register(string uiVersion, Control ctrl, Page page, string name, bool localizable, bool defer)
	{
		Register(ctrl, page, name, localizable, defer, "javascript", uiVersion);
	}

	internal static List<ScriptLinkInfo> GetScriptLinks()
	{
		List<ScriptLinkInfo> list = HttpContext.Current.Items["sp-scriptlinks"] as List<ScriptLinkInfo>;
		if (list == null)
		{
			list = new List<ScriptLinkInfo>();
			HttpContext.Current.Items["sp-scriptlinks"] = list;
		}
		return list;
	}

	private static List<ScriptReference> GetAxdReferences()
	{
		List<ScriptReference> list = HttpContext.Current.Items["sp-axdreferences"] as List<ScriptReference>;
		if (list == null)
		{
			list = new List<ScriptReference>();
			HttpContext.Current.Items["sp-axdreferences"] = list;
		}
		return list;
	}

	private static Dictionary<string, ScriptLinkInfo> GetScriptLinkDict()
	{
		Dictionary<string, ScriptLinkInfo> dictionary = HttpContext.Current.Items["sp-scriptlinkdict"] as Dictionary<string, ScriptLinkInfo>;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, ScriptLinkInfo>(StringComparer.OrdinalIgnoreCase);
			HttpContext.Current.Items["sp-scriptlinkdict"] = dictionary;
		}
		return dictionary;
	}

	private static List<string> GetProcessingScriptLinkList()
	{
		List<string> list = HttpContext.Current.Items["sp-procscriptlinkdict"] as List<string>;
		if (list == null)
		{
			list = new List<string>();
			HttpContext.Current.Items["sp-procscriptlinkdict"] = list;
		}
		return list;
	}

	internal static bool IsRegistered(string name, bool localizable, bool defer)
	{
		return GetRegisteredScriptLink(name, localizable, defer) != null;
	}

	private static ScriptLinkInfo GetRegisteredScriptLink(string name, bool localizable, bool defer)
	{
		Dictionary<string, ScriptLinkInfo> scriptLinkDict = GetScriptLinkDict();
		string keyName = ScriptLinkInfo.GetKeyName(ExtractFilename(name), localizable);
		IEnumerable<string> enumerable = ExtractSections(name);
		if (scriptLinkDict.TryGetValue(keyName, out var value) && value.Defer == defer && value.Sections.Intersect(enumerable).Count() == enumerable.Count())
		{
			return value;
		}
		return null;
	}

	private static string ExtractFilename(string name)
	{
		if (string.IsNullOrEmpty(name) || !SPUtility.IsScriptResourceReference(name))
		{
			return name;
		}
		return SPUtility.GetScriptResourceReferenceFilename(name);
	}

	private static IEnumerable<string> ExtractSections(string name)
	{
		if (string.IsNullOrEmpty(name) || !SPUtility.IsScriptResourceReference(name))
		{
			return new string[0];
		}
		return SPUtility.GetScriptResourceReferenceSections(name);
	}

	internal static bool IsCoreRegistered()
	{
		return IsCoreRegisteredDeferred(isDeferred: false);
	}

	internal static bool IsCoreRegisteredDeferred(bool isDeferred)
	{
		return IsRegistered("core.js", localizable: false, isDeferred);
	}

	public static void RegisterCore(Page page, bool defer)
	{
		RegisterCore(null, page, defer);
	}

	public static void RegisterCore(Control ctrl, Page page, bool defer)
	{
		if (defer)
		{
			RegisterOnDemand(ctrl, page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		else
		{
			Register(ctrl, page, "core.js", SPUtility.ContextCompatibilityLevel < 15, defer);
		}
	}

	public static void Register(Page page, string name, bool localizable, bool defer, string language)
	{
		Register(null, page, name, localizable, defer, loadAfterUI: false, language, null);
	}

	public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, string language)
	{
		Register(ctrl, page, name, localizable, defer, loadAfterUI: false, language, null);
	}

	public static void Register(Page page, string name, bool localizable, bool defer, string language, string uiVersion)
	{
		Register(null, page, name, localizable, defer, loadAfterUI: false, language, uiVersion);
	}

	public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, string language, string uiVersion)
	{
		Register(ctrl, page, name, localizable, defer, loadAfterUI: false, language, uiVersion);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer)
	{
		Register(null, page, name, localizable, defer, loadAfterUI: true, "javascript", null);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer)
	{
		Register(ctrl, page, name, localizable, defer, loadAfterUI: true, "javascript", null);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer, string uiVersion)
	{
		Register(null, page, name, localizable, defer, loadAfterUI: true, "javascript", uiVersion);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer, string uiVersion)
	{
		Register(ctrl, page, name, localizable, defer, loadAfterUI: true, "javascript", uiVersion);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer, string uiVersion, string ctag)
	{
		Register(null, page, name, localizable, defer, loadAfterUI: true, "javascript", uiVersion, ctag);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer, string uiVersion, string ctag)
	{
		Register(ctrl, page, name, localizable, defer, loadAfterUI: true, "javascript", uiVersion, ctag);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable)
	{
		RegisterScriptAfterUI(null, page, name, localizable, defer: false);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable)
	{
		RegisterScriptAfterUI(ctrl, page, name, localizable, defer: false);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, string uiVersion)
	{
		RegisterScriptAfterUI(null, page, name, localizable, defer: false, uiVersion);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, string uiVersion)
	{
		RegisterScriptAfterUI(ctrl, page, name, localizable, defer: false, uiVersion);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, string uiVersion, string ctag)
	{
		RegisterScriptAfterUI(null, page, name, localizable, defer: false, uiVersion, ctag);
	}

	public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, string uiVersion, string ctag)
	{
		RegisterScriptAfterUI(ctrl, page, name, localizable, defer: false, uiVersion, ctag);
	}

	private static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, string uiVersion, string ctag = null)
	{
		if (page == null)
		{
			return;
		}
		AssertLocalizableCompatibility(name, localizable);
		SPContext current = SPContext.Current;
		if (current != null && current.Web != null)
		{
			if (SPUtility.UIVersionsAreCompatible(current.Web.UIVersion, uiVersion))
			{
				if (string.IsNullOrWhiteSpace(ctag))
				{
					RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, controlRegistration: false);
				}
				else
				{
					RegisterForControlCache(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, controlRegistration: false, loadInlineLast: false, ignoreFileNotFound: false, ctag);
				}
			}
		}
		else if (string.IsNullOrEmpty(uiVersion))
		{
			if (string.IsNullOrWhiteSpace(ctag))
			{
				RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, controlRegistration: false);
			}
			else
			{
				RegisterForControlCache(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, controlRegistration: false, loadInlineLast: false, ignoreFileNotFound: false, ctag);
			}
		}
	}

	internal static void RegisterForControl(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool injectNoDefer, bool controlRegistration, bool loadInlineLast = false, bool ignoreFileNotFound = false)
	{
		if (ctrl == null)
		{
			ctrl = page;
		}
		RegisterStringsJsIfNecessary(name, page);
		if (string.Compare(name, "core.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "bform.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, defer: false);
			RegisterOnDemand(ctrl, page, "SP.UI.Dialog.js", localizable: false);
			RegisterOnDemand(ctrl, page, "SP.js", localizable: false);
		}
		if (string.Compare(name, "SP.Core.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (ScriptManager.GetCurrent(page) == null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
			{
				page.ClientScript.RegisterClientScriptResource(typeof(ScriptManager), "MicrosoftAjax.js");
			}
			SharePointClientJs_Register(page);
		}
		else if (string.Compare(name, "init.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			InitJs_Register(page);
		}
		else if (string.Compare(name, "SP.DateTimeUtil.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "hierarchytaskslist.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "sp.ui.reputation.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "SP.UI.Blogs.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			EnableScriptGlobalization = true;
		}
		string alternateName = null;
		bool includedForExpFeature = false;
		string expFeatureIdStr = null;
		if (!SPUtility.IsScriptResourceReference(name))
		{
			ScriptDependency scriptDependency = GetScriptDependency(name);
			if (scriptDependency != null)
			{
				foreach (ScriptDependentFile dependentFile in scriptDependency.DependentFiles)
				{
					if (string.IsNullOrEmpty(dependentFile.ExpFeatureIdStr) || ((dependentFile.IncludedForExpFeature || !IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr)) && (!dependentFile.IncludedForExpFeature || IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr))))
					{
						if (dependentFile.LoadDependency)
						{
							RegisterForControl(ctrl, page, dependentFile.Name, dependentFile.Localized, defer, loadAfterUI, language, injectNoDefer, controlRegistration, loadInlineLast);
						}
						else
						{
							RegisterOnDemand(ctrl, page, dependentFile.Name, dependentFile.Localized);
						}
					}
				}
				alternateName = scriptDependency.AlternateName;
				includedForExpFeature = scriptDependency.IncludedForExpFeature;
				expFeatureIdStr = scriptDependency.ExpFeatureIdStr;
			}
		}
		if (injectNoDefer)
		{
			defer = false;
		}
		Dictionary<string, ScriptLinkInfo> scriptLinkDict = GetScriptLinkDict();
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		string key;
		ScriptLinkInfo scriptLinkInfo;
		if (controlRegistration || HttpContext.Current.Items["sp-ScriptLinkControlRegistered"] == null)
		{
			scriptLinkInfo = new ScriptLinkInfo(ctrl, name, localizable, defer, loadAfterUI, language, loadInlineLast: false, ignoreFileNotFound, alternateName, includedForExpFeature, expFeatureIdStr);
			key = scriptLinkInfo.Key;
			if (!scriptLinkDict.ContainsKey(key))
			{
				scriptLinkDict[key] = scriptLinkInfo;
			}
			if (!controlRegistration)
			{
				if (loadAfterUI)
				{
					ScriptManager.RegisterStartupScript(page, typeof(ScriptLink), key, scriptLinkInfo.ToScriptBlock(page), addScriptTags: false);
				}
				else
				{
					ScriptManager.RegisterClientScriptBlock(page, typeof(ScriptLink), key, scriptLinkInfo.ToScriptBlock(page), addScriptTags: false);
				}
			}
			else
			{
				ScriptManager.RegisterClientScriptInclude(ctrl, typeof(ScriptLink), key, scriptLinkInfo.ToScriptUrl(page));
			}
			return;
		}
		scriptLinkInfo = null;
		key = ScriptLinkInfo.GetKeyName(ExtractFilename(name), localizable);
		if (scriptLinkDict.TryGetValue(key, out scriptLinkInfo))
		{
			LoadTimeLevel loadTimeLevel = GetLoadTimeLevel(onDemand: false, loadAfterUI, defer, loadInlineLast);
			LoadTimeLevel loadTimeLevel2 = GetLoadTimeLevel(scriptLinkInfo);
			if (loadTimeLevel < loadTimeLevel2)
			{
				scriptLinkInfo.OnDemand = false;
				scriptLinkInfo.OnDemandKey = null;
				scriptLinkInfo.Defer = defer;
				scriptLinkInfo.LoadAfterUI = loadAfterUI;
				scriptLinkInfo.LoadInlineLast = loadInlineLast;
			}
			scriptLinkInfo.AddSections(ExtractSections(name));
		}
		else
		{
			scriptLinkInfo = (scriptLinkDict[key] = new ScriptLinkInfo(ctrl, name, localizable, defer, loadAfterUI, language, loadInlineLast, ignoreFileNotFound, alternateName, includedForExpFeature, expFeatureIdStr));
			GetScriptLinks().Add(scriptLinkInfo);
		}
	}

	internal static void RegisterForControlCache(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool injectNoDefer, bool controlRegistration, bool loadInlineLast, bool ignoreFileNotFound, string clientTag)
	{
		RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, injectNoDefer, controlRegistration, loadInlineLast, ignoreFileNotFound);
		if (!string.IsNullOrEmpty(clientTag))
		{
			ScriptLinkInfo registeredScriptLink = GetRegisteredScriptLink(name, localizable, defer);
			if (registeredScriptLink != null)
			{
				registeredScriptLink.ClientTag = clientTag;
			}
		}
	}

	private static string ConvertToDocumentWriteStatement(string scriptRef)
	{
		return "document.write('" + scriptRef.Replace("</script>", "</' + 'script>") + "');";
	}

	public static void RegisterOnDemand(Page page, string strFile, bool localizable)
	{
		RegisterOnDemand(null, page, null, strFile, localizable);
	}

	public static void RegisterOnDemand(Control ctrl, Page page, string strFile, bool localizable)
	{
		RegisterOnDemand(ctrl, page, null, strFile, localizable);
	}

	public static string BuildInteractiveOnDemandScript(string strFileKey, string strMethod, params string[] scriptSafeArgs)
	{
		string text = BuildSodArgString(scriptSafeArgs);
		return "EnsureScript('" + strFileKey + "', TypeofFullName('" + strMethod + "'), function(){" + strMethod + "(" + text.ToString() + ");});";
	}

	public static string BuildDelayedExecutionScript(string strFileKey, string strMethod, params string[] scriptSafeArgs)
	{
		string text = BuildSodArgString(scriptSafeArgs);
		return "ExecuteOrDelayUntilScriptLoaded(function(){" + strMethod + "(" + text + ");}, '" + strFileKey + "')";
	}

	public static void RegisterDelayedExecutionScript(Page page, string strFileKey, string scriptBlockId, string strMethod, params string[] scriptSafeArgs)
	{
		if (page != null)
		{
			SPPageContentManager.RegisterStartupScript(page, typeof(ScriptLink), scriptBlockId, BuildDelayedExecutionScript(strFileKey, strMethod, scriptSafeArgs));
		}
	}

	private static string BuildSodArgString(string[] scriptSafeArgs)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (scriptSafeArgs != null)
		{
			foreach (string text in scriptSafeArgs)
			{
				stringBuilder.Append((stringBuilder.Length == 0) ? text : (", " + text));
			}
		}
		return stringBuilder.ToString();
	}

	internal static void RegisterStringsJsIfNecessary(string strFile, Page page)
	{
		if (string.Compare(strFile, "init.js", StringComparison.OrdinalIgnoreCase) == 0 && !IsRegistered("strings.js", localizable: true, defer: false) && SPUtility.ContextCompatibilityLevel >= 15)
		{
			RegisterOnDemand(page, "strings.js", localizable: true);
		}
	}

	private static void AssertLocalizableCompatibility(string strFile, bool localizable)
	{
		bool isCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;
		if ((!isCompatibilityLevel15Up || ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose)) && !string.IsNullOrEmpty(strFile) && ScriptLinkInfo.MigratedCoreJSFiles.Contains(strFile) && !(isCompatibilityLevel15Up ^ localizable))
		{
			if (!isCompatibilityLevel15Up)
			{
				ULS.SendTraceTag(6420247u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, strFile + " is should be localized in o14,  call with attribute Localizable = \"true\".");
				throw new ArgumentException(strFile);
			}
			ULS.SendTraceTag(6420246u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, strFile + " is no longer localized in o15,  call with attribute Localizable = \"false\".");
		}
	}

	internal static void RegisterOnDemand(Control ctrl, Page page, string strKey, string strFile, bool localizable)
	{
		AssertLocalizableCompatibility(strFile, localizable);
		Dictionary<string, ScriptLinkInfo> scriptLinkDict = GetScriptLinkDict();
		List<string> processingScriptLinkList = GetProcessingScriptLinkList();
		string keyName = ScriptLinkInfo.GetKeyName(ExtractFilename(strFile), localizable);
		if (scriptLinkDict.ContainsKey(keyName) || processingScriptLinkList.Contains(keyName))
		{
			return;
		}
		processingScriptLinkList.Add(keyName);
		if (string.Compare(strFile, "init.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, defer: false);
			return;
		}
		RegisterStringsJsIfNecessary(strFile, page);
		if (string.Compare(strFile, "core.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, defer: false);
			RegisterOnDemand(ctrl, page, "SP.UI.Dialog.js", localizable: false);
		}
		else if (string.Compare(strFile, "SP.Core.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (ScriptManager.GetCurrent(page) == null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
			{
				page.ClientScript.RegisterClientScriptResource(typeof(ScriptManager), "MicrosoftAjax.js");
			}
			SharePointClientJs_Register(page);
		}
		else if (string.Compare(strFile, "SP.DateTimeUtil.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(strFile, "SP.UI.Blogs.js", StringComparison.OrdinalIgnoreCase) == 0)
		{
			EnableScriptGlobalization = true;
		}
		ScriptDependency dependency = null;
		string onDemandScriptKey = GetOnDemandScriptKey(strKey, strFile, registerDependencies: true, ctrl, page, ref dependency);
		ScriptLinkInfo scriptLinkInfo = ((dependency == null) ? new ScriptLinkInfo(ctrl, strFile, localizable, defer: true, loadAfterUI: true, "javascript") : new ScriptLinkInfo(ctrl, strFile, localizable, defer: true, loadAfterUI: true, "javascript", loadInlineLast: false, ignoreFileNotFound: false, dependency.AlternateName, dependency.IncludedForExpFeature, dependency.ExpFeatureIdStr));
		scriptLinkInfo.OnDemand = true;
		scriptLinkInfo.OnDemandKey = onDemandScriptKey;
		scriptLinkDict[keyName] = scriptLinkInfo;
		GetScriptLinks().Add(scriptLinkInfo);
		if (page != null && HttpContext.Current.Items["sp-ScriptLinkControlRegistered"] == null)
		{
			ScriptManager.RegisterStartupScript(page, typeof(SPControl), strKey, scriptLinkInfo.ToScriptBlock(page), addScriptTags: false);
		}
	}

	private static string GetOnDemandScriptKey(string strKey, string strFile, bool registerDependencies, Control ctrl, Page page, ref ScriptDependency dependency)
	{
		if (!SPUtility.IsScriptResourceReference(strFile))
		{
			dependency = GetScriptDependency(strFile);
			if (string.IsNullOrEmpty(strKey))
			{
				strKey = ((dependency == null) ? strFile.ToLowerInvariant() : dependency.OnDemandKey);
			}
			if (registerDependencies && dependency != null)
			{
				foreach (ScriptDependentFile dependentFile in dependency.DependentFiles)
				{
					if (string.IsNullOrEmpty(dependentFile.ExpFeatureIdStr) || ((dependentFile.IncludedForExpFeature || !IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr)) && (!dependentFile.IncludedForExpFeature || IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr))))
					{
						RegisterOnDemand(ctrl, page, dependentFile.Name, dependentFile.Localized);
					}
				}
			}
		}
		else if (string.IsNullOrEmpty(strKey))
		{
			strKey = strFile;
			int num = strKey.IndexOf('?');
			strKey = ((num <= 0) ? strFile.ToLowerInvariant() : (strFile.Substring(0, num).ToLowerInvariant() + strFile.Substring(num)));
		}
		return strKey;
	}

	public static string GetRegisterOnDemandScriptStatement(Page page, string fileName, bool localizable)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(null, fileName, localizable, defer: true, loadAfterUI: true, "javascript");
		scriptLinkInfo.OnDemand = true;
		ScriptDependency dependency = null;
		scriptLinkInfo.OnDemandKey = GetOnDemandScriptKey(null, fileName, registerDependencies: false, null, null, ref dependency);
		if (dependency != null)
		{
			scriptLinkInfo.AlternateName = dependency.AlternateName;
			scriptLinkInfo.IncludedForExpFeature = dependency.IncludedForExpFeature;
			scriptLinkInfo.ExpFeatureIdStr = dependency.ExpFeatureIdStr;
		}
		return scriptLinkInfo.ToOnDemandBlock(page, bAddScriptTag: false);
	}

	public static string GetScriptUrl(Page page, string fileName, bool localizable)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(null, fileName, localizable, defer: false, loadAfterUI: false, "javascript");
		return scriptLinkInfo.ToScriptUrl(page);
	}

	internal static string GetScriptUrl(string fileName, bool localizable)
	{
		ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(null, fileName, localizable, defer: false, loadAfterUI: false, "javascript");
		return scriptLinkInfo.ToScriptUrl(useDebugJs: false);
	}

	internal static void RegisterEachJSLink(Control ctrl, Page page, string pipeDelimitedJSLinks)
	{
		SPWeb sPWeb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
		string text = ((sPWeb == null) ? string.Empty : sPWeb.SiteClientTag.ToString(CultureInfo.InvariantCulture));
		string[] array = pipeDelimitedJSLinks.Split('|');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string text3 = text2.Trim();
				if (text3.EndsWith("(d)", StringComparison.OrdinalIgnoreCase))
				{
					RegisterOnDemand(page, text3.Substring(0, text3.Length - 3), localizable: false);
					continue;
				}
				string clientTag = (text3.StartsWith("~", StringComparison.OrdinalIgnoreCase) ? text : string.Empty);
				RegisterForControlCache(ctrl, page, text3, localizable: false, defer: false, loadAfterUI: false, "javascript", page.IsPostBack, controlRegistration: false, loadInlineLast: true, ignoreFileNotFound: true, clientTag);
			}
		}
	}

	internal static void RegisterDemandDependency(Control ctrl, Page page, string strKey, string strDep)
	{
		Dictionary<string, ScriptLinkInfo> scriptLinkDict = GetScriptLinkDict();
		string text = ExtractFilename(strKey) + "_dep_" + strDep;
		text = text.ToLowerInvariant();
		if (!scriptLinkDict.ContainsKey(text))
		{
			ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(ctrl, strKey, localizable: false, defer: true, loadAfterUI: true, "javascript");
			scriptLinkInfo.OnDemandKey = strDep;
			scriptLinkDict[text] = scriptLinkInfo;
			GetScriptLinks().Add(scriptLinkInfo);
		}
	}

	private static void RenderOnDemandDependency(Page page, StringBuilder sb, ScriptLinkInfo si)
	{
		string format = "RegisterSodDep(\"{0}\", \"{1}\");";
		if (SPUtility.IsScriptResourceReference(si.Filename))
		{
			return;
		}
		ScriptDependency scriptDependency = GetScriptDependency(si.Filename);
		if (scriptDependency == null)
		{
			return;
		}
		Dictionary<string, ScriptLinkInfo> scriptLinkDict = GetScriptLinkDict();
		foreach (ScriptDependentFile dependentFile in scriptDependency.DependentFiles)
		{
			ScriptLinkInfo scriptLinkInfo = null;
			string text = ExtractFilename(dependentFile.Name) + dependentFile.Localized;
			text = text.ToLowerInvariant();
			if (scriptLinkDict.ContainsKey(text))
			{
				scriptLinkInfo = scriptLinkDict[text];
				if (scriptLinkInfo.OnDemand && (string.IsNullOrEmpty(dependentFile.ExpFeatureIdStr) || ((dependentFile.IncludedForExpFeature || !IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr)) && (!dependentFile.IncludedForExpFeature || IsExpFeatureEnabled(dependentFile.ExpFeatureIdStr)))) && dependentFile.LoadDependency)
				{
					sb.AppendFormat(format, si.OnDemandKey, scriptLinkInfo.OnDemandKey);
				}
			}
		}
	}

	private static string GetReferenceFromAxdReference(ScriptManager sm, ScriptReference scriptReference)
	{
		OpenScriptReference openScriptReference = new OpenScriptReference(scriptReference);
		return openScriptReference.GetUrl(sm);
	}

	private static string GenerateCompatibilityScriptBlock(Page page, bool afterUI)
	{
		if (!afterUI)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			foreach (ScriptReference axdReference in GetAxdReferences())
			{
				string referenceFromAxdReference = GetReferenceFromAxdReference(current, axdReference);
				Register(page, referenceFromAxdReference, localizable: false);
			}
		}
		List<ScriptLinkInfo> scriptLinks = GetScriptLinks();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		stringBuilder.Append("<script id=\"sp-js-parallelizer\" type=\"text/javascript\">\n");
		foreach (ScriptLinkInfo item in scriptLinks)
		{
			if (!item.OnDemand)
			{
				if (!string.IsNullOrEmpty(item.OnDemandKey) && afterUI)
				{
					flag = true;
				}
				else if (item.LoadAfterUI == afterUI)
				{
					stringBuilder.Append(ConvertToDocumentWriteStatement(item.ToScriptBlock(page)));
					stringBuilder.Append("\n");
				}
			}
		}
		stringBuilder.Append("</script>\n");
		foreach (ScriptLinkInfo item2 in scriptLinks)
		{
			if (item2.OnDemand)
			{
				if (afterUI)
				{
					stringBuilder.Append(item2.ToScriptBlock(page));
					stringBuilder.Append("\n");
				}
				else if (item2.LoadAfterUI == afterUI)
				{
					stringBuilder.Append(item2.ToScriptBlock(page));
					stringBuilder.Append("\n");
				}
			}
		}
		if (flag)
		{
			stringBuilder.Append("<script type=\"text/javascript\">");
			foreach (ScriptLinkInfo item3 in scriptLinks)
			{
				if (!item3.OnDemand && !string.IsNullOrEmpty(item3.OnDemandKey))
				{
					stringBuilder.AppendFormat("RegisterSodDep(\"{0}\", \"{1}\");", item3.Filename, item3.OnDemandKey);
				}
			}
			stringBuilder.Append("</script>");
		}
		return stringBuilder.ToString();
	}

	internal static void RenderScriptBlock(Control ctrl, Page page, HtmlTextWriter writer, bool afterUI, bool noRenderAxdScripts, bool renderJSLinkScript)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			RenderScriptBlockInternal(ctrl, page, afterUI, writer, deltaPage: false, noRenderAxdScripts, renderJSLinkScript);
		}
		else
		{
			writer.Write(GenerateCompatibilityScriptBlock(page, afterUI));
		}
	}

	internal static void RenderScriptBlockDeltaPage(DeltaPage deltaPage, HtmlTextWriter writer, bool afterUI)
	{
		RenderScriptBlockInternal(null, deltaPage, afterUI, writer, deltaPage: true);
	}

	internal static void RenderScriptBlockInternal(Control ctrl, Page page, bool afterUI, HtmlTextWriter writer, bool deltaPage, bool noRenderAxdScripts = false, bool renderJSLinkScript = false)
	{
		if (!afterUI && !noRenderAxdScripts)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			foreach (ScriptReference axdReference in GetAxdReferences())
			{
				string referenceFromAxdReference = GetReferenceFromAxdReference(current, axdReference);
				if (deltaPage)
				{
					DeltaPage.EncodeString(writer, "scriptBlock", "ScriptPath", referenceFromAxdReference);
					continue;
				}
				Register(ctrl, page, referenceFromAxdReference, localizable: false);
				Register(ctrl, page, "blank.js", localizable: false);
			}
		}
		List<ScriptLinkInfo> scriptLinks = GetScriptLinks();
		Dictionary<LoadTimeLevel, StringBuilder> dictionary = new Dictionary<LoadTimeLevel, StringBuilder>();
		bool flag = false;
		LoadTimeLevel[] loadTimeLevels = LoadTimeLevels;
		foreach (LoadTimeLevel loadTimeLevel in loadTimeLevels)
		{
			dictionary[loadTimeLevel] = new StringBuilder();
			foreach (ScriptLinkInfo item in scriptLinks)
			{
				if (GetLoadTimeLevel(item) == loadTimeLevel)
				{
					if (item.OnDemand)
					{
						RenderScriptBlockOnDemand(page, afterUI, deltaPage, dictionary[loadTimeLevel], item);
					}
					else if (!string.IsNullOrEmpty(item.OnDemandKey) && !afterUI)
					{
						flag = true;
					}
					else if (string.IsNullOrEmpty(item.OnDemandKey) && !afterUI)
					{
						RenderScriptBlockInline(page, writer, deltaPage, dictionary[loadTimeLevel], item);
					}
				}
			}
		}
		StringBuilder stringBuilder = dictionary[LoadTimeLevel.Level7];
		if (flag)
		{
			if (!deltaPage)
			{
				stringBuilder.Append("<script type=\"text/javascript\">");
			}
			foreach (ScriptLinkInfo item2 in scriptLinks)
			{
				if (!item2.OnDemand && !string.IsNullOrEmpty(item2.OnDemandKey))
				{
					stringBuilder.AppendFormat("RegisterSodDep(\"{0}\", \"{1}\");", item2.Filename, item2.OnDemandKey);
				}
			}
			if (!deltaPage)
			{
				stringBuilder.Append("</script>");
			}
		}
		RenderUpdateUrlWhenServerRedirectsSciptBlock(page, writer, deltaPage);
		RenderOnePageSnapshotSciptBlock(page, writer, deltaPage);
		RenderKillSwitchScriptBlock(page, writer, deltaPage);
		if (renderJSLinkScript)
		{
			RenderStartupJSLinkScript(writer);
		}
		if (deltaPage)
		{
			DeltaPage deltaPage2 = page as DeltaPage;
			deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", stringBuilder.ToString());
			return;
		}
		LoadTimeLevel[] loadTimeLevels2 = LoadTimeLevels;
		foreach (LoadTimeLevel key in loadTimeLevels2)
		{
			writer.Write(dictionary[key].ToString());
		}
	}

	private static void RenderScriptBlockInline(Page page, HtmlTextWriter writer, bool deltaPage, StringBuilder sb, ScriptLinkInfo s)
	{
		if (deltaPage)
		{
			DeltaPage.EncodeString(writer, "scriptBlock", "ScriptPath", s.ToScriptUrl(page));
			return;
		}
		sb.Append(s.ToScriptBlock(page));
		sb.Append("\n");
	}

	private static void RenderScriptBlockOnDemand(Page page, bool afterUI, bool deltaPage, StringBuilder sbSOD, ScriptLinkInfo s)
	{
		if (!afterUI)
		{
			sbSOD.Append(s.ToOnDemandBlock(page, !deltaPage));
			sbSOD.Append("\n");
		}
	}

	private static void RenderKillSwitchScriptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
	{
		string text = "var g_SPOffSwitches=" + GetJsonKillSwitchesObject() + ";";
		if (deltaPage)
		{
			DeltaPage deltaPage2 = page as DeltaPage;
			deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text);
			return;
		}
		writer.Write("<script type=\"text/javascript\">");
		writer.WriteLine("// <![CDATA[ \n");
		writer.WriteLine(text);
		writer.WriteLine("// ]]>");
		writer.WriteLine("</script>");
	}

	private static void RenderUpdateUrlWhenServerRedirectsSciptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
	{
		if (SPKillSwitch.IsActivated(RegisterUpdateUrlWhenServerRedirectsKillSwitch, "5/18/2017", "RenderUpdateUrlWhenServerRedirectsSciptBlock") || !SPRequestModule.PageServerRedirectFeatureEnabled || !SPContext.IsCurrentContextInitialized || SPContext.Current.HttpRequestContext == null || SPContext.Current.HttpRequestContext.Request == null)
		{
			return;
		}
		HttpRequest request = SPContext.Current.HttpRequestContext.Request;
		string text = request.ServerVariables["ServerRedirectUrl"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			UriBuilder uriBuilder = new UriBuilder(text);
			if (string.CompareOrdinal(uriBuilder.Scheme.ToLowerInvariant(), "http") == 0 && SPGlobal.IsSPO)
			{
				uriBuilder.Scheme = "https";
			}
			text = ((!SPKillSwitch.IsActivated(ServerReidrectUrlLiteralEncodingKillSwitch, "08/02/2017", "ServerReidrectUrlLiteralEncodingKillSwitch")) ? SPHttpUtility.EcmaScriptStringLiteralEncode(uriBuilder.Uri.AbsoluteUri) : uriBuilder.Uri.AbsoluteUri);
			string text2 = ((!SPKillSwitch.IsActivated(ServerReidrectUrlFallBackBugFixKillSwitch, "06/19/2017", "ServerReidrectUrlFallBackBugFixKillSwitch")) ? ("\r\nif (Boolean(window.history) && Boolean(window.history.replaceState)) {\r\n    window.history.replaceState({reason: 'SPServerRedirect'}, 'SPServerRedirect', '" + text + "');\r\n} else {\r\n    window.location.href = '" + text + "';\r\n}") : ("\r\nif (Boolean(window.history) && Boolean(window.history.replaceState)) {\r\n    window.history.replaceState({reason: 'SPServerRedirect'}, 'SPServerRedirect', '" + text + "');\r\n} else {\r\n    window.location.href = '" + text + "';\r\n}"));
			if (deltaPage)
			{
				DeltaPage deltaPage2 = page as DeltaPage;
				deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text2);
				return;
			}
			writer.Write("<script type=\"text/javascript\">");
			writer.WriteLine("// <![CDATA[ \n");
			writer.WriteLine(text2);
			writer.WriteLine("// ]]>");
			writer.WriteLine("</script>");
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(23094428u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "register UpdateUrlWhenServerRedirectsSciptBlock uri format error for this url: {0}", text);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23094429u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "register UpdateUrlWhenServerRedirectsSciptBlock error: {0}", ex2);
		}
	}

	private static void RenderOnePageSnapshotSciptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
	{
		if (DeltaPage.ClassicToModernOnePageNavigationEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var _initGlobalSnapShot = {};");
			stringBuilder.Append("try { ");
			stringBuilder.Append("   if (Object.keys(_initGlobalSnapShot).length == 0) { ");
			stringBuilder.Append("      for (var memberIndex in window) { ");
			stringBuilder.Append("         if (Boolean(memberIndex)) { ");
			stringBuilder.Append("             _initGlobalSnapShot[memberIndex] = 1;");
			stringBuilder.Append("         }");
			stringBuilder.Append("      }");
			stringBuilder.Append("   }");
			stringBuilder.Append("} catch (ex) {};");
			if (deltaPage)
			{
				DeltaPage deltaPage2 = page as DeltaPage;
				deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", stringBuilder.ToString());
				return;
			}
			writer.Write("<script type=\"text/javascript\">");
			writer.WriteLine("// <![CDATA[ \n");
			writer.WriteLine(stringBuilder.ToString());
			writer.WriteLine("// ]]>");
			writer.WriteLine("</script>");
		}
	}

	private static void RenderStartupJSLinkScript(HtmlTextWriter writer)
	{
		writer.Write("<script type=\"text/javascript\">");
		writer.WriteLine("// <![CDATA[ \n");
		writer.WriteLine(XsltListViewWebPart.StartupJSLinkScript);
		writer.WriteLine("// ]]>");
		writer.WriteLine("</script>");
	}

	internal static string GetJsonKillSwitchesObject()
	{
		IReadOnlyCollection<Guid> activatedKillSwitches = SPKillSwitch.GetActivatedKillSwitches();
		StringBuilder stringBuilder = new StringBuilder(41 * activatedKillSwitches.Count + 2);
		stringBuilder.Append("{");
		bool flag = true;
		foreach (Guid item in activatedKillSwitches)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(item.ToString("D", CultureInfo.InvariantCulture).ToUpperInvariant());
			stringBuilder.Append("\":1");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private void ResolveScriptReferenceHandler(object sender, ScriptReferenceEventArgs e)
	{
		if (string.IsNullOrEmpty(e.Script.Path) && !ScriptManager.GetCurrent(Page).IsInAsyncPostBack)
		{
			ScriptReference scriptReference = (string.IsNullOrEmpty(e.Script.Path) ? new ScriptReference(e.Script.Name, e.Script.Assembly) : new ScriptReference(e.Script.Path));
			scriptReference.ResourceUICultures = e.Script.ResourceUICultures;
			scriptReference.ScriptMode = ScriptMode.Auto;
			GetAxdReferences().Add(scriptReference);
			ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(null, "blank.js", localizable: false, defer: false, loadAfterUI: false, null);
			e.Script.Path = scriptLinkInfo.ToScriptUrl(Page);
			e.Script.Assembly = string.Empty;
			e.Script.Name = string.Empty;
		}
	}

	private void ResolveCompositeScriptReference(object sender, CompositeScriptReferenceEventArgs e)
	{
		if (ScriptManager.GetCurrent(Page).IsInAsyncPostBack)
		{
			return;
		}
		bool flag = false;
		foreach (ScriptReference script in e.CompositeScript.Scripts)
		{
			if (string.Compare(script.Name, "MicrosoftAjax.js", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag && !string.IsNullOrEmpty(e.CompositeScript.Path))
		{
			ScriptReference scriptReference = new ScriptReference(e.CompositeScript.Path);
			scriptReference.ResourceUICultures = e.CompositeScript.ResourceUICultures;
			scriptReference.ScriptMode = ScriptMode.Auto;
			GetAxdReferences().Add(scriptReference);
			ScriptLinkInfo scriptLinkInfo = new ScriptLinkInfo(null, "blank.js", localizable: false, defer: false, loadAfterUI: false, null);
			e.CompositeScript.Path = scriptLinkInfo.ToScriptUrl(Page);
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Context.Items["sp-ScriptLinkControlRegistered"] = EmptyObject;
		if (string.IsNullOrEmpty(Name))
		{
			IsMinimalMode = true;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!string.IsNullOrEmpty(Name))
		{
			if (OnDemand)
			{
				RegisterOnDemand(Page, Page, Name, Localizable);
			}
			else if (LoadAfterUI)
			{
				RegisterScriptAfterUI(Page, Page, Name, Localizable, !m_deferSet || Defer);
			}
			else
			{
				Register(Page, Page, Name, Localizable, Defer, Language);
			}
		}
		_scriptManager = ScriptManager.GetCurrent(Page);
		if (ManageAxdScripts && _scriptManager != null && !Page.IsCallback)
		{
			_scriptManager.ResolveScriptReference += ResolveScriptReferenceHandler;
			_scriptManager.ResolveCompositeScriptReference += ResolveCompositeScriptReference;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ScriptLink), "flighting") && SPContext.Current != null && SPUtility.ContextCompatibilityLevel >= 15)
		{
			VariantConfigurationSnapshot defaultSnapshot = VariantConfiguration.GetDefaultSnapshot(SPContext.Current);
			string snippetForJavaScript = defaultSnapshot.SnippetForJavaScript;
			if (snippetForJavaScript != null)
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ScriptLink), "flighting", snippetForJavaScript);
			}
			defaultSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.Test, new KeyValuePair<string, string>[0]);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("ScriptLink Control Render"))
		{
			if (Page.Items["sp-ScriptLinkRendered"] != null)
			{
				return;
			}
			if (NoRenderAxdScripts)
			{
				GetScriptLinks().Clear();
				return;
			}
			if (m_enableCustomActions && !DeltaPage.IsStartPage)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						AddCustomActions();
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(6420248u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ScriptLink.Render - Suppressing UnauthorizedAccessException while adding custom actions since it's not required for guest users.");
					}
				}
			}
			RenderScriptBlock(this, Page, writer, afterUI: false, NoRenderAxdScripts, RenderJSLinkScript);
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				ScriptManager.RegisterStartupScript(this, typeof(ScriptLink), "script", GenerateCompatibilityScriptBlock(Page, afterUI: true), addScriptTags: false);
			}
			if (EnableScriptGlobalization)
			{
				string globalizationScript = GlobalizationScript;
				if (globalizationScript != null)
				{
					SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ScriptLink), "SPGlob", globalizationScript);
				}
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ScriptLink), "DeferWebFormInitCallback", "if (typeof(DeferWebFormInitCallback) == 'function') DeferWebFormInitCallback();");
			Page.Items["sp-ScriptLinkRendered"] = EmptyObject;
		}
	}

	private void AddCustomActions()
	{
		SPWeb sPWeb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
		if (sPWeb == null)
		{
			return;
		}
		SPList list = SPContext.Current.List;
		SPListItem sPListItem = SPContext.Current.Item as SPListItem;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		if (availableProvider == null)
		{
			return;
		}
		List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(SPContext.Current.Web, SPContext.Current.List, null, "ScriptLink", null);
		if (list2 == null || list2.Count <= 0)
		{
			return;
		}
		bool flag = sPWeb.CurrentUser != null && sPWeb.CurrentUser.IsSiteAuditor;
		foreach (SPCustomActionElement item in list2)
		{
			bool flag2 = flag;
			if (!flag)
			{
				SPBasePermissions rights = item.Rights;
				flag2 = ((sPListItem != null && !sPListItem.IsNew) ? sPListItem.DoesUserHavePermissionsForUI(rights) : (list?.DoesUserHavePermissionsForUI(rights) ?? sPWeb.DoesUserHavePermissions(rights)));
			}
			if (flag2)
			{
				if (!string.IsNullOrEmpty(item.ScriptSrc))
				{
					Register(this, Page, item.ScriptSrc, localizable: false);
				}
				if (!string.IsNullOrEmpty(item.ScriptBlock))
				{
					string script = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(item.ScriptBlock);
					SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ScriptLink), item.Id, script);
				}
			}
		}
	}

	private static LoadTimeLevel GetLoadTimeLevel(bool onDemand, bool loadAfterUI, bool defer, bool loadInlineLast)
	{
		int num = (Convert.ToUInt16(onDemand) << 3) | (Convert.ToUInt16(loadAfterUI) << 1) | (Convert.ToUInt16(defer) << 2) | Convert.ToUInt16(loadInlineLast);
		return LoadTimeLevelsByFlags[num];
	}

	private static LoadTimeLevel GetLoadTimeLevel(ScriptLinkInfo s)
	{
		return GetLoadTimeLevel(s.OnDemand, s.LoadAfterUI, s.Defer, s.LoadInlineLast);
	}

	private static ScriptDependency GetScriptDependency(string name)
	{
		name = name.ToLowerInvariant();
		ScriptDependency retval = null;
		string key = SPUtility.ContextCompatibilityLevel.ToString(CultureInfo.InvariantCulture) + "|" + name;
		if (s_scriptDependencies.TryGetValue(key, out retval))
		{
			return retval;
		}
		string text = null;
		if (name.EndsWith(".debug.js"))
		{
			text = name.Substring(0, name.Length - ".debug.js".Length);
		}
		else if (name.EndsWith(".js"))
		{
			text = name.Substring(0, name.Length - ".js".Length);
		}
		if (string.IsNullOrEmpty(text))
		{
			return retval;
		}
		string onDemandKey = text + ".js";
		text += ".xml";
		string fullName = SPUtility.GetVersionedGenericSetupPath("template\\xml", SPUtility.ContextCompatibilityLevel) + "\\" + text;
		retval = LoadScriptDependency(fullName);
		if (retval != null && string.IsNullOrEmpty(retval.OnDemandKey))
		{
			retval.OnDemandKey = onDemandKey;
		}
		s_scriptDependencies[key] = retval;
		return retval;
	}

	private static ScriptDependency LoadScriptDependency(string fullName)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (!File.Exists(fullName))
					{
						return null;
					}
					xmlDocument.Load(fullName);
				}
			}
			catch
			{
				throw;
			}
		}
		catch (IOException)
		{
			return null;
		}
		List<ScriptDependentFile> list = new List<ScriptDependentFile>();
		ScriptDependency scriptDependency = new ScriptDependency(null);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			if (childNode.Name.Equals("File", StringComparison.OrdinalIgnoreCase))
			{
				bool localized = false;
				bool loadDependency = true;
				string innerText = childNode.InnerText;
				XmlAttribute xmlAttribute = childNode.Attributes["Localized"];
				if (xmlAttribute != null && bool.Parse(xmlAttribute.Value))
				{
					localized = true;
				}
				xmlAttribute = childNode.Attributes["LoadDependency"];
				if (xmlAttribute != null && !bool.Parse(xmlAttribute.Value))
				{
					loadDependency = false;
				}
				ScriptDependentFile item = ((childNode.Attributes["ExcludedForExpFeature"] != null) ? new ScriptDependentFile(innerText, localized, loadDependency, includedForExpFeature: false, childNode.Attributes["ExcludedForExpFeature"].Value) : ((childNode.Attributes["IncludedForExpFeature"] == null) ? new ScriptDependentFile(innerText, localized, loadDependency) : new ScriptDependentFile(innerText, localized, loadDependency, includedForExpFeature: true, childNode.Attributes["IncludedForExpFeature"].Value)));
				list.Add(item);
			}
			else if (childNode.Name.Equals("AlternateName", StringComparison.OrdinalIgnoreCase))
			{
				if (childNode.Attributes["ExcludedForExpFeature"] != null)
				{
					scriptDependency.AlternateName = childNode.InnerText;
					scriptDependency.IncludedForExpFeature = false;
					scriptDependency.ExpFeatureIdStr = childNode.Attributes["ExcludedForExpFeature"].Value;
				}
				else if (childNode.Attributes["IncludedForExpFeature"] != null)
				{
					scriptDependency.AlternateName = childNode.InnerText;
					scriptDependency.IncludedForExpFeature = true;
					scriptDependency.ExpFeatureIdStr = childNode.Attributes["IncludedForExpFeature"].Value;
				}
			}
		}
		scriptDependency.DependentFiles = list;
		if (xmlDocument.DocumentElement.Attributes["OnDemandKey"] != null)
		{
			scriptDependency.OnDemandKey = xmlDocument.DocumentElement.Attributes["OnDemandKey"].Value;
		}
		return scriptDependency;
	}

	internal static bool IsExpFeatureEnabled(string featureIdStr)
	{
		if (int.TryParse(featureIdStr, out var result) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)result))
		{
			return true;
		}
		return false;
	}

	internal static string GetPageContextInfoJs()
	{
		if (SPContext.Current != null)
		{
			SPWeb web = SPContext.Current.Web;
			SPSite site = SPContext.Current.Site;
			string scriptLiteralToEncode = (string.IsNullOrEmpty(web.SiteLogoUrl) ? (SPUtility.GetLayoutsFolder(web) + "/images/siteicon.png") : web.SiteLogoUrl);
			StringBuilder stringBuilder = new StringBuilder();
			if (web != null)
			{
				stringBuilder.Append("var _fV4UI=");
				stringBuilder.Append((web.UIVersion > 3) ? "true;" : "false;");
				stringBuilder.Append("var _spPageContextInfo = {webServerRelativeUrl: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.ServerRelativeUrl));
				stringBuilder.Append("\", webAbsoluteUrl: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Url));
				stringBuilder.Append("\", siteAbsoluteUrl: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.Url));
				stringBuilder.Append("\", serverRequestPath: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(HttpContext.Current.Request.Path));
				stringBuilder.Append("\", layoutsUrl: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.ContextLayoutsFolder));
				stringBuilder.Append("\", webTitle: \"");
				if (web.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
				}
				else
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(""));
				}
				stringBuilder.Append("\", webTemplate: \"");
				if (web.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.WebTemplateId.ToString(CultureInfo.InvariantCulture)));
				}
				else
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(""));
				}
				stringBuilder.Append("\", tenantAppVersion: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPTenantAppUtils.GetTenantAppEtag(web)));
				stringBuilder.Append("\", isAppWeb: ");
				stringBuilder.Append(web.IsAppWeb ? "true" : "false");
				if (DateOptions.SupportsJapaneseEmperorNewEra2019())
				{
					stringBuilder.Append(", Has2019Era: ");
					stringBuilder.Append("true");
				}
				stringBuilder.Append(", hasManageWebPermissions: ");
				stringBuilder.Append(web.DoesUserHavePermissions(SPBasePermissions.ManageWeb) ? "true" : "false");
				stringBuilder.Append(", webLogoUrl: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode));
				stringBuilder.Append("\", webLanguage: ");
				stringBuilder.Append(web.Language);
				stringBuilder.Append(", currentLanguage: ");
				stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
				{
					stringBuilder.Append(", supportPoundStorePath: ");
					stringBuilder.Append("true");
					stringBuilder.Append(", supportPercentStorePath: ");
					stringBuilder.Append("true");
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportNGSCForTS))
				{
					web.SiteSubscriptionSettingsCache.EnsureCache();
					if (web.SiteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnTS)
					{
						stringBuilder.Append(", showNGSCDialogForSyncOnTS: ");
						stringBuilder.Append("true");
						if (SPFarm.IsSPO)
						{
							stringBuilder.Append(", isSPO: ");
							stringBuilder.Append("true");
						}
					}
				}
				stringBuilder.Append(", currentUICultureName: \"");
				stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.Name);
				stringBuilder.Append("\", currentCultureName: \"");
				stringBuilder.Append(Thread.CurrentThread.CurrentCulture.Name);
				stringBuilder.Append("\", clientServerTimeDelta: new Date(\"");
				stringBuilder.Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
				stringBuilder.Append("\") - new Date()");
				DateTime utcNow = DateTime.UtcNow;
				stringBuilder.Append(", updateFormDigestPageLoaded: new Date(\"");
				stringBuilder.Append(utcNow.ToString("o", CultureInfo.InvariantCulture));
				stringBuilder.Append("\")");
				stringBuilder.Append(", siteClientTag: \"");
				stringBuilder.Append(web.SiteClientTag.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("\", crossDomainPhotosEnabled:");
				stringBuilder.Append(site.WebApplication.CrossDomainPhotosEnabled ? "true" : "false");
				stringBuilder.Append(", webUIVersion:");
				stringBuilder.Append(web.UIVersion.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(", webPermMasks:");
				stringBuilder.Append(SPUtility.BasePermissionsToJson(web.EffectiveBasePermissions));
				if (SPContext.Current.ListId != Guid.Empty)
				{
					stringBuilder.AppendFormat(",pageListId:\"{0}\"", SPContext.Current.ListId.ToString("B"));
				}
				if (SPContext.IsPageDoclibItem)
				{
					stringBuilder.AppendFormat(",pageItemId:{0}", SPContext.Current.PageItemId);
				}
				PersonalizationScope personalizationScope = ((web.WebPartManager == null) ? PersonalizationScope.Shared : web.WebPartManager.Scope);
				stringBuilder.AppendFormat(", pagePersonalizationScope:{0}", (int)personalizationScope);
				if (web.CurrentUser != null)
				{
					stringBuilder.Append(",userId:");
					stringBuilder.Append(web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture));
					string text = web.CurrentUser.LoginName;
					if (web.Site.WebApplication.UseClaimsAuthentication && SPClaimProviderManager.IsEncodedClaim(text))
					{
						SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(text);
						if (sPClaim != null)
						{
							text = sPClaim.Value;
						}
					}
					stringBuilder.AppendFormat(",userLoginName:\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
					stringBuilder.AppendFormat(", systemUserKey:\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(web.CurrentUser.SystemUserKey));
					stringBuilder.Append(", isAnonymousGuestUser: ");
					stringBuilder.Append(web.CurrentUser.IsShareByLinkGuestUser ? "true" : "false");
					stringBuilder.Append(", isEmailAuthenticationGuestUser: ");
					stringBuilder.Append(web.CurrentUser.IsEmailAuthenticationGuestUser ? "true" : "false");
				}
				if (site != null)
				{
					SPWebApplication webApplication = site.WebApplication;
					stringBuilder.Append(", alertsEnabled:");
					if (webApplication != null && webApplication.AlertsEnabled && webApplication.IsEmailServerSet)
					{
						stringBuilder.Append("true");
					}
					else
					{
						stringBuilder.Append("false");
					}
					stringBuilder.Append(", siteServerRelativeUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath)));
					stringBuilder.AppendFormat("\", allowSilverlightPrompt:'{0}'", site.WebApplication.AllowSilverlightPrompt);
				}
				stringBuilder.Append(", themeCacheToken: \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.ThemeToken));
				stringBuilder.Append("\"");
				string themedCssFolderUrl = SPUtility.GetThemedCssFolderUrl();
				if (!string.IsNullOrEmpty(themedCssFolderUrl))
				{
					stringBuilder.Append(",\"themedCssFolderUrl\" : \"" + themedCssFolderUrl + "\"");
					StringCollection stringCollection = new StringCollection();
					StringCollection stringCollection2 = new StringCollection();
					HashSet<string> addedThemedImages = new HashSet<string>();
					HashSet<string> addedThemedImages2 = new HashSet<string>();
					AddImageToCollection(stringCollection, "spcommon.png", addedThemedImages);
					AddImageToCollection(stringCollection, "ellipsis.11x11x32.png", addedThemedImages);
					AddImageToCollection(stringCollection, "O365BrandSuite.95x30x32.png", addedThemedImages);
					AddImageToCollection(stringCollection, "socialcommon.png", addedThemedImages);
					AddImageToCollection(stringCollection, "spnav.png", addedThemedImages);
					SPWebPartManager webPartManager = web.WebPartManager;
					WebPartCollection webPartCollection = null;
					if (webPartManager != null)
					{
						webPartCollection = webPartManager.WebParts;
					}
					if (webPartCollection != null)
					{
						for (int i = 0; i < webPartCollection.Count; i++)
						{
							if (webPartCollection[i] is Microsoft.SharePoint.WebPartPages.WebPart webPart)
							{
								AddWebpartThemedImagesToCollection(stringCollection, webPart.GetThemedImages(), addedThemedImages);
								AddWebpartThemedImagesToCollection(stringCollection2, webPart.GetThemedLocalizedImages(), addedThemedImages2);
							}
						}
					}
					GenerateThemedImageJson(stringCollection, stringCollection2, stringBuilder);
				}
				if (SPContext.Current != null && SPContext.Current.HasRemoteContext && SPContext.Current.GetRemoteContext().IsGroupRemoteContext)
				{
					stringBuilder.Append(", isGroup: true");
				}
				bool flag = SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsSiteAdmin;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", isSiteAdmin: {0}", new object[1] { flag ? "true" : "false" });
				if (SPUtility.TryGetGridInformation(SPFarm.Local, out var _, out var environmentSubtype, out var _, out var _, out var _) && !string.IsNullOrEmpty(environmentSubtype))
				{
					stringBuilder.Append(", env: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(environmentSubtype));
					stringBuilder.Append("\"");
				}
				if (SPRequestModule.PageServerRedirectFeatureEnabled && HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.ServerVariables["ServerRedirectUrl"]))
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", serverRedirectedUrl: \"{0}\"", new object[1] { HttpContext.Current.Request.ServerVariables["ServerRedirectUrl"] }));
				}
				stringBuilder.Append("};");
				return stringBuilder.ToString();
			}
		}
		return string.Empty;
	}

	internal static void SharePointClientJs_Register(Page page)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(page, typeof(ScriptLink), "pagecontextinfo") && !SPRibbon.ToolbarRibbonAdapterDataRenderingOnly)
		{
			string text = null;
			if (!SPKillSwitch.IsActivated(UseSPPageContextInfoKillSwitch, "1/25/2017", "SwitchToSPPageContextInfoClass"))
			{
				text = SPPageContextInfo.Script;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = GetPageContextInfoJs();
			}
			if (!string.IsNullOrEmpty(text))
			{
				SPPageContentManager.RegisterClientScriptBlock(page, typeof(ScriptLink), "pagecontextinfo", text);
			}
		}
	}

	private static void AddImageToCollection(StringCollection themedImages, string imageToAdd, HashSet<string> addedThemedImages)
	{
		if (themedImages != null && (addedThemedImages == null || !addedThemedImages.Contains(imageToAdd)))
		{
			themedImages.Add(imageToAdd);
			addedThemedImages?.Add(imageToAdd);
		}
	}

	private static void AddWebpartThemedImagesToCollection(StringCollection themedImages, string[] webpartThemedImagesToAdd, HashSet<string> addedThemedImages)
	{
		if (webpartThemedImagesToAdd != null)
		{
			foreach (string imageToAdd in webpartThemedImagesToAdd)
			{
				AddImageToCollection(themedImages, imageToAdd, addedThemedImages);
			}
		}
	}

	private static void GenerateThemedImageJson(StringCollection StandardImageFileNames, StringCollection LocalizedImageFileNames, StringBuilder sb)
	{
		if (sb == null)
		{
			return;
		}
		bool flag = StandardImageFileNames != null && StandardImageFileNames.Count > 0;
		bool flag2 = LocalizedImageFileNames != null && LocalizedImageFileNames.Count > 0;
		if (!flag && !flag2)
		{
			return;
		}
		sb.Append(",\"themedImageFileNames\" : {");
		if (flag)
		{
			GenerateThemedImageJsonChunk(StandardImageFileNames, SPUtility.ContextImagesRoot, sb);
		}
		if (flag2)
		{
			if (flag)
			{
				sb.Append(",");
			}
			GenerateThemedImageJsonChunk(LocalizedImageFileNames, SPUtility.LocalizedContextImagesRoot, sb);
		}
		sb.Append("}");
	}

	private static void GenerateThemedImageJsonChunk(StringCollection ThemedImageFileNames, string ImageRootPath, StringBuilder sb)
	{
		if (ThemedImageFileNames == null || ThemedImageFileNames.Count == 0 || string.IsNullOrEmpty(ImageRootPath) || sb == null)
		{
			return;
		}
		bool flag = true;
		StringEnumerator enumerator = ThemedImageFileNames.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (flag)
				{
					flag = false;
					sb.Append("\"");
				}
				else
				{
					sb.Append(",\"");
				}
				int num = current.LastIndexOf('.');
				if (num > 0)
				{
					string themeKey = current.Substring(0, num);
					sb.Append(current);
					sb.Append("\" : \"");
					sb.Append(SPUtility.GetThemedImageFileName(ImageRootPath + current, themeKey));
					sb.Append("\"");
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static JapaneseEra[] GetJapaneseEras()
	{
		if (_japaneseEraCollection == null)
		{
			MethodInfo method = typeof(JapaneseCalendar).GetMethod("GetEraInfo", BindingFlags.Static | BindingFlags.NonPublic);
			object[] array = (object[])method.Invoke(null, null);
			Type type = Type.GetType("System.Globalization.EraInfo");
			FieldInfo field = type.GetField("eraName", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field2 = type.GetField("ticks", BindingFlags.Instance | BindingFlags.NonPublic);
			JapaneseEra[] array2 = new JapaneseEra[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				object obj = array[i];
				string eraName = (string)field.GetValue(obj);
				long ticks = (long)field2.GetValue(obj);
				DateTime dateTime = new DateTime(ticks);
				int year = dateTime.Year;
				int month = dateTime.Month;
				int day = dateTime.Day;
				array2[i] = new JapaneseEra(eraName, year, month, day);
			}
			_japaneseEraCollection = array2;
		}
		return _japaneseEraCollection;
	}

	private static void InitJs_Register(Page page)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(page, typeof(ScriptLink), "init-js-var") && SPContext.Current != null)
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var g_presenceEnabled = ");
				stringBuilder.Append(web.Site.WebApplication.PresenceEnabled ? "true;" : "false;");
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPDiagnosticsService local = SPDiagnosticsService.Local;
						bool flag = BrowserCEIPEnabled(local);
						string text = BrowserQoSDataPoints(local);
						bool flag2 = !(text == "[]") && BrowserCEIPQoSEnabled(local, flag);
						bool flag3 = BrowserCEIPRUMEnabled(local, flag);
						stringBuilder.Append("\nvar g_wsaEnabled = ");
						stringBuilder.Append(flag ? "true;" : "false;\n");
						stringBuilder.Append("\nvar g_correlationId = '");
						stringBuilder.Append(ULS.CorrelationGetVisibleID().ToString());
						stringBuilder.Append("';\n");
						stringBuilder.Append("var g_wsaQoSEnabled = ");
						stringBuilder.Append(flag2 ? "true;" : "false;\n");
						stringBuilder.Append("var g_wsaQoSDataPoints = ");
						stringBuilder.Append(text);
						stringBuilder.Append(";\n");
						stringBuilder.Append("var g_wsaRUMEnabled = ");
						stringBuilder.Append(flag3 ? "true;" : "false;\n");
						int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
						stringBuilder.Append("var g_wsaLCID = ");
						stringBuilder.Append(lCID);
						stringBuilder.Append(";\n");
						string value = ((SPContext.Current.List == null) ? "null" : ((int)SPContext.Current.List.BaseTemplate).ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append("var g_wsaListTemplateId = ");
						stringBuilder.Append(value);
						stringBuilder.Append(";\n");
						string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.WebTemplateConfiguration);
						stringBuilder.Append("var g_wsaSiteTemplateId = '");
						stringBuilder.Append(value2);
						stringBuilder.Append("';\n");
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
				if (!page.Items.Contains("ULSClientConfig") && ULSClientConfig.ReportingEnabled)
				{
					stringBuilder.Append(ULSClientConfig.GetULSScriptObject());
				}
				SPPageContentManager.RegisterClientScriptBlock(page, typeof(ScriptLink), "init-js-var", stringBuilder.ToString());
			}
		}
		SharePointClientJs_Register(page);
	}

	internal static bool BrowserCEIPEnabled(SPDiagnosticsService ds)
	{
		bool flag = false;
		try
		{
			SPFarm local = SPFarm.Local;
			if (ds.CEIPEnabled && local.Services.GetValue<SPWebService>().BrowserCEIPEnabled)
			{
				SPSite site = SPContext.Current.Site;
				SPWebApplication webApplication = site.WebApplication;
				if (webApplication != null)
				{
					flag = webApplication.BrowserCEIPEnabled;
				}
			}
			if (flag && SQM.IsSqmThrottled(89u, 0))
			{
				flag = false;
			}
		}
		catch (Exception ex)
		{
			if (ex is UnauthorizedAccessException)
			{
				ULS.SendTraceTag(6420252u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to access Properties from SubscriptionSettings. Turning BSQM Off");
			}
			else
			{
				ULS.SendExceptionTag(6420253u, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM opt in state");
			}
			flag = false;
		}
		return flag;
	}

	private static bool BrowserCEIPQoSEnabled(SPDiagnosticsService ds, bool browserCEIPEnabled)
	{
		bool result = false;
		try
		{
			if (ds != null)
			{
				result = ((!browserCEIPEnabled) ? (ds.CEIPQoSExtractionEnabled && ds.CEIPQoSEnabled) : ds.CEIPQoSExtractionEnabled);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6420254u, ULSCat.msoulscat_WSS_WebControls, ex, "There was an error during the checking of BSQM QoS flag");
		}
		ULS.SendTraceTag(6420255u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "fQoSEnabled is " + result);
		return result;
	}

	private static bool BrowserCEIPRUMEnabled(SPDiagnosticsService ds, bool browserCEIPEnabled)
	{
		bool result = false;
		try
		{
			if (ds != null && browserCEIPEnabled)
			{
				result = ds.ClientPerformanceMeasurementEnabled;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6420256u, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM RUM flag");
		}
		ULS.SendTraceTag(6420257u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "fRUMEnabled is " + result);
		return result;
	}

	private static string BrowserQoSDataPoints(SPDiagnosticsService ds)
	{
		string empty = string.Empty;
		try
		{
			if (ds != null && ds.CEIPQoSExtractCriterias != null && ds.CEIPQoSExtractCriterias.Count > 0)
			{
				Dictionary<uint, string> cEIPQoSExtractCriterias = ds.CEIPQoSExtractCriterias;
				bool flag = true;
				empty += "[";
				foreach (KeyValuePair<uint, string> item in cEIPQoSExtractCriterias)
				{
					if (!flag)
					{
						empty += ",";
					}
					empty += item.Key.ToString(CultureInfo.InvariantCulture);
					flag = false;
				}
				empty += "]";
			}
			else
			{
				empty = "[]";
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6420258u, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM QoS data points");
			empty = "[]";
		}
		ULS.SendTraceTag(6420259u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "QoS data point list: " + empty);
		return empty;
	}
}
