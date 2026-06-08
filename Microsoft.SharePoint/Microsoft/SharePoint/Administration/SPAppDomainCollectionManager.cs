using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000729 RID: 1833
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAppDomainCollectionManager : IEnumerable<SPAppDomain>, IEnumerable
	{
		// Token: 0x06004792 RID: 18322 RVA: 0x00232F65 File Offset: 0x00231165
		internal SPAppDomainCollectionManager()
		{
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x00232F6D File Offset: 0x0023116D
		public List<SPAppDomain> LookupAppDomainList(string appDomain)
		{
			this.Initialize();
			return this.m_Cache[appDomain.ToUpper(CultureInfo.InvariantCulture)];
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x00232F8C File Offset: 0x0023118C
		public SPAppDomain LookupAppDomain(string appDomain)
		{
			List<SPAppDomain> list = this.LookupAppDomainList(appDomain);
			if (list != null)
			{
				return list[0];
			}
			return null;
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x00232FAD File Offset: 0x002311AD
		internal void FlushCaches()
		{
			this.m_Cache = null;
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x00232FB8 File Offset: 0x002311B8
		internal bool VerifyHealth()
		{
			this.Initialize();
			foreach (string text in this.m_Cache.Keys)
			{
				List<SPAppDomain> list = this.m_Cache[text];
				SPAppDomain spappDomain = list[0];
				int port = spappDomain.Port;
				SPUrlZone urlZone = spappDomain.UrlZone;
				int port2 = spappDomain.Collection.WebApplication.GetResponseUri(urlZone).Port;
				bool isSchemeSSL = spappDomain.IsSchemeSSL;
				string username = spappDomain.Collection.WebApplication.ApplicationPool.Username;
				SPIisSettings spiisSettings;
				try
				{
					spiisSettings = spappDomain.Collection.WebApplication.IisSettings[urlZone];
				}
				catch (KeyNotFoundException)
				{
					ULS.SendTraceTag(2885704U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Verifying App Domain Health: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Zone: {0}.", new object[] { urlZone });
					return false;
				}
				for (int j = 1; j < list.Count; j++)
				{
					SPAppDomain spappDomain2 = list[j];
					SPIisSettings spiisSettings2;
					try
					{
						spiisSettings2 = spappDomain2.Collection.WebApplication.IisSettings[urlZone];
					}
					catch (KeyNotFoundException)
					{
						ULS.SendTraceTag(2885705U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Verifying App Domain Health: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Zone: {0}.", new object[] { urlZone });
						return false;
					}
					if (port != spappDomain2.Port || urlZone != spappDomain2.UrlZone || isSchemeSSL != spappDomain2.IsSchemeSSL || username != spappDomain2.Collection.WebApplication.ApplicationPool.Username || port2 != spappDomain2.Collection.WebApplication.GetResponseUri(spappDomain2.UrlZone).Port || !SPUtility.HaveMatchingAuthSchemes(spiisSettings, spiisSettings2))
					{
						ULS.SendTraceTag(2885706U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Verifying App Domain Health: There is a mismatch in the properties for this app domain or the web applications where it is shared. App domain: {0}, Port - WebApp1: {1}, WebApp2: {2}; Zone - WebApp1: {3}, WebApp2: {4}; SchemeIsSSL - WebApp1: {5}, WebApp2: {6}; AppPool User - WebApp1: {7}, WebApp2: {8}; WebApp Public Url Port - WebApp1: {9}, WebApp2: {10}", new object[]
						{
							spappDomain2.AppDomain,
							port,
							spappDomain2.Port,
							urlZone,
							spappDomain2.UrlZone,
							isSchemeSSL,
							spappDomain2.IsSchemeSSL,
							username,
							spappDomain2.Collection.WebApplication.ApplicationPool.Username,
							port2,
							spappDomain2.Collection.WebApplication.GetResponseUri(spappDomain2.UrlZone).Port
						});
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x0023327C File Offset: 0x0023147C
		private void Initialize()
		{
			SPVolatileCache<string, List<SPAppDomain>> spvolatileCache = this.m_Cache;
			if (spvolatileCache == null)
			{
				spvolatileCache = new SPVolatileCache<string, List<SPAppDomain>>("App Domain Lookup Cache");
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					foreach (SPAppDomain spappDomain in spwebApplication.AppDomains)
					{
						string text = spappDomain.AppDomain.ToUpper(CultureInfo.InvariantCulture);
						if (!spvolatileCache.ContainsKey(text))
						{
							spvolatileCache[text] = new List<SPAppDomain>();
						}
						spvolatileCache[text].Add(spappDomain);
					}
				}
				this.m_Cache = spvolatileCache;
			}
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x00233514 File Offset: 0x00231714
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPAppDomain> IEnumerable<SPAppDomain>.GetEnumerator()
		{
			foreach (SPWebApplication webApp in SPWebService.ContentService.WebApplications)
			{
				foreach (SPAppDomain appDomain in webApp.AppDomains)
				{
					yield return appDomain;
				}
			}
			yield break;
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x002336EC File Offset: 0x002318EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (SPWebApplication webApp in SPWebService.ContentService.WebApplications)
			{
				foreach (SPAppDomain appDomain in webApp.AppDomains)
				{
					yield return appDomain;
				}
			}
			yield break;
		}

		// Token: 0x04002CE5 RID: 11493
		private SPVolatileCache<string, List<SPAppDomain>> m_Cache;
	}
}
