using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA3 RID: 6819
	internal static class FlightContext
	{
		// Token: 0x06011082 RID: 69762 RVA: 0x0069729C File Offset: 0x0069549C
		public static KeyValuePair<string, string>[] GetKeyValuePairs(SPContext spContext = null)
		{
			List<KeyValuePair<string, string>> list = FlightContext.GetFarmContext().ToList<KeyValuePair<string, string>>();
			if (spContext != null)
			{
				string userLoginName = FlightContext.GetUserLoginName(spContext);
				list.Add(new KeyValuePair<string, string>("user", userLoginName));
				string siteSubscriptionId = FlightContext.GetSiteSubscriptionId(spContext);
				if (!string.IsNullOrWhiteSpace(siteSubscriptionId))
				{
					list.Add(new KeyValuePair<string, string>("tenant", siteSubscriptionId));
				}
				string companyId = FlightContext.GetCompanyId();
				if (!string.IsNullOrWhiteSpace(companyId) && !companyId.Equals(siteSubscriptionId, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(new KeyValuePair<string, string>("CompanyId", companyId));
				}
				if (FlightContext.IsThreadCultureSet())
				{
					string uiLanguage = FlightContext.GetUiLanguage();
					list.Add(new KeyValuePair<string, string>("uilanguage", uiLanguage));
				}
				string text = FlightContext.GetTenantReleaseTrack(spContext).ToString();
				list.Add(new KeyValuePair<string, string>("releasetrack", text));
				list.Add(new KeyValuePair<string, string>("tenantreleasetrack", text));
				UserReleaseTrack userReleaseTrack = FlightContext.GetUserReleaseTrack();
				list.Add(new KeyValuePair<string, string>("userreleasetrack", userReleaseTrack.ToString()));
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				string text2 = string.Join(",", list.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => string.Format("{0} = {1}", p.Key, p.Value)));
				ULS.SendTraceTag(5911439U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Context values: {0}", new object[] { text2 });
			}
			return list.ToArray();
		}

		// Token: 0x06011083 RID: 69763 RVA: 0x00697400 File Offset: 0x00695600
		public static bool IsFarmContextChanged(Dictionary<string, string> oldFarmContextDict, Dictionary<string, string> newFarmContextDict)
		{
			if (oldFarmContextDict == null)
			{
				throw new ArgumentNullException("oldFarmContextDict");
			}
			if (newFarmContextDict == null)
			{
				throw new ArgumentNullException("newFarmContextDict");
			}
			string text = (oldFarmContextDict.ContainsKey("farm") ? oldFarmContextDict["farm"] : string.Empty);
			string text2 = (newFarmContextDict.ContainsKey("farm") ? newFarmContextDict["farm"] : string.Empty);
			string text3 = (oldFarmContextDict.ContainsKey("farmlabel") ? oldFarmContextDict["farmlabel"] : string.Empty);
			string text4 = (newFarmContextDict.ContainsKey("farmlabel") ? newFarmContextDict["farmlabel"] : string.Empty);
			return !text.Equals(text2, StringComparison.OrdinalIgnoreCase) || !text3.Equals(text4, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06011084 RID: 69764 RVA: 0x006974C0 File Offset: 0x006956C0
		public static KeyValuePair<string, string>[] GetMergedContextWithAnyLanguage(KeyValuePair<string, string>[] context, KeyValuePair<string, string>[] extraContext)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			if (context != null && context.Any<KeyValuePair<string, string>>())
			{
				list.AddRange(context);
			}
			if (extraContext != null && extraContext.Any<KeyValuePair<string, string>>())
			{
				list.AddRange(extraContext);
			}
			list.Add(new KeyValuePair<string, string>("uilanguage", "any"));
			return list.ToArray();
		}

		// Token: 0x06011085 RID: 69765 RVA: 0x0069752C File Offset: 0x0069572C
		public static string GetContextString(KeyValuePair<string, string>[] keyValuePairs)
		{
			if (keyValuePairs == null || !keyValuePairs.Any<KeyValuePair<string, string>>())
			{
				return string.Empty;
			}
			IEnumerable<string> enumerable = keyValuePairs.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => p.Key + "=" + p.Value);
			return string.Join(", ", enumerable);
		}

		// Token: 0x06011086 RID: 69766 RVA: 0x00697598 File Offset: 0x00695798
		public static string GetValue(KeyValuePair<string, string>[] keyValuePairs, string key)
		{
			string text = string.Empty;
			if (keyValuePairs != null && keyValuePairs.Any<KeyValuePair<string, string>>())
			{
				KeyValuePair<string, string>[] array = keyValuePairs.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> pair) => pair.Key.Equals(key, StringComparison.OrdinalIgnoreCase)).ToArray<KeyValuePair<string, string>>();
				if (array.Length > 0)
				{
					text = array.First<KeyValuePair<string, string>>().Value;
				}
			}
			return text;
		}

		// Token: 0x06011087 RID: 69767 RVA: 0x006975F9 File Offset: 0x006957F9
		public static bool IsThreadCultureSet()
		{
			return HttpContext.Current != null && HttpContext.Current.Items[Utility.IsThreadCultureSet] != null;
		}

		// Token: 0x06011088 RID: 69768 RVA: 0x00697620 File Offset: 0x00695820
		public static Dictionary<string, string> GetFarmContext()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				ULS.SendTraceTag(6398744U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "SPFarm.Local returns null, no value is returned for farmContext");
				return dictionary;
			}
			if (!local.Id.Equals(Guid.Empty))
			{
				dictionary["farm"] = local.Id.ToString();
			}
			else
			{
				ULS.SendTraceTag(6398745U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Farm id equals to Guid.Empty, it is not added to the farmContext");
			}
			if (local.Properties.ContainsKey("farmlabel"))
			{
				string text = local.Properties["farmlabel"].ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					dictionary["farmlabel"] = text;
				}
				else
				{
					ULS.SendTraceTag(6398746U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Farm label is null or white space, it is not added to the farmContext");
				}
			}
			else
			{
				ULS.SendTraceTag(6398747U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Farm label is not available in properties bag");
			}
			return dictionary;
		}

		// Token: 0x06011089 RID: 69769 RVA: 0x0069771C File Offset: 0x0069591C
		public static UserReleaseTrack GetUserReleaseTrack()
		{
			UserReleaseTrack userReleaseTrack = UserReleaseTrack.Undefined;
			string text = string.Empty;
			if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null && FlightContext.GetUserReleaseTrackForIdentity(HttpContext.Current.User.Identity, out userReleaseTrack))
			{
				text = string.Format("retrieved value {0} for HttpContext.Current.User.Identity {1}", userReleaseTrack, HttpContext.Current.User.Identity.Name);
			}
			else if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && FlightContext.GetUserReleaseTrackForIdentity(Thread.CurrentPrincipal.Identity, out userReleaseTrack))
			{
				text = string.Format("retrieved value {0} for Thread.CurrentPrincipal.Identity {1}", userReleaseTrack, Thread.CurrentPrincipal.Identity.Name);
			}
			else
			{
				text = string.Format("did not retrieve value and will use the default {0}", userReleaseTrack);
			}
			ULS.SendTraceTag(9203912U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrack: {0}", new object[] { text });
			return userReleaseTrack;
		}

		// Token: 0x0601108A RID: 69770 RVA: 0x00697810 File Offset: 0x00695A10
		private static string GetUserLoginName(SPContext spContext)
		{
			if (spContext != null && spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				return spContext.Web.CurrentUser.LoginName;
			}
			if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
			{
				return Thread.CurrentPrincipal.Identity.Name;
			}
			return string.Empty;
		}

		// Token: 0x0601108B RID: 69771 RVA: 0x0069787F File Offset: 0x00695A7F
		private static string GetSystemUserKey(SPContext spContext)
		{
			if (spContext != null && spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				return spContext.Web.CurrentUser.SystemUserKey;
			}
			return string.Empty;
		}

		// Token: 0x0601108C RID: 69772 RVA: 0x006978B0 File Offset: 0x00695AB0
		private static bool GetUserReleaseTrackForIdentity(IIdentity identity, out UserReleaseTrack value)
		{
			value = UserReleaseTrack.Undefined;
			if (identity == null)
			{
				ULS.SendTraceTag(9203913U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrackForIdentity: identity is null");
				return false;
			}
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity == null)
			{
				ULS.SendTraceTag(9203914U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrackForIdentity: identity type '{0}' is not IClaimsIdentity", new object[] { identity.GetType().FullName });
				return false;
			}
			if (claimsIdentity.Claims == null || !claimsIdentity.Claims.Any<Claim>())
			{
				ULS.SendTraceTag(9203915U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrackForIdentity: identity.Claims is null or empty");
				return false;
			}
			bool flag;
			try
			{
				Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.ReleaseProgram);
				int num;
				if (singleClaim == null || string.IsNullOrWhiteSpace(singleClaim.Value))
				{
					ULS.SendTraceTag(9203916U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrackForIdentity: retrieved claim is null or with no value");
					flag = false;
				}
				else if (!int.TryParse(singleClaim.Value, out num) || !Enum.IsDefined(typeof(UserReleaseTrack), num))
				{
					ULS.SendTraceTag(9203917U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "GetUserReleaseTrackForIdentity: retrieved claim value '{0}' is not defined in UserReleaseTrack enum", new object[] { singleClaim.Value });
					flag = false;
				}
				else
				{
					value = (UserReleaseTrack)num;
					ULS.SendTraceTag(9203918U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetUserReleaseTrackForIdentity: retrieved value '{0}'", new object[] { value });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9203919U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "GetUserReleaseTrackForIdentity: failed to retrieve UserReleaseTrack. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601108D RID: 69773 RVA: 0x00697A58 File Offset: 0x00695C58
		private static string GetSiteSubscriptionId(SPContext spContext)
		{
			if (spContext == null || spContext.SiteSubscription == null || spContext.SiteSubscription.Id == null)
			{
				ULS.SendTraceTag(6320778U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "SiteSubscriptionId is not available. spContext:{0}, spContext.SiteSubscription:{1}, spContext.SiteSubscription.Id:{2}", new object[]
				{
					(spContext == null) ? "null" : "not null",
					(spContext == null) ? "n/a" : ((spContext.SiteSubscription == null) ? "null" : "not null"),
					(spContext == null || spContext.SiteSubscription == null) ? "n/a" : ((spContext.SiteSubscription.Id == null) ? "null" : "not null")
				});
				return null;
			}
			return spContext.SiteSubscription.Id.Id.ToString();
		}

		// Token: 0x0601108E RID: 69774 RVA: 0x00697B2C File Offset: 0x00695D2C
		private static string GetCompanyId()
		{
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext == null)
			{
				ULS.SendTraceTag(6320779U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "SPServiceContext is not available");
				return null;
			}
			string text;
			if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(spserviceContext, out text))
			{
				ULS.SendTraceTag(6123847U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Retrieved company id from cache: {0}", new object[] { text });
				return text;
			}
			text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			ULS.SendTraceTag(6123848U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Refreshed company id in cache: {0}", new object[] { text });
			return text;
		}

		// Token: 0x0601108F RID: 69775 RVA: 0x00697BC8 File Offset: 0x00695DC8
		private static string GetUiLanguage()
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			return currentUICulture.Name;
		}

		// Token: 0x06011090 RID: 69776 RVA: 0x00697BE4 File Offset: 0x00695DE4
		public static SPTenantAdmin.ReleaseTrack GetTenantReleaseTrack(SPContext spContext)
		{
			if (spContext == null || spContext.Web == null || spContext.Web.SiteSubscriptionSettingsCache == null)
			{
				ULS.SendTraceTag(5857673U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "GetTenantReleaseTrack: SiteSubscriptionSettingsCache is not available");
				return SPTenantAdmin.ReleaseTrack.Default;
			}
			return spContext.Web.SiteSubscriptionSettingsCache.ReleaseTrack;
		}
	}
}
