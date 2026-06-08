using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000810 RID: 2064
	[Guid("F8C81FDE-FDD6-4D21-A933-BB78CE8CEEB6")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPAllSitesJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060054CF RID: 21711 RVA: 0x0028F495 File Offset: 0x0028D695
		protected SPAllSitesJobDefinition()
		{
		}

		// Token: 0x060054D0 RID: 21712 RVA: 0x0028F49D File Offset: 0x0028D69D
		protected SPAllSitesJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x060054D1 RID: 21713 RVA: 0x0028F4A8 File Offset: 0x0028D6A8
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
				bool flag;
				i = SPUtility.BinarySearchWithFallback<string>(names, text, StringComparer.OrdinalIgnoreCase, out flag);
				if (flag)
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
			while (i < count)
			{
				if (i == 0 && num == 1)
				{
					base.UpdateProgress(5);
				}
				string text2 = string.Empty;
				using (SPSite spsite = sites[i])
				{
					if (spsite != null)
					{
						this.ProcessSite(spsite, jobState);
						text2 = spsite.Url;
					}
					else
					{
						ULS.SendTraceTag(1667314284U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Job: {0} skipped processing a site '{1}' which could not be retrieved.", new object[]
						{
							this.Name,
							names[i]
						});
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
					base.UpdateProgress((int)num2);
				}
				ULS.SendTraceTag(846035303U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Job: {0} finished processing site: {1}", new object[] { this.Name, text2 });
				i++;
			}
			if ((i - 1) % num != 0)
			{
				base.UpdateProgress(100);
			}
		}

		// Token: 0x060054D2 RID: 21714
		public abstract void ProcessSite(SPSite site, SPJobState jobState);

		// Token: 0x0400341C RID: 13340
		private const string LastSitePathKey = "LastSitePath";
	}
}
