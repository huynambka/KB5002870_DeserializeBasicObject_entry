using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal interface IBulkSyncAction
{
	void SetContext(IPlatformContext platformContext, bool isRefreshAction);

	void Execute();
}
