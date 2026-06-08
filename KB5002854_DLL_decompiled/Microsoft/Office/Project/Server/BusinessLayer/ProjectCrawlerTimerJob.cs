using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectCrawlerTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "ProjectCrawler";

	public string DisplayName => PSResourceManager.PSI.GetString("PROJECTCRAWLER_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("PROJECTCRAWLER_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => SPSchedule.FromString("every 5 minutes between 0 and 59");

	public void Execute(IPlatformContext context)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		Admin admin = new Admin(context);
		DataSet allProjectsAndWorkspaces = admin.GetAllProjectsAndWorkspaces();
		List<Exception> list = new List<Exception>();
		foreach (DataRow row in allProjectsAndWorkspaces.Tables[0].Rows)
		{
			Guid guid = row.Field<Guid>("PROJ_UID");
			if (string.IsNullOrEmpty(row["WSS_WORKSPACE_URL"] as string))
			{
				continue;
			}
			bool flag = false;
			try
			{
				flag = Project.IsProjectInVisibilityMode(context, guid, row);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5810369u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Workspace for project {0} is not valid, not crawling. [Exception={1}][StackTrace={2}]", guid, ex.Message, ex.StackTrace);
				continue;
			}
			if (!flag)
			{
				continue;
			}
			ULS.SendTraceTag(5810370u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Starting to crawl {0}", guid);
			try
			{
				SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Crawl of project {0}", new object[1] { guid }));
				try
				{
					context.Error.ClearAllErrors();
					ProjectModeVisibility projectModeVisibility = new ProjectModeVisibility(context, ignoreErrorsNotFatalToSynchronizer: true);
					projectModeVisibility.SyncronizeTasksInVisibilityMode(guid, row);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex2)
			{
				Guid workspaceId = Project.GetWorkspaceId(row["WSS_WORKSPACE_URL"] as string);
				ULS.SendExceptionTag(5810371u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex2, "Exception while crawling {0} on project site {1}. {2}", guid, workspaceId.ToString(), ex2);
				list.Add(ex2);
			}
			ULS.SendTraceTag(5810372u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Finish crawling {0}", guid);
		}
		allProjectsAndWorkspaces = null;
		if (list.Any())
		{
			throw new AggregateException(list);
		}
	}
}
