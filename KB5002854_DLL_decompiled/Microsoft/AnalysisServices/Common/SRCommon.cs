using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.AnalysisServices.Common;

[CompilerGenerated]
internal class SRCommon
{
	[CompilerGenerated]
	public class Keys
	{
		public const string SQMTrayNotificationCaption = "SQMTrayNotificationCaption";

		public const string SQMTrayNotificationText = "SQMTrayNotificationText";

		public const string SQMTitle = "SQMTitle";

		public const string SQMTitle_Excel = "SQMTitle_Excel";

		public const string Error_UserNameIsBlank = "Error_UserNameIsBlank";

		public const string TranslationsError_ErrorLogMessage = "TranslationsError_ErrorLogMessage";

		public const string FWC_Dialog = "FWC_Dialog";

		public const string FWC_Warning = "FWC_Warning";

		public const string FWC_NewCalcTable = "FWC_NewCalcTable";

		public const string FWC_TwoWayCrossFilter = "FWC_TwoWayCrossFilter";

		public const string FWC_OneToOne = "FWC_OneToOne";

		public const string FWC_DatetimeToDate = "FWC_DatetimeToDate";

		public const string FWC_CannotDisplayShort = "FWC_CannotDisplayShort";

		public const string FWC_CannotDisplayLong = "FWC_CannotDisplayLong";

		public const string SortByCategory = "SortByCategory";

		public const string SortAlphabetically = "SortAlphabetically";

		public const string ComboSourceColumnAccessibleName = "ComboSourceColumnAccessibleName";

		public const string ComboTargetColumnAccessibleName = "ComboTargetColumnAccessibleName";

		private static ResourceManager resourceManager = new ResourceManager(typeof(SRCommon).FullName, typeof(SRCommon).Module.Assembly);

		private static CultureInfo _culture = null;

		public static CultureInfo Culture
		{
			get
			{
				return _culture;
			}
			set
			{
				_culture = value;
			}
		}

		private Keys()
		{
		}

		public static string GetString(string key)
		{
			return resourceManager.GetString(key, _culture);
		}

		public static string GetString(string key, object arg0)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2);
		}
	}

	public static CultureInfo Culture
	{
		get
		{
			return Keys.Culture;
		}
		set
		{
			Keys.Culture = value;
		}
	}

	public static string SQMTrayNotificationCaption => Keys.GetString("SQMTrayNotificationCaption");

	public static string SQMTrayNotificationText => Keys.GetString("SQMTrayNotificationText");

	public static string SQMTitle => Keys.GetString("SQMTitle");

	public static string SQMTitle_Excel => Keys.GetString("SQMTitle_Excel");

	public static string Error_UserNameIsBlank => Keys.GetString("Error_UserNameIsBlank");

	public static string FWC_Dialog => Keys.GetString("FWC_Dialog");

	public static string FWC_NewCalcTable => Keys.GetString("FWC_NewCalcTable");

	public static string FWC_TwoWayCrossFilter => Keys.GetString("FWC_TwoWayCrossFilter");

	public static string FWC_OneToOne => Keys.GetString("FWC_OneToOne");

	public static string FWC_DatetimeToDate => Keys.GetString("FWC_DatetimeToDate");

	public static string FWC_CannotDisplayShort => Keys.GetString("FWC_CannotDisplayShort");

	public static string FWC_CannotDisplayLong => Keys.GetString("FWC_CannotDisplayLong");

	public static string SortByCategory => Keys.GetString("SortByCategory");

	public static string SortAlphabetically => Keys.GetString("SortAlphabetically");

	public static string ComboSourceColumnAccessibleName => Keys.GetString("ComboSourceColumnAccessibleName");

	public static string ComboTargetColumnAccessibleName => Keys.GetString("ComboTargetColumnAccessibleName");

	protected SRCommon()
	{
	}

	public static string TranslationsError_ErrorLogMessage(string SheetName, string RowNumber, string ObjectName)
	{
		return Keys.GetString("TranslationsError_ErrorLogMessage", SheetName, RowNumber, ObjectName);
	}

	public static string FWC_Warning(string feature)
	{
		return Keys.GetString("FWC_Warning", feature);
	}
}
