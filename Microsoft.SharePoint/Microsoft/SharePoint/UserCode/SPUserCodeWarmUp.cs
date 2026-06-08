using System;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F52 RID: 8018
	internal static class SPUserCodeWarmUp
	{
		// Token: 0x06013D57 RID: 81239 RVA: 0x007B02D0 File Offset: 0x007AE4D0
		internal static void DoWarmUp()
		{
			try
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898633U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeWarmUp.DoWarmUp"))
				{
					string text = SPUserCodeWarmUp.TryFindWarmUpPageUrl();
					if (!string.IsNullOrEmpty(text))
					{
						SPUserCodeWarmUp.TryPingWarmUpSite(text);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6553887U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Unknown exception caught when trying to do warmup. Exception will be ignored. Exception: {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013D58 RID: 81240 RVA: 0x007B0364 File Offset: 0x007AE564
		private static void TryPingWarmUpSite(string warmUpUrl)
		{
			using (SPSite spsite = SPUserCodeWarmUp.TryGetWarmUpSite(warmUpUrl))
			{
				if (spsite != null)
				{
					SPWeb rootWeb = spsite.RootWeb;
					SPUserCodeWarmUp.TryWarmUpRootWeb(rootWeb, warmUpUrl);
				}
			}
		}

		// Token: 0x06013D59 RID: 81241 RVA: 0x007B03A8 File Offset: 0x007AE5A8
		private static void TryWarmUpRootWeb(SPWeb web, string warmUpUrl)
		{
			try
			{
				ULS.SendTraceTag(6553889U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to warmUp RootWeb. WarmUp URL is {0}.", new object[] { warmUpUrl });
				string title = web.Title;
				ULS.SendTraceTag(6553890U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to warmUp SPLimitedWebPartManager. WarmUp URL is {0}.", new object[] { warmUpUrl });
				web.GetLimitedWebPartManager(warmUpUrl, PersonalizationScope.Shared);
				ULS.SendTraceTag(6553891U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully warmed up RootWeb. WarmUp URL is {0}.", new object[] { warmUpUrl });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6553920U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp for RootWeb failed. WarmUp URL is {0}. Exception will be ignored. Exception: {1}.", new object[]
				{
					warmUpUrl,
					ex.ToString()
				});
			}
		}

		// Token: 0x06013D5A RID: 81242 RVA: 0x007B0470 File Offset: 0x007AE670
		private static SPSite TryGetWarmUpSite(string warmUpUrl)
		{
			SPSite spsite = null;
			ULS.SendTraceTag(6553921U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to get SPSite from warmUp page URL {0}.", new object[] { warmUpUrl });
			try
			{
				spsite = new SPSite(warmUpUrl);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(6553922U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found because of FileNotFoundException. The SPSite does not exist. Exception: {1}", new object[]
				{
					warmUpUrl,
					ex.ToString()
				});
			}
			catch (DirectoryNotFoundException ex2)
			{
				ULS.SendTraceTag(6553923U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found because of DirectoryNotFoundException. The SPSite does not exist. Exception: {1}", new object[]
				{
					warmUpUrl,
					ex2.ToString()
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6553924U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found. Exception will be ignored. Exception: {1}", new object[]
				{
					warmUpUrl,
					ex3.ToString()
				});
			}
			if (spsite == null)
			{
				ULS.SendTraceTag(6553925U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found.", new object[] { warmUpUrl });
			}
			else
			{
				ULS.SendTraceTag(6553926U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} was found.", new object[] { warmUpUrl });
			}
			return spsite;
		}

		// Token: 0x06013D5B RID: 81243 RVA: 0x007B05C0 File Offset: 0x007AE7C0
		private static string TryFindWarmUpPageUrl()
		{
			string text = null;
			try
			{
				SPWebService contentService = SPWebService.ContentService;
				if (null == contentService)
				{
					ULS.SendTraceTag(6553927U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPWebService.ContentService is null. Cannot find the warmUp page URL. This may be due to the farm not being up or not joined to the farm.");
					return null;
				}
				SPWebApplicationCollection webApplications = contentService.WebApplications;
				if (webApplications == null || webApplications.Count == 0)
				{
					ULS.SendTraceTag(6553928U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPWebService.ContentService.WebApplications or null or there are no SPWebApplications. Cannot find the warmUp page URL. This may occur if the server is joined to the farm, but there are no SPWebApplications created yet.");
					return null;
				}
				foreach (SPWebApplication spwebApplication in webApplications)
				{
					text = spwebApplication.PingWarmupPage;
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(6553929U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL of {0} found for SPWebApplication: Name: {1} Id: {2}", new object[] { text, spwebApplication.Name, spwebApplication.Id });
						break;
					}
					ULS.SendTraceTag(6553930U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No warmUp page URL found for SPWebApplication: Name: {0} Id: {1}", new object[] { spwebApplication.Name, spwebApplication.Id });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6553931U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Exception caught when trying to find the warmpup page URL. Exception will be ignored. Exception: {0}", new object[] { ex.ToString() });
				text = null;
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(6553932U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL found: {0}.", new object[] { text });
			}
			else
			{
				ULS.SendTraceTag(6553933U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL not found.");
			}
			return text;
		}
	}
}
