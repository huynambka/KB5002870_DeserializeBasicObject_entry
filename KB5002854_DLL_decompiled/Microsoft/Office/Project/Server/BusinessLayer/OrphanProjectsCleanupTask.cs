using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OrphanProjectsCleanupTask : IProjectCleanupTask
{
	private const int maxProjectsToDelete = 20;

	public void ExecuteTask(IPlatformContext context)
	{
		ULS.SendTraceTag(19429261u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Starting OrphanProjectsCleanupTask for Site:{0}. Executing Delete", context.SiteId);
		IEnumerable<Guid> enumerable = null;
		try
		{
			DataTable dataTable = context.Dal.Operational.Admin.GetOrphanProjects().Tables[0];
			int count = ((dataTable.Rows.Count <= 20) ? dataTable.Rows.Count : 20);
			enumerable = (from dr in dataTable.Rows.OfType<DataRow>()
				orderby dr.GetValue<DateTime>("MOD_DATE")
				select dr.GetValue<Guid>("PROJ_UID")).Take(count);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19429262u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to get orphan projects for site:{0}. Exception:{1}", context.SiteId, ex);
		}
		if (enumerable == null)
		{
			return;
		}
		Project project = new Project(context);
		foreach (Guid item in enumerable)
		{
			Guid guid = PSUtility.NewSequentialUid();
			context.Error.SendTraceTag(19429263u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Deleting orphan project: ProjUid = {0}, JobUid = {1}", item, guid);
			try
			{
				project.DeletePublishedProject(item, guid, fDelWSS: false);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19429264u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to delete orphan project {0} for site:{1}. Exception:{2}", item, context.SiteId, ex2);
			}
		}
	}
}
