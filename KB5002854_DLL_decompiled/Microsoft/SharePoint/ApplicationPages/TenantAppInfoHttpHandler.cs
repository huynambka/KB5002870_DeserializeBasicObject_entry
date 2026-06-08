using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class TenantAppInfoHttpHandler : IHttpHandler, IRequestResources
{
	private SPWeb m_web;

	public bool IsReusable => false;

	public RequestResources RequestResources => (RequestResources)4;

	public Guid RequestViewGuid => Guid.Empty;

	private SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPContext.Current.Web;
			}
			return m_web;
		}
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPSimpleUsageMonitoredScope val = new SPSimpleUsageMonitoredScope("Apps.TenantAppInfo.ProcessRequest");
		try
		{
			ProcessRequestHelper(context);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ProcessRequestHelper(HttpContext context)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		HttpResponse response = context.Response;
		HttpRequest request = context.Request;
		string value = SPRequestParameterUtility.GetValue<string>(request, "lcid");
		int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
		if (value != null && !int.TryParse(value, out lcid))
		{
			ULS.SendTraceTag(2122244u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "tenantappinfo.ashx: Got lcid value: {1} from the query string in site {0} but this is not a valid integer.  Setting lcid to current thread ui culture {2}", new object[3]
			{
				Web.ID.ToString(),
				value,
				Thread.CurrentThread.CurrentUICulture
			});
			throw new ArgumentException("tenantappinfo.lcid: " + value);
		}
		string specifiedEtag = SPRequestParameterUtility.GetValue<string>(request, "etag");
		bool cache = true;
		ULS.SendTraceTag(2122245u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "tenantappinfo.ashx: Using: {1} for its lcid in site {0}.", new object[2]
		{
			Web.ID.ToString(),
			value
		});
		bool isCorpSite = false;
		Dictionary<string, TenantAppRecord> apps = null;
		if (SPAppAdministrationSecurityContext.UserHasTenantAppAccess(Web))
		{
			ULS.SendTraceTag(1435153u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "tenantappinfo.ashx elevating to access corporate gallery site collection with id: {0}.", new object[1] { Web.Site.ID });
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0023: Expected O, but got Unknown
					//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
					//IL_00f3: Expected O, but got Unknown
					//IL_0137: Unknown result type (might be due to invalid IL or missing references)
					//IL_013e: Expected O, but got Unknown
					SPCorporateCuratedGallerySettingsBase val2 = null;
					Guid guid = Guid.Empty;
					try
					{
						val2 = SPCorporateCuratedGallerySettingsFactory.GetSettings(Web);
						guid = val2.HostSiteId;
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(1435154u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "tenantappinfo.ashx experienced error when trying to get corporate gallery site id.  Is the corporate gallery settings feature not activated?.  siteid:{0}, webid:{1} message:{2}", new object[3]
						{
							Web.Site.ID,
							Web.ID,
							((Exception)(object)ex2).Message
						});
					}
					if (guid == Web.Site.ID && Web.IsRootWeb)
					{
						isCorpSite = true;
					}
					if (guid != Guid.Empty && !isCorpSite)
					{
						SPSite val3 = new SPSite(guid, Web.Site.Zone);
						try
						{
							SqlSession sqlSession = ((SPDatabase)val3.ContentDatabase).SqlSession;
							string connectionString = sqlSession.ConnectionString;
							ULS.SendTraceTag(1435155u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "tenantappinfo.ashx will open corporate gallery content database with connection string: {0}.", new object[1] { connectionString });
							uint num = 0u;
							SPSimpleUsageMonitoredScope val4 = new SPSimpleUsageMonitoredScope("Apps.TenantAppInfo.GetTenantAppInfoSproc");
							try
							{
								apps = SprocWrappers.GetTenantAppInfo(sqlSession, val3, Web, lcid, true, ref num);
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
							SPTenantAppUtils.SetTenantAppEtag(Web, num);
							if (!string.IsNullOrEmpty(specifiedEtag) && !string.Equals(num.ToString(CultureInfo.InvariantCulture), specifiedEtag, StringComparison.Ordinal))
							{
								cache = false;
							}
							val3.RootWeb.Close();
							val3.Close();
							return;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					ULS.SendTraceTag(1435156u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "The corporate currated gallery is not enabled in this site or this site is inside the corporate gallery site.  siteid: {0} in sitecollection: {1} .", new object[2]
					{
						Web.ID,
						Web.Site.ID
					});
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			response.Write("{\"isCorpSite\":");
			response.Write(isCorpSite ? "true" : "false");
			response.Write(",\"apps\":[");
			if (apps != null)
			{
				bool flag = true;
				foreach (string key in apps.Keys)
				{
					if (!flag)
					{
						response.Write(",");
					}
					TenantAppRecord app = apps[key];
					WriteApp(response, app);
					flag = false;
				}
			}
			response.Write("]}");
			if (cache)
			{
				response.Cache.SetExpires(DateTime.Now.AddYears(1));
			}
			else
			{
				SPUtility.SetBrowserCacheHeaders(context);
			}
		}
		else
		{
			SPUtility.SetBrowserCacheHeaders(context);
		}
		response.ContentType = "application/json";
		response.Headers.Add("X-Content-Type-Options", "nosniff");
		response.Flush();
	}

	private void WriteApp(HttpResponse resp, TenantAppRecord app)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		resp.Write("{\"isTenantApp\":true,");
		resp.Write("\"id\":\"");
		resp.Write(app.Id.ToString("D"));
		resp.Write("\",\"creationTime\":\"");
		resp.Write(app.CreationTime);
		resp.Write("\",\"inError\":");
		resp.Write((app.InError == true) ? "true" : "false");
		resp.Write(",\"launchUrl\":\"");
		string target = SPAppUtils.GetTarget(app);
		resp.Write(SPEncode.ScriptEncode(target));
		resp.Write("\",\"oauthId\":\"");
		resp.Write(SPEncode.ScriptEncode(app.OAuthId));
		resp.Write("\",\"productId\":\"");
		resp.Write(SPEncode.ScriptEncode(app.ProductId.ToString("D")));
		resp.Write("\",\"status\":");
		resp.Write(Convert.ToUInt32(app.Status, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
		resp.Write(",\"version\":\"");
		resp.Write(SPTenantAppUtils.GetFullAppVersion(app.MajorVersion, app.MinorVersion, app.BuildVersion, app.RevisionVersion));
		resp.Write("\",\"appSource\":");
		resp.Write(app.Source.ToString(CultureInfo.InvariantCulture));
		resp.Write(",\"contentMarket\":\"");
		resp.Write(SPEncode.ScriptEncode(app.ContentMarket));
		resp.Write("\",\"assetId\":\"");
		resp.Write(SPEncode.ScriptEncode(app.AssetId));
		resp.Write("\",\"title\":\"");
		resp.Write(SPEncode.ScriptEncode(app.Title));
		resp.Write("\",\"thumbnailUrl\":\"");
		resp.Write(SPEncode.ScriptEncode(app.AbsoluteIconUrl ?? "null"));
		resp.Write("\",\"customActions\":[");
		if (app.CustomActions != null && ((int)app.Status == 5 || (int)app.Status == 13))
		{
			bool flag = true;
			foreach (TenantAppCustomAction customAction in app.CustomActions)
			{
				SPUserCustomAction val = new SPUserCustomAction();
				val.DeserializePropertiesFromXml(customAction.Xml);
				if (!(val.Location != "EditControlBlock"))
				{
					if (!flag)
					{
						resp.Write(",");
					}
					WriteCustomAction(resp, customAction, val, app.RemoteAppUrl, app.AppWebFullUrl);
					flag = false;
				}
			}
		}
		resp.Write("]");
		resp.Write("}");
	}

	private void WriteCustomAction(HttpResponse resp, TenantAppCustomAction ca, SPUserCustomAction uca, string remoteAppWebToken, string appWebUrlToken)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected I8, but got Unknown
		resp.Write("{\"id\":\"");
		resp.Write(SPEncode.ScriptEncode(ca.Id.ToString("D")));
		resp.Write("\",\"appId\":\"");
		resp.Write(SPEncode.ScriptEncode(ca.AppId.ToString("D")));
		resp.Write("\",\"registrationType\":\"");
		resp.Write(SPEncode.ScriptEncode(((object)uca.RegistrationType).ToString()));
		resp.Write("\",\"registrationId\":\"");
		resp.Write(SPEncode.ScriptEncode(uca.RegistrationId));
		string text = default(string);
		string text2 = default(string);
		SPCustomActionElement.GetRightsHexPair(false, (ulong)(long)uca.Rights, ref text, ref text2);
		resp.Write("\",\"rightsHigh\":\"");
		resp.Write(SPEncode.ScriptEncode(text));
		resp.Write("\",\"rightsLow\":\"");
		resp.Write(SPEncode.ScriptEncode(text2));
		resp.Write("\",\"title\":\"");
		resp.Write(SPEncode.ScriptEncode(uca.Title));
		resp.Write("\",\"imageUrl\":");
		if (uca.ImageUrl == null)
		{
			resp.Write("null");
		}
		else
		{
			resp.Write("\"");
			resp.Write(SPEncode.ScriptEncode(uca.ImageUrl));
			resp.Write("\"");
		}
		resp.Write(",\"action\":");
		if (uca.Url == null)
		{
			resp.Write("null");
		}
		else
		{
			resp.Write("\"");
			string url = uca.Url;
			url = ReplaceRemoteAppWebTokensInCustomActionScript(url, remoteAppWebToken, appWebUrlToken);
			resp.Write(SPEncode.ScriptEncode(url));
			resp.Write("\"");
		}
		resp.Write(",\"sequence\":\"");
		resp.Write(SPEncode.ScriptEncode(uca.Sequence.ToString(CultureInfo.InvariantCulture)));
		resp.Write("\"");
		resp.Write("}");
	}

	private string ReplaceRemoteAppWebTokensInCustomActionScript(string url, string remoteAppUrl, string appWebUrl)
	{
		string text = url;
		int num = url.IndexOf("', {width:", StringComparison.Ordinal);
		if (num != -1)
		{
			text = url.Substring(0, num);
		}
		if (remoteAppUrl != null)
		{
			text = text.Replace("{RemoteAppUrl}", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(remoteAppUrl)));
			text = text.Replace("~remoteAppUrl", SPHttpUtility.EcmaScriptStringLiteralEncode(remoteAppUrl));
		}
		if (appWebUrl != null)
		{
			text = text.Replace("{AppWebUrl}", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(appWebUrl)));
			text = text.Replace("~appWebUrl", SPHttpUtility.EcmaScriptStringLiteralEncode(appWebUrl));
			if (text.Contains("{StandardTokens}"))
			{
				string text2 = "{StandardTokens}&SPAppWebUrl=" + SPHttpUtility.UrlKeyValueEncode(appWebUrl);
				text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
				text = text.Replace("{StandardTokens}", text2);
			}
		}
		if (num != -1)
		{
			text += url.Substring(num);
		}
		return text;
	}
}
