using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.SPSQLConfigure
{
	// Token: 0x020006C3 RID: 1731
	internal class SQLDBCheckTimerJob : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x00219B6C File Offset: 0x00217D6C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SQLDBCheckTimerJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x060043E1 RID: 17377 RVA: 0x00219B7E File Offset: 0x00217D7E
		public override string Description
		{
			get
			{
				return SPResource.GetString("SQLDBCheckTimerJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x00219B90 File Offset: 0x00217D90
		public SQLDBCheckTimerJob()
		{
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x00219B98 File Offset: 0x00217D98
		public SQLDBCheckTimerJob(SPService service)
			: base("job-SQLDBCheckTimerJob", service)
		{
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x00219BA6 File Offset: 0x00217DA6
		public override void Execute(SPJobState jobState)
		{
			this.CheckSPContentDatabaseCollectionIntegrity();
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x00219BB0 File Offset: 0x00217DB0
		private void CheckSPContentDatabaseCollectionIntegrity()
		{
			bool flag = true;
			if (SPWebService.ContentService != null && SPWebService.ContentService.WebApplications != null && SPWebService.ContentService.WebApplications.Count > 0)
			{
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					if (!(spwebApplication == null))
					{
						SPContentDatabaseCollection contentDatabases = spwebApplication.ContentDatabases;
						if (contentDatabases != null)
						{
							string text;
							try
							{
								IList<Guid> list = contentDatabases.CheckIntegrity(flag);
								if (list.Count > 0)
								{
									text = string.Format(CultureInfo.InvariantCulture, "Found corrupted SPContentDatabaseCollection entries [WebApp={0}; Count={1}; IDs={2}; Repair?={3}]", new object[]
									{
										spwebApplication.Name,
										list.Count,
										string.Join<Guid>(",", list),
										flag
									});
								}
								else
								{
									text = string.Format(CultureInfo.InvariantCulture, "No SPContentDatabaseCollection corruption found [WebApp={0}; Repair?={1}]", new object[] { spwebApplication.Name, flag });
								}
							}
							catch (Exception ex)
							{
								text = string.Format(CultureInfo.InvariantCulture, "SPContentDatabaseCollection corruption check failed on [WebApp={0}; Repair?={1}]. Exception=[{2}]", new object[] { spwebApplication.Name, flag, ex });
							}
							ULS.SendTraceTag(590402063U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, text);
						}
					}
				}
			}
		}

		// Token: 0x04002B44 RID: 11076
		internal const string DefaultName = "job-SQLDBCheckTimerJob";
	}
}
