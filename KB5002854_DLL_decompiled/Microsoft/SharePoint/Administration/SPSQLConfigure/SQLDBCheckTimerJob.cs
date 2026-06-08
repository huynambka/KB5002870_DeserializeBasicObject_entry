using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.SPSQLConfigure;

internal class SQLDBCheckTimerJob : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "job-SQLDBCheckTimerJob";

	public override string DisplayName => SPResource.GetString("SQLDBCheckTimerJobDefinitionTitle");

	public override string Description => SPResource.GetString("SQLDBCheckTimerJobDefinitionDescription");

	public SQLDBCheckTimerJob()
	{
	}

	public SQLDBCheckTimerJob(SPService service)
		: base("job-SQLDBCheckTimerJob", service)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		CheckSPContentDatabaseCollectionIntegrity();
	}

	private void CheckSPContentDatabaseCollectionIntegrity()
	{
		bool flag = true;
		if (!(SPWebService.ContentService != null) || SPWebService.ContentService.WebApplications == null || SPWebService.ContentService.WebApplications.Count <= 0)
		{
			return;
		}
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			if (webApplication == null)
			{
				continue;
			}
			SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
			if (contentDatabases != null)
			{
				string output;
				try
				{
					IList<Guid> list = contentDatabases.CheckIntegrity(flag);
					output = ((list.Count <= 0) ? string.Format(CultureInfo.InvariantCulture, "No SPContentDatabaseCollection corruption found [WebApp={0}; Repair?={1}]", new object[2] { webApplication.Name, flag }) : string.Format(CultureInfo.InvariantCulture, "Found corrupted SPContentDatabaseCollection entries [WebApp={0}; Count={1}; IDs={2}; Repair?={3}]", webApplication.Name, list.Count, string.Join(",", list), flag));
				}
				catch (Exception ex)
				{
					output = string.Format(CultureInfo.InvariantCulture, "SPContentDatabaseCollection corruption check failed on [WebApp={0}; Repair?={1}]. Exception=[{2}]", new object[3] { webApplication.Name, flag, ex });
				}
				ULS.SendTraceTag(590402063u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, output);
			}
		}
	}
}
