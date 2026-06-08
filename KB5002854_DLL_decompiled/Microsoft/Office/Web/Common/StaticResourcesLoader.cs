using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Flighting;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public abstract class StaticResourcesLoader : PlaceHolder
{
	protected AApplication _app;

	private readonly DateTime _serverStartTime = DateTime.UtcNow;

	public string WordEditUrl { get; set; }

	public string WordViewerUrl { get; set; }

	public BaseDocument BaseDoc { get; set; }

	public bool IsEmbedded => _app.IsEmbedded;

	public Measurement ApplicationInitMeasurement => _app.ApplicationInitMeasurement;

	public bool IsStatsOnServer => PageStats.CheckFlag(_app.PageStatsFlags, PageStatsFlag.CollectOnServer);

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		MsoSpHttpUtility.AddStaticContentHostOverrideToRequest();
		_app = CreateApplication();
		_app.ID = "application";
		_app.ServerStartTime = _serverStartTime;
		_app.StaticResourcesLoader = this;
		_app.Initialize(Page);
	}

	protected abstract AApplication CreateApplication();

	private string GenerateBootTelemetryJavascript(string url)
	{
		return string.Format(" _bB.sendResourceSuccess(\"{0}\");' onerror='_bB.sendResourceFailure(\"{0}\");'", url);
	}

	public static StaticContentUrlOnFlightType FlightTypeForStaticContentUrl(BaseDocument baseDoc)
	{
		StaticContentUrlOnFlightType staticContentUrlOnFlightType = StaticContentUrlOnFlightType.NoFlight;
		try
		{
			if (FlightContext.IsFlightEnabled(new StaticContentPrefetchUsingHttp2FlightAttendant(), baseDoc))
			{
				staticContentUrlOnFlightType = StaticContentUrlOnFlightType.OnHttp2;
			}
			if (FlightContext.IsFlightEnabled(new BrotliCompressionForStaticContentSettingsFlightAttendent(), baseDoc))
			{
				staticContentUrlOnFlightType = ((staticContentUrlOnFlightType != StaticContentUrlOnFlightType.OnHttp2) ? StaticContentUrlOnFlightType.OnBrotli : StaticContentUrlOnFlightType.OnHttp2AndBrotli);
			}
		}
		catch (CheckFileNeverCalledException)
		{
		}
		return staticContentUrlOnFlightType;
	}

	public static string AddStaticResourceIdToQueryString(string queryString, BaseDocument baseDoc)
	{
		queryString = MsoSpHttpUtility.AppendQueryString(queryString, "StaticResourceId", Guid.NewGuid().ToString());
		if (queryString.Length > 1)
		{
			queryString = "?" + queryString;
		}
		return queryString;
	}

	public static string AddStaticResourceIdToStaticContentUrl(string url, BaseDocument baseDoc)
	{
		UriBuilder uriBuilder = new UriBuilder(url);
		string text = AddStaticResourceIdToQueryString(uriBuilder.Query, baseDoc);
		if (!string.IsNullOrEmpty(text) && text.Length > 1)
		{
			uriBuilder.Query = text.Substring(1);
		}
		return uriBuilder.ToString();
	}

	public static bool LogUniqueIdOnStaticContentUrlIsEnabled(BaseDocument baseDoc)
	{
		if (Config.GetClusterSpecificValueWithFallback("LogUniqueIdOnStaticContentRequestIsEnabled", defaultValue: false))
		{
			return FlightContext.IsFlightEnabled(new LogUniqueIdOnStaticContentRequestFlightingAttendant(), baseDoc);
		}
		return false;
	}

	internal void AddCssResource(string url)
	{
		url = StaticContentResourceFlighting.MutateUrlToInvalidateCachce(url, FlightTypeForStaticContentUrl(BaseDoc));
		if (LogUniqueIdOnStaticContentUrlIsEnabled(BaseDoc))
		{
			url = AddStaticResourceIdToStaticContentUrl(url, BaseDoc);
		}
		Page.Header.Controls.Add(new LiteralControl("<link rel='stylesheet' type='text/css' href='" + url + "'  onload='g_cssLT=new Date();" + (_app.SendBUlsBeaconAvailable ? GenerateBootTelemetryJavascript(url) : "'") + "/>"));
	}

	internal void AddCssStyleBlock(string innerHtml)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("style")
		{
			InnerHtml = innerHtml
		};
		htmlGenericControl.Attributes["type"] = "text/css";
		Page.Header.Controls.Add(htmlGenericControl);
	}

	internal void AddScriptInclude(string url, bool async, bool defer, bool crossOrigin)
	{
		string format = "<script src='{0}' type='text/javascript'{1}{2}{3}{4}></script>";
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		url = StaticContentResourceFlighting.MutateUrlToInvalidateCachce(url, FlightTypeForStaticContentUrl(BaseDoc));
		if (LogUniqueIdOnStaticContentUrlIsEnabled(BaseDoc))
		{
			url = AddStaticResourceIdToStaticContentUrl(url, BaseDoc);
		}
		if (async)
		{
			text = " async onload='g_jsLT=new Date();'";
		}
		if (defer)
		{
			text2 = " defer onload='g_jsLT=new Date();" + (_app.SendBUlsBeaconAvailable ? GenerateBootTelemetryJavascript(url) : "'");
		}
		else
		{
			text3 = (_app.SendBUlsBeaconAvailable ? (" onload='" + GenerateBootTelemetryJavascript(url)) : "");
		}
		if (crossOrigin)
		{
			text4 = " crossorigin='anonymous'";
		}
		Controls.Add(new LiteralControl(string.Format(format, url, text, text2, text3, text4)));
	}

	internal void AddScriptBlock(string scriptBody, bool addToHeader = false)
	{
		LiteralControl child = new LiteralControl("<script type='text/javascript'>" + scriptBody + "</script>");
		if (addToHeader)
		{
			Page.Header.Controls.Add(child);
		}
		else
		{
			Controls.Add(child);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		_app.BaseDoc = BaseDoc;
		_app.WordEditUrl = WordEditUrl;
		_app.WordViewerUrl = WordViewerUrl;
		_app.RegisterStaticResources(Page);
		ChunkedEncodingSettings();
	}

	protected virtual void ChunkedEncodingSettings()
	{
		if (_app.UseChunkedEncoding && !_app.CompressChunkedEncoding)
		{
			HttpContext.Current.Request.Headers.Remove("Accept-Encoding");
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (_app.UseChunkedEncoding)
		{
			try
			{
				Log.TraceTag(6063200u, (LogCategory)385, Log.Level.Info, "StaticResourcesLoader: Flushing http page response");
				_app.OnStaticResourcesFlush();
				Page.Response.Flush();
				_app.OnStaticResourcesFlushEndTime();
			}
			catch (Exception ex)
			{
				Log.TraceTag(5023620u, (LogCategory)385, Log.Level.Error, "StaticResourcesLoader: Exception flushing http page response, rethrowing. {0}", ex);
				throw;
			}
		}
		HtmlControl htmlControl = (HtmlControl)FindControl("ApplicationContainer");
		if (htmlControl == null)
		{
			Log.TraceTag(1926370u, (LogCategory)385, Log.Level.Error, "StaticResourcesLoader: Word Viewer application container not present.");
		}
		else
		{
			htmlControl.Controls.Add(_app);
		}
	}
}
