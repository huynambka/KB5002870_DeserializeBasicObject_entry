using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000855 RID: 2133
	[Guid("43A5F0BC-BF9A-4297-97AB-0AA19CD30D99")]
	[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
	internal class SPDeleteUpgradeEvalSiteJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x0600577A RID: 22394 RVA: 0x002A2C8F File Offset: 0x002A0E8F
		public SPDeleteUpgradeEvalSiteJobDefinition()
		{
		}

		// Token: 0x0600577B RID: 22395 RVA: 0x002A2C97 File Offset: 0x002A0E97
		public SPDeleteUpgradeEvalSiteJobDefinition(string name, SPWebApplication webApp)
			: base(name, webApp)
		{
		}

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x0600577C RID: 22396 RVA: 0x002A2CA1 File Offset: 0x002A0EA1
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("DeletePreviewSitesJobName", new object[0]);
			}
		}

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x0600577D RID: 22397 RVA: 0x002A2CB3 File Offset: 0x002A0EB3
		public override string Description
		{
			get
			{
				return SPResource.GetString("DeletePreviewSitesJobDescription", new object[0]);
			}
		}

		// Token: 0x0600577E RID: 22398 RVA: 0x002A2CC8 File Offset: 0x002A0EC8
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			IEnumerable<SPPreviewSiteInfo> previewSitesNearingExpiry = SPPreviewSitesManager.GetPreviewSitesNearingExpiry(contentDatabase);
			foreach (SPPreviewSiteInfo sppreviewSiteInfo in previewSitesNearingExpiry)
			{
				if (jobState.ShouldStop)
				{
					break;
				}
				if (sppreviewSiteInfo.ExpirationDate < DateTime.UtcNow)
				{
					try
					{
						using (SPSite spsite = new SPSite(sppreviewSiteInfo.SiteId))
						{
							if (spsite.IsEvalSite)
							{
								Guid sourceSiteId = spsite.SourceSiteId;
								ULS.SendTraceTag(862176U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Deleting Eval site {0} which has expired. Expiration date: {1}.", new object[]
								{
									spsite.Url,
									spsite.ExpirationDate.ToLocalTime().Date
								});
								string email = spsite.Owner.Email;
								string text = ((spsite.SecondaryContact != null) ? spsite.SecondaryContact.Email : string.Empty);
								MailMessage evalSiteDeletedMailMessage = MailMessages.GetEvalSiteDeletedMailMessage(spsite, email, text);
								spsite.Delete(true, true);
								try
								{
									using (SPSite spsite2 = new SPSite(sourceSiteId))
									{
										if (!spsite2.ContentDatabase.IsReadOnly)
										{
											ULS.SendTraceTag(862177U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Resetting EvalSiteId property for site {0} to NULL.", new object[] { spsite2.Url });
											SPPreviewSitesManager.MarkAsSourceSite(spsite2, null);
										}
										else
										{
											ULS.SendTraceTag(862178U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Unable to reset EvalSiteId property for site {0} to NULL because content database {1} is read only.", new object[]
											{
												spsite2.Url,
												spsite2.ContentDatabase.Name
											});
										}
									}
								}
								catch (FileNotFoundException)
								{
								}
								using (SPSmtpClient spsmtpClient = new SPSmtpClient(base.WebApplication))
								{
									spsmtpClient.TrySend(evalSiteDeletedMailMessage);
									continue;
								}
							}
							ULS.SendTraceTag(862179U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Delete eval sites job: Site {0} is not an Eval site", new object[] { spsite.Url });
						}
						continue;
					}
					catch (FileNotFoundException)
					{
						continue;
					}
				}
				ULS.SendTraceTag(862208U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Eval site {0} is nearing expiry and will be deleted on {1}.", new object[]
				{
					sppreviewSiteInfo.SiteId,
					sppreviewSiteInfo.ExpirationDate.ToLocalTime().Date
				});
				using (SPSmtpClient spsmtpClient2 = new SPSmtpClient(base.WebApplication))
				{
					using (SPSite spsite3 = new SPSite(sppreviewSiteInfo.SiteId))
					{
						MailMessage evalSiteNearingExpiryMailMessage = MailMessages.GetEvalSiteNearingExpiryMailMessage(spsite3);
						spsmtpClient2.TrySend(evalSiteNearingExpiryMailMessage);
					}
				}
			}
		}

		// Token: 0x04003531 RID: 13617
		internal const string DefaultName = "job-delete-upgrade-eval-sites";
	}
}
