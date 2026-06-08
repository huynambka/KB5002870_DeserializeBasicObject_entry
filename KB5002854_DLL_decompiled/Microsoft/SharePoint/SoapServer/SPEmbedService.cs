using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.ServiceModel.Activation;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class SPEmbedService : IEmbedDataService
{
	private static readonly Guid truncateDescriptionKillSwitch = new Guid("a3f6e2da-46e4-4492-9a3a-541ef54ab54d");

	private static readonly string RtFaCookieName = "rtFa";

	private static readonly string FedAuthCookieName = "FedAuth";

	private static readonly int MaxRedirectCount = 3;

	private static readonly int RedirectTimeout = 2000;

	private static readonly int MaxDescriptionLength = 250;

	private static bool IsEmbedFlightEnabled
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexRESTSPEmbedService);
			}
			return false;
		}
	}

	public SPEmbedData GetEmbedableCode(string url)
	{
		SPUserEngagement.WriteLog("EmbedService.Legacy", (Dictionary<string, object>)null);
		return GetEmbedableCodeInternal(url);
	}

	public SPEmbedData GetEmbedableCodeInternal(string url)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		SPEmbedData sPEmbedData = new SPEmbedData();
		if (!IsEmbedFlightEnabled)
		{
			return sPEmbedData;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor("SPEmbedService.CheckTenantUserPermission", TaggingUtilities.ReserveTag(21268575u), TaggingUtilities.ReserveTag(21268576u), TaggingUtilities.ReserveTag(21268577u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)901, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (HttpContext.Current.User == null || HttpContext.Current.User.Identity == null || !HttpContext.Current.User.Identity.IsAuthenticated)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(21268578u), "User is not resolved or not authenticated, return unauthorized access.", (Dictionary<string, object>)null);
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				return null;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPReliabilityMonitor val2 = new SPReliabilityMonitor("SPEmbedService.GetEmbedData", TaggingUtilities.ReserveTag(19223060u), TaggingUtilities.ReserveTag(19223061u), TaggingUtilities.ReserveTag(19223062u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)908, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			TryRedirectUrl(ref url);
			EmbeddableDataProvider embeddableDataProvider = EmbeddableServiceDataProviderFactory.CreateEmbeddableDataProvider(url);
			if (embeddableDataProvider == null)
			{
				((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(21012574u), "Can't find matching data providers for the input url.", (Dictionary<string, object>)null);
				sPEmbedData.ResponseCode = SPEmbedDataResponseCode.NoSupportProvider;
				return sPEmbedData;
			}
			try
			{
				sPEmbedData = embeddableDataProvider.GetEmbedData();
				if (sPEmbedData.ResponseCode == SPEmbedDataResponseCode.OK)
				{
					if (!SPKillSwitch.IsActivated(truncateDescriptionKillSwitch, "4/23/2017", "Truncate the description and append ellipsis.") && !string.IsNullOrEmpty(sPEmbedData.EmbedMetadata.Description) && sPEmbedData.EmbedMetadata.Description.Length > MaxDescriptionLength)
					{
						sPEmbedData.EmbedMetadata.Description = sPEmbedData.EmbedMetadata.Description.Substring(0, MaxDescriptionLength) + "…";
					}
					((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
				}
				else
				{
					((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(19223065u), "Cannot find Embed Serivce URL", (Dictionary<string, object>)null);
				}
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(35168271u), ex, (Dictionary<string, object>)null);
				if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
				{
					if (string.IsNullOrEmpty(sPEmbedData.ErrorMessage))
					{
						sPEmbedData.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_FailedToGetData", new object[0]);
					}
				}
				else
				{
					sPEmbedData.ErrorMessage = ex.Message;
				}
			}
			return sPEmbedData;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private bool TryRedirectUrl(ref string url)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("SPEmbedService.TryRedirectUrl", TaggingUtilities.ReserveTag(21550103u), TaggingUtilities.ReserveTag(21550104u), TaggingUtilities.ReserveTag(21550105u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)909, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string text = url;
			CookieContainer cookieContainer = null;
			HttpCookieCollection cookies = SPContext.Current.HttpRequestContext.Request.Cookies;
			if (cookies[RtFaCookieName] != null && cookies[FedAuthCookieName] != null)
			{
				cookieContainer = new CookieContainer();
				try
				{
					bool flag = false;
					string currentGeoRootSiteHostName = TenantInfoHelper.CurrentGeoRootSiteHostName;
					Uri uri = new Uri(url);
					if (string.Equals(uri.Host, TenantInfoHelper.CurrentGeoRootSiteHostName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
					if (flag)
					{
						currentGeoRootSiteHostName = uri.Host;
						ULS.SendTraceTag(587589580u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Target url is trustable.");
						cookieContainer.Add(new Cookie(RtFaCookieName, cookies[RtFaCookieName].Value, "/", currentGeoRootSiteHostName));
						cookieContainer.Add(new Cookie(FedAuthCookieName, cookies[FedAuthCookieName].Value, "/", currentGeoRootSiteHostName));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(589137379u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Failed to check if url is trustable: {0}", new object[1] { ex });
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				}
			}
			try
			{
				bool flag2 = false;
				for (int i = 0; i < MaxRedirectCount; i++)
				{
					HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(text), SPContext.Current);
					httpWebRequest.Method = "HEAD";
					httpWebRequest.Timeout = RedirectTimeout;
					httpWebRequest.CookieContainer = cookieContainer;
					ULS.SendTraceTag(21550106u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "User: <name>{0}</name> requested the URL: <name>{1}</name>", new object[2]
					{
						HttpContext.Current.User.Identity.Name,
						text
					});
					using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					if (httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found || httpWebResponse.StatusCode == HttpStatusCode.Found || httpWebResponse.StatusCode == HttpStatusCode.TemporaryRedirect || httpWebResponse.StatusCode == HttpStatusCode.TemporaryRedirect)
					{
						text = httpWebResponse.Headers["Location"];
						flag2 = true;
					}
					else if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						if (EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
						{
							url = text;
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						}
						else if (flag2)
						{
							url = text;
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						}
						else
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24749394u), $"Not redirected Url", (Dictionary<string, object>)null);
						}
						return true;
					}
				}
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(21550107u), $"Exceeds the max redirect count: {MaxRedirectCount}", (Dictionary<string, object>)null);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20854619u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the redirected URL due to: {0}", new object[1] { ex2 });
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			}
			return false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
