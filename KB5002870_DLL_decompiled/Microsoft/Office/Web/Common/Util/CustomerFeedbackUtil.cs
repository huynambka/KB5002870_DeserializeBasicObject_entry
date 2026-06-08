using System.Globalization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Util;

public static class CustomerFeedbackUtil
{
	public static bool IsFeedbackEnabled(BaseDocument baseDoc, CultureInfo uiCultureInfo)
	{
		if (baseDoc == null || baseDoc.SuppressFeedback)
		{
			return false;
		}
		if (!Config.GetValue("ShowFeedbackLink", defaultValue: false))
		{
			return false;
		}
		if (IsFeedbackDisabledForTenant(baseDoc))
		{
			return false;
		}
		return FeedbackEnabledForCurrentLanguage(uiCultureInfo);
	}

	private static bool FeedbackEnabledForCurrentLanguage(CultureInfo uiCultureInfo)
	{
		bool result = true;
		if (!Config.GetValue("FeedbackEnabledForAllLanguages", defaultValue: false))
		{
			int lCID = uiCultureInfo.LCID;
			if (lCID != 1033 && lCID != 1041 && lCID != 1046 && lCID != 3082 && lCID != 1025)
			{
				result = false;
			}
		}
		return result;
	}

	public static bool IsFeedbackExternal()
	{
		if (Config.IsProductionEnvironment())
		{
			return !DogfoodUtil.IsDogfoodEnvironment();
		}
		return false;
	}

	private static bool IsFeedbackDisabledForTenant(BaseDocument baseDoc)
	{
		if (baseDoc != null && baseDoc.TenantId.Length > 0)
		{
			return ConfigSettingsUtil.ListValueContainsEntry("ControllerServiceOCVTenantOptoutList", baseDoc.TenantId);
		}
		return false;
	}
}
