using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000820 RID: 2080
	[Guid("599DF92A-B3AE-4B35-891D-581A70689713")]
	[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
	internal class SPCreateUpgradeEvalSitesJobDefintion : SPContentDatabaseJobDefinition
	{
		// Token: 0x06005581 RID: 21889 RVA: 0x0029641C File Offset: 0x0029461C
		public SPCreateUpgradeEvalSitesJobDefintion()
		{
		}

		// Token: 0x06005582 RID: 21890 RVA: 0x00296424 File Offset: 0x00294624
		public SPCreateUpgradeEvalSitesJobDefintion(string name, SPWebApplication webApp)
			: base(name, webApp)
		{
		}

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x06005583 RID: 21891 RVA: 0x0029642E File Offset: 0x0029462E
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("CreatePreviewSitesJobName", new object[0]);
			}
		}

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x00296440 File Offset: 0x00294640
		public override string Description
		{
			get
			{
				return SPResource.GetString("CreatePreviewSitesJobDescription", new object[0]);
			}
		}

		// Token: 0x06005585 RID: 21893 RVA: 0x00296454 File Offset: 0x00294654
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			IEnumerable<SPPreviewSiteRequest> pendingRequestsBatch = SPPreviewSitesManager.GetPendingRequestsBatch(contentDatabase);
			SPDatabaseSnapshot spdatabaseSnapshot = null;
			try
			{
				foreach (SPPreviewSiteRequest sppreviewSiteRequest in pendingRequestsBatch)
				{
					if (jobState.ShouldStop)
					{
						break;
					}
					try
					{
						if (spdatabaseSnapshot == null && contentDatabase.Snapshots.IsSnapshotSupported)
						{
							spdatabaseSnapshot = contentDatabase.Snapshots.CreateSnapshot();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(911496U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Unable to create db snapshot for db [{0}]. Cannot create eval sites for site collections in this db. Exception: {1}", new object[]
						{
							contentDatabase.Name,
							ex.ToString()
						});
						throw;
					}
					using (SPEvalSiteCreator spevalSiteCreator = new SPEvalSiteCreator(sppreviewSiteRequest, contentDatabase))
					{
						try
						{
							spevalSiteCreator.Create(spdatabaseSnapshot);
						}
						catch (FileNotFoundException)
						{
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(3551808U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Create eval sites job: Error while processing eval site requests for db [{0}]. Cannot create eval sites for site id {1} with site subscription id {2} and retry count {3}. Exception: {4}", new object[]
							{
								contentDatabase.Name,
								sppreviewSiteRequest.SiteId,
								sppreviewSiteRequest.SiteSubscriptionId,
								sppreviewSiteRequest.RetryCount,
								ex2.ToString()
							});
						}
					}
				}
			}
			finally
			{
				if (spdatabaseSnapshot != null)
				{
					spdatabaseSnapshot.Delete();
				}
			}
		}

		// Token: 0x04003474 RID: 13428
		internal const string DefaultName = "job-create-upgrade-eval-sites";
	}
}
