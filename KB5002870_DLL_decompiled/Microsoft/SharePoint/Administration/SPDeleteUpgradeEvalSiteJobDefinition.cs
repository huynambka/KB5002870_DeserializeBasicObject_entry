using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint.Administration;

[Guid("43A5F0BC-BF9A-4297-97AB-0AA19CD30D99")]
[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
internal class SPDeleteUpgradeEvalSiteJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-delete-upgrade-eval-sites";

	public override string DisplayName => SPResource.GetString("DeletePreviewSitesJobName");

	public override string Description => SPResource.GetString("DeletePreviewSitesJobDescription");

	public SPDeleteUpgradeEvalSiteJobDefinition()
	{
	}

	public SPDeleteUpgradeEvalSiteJobDefinition(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		IEnumerable<SPPreviewSiteInfo> previewSitesNearingExpiry = SPPreviewSitesManager.GetPreviewSitesNearingExpiry(contentDatabase);
		foreach (SPPreviewSiteInfo item in previewSitesNearingExpiry)
		{
			if (jobState.ShouldStop)
			{
				break;
			}
			if (item.ExpirationDate < DateTime.UtcNow)
			{
				try
				{
					using SPSite sPSite = new SPSite(item.SiteId);
					if (sPSite.IsEvalSite)
					{
						Guid sourceSiteId = sPSite.SourceSiteId;
						ULS.SendTraceTag(862176u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Deleting Eval site {0} which has expired. Expiration date: {1}.", sPSite.Url, sPSite.ExpirationDate.ToLocalTime().Date);
						string email = sPSite.Owner.Email;
						string secondaryOwnerEmail = ((sPSite.SecondaryContact != null) ? sPSite.SecondaryContact.Email : string.Empty);
						System.Net.Mail.MailMessage evalSiteDeletedMailMessage = MailMessages.GetEvalSiteDeletedMailMessage(sPSite, email, secondaryOwnerEmail);
						sPSite.Delete(deleteADAccounts: true, gradualDelete: true);
						try
						{
							using SPSite sPSite2 = new SPSite(sourceSiteId);
							if (!sPSite2.ContentDatabase.IsReadOnly)
							{
								ULS.SendTraceTag(862177u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Resetting EvalSiteId property for site {0} to NULL.", sPSite2.Url);
								SPPreviewSitesManager.MarkAsSourceSite(sPSite2, null);
							}
							else
							{
								ULS.SendTraceTag(862178u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Unable to reset EvalSiteId property for site {0} to NULL because content database {1} is read only.", sPSite2.Url, sPSite2.ContentDatabase.Name);
							}
						}
						catch (FileNotFoundException)
						{
						}
						using SPSmtpClient sPSmtpClient = new SPSmtpClient(base.WebApplication);
						sPSmtpClient.TrySend(evalSiteDeletedMailMessage);
					}
					else
					{
						ULS.SendTraceTag(862179u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Delete eval sites job: Site {0} is not an Eval site", sPSite.Url);
					}
				}
				catch (FileNotFoundException)
				{
				}
				continue;
			}
			ULS.SendTraceTag(862208u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Delete eval sites job: Eval site {0} is nearing expiry and will be deleted on {1}.", item.SiteId, item.ExpirationDate.ToLocalTime().Date);
			using SPSmtpClient sPSmtpClient2 = new SPSmtpClient(base.WebApplication);
			using SPSite evalSite = new SPSite(item.SiteId);
			System.Net.Mail.MailMessage evalSiteNearingExpiryMailMessage = MailMessages.GetEvalSiteNearingExpiryMailMessage(evalSite);
			sPSmtpClient2.TrySend(evalSiteNearingExpiryMailMessage);
		}
	}
}
