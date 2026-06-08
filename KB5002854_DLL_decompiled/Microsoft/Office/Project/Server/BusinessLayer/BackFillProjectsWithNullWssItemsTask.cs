using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class BackFillProjectsWithNullWssItemsTask : IProjectCleanupTask
{
	private const int maxProjectsToBackFill = 100;

	public void ExecuteTask(IPlatformContext context)
	{
		if (!KillSwitch.BackfillNullOwnerWssItems_IsActivated && AddOwnerUserClaimsAccountDatabaseUpgrade.IsInstalled(context.Dal))
		{
			ExecuteBackFillProjectsWithNullWssItems(context);
		}
	}

	private void ExecuteBackFillProjectsWithNullWssItems(IPlatformContext context)
	{
		ULS.SendTraceTag(36995596u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Starting BackFillProjectsWithNullWssItemsTask for Site:{0}.", context.SiteId);
		IEnumerable<Guid> enumerable = null;
		try
		{
			DataTable dataTable = context.Dal.Reporting.ReportingProject.GetProjectsWithNullOwnerWssItems().Tables[0];
			ULS.SendTraceTag(36995597u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "There are {0} projects that need to be backfilled for Site:{1}. Executing backfill of projects.", dataTable.Rows.Count, context.SiteId);
			int count = ((dataTable.Rows.Count <= 100) ? dataTable.Rows.Count : 100);
			enumerable = (from row in dataTable.Rows.OfType<DataRow>()
				select row.GetValue<Guid>("Item")).Take(count);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36995598u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to get the list of projects for site:{0} to backfill. Exception :{1}", context.SiteId, ex);
		}
		if (enumerable == null)
		{
			return;
		}
		Project project = new Project(context);
		foreach (Guid item in enumerable)
		{
			Guid guid = PSUtility.NewSequentialUid();
			context.Error.SendTraceTag(36995599u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Backfilling project: ProjUid = {0}, JobUid = {1}", item, guid);
			try
			{
				project.QueueSynchronizeProjectWorkspace(guid, item, forceFullSync: true);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36995600u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to backfill project {0} for site:{1}. Exception:{2}", item, context.SiteId, ex2);
			}
		}
	}
}
