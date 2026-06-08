using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Auth;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Query;

public class ClientRedirectionHandler
{
	private readonly ITenantSettings settingsProvider;

	private readonly IDatacenterInfoProvider datacenterInfoProvider;

	private readonly IWebRequestProcessor creator;

	private readonly string defaultUri;

	private void ThrowAppropriateException(ChameleonRequest request, HttpWebResponse response)
	{
		HttpStatusCode statusCode = response.StatusCode;
		string statusDescription = response.StatusDescription;
		switch (statusCode)
		{
		case HttpStatusCode.NotFound:
			throw new MethodNotFoundException(statusDescription);
		case HttpStatusCode.Unauthorized:
			throw AuthException.WithLoggableMessage((AuthenticationFailureReason)5, statusDescription, (Exception)null);
		case HttpStatusCode.BadRequest:
			throw BadRequestException.WrapNewInvalidOperationException(statusDescription);
		case HttpStatusCode.TemporaryRedirect:
			throw new EndpointNotFoundException(string.Format("Unable to reach the correct search farm. Number of tries: {0}, new location: {1} ", 5, response.Headers.Get("Location")));
		case HttpStatusCode.InternalServerError:
		{
			SearchServiceApplicationFault detail = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InternalError, statusDescription);
			throw new FaultException<SearchServiceApplicationFault>(detail);
		}
		}
		if (statusCode == (HttpStatusCode)520)
		{
			ChameleonResponse chameleonResponse = creator.DeserializeResponse(request, response);
			if (!(chameleonResponse.ReturnObject.GetParameter() is Exception))
			{
				string message = $"Status code [{(int)response.StatusCode}]: Expected object of type Exception but got [{chameleonResponse.ReturnObject.GetParameter().GetType()}]";
				throw new InvalidOperationException(message);
			}
			throw (Exception)chameleonResponse.ReturnObject.GetParameter();
		}
	}

	private void UpdateSearchFarmLabel(string farmLabel, Guid siteSubscriptionId)
	{
		if (!SPKillSwitch.IsActivated(Constants.KillSwitches.SearchFarmLabelIsStringInTenantStore, "20/3/2018", "SearchFarmLabelIsStringInTenantStore"))
		{
			string text = string.Empty;
			ULS.SendTraceTag(36967753u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel is stored as a json dictionary in TenantStore.");
			try
			{
				text = settingsProvider.GetProperty(siteSubscriptionId, "");
				if (string.IsNullOrEmpty(text))
				{
					text = Guid.Empty.ToString();
				}
				settingsProvider.AddOrUpdateKeyInDictionary(siteSubscriptionId, "SearchFarmLabel", text, farmLabel);
				ULS.SendTraceTag(36967754u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Successfully updated dictionary {0} in TenantStore with key {1} and value {2}.", "SearchFarmLabel", text, farmLabel);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36967755u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update dictionary {0} in TenantStore with key {1} and value {2}. Exception: {3}", "SearchFarmLabel", text, farmLabel, ex.Message);
				return;
			}
		}
		ULS.SendTraceTag(36967756u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel is stored as a string in TenantStore.");
		try
		{
			settingsProvider.SetProperty(siteSubscriptionId, "SearchFarmLabel", farmLabel);
			ULS.SendTraceTag(36313034u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Successfully updated SearchFarmLabelName to {0} in TenantStore.", farmLabel);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36313035u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update SearchFarmLabelName in TenantStore. Exception: {0}", ex2.Message);
		}
	}

	public ClientRedirectionHandler(string defaultUri, ITenantSettings settingsProvider, IDatacenterInfoProvider datacenterInfoProvider, IWebRequestProcessor creator)
	{
		this.settingsProvider = settingsProvider;
		this.datacenterInfoProvider = datacenterInfoProvider;
		this.defaultUri = defaultUri;
		this.creator = creator;
	}

	private string ResolveFarmLabel(Guid siteSubscriptionId)
	{
		string text = settingsProvider.GetProperty(siteSubscriptionId, "");
		if (string.IsNullOrEmpty(text))
		{
			text = Guid.Empty.ToString();
		}
		ULS.SendTraceTag(36967745u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Value for InstanceId in TenantStore is {0}.", text);
		if (!SPKillSwitch.IsActivated(Constants.KillSwitches.SearchFarmLabelIsStringInTenantStore, "20/3/2018", "SearchFarmLabelIsStringInTenantStore"))
		{
			ULS.SendTraceTag(36967749u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel is stored as a json dictionary in TenantStore.");
			string value = string.Empty;
			IDictionary<string, string> dictionary = settingsProvider.GetDictionary(siteSubscriptionId, "SearchFarmLabel");
			if (dictionary.TryGetValue(text, out value))
			{
				ULS.SendTraceTag(36967750u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel for instance {0} is {1}.", text, value);
				return value;
			}
			ULS.SendTraceTag(36967751u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel for instance {0} was not found in dict.", text);
			return string.Empty;
		}
		ULS.SendTraceTag(36967752u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchFarmLabel is stored as a string in TenantStore.");
		return settingsProvider.GetProperty(siteSubscriptionId, "SearchFarmLabel");
	}

	public ChameleonResponse ExecuteWithRetries(ChameleonRequest request, int timeout)
	{
		string endpointFqdn = defaultUri;
		SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
		string text = ResolveFarmLabel(SPSiteSubscriptionIdentifier.op_Implicit(siteSubscriptionId));
		ULS.SendTraceTag(36542239u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Value for SearchFarmLabel in TenantStore: {0}.", text);
		if (!string.IsNullOrEmpty(text))
		{
			endpointFqdn = datacenterInfoProvider.GetEndpointFqdn(text);
			ULS.SendTraceTag(36313036u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Endpoint initialized using TenantStore. New endpoint: {0}.", endpointFqdn);
		}
		HttpWebResponse httpWebResponse = null;
		try
		{
			for (int i = 0; i < 5; i++)
			{
				try
				{
					HttpWebRequest httpWebRequest = creator.CreateWebRequest(SPServiceContext.Current, new Uri(endpointFqdn), request.Method, timeout);
					creator.SerializeChameleonRequest(httpWebRequest, request);
					ULS.SendTraceTag(36542240u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Using endpoint: {0}", endpointFqdn);
					httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
					if (httpWebResponse == null)
					{
						throw new InvalidOperationException("WebResponse is not a HTTPWebResponse.");
					}
				}
				catch (WebException ex)
				{
					httpWebResponse?.Dispose();
					httpWebResponse = (HttpWebResponse)ex.Response;
					ULS.SendTraceTag(36313037u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "ExecuteWithRetries caught WebException: {0}", ex.ToString());
					if (httpWebResponse == null)
					{
						ULS.SendTraceTag(36313038u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Response in the exception in null.");
						throw ex;
					}
				}
				if (httpWebResponse.StatusCode == HttpStatusCode.TemporaryRedirect)
				{
					string text2 = httpWebResponse.Headers["X-SP-RedirectType"];
					ULS.SendTraceTag(36542241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Value for RedirectTypeHeader in response is {0}.", text2);
					if (string.Equals(text2, "PrimaryFarm", StringComparison.OrdinalIgnoreCase))
					{
						HandleSearchFarmFailover();
					}
					else
					{
						if (!string.Equals(text2, "Tenant", StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException($"Http TemporaryRedirect response contains incorrect RedirectTypeHeader: {text2}");
						}
						string text3 = httpWebResponse.Headers["Location"];
						ULS.SendTraceTag(36542242u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Location in response headers: {0}.", text3);
						if (string.IsNullOrEmpty(text3))
						{
							throw new ArgumentException($"Http TemporaryRedirect response contains incorrect location header: {text3}.");
						}
						string text4 = NormalizeSearchFarmLabel(text3);
						ULS.SendTraceTag(36542243u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Storing SearchFarmLabel [{0}] in SPTenantStore.", text4);
						UpdateSearchFarmLabel(text4, SPSiteSubscriptionIdentifier.op_Implicit(siteSubscriptionId));
						endpointFqdn = datacenterInfoProvider.GetEndpointFqdn(text4);
						ULS.SendTraceTag(36542272u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "New endpoint: {0}", endpointFqdn);
					}
				}
				if (httpWebResponse != null && httpWebResponse.StatusCode != HttpStatusCode.TemporaryRedirect)
				{
					break;
				}
			}
			ThrowAppropriateException(request, httpWebResponse);
			return creator.DeserializeResponse(request, httpWebResponse);
		}
		finally
		{
			httpWebResponse?.Dispose();
		}
	}

	public static void HandleSearchFarmFailover()
	{
		ULS.SendTraceTag(36542273u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invoked HandleSearchFarmFailover to redirect request to primary farm.");
	}

	private static string NormalizeSearchFarmLabel(string location)
	{
		Regex regex = new Regex("_FederatedSearch", RegexOptions.IgnoreCase);
		string text = regex.Replace(location, "");
		return text.Replace("_", "").ToLower();
	}
}
