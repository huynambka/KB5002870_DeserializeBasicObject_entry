using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;

namespace Microsoft.Office.Visio.Server;

internal sealed class FrontEndAsyncTask : FrontEndAsyncTaskBase
{
	internal enum RequestType
	{
		GetRasterPage,
		GetRasterPageItem,
		SaveComments,
		Invalid
	}

	internal const string VersionParameterName = "V";

	internal const string Version = "15";

	private const string RequestTypeParameterName = "T";

	private const string FileUrlParameterName = "F";

	private const string PageIdParameterName = "P";

	private const string DataModeParameterName = "D";

	private const string SequenceIdParameterName = "S";

	private const string PageItemParameterName = "I";

	private const string DocIdParameterName = "DocId";

	private const string HighContrastParameterName = "H";

	private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(5.0);

	private readonly HttpContext context;

	private RasterPageRequest request;

	public FrontEndAsyncTask(HttpContext context, AsyncCallback callback, object asyncState)
		: base(callback, asyncState)
	{
		this.context = context;
	}

	public override void Start()
	{
		switch (ParseRequestType())
		{
		case RequestType.GetRasterPage:
			HandleRasterPageRequest();
			break;
		case RequestType.GetRasterPageItem:
			HandleRasterPageItemRequest();
			break;
		case RequestType.SaveComments:
			HandleSaveCommentsRequest();
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	private RequestType ParseRequestType()
	{
		string s = context.Request.QueryString["T"];
		if (byte.TryParse(s, out var result) && result < 3)
		{
			return (RequestType)result;
		}
		throw new HttpException(400, string.Empty);
	}

	private RasterPageTag ParseRasterPageTag()
	{
		string etag = context.Request.Headers["If-None-Match"];
		try
		{
			etag = ETagHelper.RemoveQuotes(etag);
		}
		catch (ArgumentException)
		{
			throw new HttpException(400, string.Empty);
		}
		if (string.Compare(etag, "*", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RasterPageTag.Empty;
		}
		try
		{
			return RasterPageTag.Parse(etag);
		}
		catch (FormatException)
		{
			throw new HttpException(400, string.Empty);
		}
	}

	private RasterPageItemTag ParseRasterPageItemTag()
	{
		string etag = context.Request.Headers["If-None-Match"];
		try
		{
			etag = ETagHelper.RemoveQuotes(etag);
		}
		catch (ArgumentException)
		{
			throw new HttpException(400, string.Empty);
		}
		try
		{
			return RasterPageItemTag.Parse(etag);
		}
		catch (FormatException)
		{
			throw new HttpException(400, string.Empty);
		}
	}

	private string ParseSequenceId()
	{
		string text = context.Request.QueryString["S"];
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		throw new HttpException(400, string.Empty);
	}

	private string ParseDocId()
	{
		string text = context.Request.QueryString["DocId"];
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private RasterPageItem ParsePageItem()
	{
		string value = context.Request.QueryString["I"];
		if (!string.IsNullOrEmpty(value) && Enum.TryParse<RasterPageItem>(value, out var result))
		{
			return result;
		}
		throw new HttpException(400, string.Empty);
	}

	private Uri ParseFileUrl()
	{
		string text = context.Request.QueryString["F"];
		if (!string.IsNullOrEmpty(text))
		{
			return new Uri(text, UriKind.Absolute);
		}
		throw new HttpException(400, string.Empty);
	}

	private long ParsePageId()
	{
		string text = context.Request.QueryString["P"];
		if (string.IsNullOrEmpty(text))
		{
			return -1L;
		}
		if (long.TryParse(text, out var result))
		{
			return result;
		}
		throw new HttpException(400, string.Empty);
	}

	private DataMode ParseDataMode()
	{
		string text = context.Request.QueryString["D"];
		if (string.IsNullOrEmpty(text))
		{
			return DataMode.DynamicSafe;
		}
		if (int.TryParse(text, out var result))
		{
			if (result == 0)
			{
				return DataMode.Static;
			}
			return DataMode.DynamicSafe;
		}
		throw new HttpException(400, string.Empty);
	}

	private void SetRefreshCookie()
	{
		VisioProxyContext visioProxyContext = VisioProxyContext.Default;
		string text = visioProxyContext.CurrentFileUniqueID.ToString();
		int currentUserID = VwaUtility.CurrentUserID;
		string name = string.Format(CultureInfo.InvariantCulture, "VwaRefresh{0}{1}", new object[2] { text, currentUserID });
		HttpCookie httpCookie = context.Request.Cookies.Get(name);
		if (httpCookie != null)
		{
			request.RefreshCookie = httpCookie.Value;
		}
	}

	private void SetHighContrastSettings()
	{
		request.HighContrastSettings = new HighContrastSettings(isHc: false, "", "");
		string text = context.Request.QueryString["H"];
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			if (!string.IsNullOrEmpty(array[0]) && array[0].Equals("true"))
			{
				request.HighContrastSettings.IsHighContrast = true;
				request.HighContrastSettings.BackgroundColor = array[1];
				request.HighContrastSettings.ForegroundColor = array[2];
			}
		}
	}

	private void HandleRasterPageRequest()
	{
		request = new RasterPageRequest();
		request.EntityTag = ParseRasterPageTag();
		request.FileUrl = ParseFileUrl();
		request.PageId = ParsePageId();
		request.DataMode = ParseDataMode();
		request.FileGuid = ParseDocId();
		if (!ServiceWrapper.CheckUserAccess(request.FileUrl.AbsoluteUri, request.FileGuid))
		{
			Exception exception = new HttpException(403, string.Empty);
			WriteException(exception);
			return;
		}
		SetRefreshCookie();
		SetHighContrastSettings();
		if (!RasterPageRequest.IsValid(request))
		{
			throw new InvalidOperationException();
		}
		RasterPageResponse rasterPage;
		try
		{
			rasterPage = ServiceWrapper.GetRasterPage(request);
		}
		catch (Exception exception2)
		{
			WriteException(exception2);
			return;
		}
		if (!RasterPageResponse.IsValid(rasterPage))
		{
			throw new InvalidOperationException();
		}
		ProcessServiceResponse(rasterPage);
	}

	private void HandleRasterPageItemRequest()
	{
		RasterPageItemRequest rasterPageItemRequest = new RasterPageItemRequest();
		rasterPageItemRequest.EntityTag = ParseRasterPageItemTag();
		rasterPageItemRequest.SequenceId = ParseSequenceId();
		rasterPageItemRequest.Item = ParsePageItem();
		rasterPageItemRequest.FileUrl = ParseFileUrl();
		rasterPageItemRequest.FileGuid = ParseDocId();
		if (!ServiceWrapper.CheckUserAccess(rasterPageItemRequest.FileUrl.AbsoluteUri, rasterPageItemRequest.FileGuid))
		{
			throw new HttpException(403, string.Empty);
		}
		if (!RasterPageItemRequest.IsValid(rasterPageItemRequest))
		{
			throw new InvalidOperationException();
		}
		RasterPageItemResponse rasterPageItem = ServiceWrapper.GetRasterPageItem(rasterPageItemRequest);
		if (!RasterPageItemResponse.IsValid(rasterPageItem))
		{
			throw new InvalidOperationException();
		}
		WriteRasterPageItem(rasterPageItemRequest, rasterPageItem);
	}

	private void HandleSaveCommentsRequest()
	{
		Uri uri = ParseFileUrl();
		string fileGuid = ParseDocId();
		if (!ServiceWrapper.CheckUserAccess(uri.AbsoluteUri, fileGuid))
		{
			throw new HttpException(403, string.Empty);
		}
		ULS.SendTraceTag(4285474u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "[Telemetry] Save Comment Request. FileId = {0}", uri.AbsoluteUri);
		string comments;
		using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
		{
			comments = streamReader.ReadToEnd();
		}
		string xmlResult;
		try
		{
			xmlResult = ServiceWrapper.SaveComments(uri, comments, fileGuid);
		}
		catch (Exception exception)
		{
			WriteException(exception);
			return;
		}
		WriteCommentStatusCodeOK(xmlResult);
	}

	private void ProcessServiceResponse(RasterPageResponse response)
	{
		if (response.ResponseCode != RasterPageResponseCode.DataSources)
		{
			WriteRasterPage(response);
		}
		else
		{
			BeginGetAddonData(EndGetAddonData, response.DataSources);
		}
	}

	private bool BeginGetAddonData(AsyncCallback callback, AddonDataSource[] dataSources)
	{
		try
		{
			string reqId = request.EntityTag.ToString();
			GetDataAsyncDriver getDataAsyncDriver = new GetDataAsyncDriver(context, reqId, callback, null);
			getDataAsyncDriver.RegisterDataSources(dataSources);
			getDataAsyncDriver.BeginGetData();
			return true;
		}
		catch (Exception exception)
		{
			WriteException(exception);
			return false;
		}
	}

	private void EndGetAddonData(IAsyncResult result)
	{
		HttpContext.Current = context;
		GetDataAsyncDriver getDataAsyncDriver = (GetDataAsyncDriver)result;
		if (getDataAsyncDriver.Error != null)
		{
			WriteException(getDataAsyncDriver.Error);
			return;
		}
		request.DataSources = ((getDataAsyncDriver.Data != null) ? getDataAsyncDriver.Data.ToArray() : new AddonDataSource[0]);
		RasterPageResponse rasterPage;
		try
		{
			rasterPage = ServiceWrapper.GetRasterPage(request);
		}
		catch (Exception exception)
		{
			WriteException(exception);
			return;
		}
		ProcessServiceResponse(rasterPage);
	}

	private void WriteRasterPage(RasterPageResponse response)
	{
		context.Response.Cache.SetAllowResponseInBrowserHistory(allow: false);
		context.Response.Cache.SetCacheability(HttpCacheability.Private);
		context.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
		context.Response.Cache.SetMaxAge(TimeSpan.Zero);
		context.Response.Headers["ETag"] = ETagHelper.AddQuotes(response.EntityTag.ToString());
		context.Response.ContentType = "text/plain";
		switch (response.ResponseCode)
		{
		case RasterPageResponseCode.NotModified:
			context.Response.StatusCode = 304;
			break;
		case RasterPageResponseCode.OK:
		{
			context.Response.StatusCode = 200;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string s = javaScriptSerializer.Serialize(response.PageInfo);
			context.Response.Write(s);
			break;
		}
		default:
			throw new InvalidOperationException();
		}
		SetCompleted();
	}

	private void WriteRasterPageItem(RasterPageItemRequest rasterPageItemRequest, RasterPageItemResponse response)
	{
		context.Response.Cache.SetAllowResponseInBrowserHistory(allow: false);
		context.Response.Cache.SetCacheability(HttpCacheability.Private);
		context.Response.Cache.SetMaxAge(MaxAge);
		context.Response.Headers["ETag"] = ETagHelper.AddQuotes(response.EntityTag.ToString());
		bool flag = true;
		switch (rasterPageItemRequest.Item)
		{
		case RasterPageItem.Image0:
		case RasterPageItem.Image1:
		case RasterPageItem.Image2:
		case RasterPageItem.Image3:
			context.Response.ContentType = "image/png";
			break;
		case RasterPageItem.ShapeInfo:
			context.Response.ContentType = "text/xml; charset=UTF-8";
			context.Response.AddHeader("Content-Encoding", "gzip");
			break;
		case RasterPageItem.Comments:
			context.Response.ContentType = "text/xml; charset=UTF-8";
			flag = false;
			break;
		default:
			throw new InvalidOperationException();
		}
		switch (response.ResponseCode)
		{
		case RasterPageItemResponseCode.NotModified:
			context.Response.StatusCode = 304;
			break;
		case RasterPageItemResponseCode.OK:
			if (flag && (response.ItemData == null || response.ItemData.Length == 0))
			{
				context.Response.StatusCode = 204;
				break;
			}
			context.Response.StatusCode = 200;
			context.Response.BinaryWrite(response.ItemData);
			break;
		default:
			throw new InvalidOperationException();
		}
		SetCompleted();
	}

	private void WriteException(Exception exception)
	{
		context.Response.Cache.SetAllowResponseInBrowserHistory(allow: false);
		context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		context.Response.StatusCode = 500;
		context.Response.ContentType = "text/xml";
		VwaErrorInfo vwaErrorInfo = VwaErrorInfo.Create(exception);
		context.Response.Write(vwaErrorInfo.ToXml());
		SetCompleted();
	}

	private void WriteCommentStatusCodeOK(string xmlResult)
	{
		context.Response.Cache.SetAllowResponseInBrowserHistory(allow: false);
		context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		context.Response.StatusCode = 200;
		context.Response.ContentType = "text/xml";
		context.Response.Write(xmlResult);
		SetCompleted();
	}
}
