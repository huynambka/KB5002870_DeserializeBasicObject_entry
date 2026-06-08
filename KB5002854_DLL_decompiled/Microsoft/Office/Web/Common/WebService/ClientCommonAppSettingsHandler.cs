using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public abstract class ClientCommonAppSettingsHandler : IHttpHandler
{
	public bool IsReusable => true;

	protected IFeatureSettings FeatureSettings { get; private set; }

	public virtual void ProcessRequest(HttpContext context)
	{
		if (context.Request.QueryString["health"] == "1")
		{
			if (!IsHealthy())
			{
				context.Response.StatusCode = 500;
				context.Response.End();
			}
			return;
		}
		Log.TraceTag(4850134u, (LogCategory)482, Log.Level.Info, "AppSettings Handler request received.");
		context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		context.Response.Cache.SetNoStore();
		MsoSpHttpUtility.AddCommonPageHeaders(context.Response);
		BaseUser baseUser = IdentityEnvironment.UserAdapter.GetBaseUser();
		if (!MsoSpHttpUtility.TryValidateCanary(context, baseUser))
		{
			context.Response.StatusCode = 412;
			context.Response.End();
			return;
		}
		BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromContext(context);
		FeatureSettings = CreateFeatureSettings();
		BaseDocumentCache.Instance.CheckBaseDocument(baseDocument, baseUser, FeatureSettings.BaseDocumentRequiresVersion, string.IsNullOrEmpty(baseDocument.SessionContext));
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		GetAppSettings(baseDocument, dictionary);
		WireSerializer wireSerializer = new WireSerializer();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			wireSerializer.AddValue(item.Key, item.Value);
		}
		string s = "{" + wireSerializer.Serialization + "}";
		context.Response.Write(s);
	}

	public virtual void GetAppSettings(BaseDocument baseDoc, Dictionary<string, string> appSettings)
	{
		foreach (KeyValuePair<string, string> commonFullCheckedDocumentSetting in DocumentSettingsProvider.GetCommonFullCheckedDocumentSettings(baseDoc))
		{
			appSettings[commonFullCheckedDocumentSetting.Key] = commonFullCheckedDocumentSetting.Value;
		}
	}

	public virtual string BrowserAppSettingMethod()
	{
		return "Common.FASL.Load";
	}

	protected abstract IFeatureSettings CreateFeatureSettings();

	private bool IsHealthy()
	{
		return true;
	}
}
