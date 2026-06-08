using System;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Rasterizer;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Core
{
	internal enum RasterResolution
	{
		Normal = 1,
		High
	}

	private const int NormalRasterResolutionWidth = 1024;

	private const int NormalRasterResolutionHeight = 768;

	private const int HighRasterResolutionWidth = 2048;

	private const int HighRasterResolutionHeight = 1536;

	private static bool isStandaloneMode;

	private static string rootResourceFolder;

	private DiagramRequest diagramRequest;

	private RasterDiagram rasterDiagram;

	private VectorDiagram vectorDiagram;

	private bool enablePublishedFileCache = true;

	private bool enableRenderedFileCache = true;

	private bool enableODCFileCache = true;

	private bool disableConfigChecks;

	private bool cacheFlushed;

	internal static bool IsStandaloneMode
	{
		get
		{
			return isStandaloneMode;
		}
		set
		{
			isStandaloneMode = value;
		}
	}

	internal static string RootResourceFolder
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			if (rootResourceFolder == null)
			{
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					rootResourceFolder = ResourceUtils.GetRootResourceFolder();
				});
			}
			return rootResourceFolder;
		}
	}

	internal RasterDiagram RasterDiagram
	{
		get
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Expected O, but got Unknown
			ULS.SendTraceTag(909206584u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Start a new request for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
			StartPerformanceTracking(out var requestStartTime, out var serverProcessingDuration);
			if (EnableRenderedFileCache && !cacheFlushed)
			{
				RenderedImageCacheItem renderedImageCacheItem = RenderedImageCacheManager.Get(diagramRequest);
				if (renderedImageCacheItem != null && renderedImageCacheItem.Diagram != null)
				{
					rasterDiagram = renderedImageCacheItem.Diagram;
					ULS.SendTraceTag(909206585u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Found it from rendered image cache for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
				}
			}
			if (rasterDiagram == null)
			{
				VectorizeDiagram();
				rasterDiagram = new RasterDiagram();
				((DiagramBase)rasterDiagram).DataSources = ((DiagramBase)vectorDiagram).DataSources;
				if (((DiagramBase)rasterDiagram).DataSources == null)
				{
					RasterizeDiagram();
				}
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_PNGUSAGERATE, 100u);
			EndPerformanceTracking(requestStartTime, serverProcessingDuration);
			return rasterDiagram;
		}
	}

	internal VectorDiagram VectorDiagram
	{
		get
		{
			ULS.SendTraceTag(1647666281u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Start a new request for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
			StartPerformanceTracking(out var requestStartTime, out var serverProcessingDuration);
			VectorizeDiagram();
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_PNGUSAGERATE, 0u);
			EndPerformanceTracking(requestStartTime, serverProcessingDuration);
			return vectorDiagram;
		}
	}

	internal bool EnablePublishedFileCache
	{
		get
		{
			return enablePublishedFileCache;
		}
		set
		{
			enablePublishedFileCache = value;
		}
	}

	internal bool EnableRenderedFileCache
	{
		get
		{
			return enableRenderedFileCache;
		}
		set
		{
			enableRenderedFileCache = value;
		}
	}

	internal bool EnableODCFileCache
	{
		get
		{
			return enableODCFileCache;
		}
		set
		{
			enableODCFileCache = value;
		}
	}

	internal bool DisableConfigChecks
	{
		get
		{
			return disableConfigChecks;
		}
		set
		{
			disableConfigChecks = value;
		}
	}

	internal bool DisableRefresh
	{
		get
		{
			string text = ConfigurationManager.AppSettings["ForceRefresh"];
			if (!string.IsNullOrEmpty(text) && string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return false;
			}
			return ((BaseRequestContract)diagramRequest).DisableRefresh;
		}
	}

	internal Core(DiagramRequest request)
	{
		diagramRequest = request;
		ValidateCache();
	}

	private static void StartPerformanceTracking(out SQM.DpTimer requestStartTime, out PerfmonDuration serverProcessingDuration)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SQM.DpIncrementOne(SQMDP.DATAID_VISIOSERVER_REQUESTS);
		requestStartTime = default(SQM.DpTimer);
		SQM.StartTimer(ref requestStartTime);
		ULS.PerfmonIncrement(PCID.VsrvVGSRequestsReceivedPerSecond, 1L);
		serverProcessingDuration = new PerfmonDuration();
		serverProcessingDuration.Start(PCID.VsrvVGSRequestProcessingTime, PCID.VsrvVGSRequestProcessingTimeBase);
	}

	private static void EndPerformanceTracking(SQM.DpTimer requestStartTime, PerfmonDuration serverProcessingDuration)
	{
		SQM.SqmAddTimeToAvg(SQMDP.DATAID_VISIOSERVER_ELAPSEDTTLB, ref requestStartTime);
		serverProcessingDuration.End();
	}

	private void VectorizeDiagram()
	{
		ULS.SendTraceTag(1647601516u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering Core.VectorizeDiagram");
		if (EnableRenderedFileCache && !cacheFlushed)
		{
			RenderedCacheItem renderedCacheItem = RenderedCacheManager.Get(diagramRequest);
			if (renderedCacheItem != null && renderedCacheItem.Diagram != null)
			{
				vectorDiagram = renderedCacheItem.Diagram;
				ULS.SendTraceTag(1634890809u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Found it from rendered cache for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
				return;
			}
		}
		try
		{
			ULS.SendTraceTag(909206625u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "To open it through FileHandler for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
			FileHandler fileHandler = new FileHandler(this);
			PublishedDiagram publishedDiagram = fileHandler.OpenFile(diagramRequest);
			diagramRequest.IsStaticPage = publishedDiagram.IsStaticPage(((BaseRequestContract)diagramRequest).PageNumber);
			RefreshEngine refreshEngine = new RefreshEngine(this, diagramRequest, publishedDiagram);
			vectorDiagram = refreshEngine.CreateOutputDiagram(DisableRefresh);
			ULS.SendTraceTag(909206632u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "The requested output format is vector for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
			if (EnableRenderedFileCache && ((DiagramBase)vectorDiagram).DataSources == null && (!DisableRefresh || diagramRequest.IsStaticPage))
			{
				RenderedCacheItem renderedCacheItem2 = new RenderedCacheItem();
				renderedCacheItem2.Diagram = vectorDiagram;
				renderedCacheItem2.CacheAge = ((DiagramBase)vectorDiagram).CacheAge;
				RenderedCacheManager.Add(diagramRequest, renderedCacheItem2, renderedCacheItem2.CacheAge);
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.PerfmonIncrement(PCID.VsrvVWARequestsWithErrorsPerSecond, 1L);
			ULSEvent.eventVsrvFileNotFound.Send(((BaseRequestContract)diagramRequest).FileUri.ToString(), ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.PerfmonIncrement(PCID.VsrvVWARequestsWithErrorsPerSecond, 1L);
			ULS.SendTraceTag(897086842u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Request could not be processd {0}: Exception={1}", ((BaseRequestContract)diagramRequest).FileUri, ex2);
			throw;
		}
	}

	private void RasterizeDiagram()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		try
		{
			CodeToRunElevated val = null;
			ULS.SendTraceTag(909206627u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering Core.RasterizeDiagram. The requested output format is PNG for file {0}", ((BaseRequestContract)diagramRequest).FileUri.ToString());
			PerfmonDuration val2 = new PerfmonDuration();
			val2.Start(PCID.VsrvVGSRasterizationTime, PCID.VsrvVGSRasterizationTimeBase);
			int width;
			int height;
			if (vectorDiagram != null && vectorDiagram.OutputPage != null && vectorDiagram.OutputPage.Width > 0 && vectorDiagram.OutputPage.Height > 0)
			{
				width = vectorDiagram.OutputPage.Width;
				height = vectorDiagram.OutputPage.Height;
			}
			else if (2 == diagramRequest.Resolution)
			{
				width = 2048;
				height = 1536;
			}
			else
			{
				width = 1024;
				height = 768;
			}
			if (!IsStandaloneMode)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						CreateRasterImage(width, height);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			else
			{
				CreateRasterImage(width, height);
			}
			((DiagramBase)rasterDiagram).CacheAge = ((DiagramBase)vectorDiagram).CacheAge;
			rasterDiagram.AreaMaps = vectorDiagram.AreaMaps;
			rasterDiagram.ShapeInfo = vectorDiagram.OutputPage.ShapeInfo;
			if (EnableRenderedFileCache && (!DisableRefresh || diagramRequest.IsStaticPage))
			{
				RenderedImageCacheItem renderedImageCacheItem = new RenderedImageCacheItem();
				renderedImageCacheItem.Diagram = rasterDiagram;
				renderedImageCacheItem.CacheAge = ((DiagramBase)rasterDiagram).CacheAge;
				RenderedImageCacheManager.Add(diagramRequest, renderedImageCacheItem, renderedImageCacheItem.CacheAge);
			}
			val2.End();
		}
		catch (FileNotFoundException ex)
		{
			ULS.PerfmonIncrement(PCID.VsrvVWARequestsWithErrorsPerSecond, 1L);
			ULSEvent.eventVsrvFileNotFound.Send(((BaseRequestContract)diagramRequest).FileUri.ToString(), ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.PerfmonIncrement(PCID.VsrvVWARequestsWithErrorsPerSecond, 1L);
			ULS.SendTraceTag(1634891057u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Request could not be processd {0}: Exception={1}", ((BaseRequestContract)diagramRequest).FileUri, ex2);
			throw;
		}
	}

	private void ValidateCache()
	{
		PublishedFileCacheItem publishedFileCacheItem = PublishedFileCacheManager.Get(diagramRequest);
		if (publishedFileCacheItem != null && publishedFileCacheItem.PublishedFile != null)
		{
			PublishedDiagram publishedDiagram = (PublishedDiagram)publishedFileCacheItem.PublishedFile;
			_ = ((BaseRequestContract)diagramRequest).TimeLastModified;
			if (DateTime.Compare(((BaseRequestContract)diagramRequest).TimeLastModified, publishedDiagram.TimeLastModified) != 0)
			{
				if (PublishedFileCacheManager.Get(diagramRequest) != null)
				{
					PublishedFileCacheManager.Remove(diagramRequest);
				}
				RenderedCacheManager.RemoveAll(diagramRequest);
				RenderedImageCacheManager.RemoveAll(diagramRequest);
				cacheFlushed = true;
			}
			diagramRequest.IsStaticPage = publishedDiagram.IsStaticPage(((BaseRequestContract)diagramRequest).PageNumber);
		}
		else
		{
			RenderedCacheManager.RemoveAll(diagramRequest);
			RenderedImageCacheManager.RemoveAll(diagramRequest);
			cacheFlushed = true;
		}
	}

	private void CreateRasterImage(int width, int height)
	{
		bool canThrow = false;
		string resFolder = null;
		string text = ((BaseRequestContract)diagramRequest).FileUri.ToString();
		try
		{
			ULS.SendTraceTag(909206626u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Preparing resources: {0}", text);
			ResourceUtils.PrepareResources(vectorDiagram.OutputPage, out resFolder);
			ULS.SendTraceTag(909206628u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Before calling rasterizer for file {0}", text);
			try
			{
				rasterDiagram.Image = XamlRasterizer.Rasterize(ResourceUtils.ProcessXaml(vectorDiagram.OutputPage.Xaml), width, height, new Uri(resFolder));
			}
			catch (COMException ex)
			{
				ULS.SendTraceTag(4015195u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Failed to create raster image: Exception={0}", ex);
				ULSEvent.eventVsrvRasterizationFailed.Send(ex.Message);
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)14));
			}
			ULS.SendTraceTag(909206630u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "After calling rasterizer for file {0}", text);
			canThrow = true;
		}
		finally
		{
			ResourceUtils.DeleteResources(resFolder, canThrow);
		}
	}
}
