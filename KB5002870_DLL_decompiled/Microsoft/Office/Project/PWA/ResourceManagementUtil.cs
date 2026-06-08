using System;

namespace Microsoft.Office.Project.PWA;

public class ResourceManagementUtil
{
	private PJContext _context;

	public ResourceManagementUtil(PJContext pjContext)
	{
		_context = pjContext;
	}

	public bool ShouldDisplayRMBanner()
	{
		return false;
	}

	public string GetResourceManagementBanner()
	{
		int num = (int)Math.Ceiling(PJUtility.ConvertUtcToLocal(new DateTime(2016, 10, 3)).Subtract(PJUtility.GetTodaysLocalDate()).TotalDays);
		return PJUtility.GetLocalizedString("NEW_RESOURCE_MANAGEMENT_FEATURE_COUNTDOWN_BANNER", (num >= 0) ? num : 0, PJUtility.FormatString("<a href=\"{0}\">{1}</a>", _context.GetPWAPageUrl("Admin/ServerConfig.aspx"), PJUtility.GetLocalizedString("NEW_RESOURCE_MANAGEMENT_FEATURE_COUNTDOWN_BANNER_LINK_TEXT")));
	}
}
