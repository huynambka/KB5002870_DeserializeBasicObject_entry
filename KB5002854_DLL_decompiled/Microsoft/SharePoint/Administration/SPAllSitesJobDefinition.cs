using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("F8C81FDE-FDD6-4D21-A933-BB78CE8CEEB6")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAllSitesJobDefinition : SPContentDatabaseJobDefinition
{
	private const string LastSitePathKey = "LastSitePath";

	protected SPAllSitesJobDefinition()
	{
	}

	protected SPAllSitesJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (contentDatabase == null)
		{
			throw new ArgumentException("contentDatabase");
		}
		if (jobState == null)
		{
			throw new ArgumentException("jobState");
		}
		int i = 0;
		string text = jobState["LastSitePath"] as string;
		SPSiteCollection sites = contentDatabase.Sites;
		string[] names = sites.Names;
		if (text != null && names.Length > 0)
		{
			i = SPUtility.BinarySearchWithFallback(names, text, StringComparer.OrdinalIgnoreCase, out var found);
			if (found)
			{
				i++;
			}
		}
		int count = sites.Count;
		int num = count / 20;
		if (num == 0)
		{
			num = 1;
		}
		for (; i < count; i++)
		{
			if (i == 0 && num == 1)
			{
				UpdateProgress(5);
			}
			string text2 = string.Empty;
			using (SPSite sPSite = sites[i])
			{
				if (sPSite != null)
				{
					ProcessSite(sPSite, jobState);
					text2 = sPSite.Url;
				}
				else
				{
					ULS.SendTraceTag(1667314284u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Job: {0} skipped processing a site '{1}' which could not be retrieved.", Name, names[i]);
				}
			}
			if (jobState.ShouldStop)
			{
				return;
			}
			jobState["LastSitePath"] = names[i];
			if (i % num == 0)
			{
				float num2 = (float)(i + 1) / (float)count * 100f;
				UpdateProgress((int)num2);
			}
			ULS.SendTraceTag(846035303u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Job: {0} finished processing site: {1}", Name, text2);
		}
		if ((i - 1) % num != 0)
		{
			UpdateProgress(100);
		}
	}

	public abstract void ProcessSite(SPSite site, SPJobState jobState);
}
