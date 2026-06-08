using System;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Data;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.Render;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class RenderingWorker
{
	private const string ThreadName = "VisioServiceApp.RenderingWorker";

	private const int MaximumTotalRasterTime = 180;

	private const long MaximumPngSize = 78643200L;

	internal static readonly TimeSpan ModelReadyTimeout = TimeSpan.FromMinutes(2.0);

	private static int[] MinimumRequiredTimeInPercent = new int[4] { 6, 14, 25, 55 };

	private readonly Guid correlationId;

	private readonly RasterPageRequest request;

	private readonly AbstractFile file;

	private readonly DocumentCacheItem dci;

	private readonly DocumentCacheItem.PageInfo pageInfo;

	private readonly Bundle bundle;

	private readonly ManualResetEvent modelReady;

	private readonly Thread thread;

	private Exception exception;

	public Exception Exception => exception;

	public RenderingWorker(Guid correlationId, RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, Bundle bundle, ManualResetEvent modelReady)
	{
		this.correlationId = correlationId;
		this.request = request;
		this.file = file;
		this.dci = dci;
		this.pageInfo = pageInfo;
		this.bundle = bundle;
		this.modelReady = modelReady;
		thread = new Thread(Run);
		thread.IsBackground = true;
		thread.Name = "VisioServiceApp.RenderingWorker";
	}

	public void Start()
	{
		thread.Start();
	}

	private void Run()
	{
		bool setModelReady = true;
		bool endAggregate = true;
		try
		{
			ULS.CorrelationStart(correlationId);
			bundle.AddRef();
			InternalRun(ref setModelReady, ref endAggregate);
		}
		catch (Exception ex)
		{
			exception = ex;
			ULS.SendTraceTag(1590550u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "RenderingWorker.Run(RequestId={0}): Exception={1}", request.Id, exception.ToString());
		}
		finally
		{
			if (setModelReady)
			{
				modelReady.Set();
			}
			if (endAggregate)
			{
				bundle.EndAggregate();
			}
			bundle.Release();
			ULS.CorrelationEnd();
		}
	}

	private void InternalRun(ref bool setModelReady, ref bool endAggregate)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		SimpleDocument simpleDocument = SimpleDocument.Create(pageInfo.Page);
		simpleDocument.ID = file.UniqueID.ToString();
		simpleDocument.FileRequiresCheckout = file.RequiresCheckout;
		simpleDocument.FileReadOnly = file.ReadOnly;
		simpleDocument.FileViewOnly = file.ViewOnly;
		simpleDocument.ETag = dci.ETag;
		simpleDocument.RefreshWarning = GetRefreshWarningFlag(request, dci, pageInfo.DataMode);
		CommentManager commentManager = dci.CommentManager;
		try
		{
			commentManager.RWLock.EnterReadLock();
			commentManager.IterateComments(delegate(Comment comment)
			{
				simpleDocument.RegisterComment(comment);
			});
		}
		finally
		{
			commentManager.RWLock.ExitReadLock();
		}
		CreateRasterPage(simpleDocument, ref setModelReady);
		DiskCache.WriteBundleData(bundle, bundle.QuickBundle.Data);
		bundle.EndAggregate();
		endAggregate = false;
		if ((int)pageInfo.DataMode == 0 && VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxDiagramCacheAge > 0)
		{
			DocumentManager.UnloadPage(request, dci);
		}
	}

	private void CreateRasterPage(SimpleDocument simpleDocument, ref bool setModelReady)
	{
		RenderingPage renderingPage = BuildRenderingPage(request, simpleDocument);
		if (!renderingPage.IsDrawingSizeSupported())
		{
			Logger.Current.LogMessageTag(2360207u, LogCategory.RDM, LogTraceLevel.High, "The page's drawing area exceeds the maximum supported size.");
			VisioGraphicsServiceFault detail = VisioGraphicsService.GenerateException((FaultCode)115);
			throw new FaultException<VisioGraphicsServiceFault>(detail);
		}
		modelReady.Set();
		setModelReady = false;
		byte[] itemData;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				SimpleDocumentWriter.CompressToStream(simpleDocument, memoryStream);
				itemData = memoryStream.ToArray();
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
		}
		bundle.QuickBundle.OnItemReady(0, itemData);
		DateTime utcNow = DateTime.UtcNow;
		byte[] image = RasterizePage(request, renderingPage, ZoomScale.Zoom80);
		Bundle((RasterPageItem)3, image);
		if (HasEnoughTime(utcNow, 0))
		{
			byte[] image2 = RasterizePage(request, renderingPage, ZoomScale.Zoom40);
			Bundle((RasterPageItem)1, image2);
		}
		if (HasEnoughTime(utcNow, 1))
		{
			byte[] image3 = RasterizePage(request, renderingPage, ZoomScale.Zoom60);
			Bundle((RasterPageItem)2, image3);
		}
		if (HasEnoughTime(utcNow, 3))
		{
			byte[] image4 = RasterizePage(request, renderingPage, ZoomScale.Zoom120);
			Bundle((RasterPageItem)4, image4);
		}
	}

	private static bool HasEnoughTime(DateTime startTime, int imageIndex)
	{
		DateTime utcNow = DateTime.UtcNow;
		if ((1.0 - (utcNow - startTime).TotalSeconds / 180.0) * 100.0 >= (double)MinimumRequiredTimeInPercent[imageIndex])
		{
			return true;
		}
		return false;
	}

	private void Bundle(RasterPageItem item, byte[] image)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		if (image != null)
		{
			if (image.LongLength <= 78643200)
			{
				bundle.QuickBundle.OnItemReady((int)item, image);
				return;
			}
			Logger.Current.LogMessageTag(2360208u, LogCategory.RDM, LogTraceLevel.High, "The produced png size of image {0} exceeds the maximum supported size.", image.LongLength);
			image = null;
			if ((int)item == 3)
			{
				VisioGraphicsServiceFault detail = VisioGraphicsService.GenerateException((FaultCode)116);
				throw new FaultException<VisioGraphicsServiceFault>(detail);
			}
		}
		else
		{
			Logger.Current.LogMessageTag(2360209u, LogCategory.RDM, LogTraceLevel.High, "The rasterizer is unable to create png image {0}.", item);
			if ((int)item == 3)
			{
				VisioGraphicsServiceFault detail2 = VisioGraphicsService.GenerateException((FaultCode)117);
				throw new FaultException<VisioGraphicsServiceFault>(detail2);
			}
		}
	}

	private static RenderingPage BuildRenderingPage(RasterPageRequest request, SimpleDocument simpleDocument)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ULS.SendTraceTag(1590551u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "RenderingWorker.BuildRenderingPage(RequestId={0})", request.Id);
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSShapeBuildingTime, PCID.VsrvVGSShapeBuildingTimeBase);
		HighContrastSettings hcSettings = new HighContrastSettings(request.HighContrastSettings.IsHighContrast, request.HighContrastSettings.BackgroundColor, request.HighContrastSettings.ForegroundColor);
		RenderingPage result = RenderingEngine.ProcessPage(simpleDocument.Page, simpleDocument, hcSettings);
		val.End();
		return result;
	}

	private static byte[] RasterizePage(RasterPageRequest request, RenderingPage renderingPage, ZoomScale zoom)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		ULS.SendTraceTag(1590552u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "RenderingWorker.RasterizePage(RequestId={0}, Zoom={1})", request.Id, zoom);
		switch (zoom)
		{
		case ZoomScale.Zoom40:
			return PrimitiveRasterizePage(request, renderingPage, ZoomScale.Zoom40);
		case ZoomScale.Zoom60:
			return PrimitiveRasterizePage(request, renderingPage, ZoomScale.Zoom60);
		case ZoomScale.Zoom80:
		{
			PerfmonDuration val = new PerfmonDuration();
			val.Start(PCID.VsrvVGSRasterizationTime, PCID.VsrvVGSRasterizationTimeBase);
			byte[] result = PrimitiveRasterizePage(request, renderingPage, ZoomScale.Zoom80);
			val.End();
			return result;
		}
		case ZoomScale.Zoom120:
			return PrimitiveRasterizePage(request, renderingPage, ZoomScale.Zoom120);
		default:
			throw new ArgumentException(null, "zoom");
		}
	}

	private static byte[] PrimitiveRasterizePage(RasterPageRequest request, RenderingPage renderingPage, ZoomScale zoom)
	{
		try
		{
			return renderingPage.GetImage(zoom);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680513u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "RenderingWorker.PrimitiveRasterizePage(RequestId={0}): Exception={1}", request.Id, ex.ToString());
			return null;
		}
	}

	private static bool GetRefreshWarningFlag(RasterPageRequest request, DocumentCacheItem dci, DataMode pageDataMode)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (DataRefreshEngine.ForceRefresh)
		{
			return false;
		}
		if ((int)request.DataMode == 3 && (pageDataMode & 4) != 0)
		{
			return !MatchRefreshCookie(request.RefreshCookie, dci.ETag);
		}
		return false;
	}

	private static bool MatchRefreshCookie(string cookie, string etag)
	{
		if (string.IsNullOrEmpty(cookie) || string.IsNullOrEmpty(etag))
		{
			return false;
		}
		if (string.Compare(cookie, "*", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return 0 == string.Compare(cookie, etag, StringComparison.OrdinalIgnoreCase);
	}
}
