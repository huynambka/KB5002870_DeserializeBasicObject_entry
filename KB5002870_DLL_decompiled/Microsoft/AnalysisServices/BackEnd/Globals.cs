using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public static class Globals
{
	public static bool PowerPivotStopCheckingUpdateTime { get; set; }

	public static void SetStringResourceCulture()
	{
		StorageSR.Culture = LocaleManager.CurrentUICulture;
	}
}
