using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.PWA;

internal sealed class PWABIODataReportsFeatureReceiver : PWABIReportsFeatureReceiverBase
{
	protected override string FeatureName => "PWABIODataReportsFeatureReceiver";

	protected override ProjectServerReportCenter.ContentTarget ContentTarget => ProjectServerReportCenter.ContentTarget.ForOData;
}
