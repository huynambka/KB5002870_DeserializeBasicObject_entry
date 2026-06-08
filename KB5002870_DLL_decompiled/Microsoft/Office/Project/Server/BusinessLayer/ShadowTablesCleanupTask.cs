using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ShadowTablesCleanupTask : IProjectCleanupTask
{
	private const int maxProjectsToCleanup = 100;

	private static readonly Guid runShadowTablesCleanupJob = new Guid("b696f26b-632d-41b9-a374-73103d68556d");

	public void ExecuteTask(IPlatformContext context)
	{
		if (!SPKillSwitch.IsActivated(runShadowTablesCleanupJob, "4/12/2018", "ProjectServer_RunShadowTablesCleanupJob"))
		{
			ULS.SendTraceTag(36995601u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Starting ShadowTablesCleanupJob for Site:{0}", context.SiteId);
			ExecuteCustomFieldValuesShadowTableCleanup(context);
		}
	}

	private void ExecuteCustomFieldValuesShadowTableCleanup(IPlatformContext context)
	{
		ULS.SendTraceTag(36995602u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Executing custom field values shadow table cleanup for Site:{0}", context.SiteId);
		IEnumerable<Guid> enumerable = null;
		try
		{
			DataTable dataTable = context.Dal.Operational.Project.GetPublishedProjectCustomFieldValuesShadowProjectIds().Tables[0];
			enumerable = (from row in dataTable.Rows.OfType<DataRow>()
				select row.GetValue<Guid>("Item")).Take(100);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36995603u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to get the list of projects for site:{0} to cleanup custom field values shadow table. Exception : {1}", context.SiteId, ex);
		}
		if (enumerable == null)
		{
			return;
		}
		foreach (Guid item in enumerable)
		{
			DBRevision reportingLastKnownProjectRevision = context.Dal.Reporting.ReportingProject.GetReportingLastKnownProjectRevision(item);
			DBRevision reportingLastKnownResourcePlanRevision = context.Dal.Reporting.ReportingProject.GetReportingLastKnownResourcePlanRevision(item);
			context.Dal.Operational.Project.DeletePublishedProjectCustomFieldValuesShadowTables(item, reportingLastKnownProjectRevision.RevisionCounter);
			context.Dal.Operational.Project.DeletePublishedProjectResourcePlanCustomFieldValuesShadowTables(item, reportingLastKnownResourcePlanRevision.RevisionCounter);
		}
	}
}
