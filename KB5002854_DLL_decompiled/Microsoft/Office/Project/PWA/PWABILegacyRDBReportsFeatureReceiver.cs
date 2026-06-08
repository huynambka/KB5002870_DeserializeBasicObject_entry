using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.PWA;

internal sealed class PWABILegacyRDBReportsFeatureReceiver : PWABIReportsFeatureReceiverBase
{
	protected override string FeatureName => "PWABILegacyRDBReportsFeatureReceiver";

	protected override ProjectServerReportCenter.ContentTarget ContentTarget => ProjectServerReportCenter.ContentTarget.ForOData;
}
