using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Delve;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal sealed class DelveApiContext : DelveApiContextBase
{
	private const string DelveMiddleTierBasePath = "/_vti_bin/DelveApi.ashx";

	private readonly SPContext spContext;

	private readonly SharePointOmUtilities spOmUtilities;

	private Guid? aadObjectId = null;

	private Uri sharePointUrl;

	private Uri apiRootUrl;

	private Uri azureActiveDirectoryServerUrl;

	private IFlightConfiguration flightConfiguration;

	public SPContext SPContext { get; private set; }

	public override Uri ApiRootUrl
	{
		get
		{
			if (apiRootUrl == null)
			{
				Uri sharePointServerUrl = SharePointServerUrl;
				apiRootUrl = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}{2}", new object[3] { sharePointServerUrl.Scheme, sharePointServerUrl.Authority, "/_vti_bin/DelveApi.ashx" }));
			}
			return apiRootUrl;
		}
	}

	public override IFlightConfiguration FlightConfiguration => flightConfiguration ?? (flightConfiguration = new SharePointFlightConfiguration(SPContext, base.RequestContext));

	public override Uri SharePointServerUrl
	{
		get
		{
			if (base.EdogFwdOverride)
			{
				return new Uri("https://msft-my.spoppe.com/");
			}
			return sharePointUrl ?? (sharePointUrl = ExtractApiRootUrlFromHttpRequest());
		}
		protected set
		{
			throw new NotImplementedException("Setting SharePointServerUrl is not implemented");
		}
	}

	public override Uri ExchangeServerUrl => new Uri("https://outlook.office365.com/");

	public override Uri YammerApiUrl => new Uri("https://api.yammer.com/");

	public override Uri AzureActiveDirectoryServerUrl
	{
		get
		{
			if (NoDiscoveryOverride)
			{
				return new Uri("https://graph.windows.net/microsoft.com/");
			}
			if (azureActiveDirectoryServerUrl == null)
			{
				azureActiveDirectoryServerUrl = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/{1}/", new object[2]
				{
					spOmUtilities.GetAadGraphEndpoint(),
					spOmUtilities.AuthenticationRealm
				}));
			}
			return azureActiveDirectoryServerUrl;
		}
	}

	public override string UserDisplayName
	{
		get
		{
			if (spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				return ((SPPrincipal)spContext.Web.CurrentUser).Name;
			}
			return null;
		}
	}

	public override Guid UserAadObjectId
	{
		get
		{
			if (!aadObjectId.HasValue)
			{
				Guid empty = Guid.Empty;
				if (DelveUtils.TryLoadCurrentUserProfile(out var userProfile) == UserProfileStatus.Success)
				{
					DelveUtils.TryGetAadObjectId(userProfile, out empty);
				}
				aadObjectId = empty;
			}
			return aadObjectId.Value;
		}
	}

	public override string UserName
	{
		get
		{
			if (spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				if (!string.IsNullOrEmpty(spContext.Web.CurrentUser.Email))
				{
					return spContext.Web.CurrentUser.Email;
				}
				try
				{
					SPClaimProviderManager local = SPClaimProviderManager.Local;
					if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
					{
						return local.DecodeClaim(((SPPrincipal)spContext.Web.CurrentUser).LoginName).Value;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7907229u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Unable to get user name using login name, exception: {0}", ex);
				}
			}
			return null;
		}
	}

	public override string UserPrincipalName => spOmUtilities.UserPrincipalName;

	public override Guid SiteSubscriptionId => spOmUtilities.CurrentTenantId;

	public override string ExoAccessS2SToken => string.Empty;

	public override HostFabric Fabric => HostFabric.Spo;

	public DelveApiContext(HttpContext httpContext, SPContext spContext, IDataAccessFactory dataAccessFactory)
		: base(httpContext, dataAccessFactory)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("SharePoint Context is null");
		}
		SPContext = (this.spContext = spContext);
		spOmUtilities = new SharePointOmUtilities();
	}

	private Uri ExtractApiRootUrlFromHttpRequest()
	{
		string text2;
		try
		{
			HttpRequest request = base.RequestContext.Request;
			string text = request.ServerVariables["HTTP_HOST"];
			string scheme = request.Url.Scheme;
			string serverRelativeUrl = spContext.Site.ServerRelativeUrl;
			text2 = string.Format(CultureInfo.InvariantCulture, "{0}://{1}{2}", new object[3] { scheme, text, serverRelativeUrl });
			ULS.SendTraceTag(8714380u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Detected SharePoint root URL: {0}", text2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8714381u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Detection of SharePoint URL failed: {0}", ex);
			return null;
		}
		return new Uri(text2);
	}
}
