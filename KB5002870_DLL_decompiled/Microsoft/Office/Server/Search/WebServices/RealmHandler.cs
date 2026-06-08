using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebServices;

public class RealmHandler : DelegatingHandler
{
	private const string ExpectationFailedMessage = "Unexpected query parameters.";

	private IRealmResolver RealmResolver;

	public RealmHandler(IRealmResolver realmResolver)
	{
		RealmResolver = realmResolver;
	}

	private bool IsValidSiteSubscription(HttpRequestMessage request)
	{
		Verify.NotNull<HttpRequestMessage>(request, "request");
		string webApiQueryParameter = ChameleonTools.GetWebApiQueryParameter(request, "realm");
		if (string.IsNullOrEmpty(webApiQueryParameter))
		{
			return false;
		}
		string singleHeader = ChameleonTools.GetSingleHeader(request, "X-SP-SubscriptionId");
		if (string.Equals(webApiQueryParameter, RealmResolver.GetSystemTenantRealm().ToString(), StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrEmpty(singleHeader))
			{
				return IsSystemTenantSiteSubscription(singleHeader);
			}
			return false;
		}
		Guid siteSubscriptionIdFromSubStore = RealmResolver.GetSiteSubscriptionIdFromSubStore(new Guid(webApiQueryParameter));
		if (!string.IsNullOrEmpty(singleHeader))
		{
			return string.Equals(singleHeader, siteSubscriptionIdFromSubStore.ToString(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsSystemTenantSiteSubscription(string value)
	{
		return string.Equals(value, SPSiteSubscriptionIdentifier.Default.Id.ToString(), StringComparison.OrdinalIgnoreCase);
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		try
		{
			if (!IsValidSiteSubscription(request))
			{
				return HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, (Exception)new BadRequestException("Unexpected query parameters.", (Exception)null));
			}
		}
		catch (Exception ex)
		{
			return HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, (Exception)new BadRequestException("Unexpected query parameters.", ex));
		}
		return await base.SendAsync(request, cancellationToken);
	}
}
