using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A8E RID: 2702
	[Guid("6ad41208-c1ee-4003-898f-2ef02c313b42")]
	internal class SPWebInfoJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x0600733C RID: 29500 RVA: 0x003522FC File Offset: 0x003504FC
		public SPWebInfoJobDefinition()
		{
		}

		// Token: 0x0600733D RID: 29501 RVA: 0x00352304 File Offset: 0x00350504
		public SPWebInfoJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002153 RID: 8531
		// (get) Token: 0x0600733E RID: 29502 RVA: 0x0035230E File Offset: 0x0035050E
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobWebInfo", new object[0]);
			}
		}

		// Token: 0x0600733F RID: 29503 RVA: 0x00352320 File Offset: 0x00350520
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			int num = 0;
			bool flag = true;
			string text = string.Empty;
			DateTime utcNow = DateTime.UtcNow;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebInfoJob", TaggingUtilities.ReserveTag(7222934U), TaggingUtilities.ReserveTag(7222935U), TaggingUtilities.ReserveTag(7222936U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPUsageManager local = SPUsageManager.Local;
					if (local == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222937U), "SPUsageManager for SiteInfoJob was null", null);
						return;
					}
					if (!local.LoggingEnabled)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222938U), "SPUsageManager for SiteInfoJob did not have logging enabled", null);
						return;
					}
					SPWebQuery spwebQuery = new SPWebQuery(contentDatabase);
					if (jobState["LastSiteId"] != null)
					{
						spwebQuery.SiteIdStart = (Guid)jobState["LastSiteId"];
					}
					if (jobState["LastWebId"] != null)
					{
						spwebQuery.WebIdStart = (Guid)jobState["LastWebId"];
					}
					SPWebInfoCollection spwebInfoCollection = spwebQuery.Execute();
					foreach (SPWebInfo spwebInfo in spwebInfoCollection)
					{
						local.LogUsage(new SPWebInfoUsageEntry
						{
							WebId = new Guid?(spwebInfo.Id),
							ContentDBId = new Guid?(contentDatabase.Id),
							SiteId = new Guid?(spwebInfo.SiteId),
							ParentWebId = new Guid?(spwebInfo.ParentWebId),
							TimeCreated = spwebInfo.TimeCreated,
							DayLastAccessed = this.Convert2Date(spwebInfo.DayLastAccessed),
							WebTemplate = spwebInfo.WebTemplateId,
							MasterUrl = spwebInfo.MasterUrl,
							CustomMasterUrl = spwebInfo.CustomMasterUrl,
							Language = spwebInfo.Language,
							AllowMUI = spwebInfo.AllowMUI,
							AlternateMUICultures = spwebInfo.AlternateMUICultures,
							OverwriteMUICultures = spwebInfo.OverwriteMUICultures,
							ThemeDefinition = spwebInfo.ThemeDefinition,
							AlternateCssUrl = spwebInfo.AlternateCssUrl,
							CustomizedCss = spwebInfo.CustomizedCss,
							CustomJavaScriptFileUrl = spwebInfo.CustomJavaScriptFileUrl,
							AlternateHeaderUrl = spwebInfo.AlternateHeaderUrl,
							SiteLogoUrl = spwebInfo.SiteLogoUrl
						});
						num++;
						jobState["LastSiteId"] = spwebInfo.SiteId;
						jobState["LastWebId"] = spwebInfo.Id;
					}
				}
				catch (Exception ex)
				{
					text = ex.ToString();
					flag = false;
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222939U), ex, null);
				}
				finally
				{
					jobState["LastSiteId"] = null;
					jobState["LastWebId"] = null;
				}
				int num2 = (int)(DateTime.UtcNow - utcNow).TotalSeconds;
				try
				{
					SPSimpleUsageEventLog.WriteLog("StaticDataUploader", new Dictionary<string, object>
					{
						{ "DataType", "AllWebs" },
						{ "ContentDBId", contentDatabase.Id },
						{ "TimerJobRunningResult", flag },
						{ "RunningTimeInSec", num2 },
						{ "RecordNumber", num },
						{ "ErrorMessage", text }
					});
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(3732120U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "logging telemetry stream for the WebInfo failed with an exception: {0}", new object[] { ex2.ToString() });
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06007340 RID: 29504 RVA: 0x00352744 File Offset: 0x00350944
		private DateTime? Convert2Date(short dayLastAccess)
		{
			if (dayLastAccess == 0)
			{
				return null;
			}
			DateTime dateTime = new DateTime(1899, 1, 1);
			return new DateTime?(dateTime.AddDays((double)((ushort)dayLastAccess)));
		}

		// Token: 0x040042CF RID: 17103
		private const string LastSiteId = "LastSiteId";

		// Token: 0x040042D0 RID: 17104
		private const string LastWebId = "LastWebId";

		// Token: 0x040042D1 RID: 17105
		internal const string DefaultName = "job-webinfo";
	}
}
