using System;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal static class TermStoreFactory
{
	public const string ClientRequestIdHeaderName = "client-request-id";

	public const int MaxRetryTimes = 3;

	public static ClientContext GetRemoteClientContext(Uri url, string username, SecureString password, bool isReplication = true, string userAgentType = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(url, "RemoteUrl");
		ClientContext clientContext = new ClientContext(url);
		((ClientRuntimeContext)clientContext).Credentials = (ICredentials)new SharePointOnlineCredentials(username, password);
		((ClientRuntimeContext)clientContext).ExecutingWebRequest += delegate(object sender, WebRequestEventArgs args)
		{
			args.WebRequestExecutor.RequestHeaders.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString("D"));
			if (isReplication)
			{
				args.WebRequestExecutor.WebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, Constants.UserAgent, string.IsNullOrWhiteSpace(userAgentType) ? "TaxonomyReplication" : userAgentType, ((object)clientContext).GetType().Assembly.GetName().Version, SPFarm.Local.BuildVersion, DateTime.UtcNow);
			}
			else
			{
				args.WebRequestExecutor.WebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, Constants.UserAgent, string.IsNullOrWhiteSpace(userAgentType) ? "TaxonomyMigration" : userAgentType, ((object)clientContext).GetType().Assembly.GetName().Version, SPFarm.Local.BuildVersion, DateTime.UtcNow);
			}
		};
		ULS.SendTraceTag(18932811u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Got ClientContext using username and password.");
		return clientContext;
	}

	public static ClientContext GetRemoteClientContext(Uri url, string userAgentType = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(url, "RemoteUrl");
		ClientContext clientContext = new ClientContext(url);
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		SPServiceContextScope val = new SPServiceContextScope(context);
		try
		{
			SPIdentityContext elevatedIdentityContext = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				elevatedIdentityContext = SPIdentityContext.Current;
			});
			((ClientRuntimeContext)clientContext).Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(elevatedIdentityContext);
			((ClientRuntimeContext)clientContext).ExecutingWebRequest += delegate(object sender, WebRequestEventArgs args)
			{
				args.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
				args.WebRequestExecutor.RequestHeaders.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString("D"));
				args.WebRequestExecutor.WebRequest.PreAuthenticate = true;
			};
			((ClientRuntimeContext)clientContext).ExecutingWebRequest += delegate(object sender, WebRequestEventArgs args)
			{
				args.WebRequestExecutor.WebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, Constants.UserAgent, string.IsNullOrWhiteSpace(userAgentType) ? "TaxonomyReplication" : userAgentType, ((object)clientContext).GetType().Assembly.GetName().Version, SPFarm.Local.BuildVersion, DateTime.UtcNow);
			};
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(18932812u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Got ClientContext using Server-To-Server authentication.");
		return clientContext;
	}

	public static TermStore GetRemoteTermStore(Uri url, string username, SecureString password)
	{
		ClientContext remoteClientContext = GetRemoteClientContext(url, username, password);
		return GetRemoteTermStore((ClientRuntimeContext)(object)remoteClientContext);
	}

	public static TermStore GetRemoteTermStore(Uri url, string userAgentType = null)
	{
		ClientContext remoteClientContext = GetRemoteClientContext(url, userAgentType);
		return GetRemoteTermStore((ClientRuntimeContext)(object)remoteClientContext);
	}

	public static TermStore GetRemoteTermStore(ClientRuntimeContext clientContext)
	{
		CommonUtilities.ConfirmNotNull(clientContext, "ClientContext");
		TermStore val = null;
		int num = 1;
		while (num <= 3)
		{
			try
			{
				TaxonomySession taxonomySession = TaxonomySession.GetTaxonomySession(clientContext);
				val = taxonomySession.GetDefaultSiteCollectionTermStore();
				clientContext.ExecuteQuery();
				clientContext.Load<TermStore>(val, new Expression<Func<TermStore, object>>[5]
				{
					(TermStore ts) => ts.Languages,
					(TermStore ts) => ts.WorkingLanguage,
					(TermStore ts) => ts.Name,
					(TermStore ts) => ts.Id,
					(TermStore ts) => ClientObjectQueryableExtension.Include<TermGroup>((IQueryable<TermGroup>)ts.Groups, new Expression<Func<TermGroup, object>>[4]
					{
						(TermGroup g) => ((TaxonomyItem)g).Name,
						(TermGroup g) => ((TaxonomyItem)g).Id,
						(TermGroup g) => g.IsSystemGroup,
						(TermGroup g) => g.IsSiteCollectionGroup
					})
				});
				clientContext.ExecuteQuery();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20019344u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Getting remote term store failed. Attempt times: {0}. Error: {1}.", num, ex.Message);
				if (checked(num++) >= 3)
				{
					clientContext.Dispose();
					throw;
				}
				continue;
			}
			break;
		}
		ULS.SendTraceTag(18932813u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Got remote TermStore successfully. Attempt times: {0}", num);
		return val;
	}

	public static TermStore GetLocalTermStore(Uri siteUrl, string termStoreName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = new SPSite(siteUrl.AbsoluteUri);
		try
		{
			TaxonomySession taxonomySession = new TaxonomySession(val);
			foreach (TermStore termStore in taxonomySession.TermStores)
			{
				if (string.Equals(termStore.Name, termStoreName, StringComparison.OrdinalIgnoreCase))
				{
					termStore.FlushCache();
					ULS.SendTraceTag(18932814u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Got local TermStore successfully. TermStore name: {0}, SiteUrl: {1}", termStoreName, siteUrl.AbsoluteUri);
					return termStore;
				}
			}
			throw new SPException(Resources.GetFormattedString("CannotFindLocalTermStoreError", termStoreName, siteUrl.AbsoluteUri), -1);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static TermStore GetLocalTermStoreById(Uri siteUrl, Guid localTermStoreId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(siteUrl, "siteUrl");
		CommonUtilities.ConfirmNotNull(localTermStoreId, "localTermStoreId");
		SPSite val = new SPSite(siteUrl.AbsoluteUri);
		try
		{
			TaxonomySession taxonomySession = new TaxonomySession(val);
			foreach (TermStore termStore in taxonomySession.TermStores)
			{
				if (localTermStoreId.Equals(termStore.Id))
				{
					termStore.FlushCache();
					ULS.SendTraceTag(22684507u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Got local TermStore successfully. TermStore Id: {0}, SiteUrl: {1}", localTermStoreId, siteUrl.AbsoluteUri);
					return termStore;
				}
			}
			throw new SPException(Resources.GetFormattedString("CannotFindLocalTermStoreByIdError", localTermStoreId, siteUrl.AbsoluteUri), -1);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static TermStore GetDefaultSiteCollectionTermStore(SPSite site)
	{
		TaxonomySession taxonomySession = new TaxonomySession(site);
		CommonUtilities.ConfirmNotNull(taxonomySession, "taxonomySession");
		return taxonomySession.DefaultSiteCollectionTermStore;
	}
}
