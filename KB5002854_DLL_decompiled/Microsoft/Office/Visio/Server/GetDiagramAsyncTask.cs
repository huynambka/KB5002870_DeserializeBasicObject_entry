using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server;

internal sealed class GetDiagramAsyncTask : FrontEndAsyncTaskBase
{
	internal enum RequestType
	{
		Unknown,
		RasterETag,
		VectorETag,
		Raster,
		Vector,
		ShapeInfo,
		Resource,
		ErrorInfo
	}

	private HttpContext context;

	private string userName;

	private RequestType requestType;

	private string entityTag;

	private string diagramUrl;

	private string fileGuid;

	private int pageIndex;

	private bool disableDataRefresh;

	private HighContrastSettings hcSettings;

	private int resolution = 1;

	public GetDiagramAsyncTask(HttpContext context, AsyncCallback callback, object asyncState)
		: base(callback, asyncState)
	{
		this.context = context;
	}

	public override void Start()
	{
		ULS.CorrelationStart(default(Guid));
		try
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				SPWeb web = current.Web;
				if (web != null)
				{
					SPUtility.SetThreadCulture(web);
				}
			}
			userName = VwaUtility.CurrentUserName;
			ParseRequestParameters();
			ULS.SendTraceTag(4015266u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Asynchronous Operation Type: {0}", requestType.ToString());
			switch (requestType)
			{
			case RequestType.RasterETag:
			case RequestType.VectorETag:
				WriteEntityTag();
				SetCompleted();
				break;
			case RequestType.Raster:
				GetRasterDiagram();
				break;
			case RequestType.Vector:
				GetVectorDiagram();
				break;
			case RequestType.ShapeInfo:
				WriteShapeInfo();
				SetCompleted();
				break;
			case RequestType.ErrorInfo:
				WriteErrorInfo();
				SetCompleted();
				break;
			default:
				SetCompleted();
				break;
			}
		}
		finally
		{
			ULS.CorrelationEnd();
		}
	}

	private static string GetRequestParam(HttpRequest request, string paramName)
	{
		return request.QueryString[paramName];
	}

	private static RequestType GetRequestType(HttpRequest request)
	{
		string requestParam = GetRequestParam(request, "Type");
		if (string.Compare(requestParam, "retag", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.RasterETag;
		}
		if (string.Compare(requestParam, "vetag", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.VectorETag;
		}
		if (string.Compare(requestParam, "image", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.Raster;
		}
		if (string.Compare(requestParam, "xaml", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.Vector;
		}
		if (string.Compare(requestParam, "shapeinfo", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.ShapeInfo;
		}
		if (string.Compare(requestParam, "errorinfo", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RequestType.ErrorInfo;
		}
		return RequestType.Unknown;
	}

	private static string GetDiagramUrl(HttpRequest request)
	{
		string requestParam = GetRequestParam(request, "Diagram");
		Uri uri = new Uri(requestParam);
		return uri.AbsoluteUri;
	}

	private static bool GetDisableRefresh(HttpRequest request)
	{
		if (!bool.TryParse(GetRequestParam(request, "disableRefresh"), out var result))
		{
			return false;
		}
		return result;
	}

	private static int GetPageIndex(HttpRequest request)
	{
		int result = 1;
		string requestParam = GetRequestParam(request, "Page");
		if (!string.IsNullOrEmpty(requestParam) && !int.TryParse(requestParam, out result))
		{
			result = 1;
		}
		return result;
	}

	private void ParseRequestParameters()
	{
		requestType = GetRequestType(context.Request);
		diagramUrl = GetDiagramUrl(context.Request);
		fileGuid = GetRequestParam(context.Request, "DocId");
		hcSettings = new HighContrastSettings(isHc: false, "", "");
		if (requestType != RequestType.RasterETag && requestType != RequestType.VectorETag)
		{
			entityTag = GetRequestParam(context.Request, "Tag");
			pageIndex = GetPageIndex(context.Request);
			disableDataRefresh = GetDisableRefresh(context.Request);
		}
		if (requestType == RequestType.Raster || requestType == RequestType.RasterETag || requestType == RequestType.VectorETag)
		{
			bool result = false;
			string requestParam = GetRequestParam(context.Request, "isHc");
			if (!string.IsNullOrEmpty(requestParam) && bool.TryParse(requestParam, out result) && result)
			{
				hcSettings.IsHighContrast = result;
				hcSettings.BackgroundColor = GetRequestParam(context.Request, "BgColor");
				hcSettings.ForegroundColor = GetRequestParam(context.Request, "FgColor");
			}
		}
	}

	private void SetResponseCacheHeaders(RequestType reqType, TimeSpan maxAge)
	{
		context.Response.Cache.SetAllowResponseInBrowserHistory(allow: false);
		ULS.SendTraceTag(4015267u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "SetResponseCacheHeaders Opertation {0}", reqType.ToString());
		switch (reqType)
		{
		case RequestType.ErrorInfo:
			context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
			break;
		case RequestType.RasterETag:
		case RequestType.VectorETag:
			context.Response.Cache.SetCacheability(HttpCacheability.Private);
			context.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
			context.Response.Cache.SetMaxAge(maxAge);
			context.Response.Headers["ETag"] = entityTag;
			break;
		default:
			context.Response.Cache.SetCacheability(HttpCacheability.Private);
			context.Response.Cache.SetMaxAge(maxAge);
			context.Response.Headers["ETag"] = entityTag;
			break;
		}
	}

	private void SetResponseCacheHeaders(TimeSpan maxAge)
	{
		SetResponseCacheHeaders(requestType, maxAge);
	}

	private DiagramEntity MatchETag()
	{
		string text = context.Request.Headers["If-None-Match"];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		DiagramEntity diagramEntity = VwaCacheManager.GetDiagramEntity(text, hcSettings);
		if (diagramEntity == null)
		{
			return null;
		}
		ULS.SendTraceTag(4015296u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Diagram is in cache");
		if (!diagramEntity.CheckOwnership(userName))
		{
			ULS.SendTraceTag(4015297u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "User does not match the ownership");
			return null;
		}
		entityTag = diagramEntity.Tag;
		return diagramEntity;
	}

	private void WriteEntityTag()
	{
		DiagramEntity diagramEntity = MatchETag();
		if (diagramEntity != null)
		{
			if (!ServiceWrapper.CheckUserAccess(diagramUrl, fileGuid))
			{
				ULS.SendTraceTag(1668166760u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Access Denied.");
				return;
			}
			if (!ServiceWrapper.CheckIfModifiedSince(diagramEntity.LastModified))
			{
				context.Response.StatusCode = 304;
				return;
			}
		}
		ULS.SendTraceTag(4015298u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "generate a new ETag and write it to the browser");
		bool useStateService = RequestType.RasterETag == requestType;
		entityTag = VwaCacheManager.GenerateBaseKey(useStateService);
		SetResponseCacheHeaders(TimeSpan.Zero);
		context.Response.ContentType = "text";
		context.Response.Write(entityTag);
	}

	private void GetRasterDiagram()
	{
		ULS.SendTraceTag(4015299u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "GetDiagramAsyncTask.GetRasterDiagram starting");
		if (MatchETag() != null)
		{
			context.Response.StatusCode = 304;
			SetCompleted();
			return;
		}
		ULS.SendTraceTag(963407475u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending RasterDiagram sync request...");
		Exception ex = null;
		try
		{
			bool disableRefresh = disableDataRefresh || !MatchRefreshCookie();
			RasterDiagram rasterDiagram = ServiceWrapper.GetRasterDiagram(fileGuid, diagramUrl, pageIndex, resolution, disableRefresh, null, hcSettings);
			if (rasterDiagram.Image != null)
			{
				OutputRasterDiagram(rasterDiagram);
			}
			else
			{
				ex = BeginGetAddonData(EndGetRasterData, rasterDiagram.DataSources);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			ULS.SendTraceTag(963407476u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "GetRasterDiagram failed: {0}", ex);
		}
		if (ex != null)
		{
			context.Response.StatusCode = 204;
			VwaCacheManager.StoreErrorInfo(entityTag, ex);
			SetCompleted();
		}
	}

	private void OutputRasterDiagram(RasterDiagram diagram)
	{
		ULS.SendTraceTag(4015300u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "GetDiagramAsyncTask.OutputRasterDiagram starting");
		VwaUtility.ProcessRasterDiagram(diagram);
		VwaCacheManager.StoreShapeInfo(entityTag, diagram);
		DiagramEntity diagramEntity = new DiagramEntity(entityTag, userName);
		diagramEntity.LastModified = DateTime.UtcNow;
		diagramEntity.MaxCacheAge = new TimeSpan(0, diagram.CacheAge, 0);
		VwaCacheManager.CacheDiagramEntity(diagramEntity, hcSettings);
		ULS.SendTraceTag(963407479u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending RasterDiagram image to browser");
		context.Response.ContentType = "image/png";
		SetResponseCacheHeaders(diagramEntity.MaxCacheAge);
		context.Response.BinaryWrite(diagram.Image);
		SetCompleted();
	}

	private void GetVectorDiagram()
	{
		ULS.SendTraceTag(4015301u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "GetDiagramAsyncTask.GetVectorDiagram starting");
		if (MatchETag() != null)
		{
			ULS.SendTraceTag(4015302u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "VectorDiagram is already cached...");
			context.Response.StatusCode = 304;
			SetCompleted();
			return;
		}
		ULS.SendTraceTag(963407667u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending VectorDiagram async request...");
		Exception ex = null;
		try
		{
			bool disableRefresh = disableDataRefresh || !MatchRefreshCookie();
			VectorDiagram vectorDiagram = ServiceWrapper.GetVectorDiagram(fileGuid, diagramUrl, pageIndex, disableRefresh, null);
			if (vectorDiagram.OutputPage != null)
			{
				OutputVectorDrawing(vectorDiagram);
			}
			else
			{
				ex = BeginGetAddonData(EndGetVectorData, vectorDiagram.DataSources);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			ULS.SendTraceTag(963407668u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "BeginGetVectorDiagram failed: {0}", ex);
		}
		if (ex != null)
		{
			WriteErrorPackage(ex);
			SetCompleted();
		}
	}

	private void OutputVectorDrawing(VectorDiagram diagram)
	{
		ULS.SendTraceTag(4015303u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "GetDiagramAsyncTask.OutputVectorDiagram starting");
		VwaUtility.ProcessVectorDiagram(diagram);
		DiagramEntity diagramEntity = new DiagramEntity(entityTag, userName);
		diagramEntity.LastModified = DateTime.UtcNow;
		diagramEntity.MaxCacheAge = new TimeSpan(0, diagram.CacheAge, 0);
		VwaCacheManager.CacheDiagramEntity(diagramEntity, hcSettings);
		ULS.SendTraceTag(963407672u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending VectorDiagram xaml to browser");
		using (VectorDiagramPackage vectorDiagramPackage = VectorDiagramPackage.Create(diagram))
		{
			SetResponseCacheHeaders(diagramEntity.MaxCacheAge);
			context.Response.ContentType = vectorDiagramPackage.ContentType;
			vectorDiagramPackage.WriteToStream(context.Response.OutputStream);
		}
		SetCompleted();
	}

	private Exception BeginGetAddonData(AsyncCallback paramCallback, AddonDataSource[] dataSources)
	{
		Exception ex = null;
		ULS.SendTraceTag(963407714u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Retrieving source data using addons");
		try
		{
			GetDataAsyncDriver getDataAsyncDriver = new GetDataAsyncDriver(context, entityTag, paramCallback, null);
			getDataAsyncDriver.RegisterDataSources(dataSources);
			getDataAsyncDriver.BeginGetData();
		}
		catch (Exception ex2)
		{
			ex = ex2;
			ULS.SendTraceTag(963407715u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Addon trusted data provider failed: {0}", ex);
			ULSEvent.eventVsrvTrustedDataProviderError.Send(ex2.Message, 6);
		}
		return ex;
	}

	private void EndGetRasterData(IAsyncResult result)
	{
		ULS.SendTraceTag(963407665u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Re-sending RasterDiagram async request");
		HttpContext.Current = context;
		Exception ex = null;
		GetDataAsyncDriver getDataAsyncDriver = (GetDataAsyncDriver)result;
		if (getDataAsyncDriver.Error == null)
		{
			try
			{
				AddonDataSource[] dataSources = ((getDataAsyncDriver.Data != null) ? getDataAsyncDriver.Data.ToArray() : new AddonDataSource[0]);
				RasterDiagram rasterDiagram = ServiceWrapper.GetRasterDiagram(fileGuid, diagramUrl, pageIndex, resolution, disableRefresh: false, dataSources, hcSettings);
				if (rasterDiagram.Image != null)
				{
					OutputRasterDiagram(rasterDiagram);
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
				ULS.SendTraceTag(963407666u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "EndGetRasterData failed: {0}", ex);
			}
		}
		else
		{
			ex = getDataAsyncDriver.Error;
		}
		if (ex != null)
		{
			context.Response.StatusCode = 204;
			VwaCacheManager.StoreErrorInfo(entityTag, ex);
			SetCompleted();
		}
	}

	private void EndGetVectorData(IAsyncResult result)
	{
		ULS.SendTraceTag(963407716u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Re-sending VectorDiagram async request");
		HttpContext.Current = context;
		Exception ex = null;
		GetDataAsyncDriver getDataAsyncDriver = (GetDataAsyncDriver)result;
		if (getDataAsyncDriver.Error == null)
		{
			try
			{
				AddonDataSource[] dataSources = ((getDataAsyncDriver.Data != null) ? getDataAsyncDriver.Data.ToArray() : new AddonDataSource[0]);
				VectorDiagram vectorDiagram = ServiceWrapper.GetVectorDiagram(fileGuid, diagramUrl, pageIndex, disableRefresh: false, dataSources);
				if (vectorDiagram.OutputPage != null)
				{
					OutputVectorDrawing(vectorDiagram);
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
				ULS.SendTraceTag(963407717u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "EndGetVectorData failed: {0}", ex);
			}
		}
		else
		{
			ex = getDataAsyncDriver.Error;
		}
		if (ex != null)
		{
			WriteErrorPackage(ex);
			SetCompleted();
		}
	}

	private void WriteShapeInfo()
	{
		ULS.SendTraceTag(963407718u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Processing ShapeInfo request");
		if (!ServiceWrapper.CheckUserAccess(diagramUrl, fileGuid))
		{
			ULS.SendTraceTag(963475570u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Access Denied.");
			return;
		}
		VwaCacheItem vwaCacheItem = VwaCacheManager.RetrieveShapeInfo(entityTag);
		if (vwaCacheItem != null)
		{
			ULS.SendTraceTag(963407719u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending ShapeInfo to browser...");
			context.Response.ContentType = "text/xml";
			SetResponseCacheHeaders(vwaCacheItem.CacheAge);
			context.Response.Write(vwaCacheItem.ShapeData);
			VwaCacheManager.DeleteShapeInfo(entityTag);
		}
		else
		{
			ULS.SendTraceTag(4015304u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ShapeInfo not modified...");
			context.Response.StatusCode = 304;
		}
	}

	private void WriteErrorInfo()
	{
		ULS.SendTraceTag(963407722u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Processing ErrorInfo request");
		VwaErrorInfo vwaErrorInfo = VwaCacheManager.RetrieveErrorInfo(entityTag);
		if (vwaErrorInfo != null)
		{
			ULS.SendTraceTag(963407723u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Sending ErrorInfo to browser");
			context.Response.ContentType = "text/xml";
			SetResponseCacheHeaders(TimeSpan.Zero);
			context.Response.Write(vwaErrorInfo.ToXml());
			VwaCacheManager.DeleteErrorInfo(entityTag);
		}
		else
		{
			ULS.SendTraceTag(963407724u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Failed to retrieve ErrorInfo.");
		}
	}

	private void WriteErrorPackage(Exception exception)
	{
		ULS.SendTraceTag(4015305u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Writing error package for Exception={0}", exception.Message);
		using VectorDiagramPackage vectorDiagramPackage = VectorDiagramPackage.Create(exception);
		SetResponseCacheHeaders(RequestType.ErrorInfo, TimeSpan.Zero);
		context.Response.ContentType = vectorDiagramPackage.ContentType;
		vectorDiagramPackage.WriteToStream(context.Response.OutputStream);
	}

	private bool MatchRefreshCookie()
	{
		if (!ServiceWrapper.CheckUserAccess(diagramUrl, fileGuid))
		{
			return false;
		}
		VisioProxyContext visioProxyContext = VisioProxyContext.Default;
		string text = visioProxyContext.CurrentFileUniqueID.ToString();
		string strB = visioProxyContext.CurrentFileLastModifiedDateTime.Ticks.ToString(CultureInfo.InvariantCulture);
		int currentUserID = VwaUtility.CurrentUserID;
		string name = string.Format(CultureInfo.InvariantCulture, "VwaRefresh{0}{1}", new object[2] { text, currentUserID });
		HttpCookie httpCookie = context.Request.Cookies.Get(name);
		if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value) && (string.Compare(httpCookie.Value, strB, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(httpCookie.Value, "*", StringComparison.OrdinalIgnoreCase) == 0))
		{
			ULS.SendTraceTag(4015306u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Refresh cookie is matching");
			return true;
		}
		return false;
	}
}
