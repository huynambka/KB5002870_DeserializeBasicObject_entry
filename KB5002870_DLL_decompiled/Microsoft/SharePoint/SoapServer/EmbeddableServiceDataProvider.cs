using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public abstract class EmbeddableServiceDataProvider : EmbeddableDataProvider
{
	protected string embedServiceURL;

	public EmbeddableServiceDataProvider(string embedServiceURL, string url)
		: base(url)
	{
		this.embedServiceURL = embedServiceURL;
	}

	public override SPEmbedData GetEmbedData()
	{
		List<string> list = ConstructServiceURL();
		SPEmbedData sPEmbedData = null;
		foreach (string item in list)
		{
			SPReliabilityMonitor val = null;
			try
			{
				if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
				{
					val = CreateSPReliabilityMonitor();
				}
				WebRequest webRequest = SPWebRequest.SafeCreate(new Uri(item), SPContext.Current);
				using HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse;
				sPEmbedData = ParseHttpResponse(httpWebResponse);
				sPEmbedData.EmbedServiceResponseCode = httpWebResponse.StatusCode;
				if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
				{
					if (sPEmbedData.IsEmpty())
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(GenerateExpectedTag(), "Got empty spEmbedData for external url.", (Dictionary<string, object>)null);
					}
					else
					{
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
				}
				return sPEmbedData;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20047965u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when accessing Embed service : {0}, error : {1}", new object[2] { item, ex });
				sPEmbedData = new SPEmbedData();
				sPEmbedData.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
				if (ex is WebException && ((WebException)ex).Response != null)
				{
					sPEmbedData.EmbedServiceResponseCode = ((HttpWebResponse)((WebException)ex).Response).StatusCode;
				}
				sPEmbedData.ErrorMessage = "AppDeploymentFailedForReason_InternalError";
				if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				}
			}
			finally
			{
				if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
				{
					((SPReliabilityMonitorBase)val).Dispose();
				}
			}
		}
		if (sPEmbedData != null)
		{
			return sPEmbedData;
		}
		throw new Exception(SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_FailedToGetData", new object[0]));
	}

	protected abstract List<string> ConstructServiceURL();

	protected abstract SPEmbedData ParseHttpResponse(HttpWebResponse response);

	internal abstract SPReliabilityMonitor CreateSPReliabilityMonitor();

	internal abstract uint GenerateExpectedTag();

	protected string GetSafeHtml(string html)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPStringCallback val = new SPStringCallback();
		SPContext.Current.Web.Request.GetSafeHtml(html, true, (ISPDataCallback)(object)val);
		return val.StringResult;
	}
}
