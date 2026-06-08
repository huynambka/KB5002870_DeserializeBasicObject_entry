using System;
using System.Globalization;
using System.ServiceModel;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

public class VisioGraphicsService : IVisioGraphicsService
{
	public static RasterDiagram GetRasterDiagram(RasterDiagramRequestContract rasterDiagramRequest)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1647602018u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetRasterDiagram");
			if (rasterDiagramRequest == null)
			{
				ULS.SendTraceTag(4015232u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "RasterDiagramRequestContract is null, exiting");
				throw new FaultException<VisioGraphicsServiceFault>(GenerateException((FaultCode)3));
			}
			((BaseRequestContract)rasterDiagramRequest).ValidateRequest();
			DiagramRequest val = new DiagramRequest();
			((BaseRequestContract)val).PageNumber = ((BaseRequestContract)rasterDiagramRequest).PageNumber;
			((BaseRequestContract)val).FileUri = ((BaseRequestContract)rasterDiagramRequest).FileUri;
			((BaseRequestContract)val).TimeLastModified = ((BaseRequestContract)rasterDiagramRequest).TimeLastModified;
			val.OutputRenderingFormat = (RenderingFormat)1;
			val.IsSharePointLocation = true;
			val.Resolution = rasterDiagramRequest.Resolution;
			((BaseRequestContract)val).DataSources = ((BaseRequestContract)rasterDiagramRequest).DataSources;
			((BaseRequestContract)val).DisableRefresh = ((BaseRequestContract)rasterDiagramRequest).DisableRefresh;
			val.HcSettings = rasterDiagramRequest.HcSettings;
			Core core = new Core(val);
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_REQUESTSUCCESSRATE, 100u);
			RasterDiagram rasterDiagram = core.RasterDiagram;
			ULS.SendTraceTag(4285466u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetRasterDiagram Successful. FileId = {0}", ((BaseRequestContract)rasterDiagramRequest).FileUri.AbsoluteUri);
			return rasterDiagram;
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(((BaseRequestContract)rasterDiagramRequest).FileUri.ToString(), ex.ToString());
			}
			ULS.SendTraceTag(4285467u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetRasterDiagram Failed. FileId = {0}", ((BaseRequestContract)rasterDiagramRequest).FileUri.AbsoluteUri);
			throw;
		}
		catch (Exception ex2)
		{
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_REQUESTSUCCESSRATE, 0u);
			if (rasterDiagramRequest == null || string.IsNullOrEmpty(((BaseRequestContract)rasterDiagramRequest).FileUri.ToString()))
			{
				ULSEvent.eventVsrvRasterDiagramGenerationFailed.Send(string.Empty, ex2.ToString());
			}
			else
			{
				ULSEvent.eventVsrvRasterDiagramGenerationFailed.Send(((BaseRequestContract)rasterDiagramRequest).FileUri.ToString(), ex2.ToString());
			}
			ULS.SendTraceTag(4285468u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetRasterDiagram Failed. FileId = {0}", ((BaseRequestContract)rasterDiagramRequest).FileUri.AbsoluteUri);
			throw;
		}
	}

	public static VectorDiagram GetVectorDiagram(VectorDiagramRequestContract vectorDiagramRequest)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1647602019u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetVectorDiagram");
			if (vectorDiagramRequest == null)
			{
				ULS.SendTraceTag(4015233u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VectorDiagramRequestContract is null, exiting");
				throw new FaultException<VisioGraphicsServiceFault>(GenerateException((FaultCode)4));
			}
			((BaseRequestContract)vectorDiagramRequest).ValidateRequest();
			DiagramRequest val = new DiagramRequest();
			((BaseRequestContract)val).PageNumber = ((BaseRequestContract)vectorDiagramRequest).PageNumber;
			((BaseRequestContract)val).FileUri = ((BaseRequestContract)vectorDiagramRequest).FileUri;
			((BaseRequestContract)val).TimeLastModified = ((BaseRequestContract)vectorDiagramRequest).TimeLastModified;
			val.OutputRenderingFormat = (RenderingFormat)0;
			val.IsSharePointLocation = true;
			((BaseRequestContract)val).DataSources = ((BaseRequestContract)vectorDiagramRequest).DataSources;
			((BaseRequestContract)val).DisableRefresh = ((BaseRequestContract)vectorDiagramRequest).DisableRefresh;
			Core core = new Core(val);
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_REQUESTSUCCESSRATE, 100u);
			VectorDiagram vectorDiagram = core.VectorDiagram;
			ULS.SendTraceTag(4285469u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetVectorDiagram Successful. FileId = {0}", ((BaseRequestContract)vectorDiagramRequest).FileUri.AbsoluteUri);
			return vectorDiagram;
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(((BaseRequestContract)vectorDiagramRequest).FileUri.ToString(), ex.ToString());
			}
			ULS.SendTraceTag(4285470u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetVectorDiagram Failed. FileId = {0}", ((BaseRequestContract)vectorDiagramRequest).FileUri.AbsoluteUri);
			throw;
		}
		catch (Exception ex2)
		{
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_REQUESTSUCCESSRATE, 0u);
			if (vectorDiagramRequest == null || string.IsNullOrEmpty(((BaseRequestContract)vectorDiagramRequest).FileUri.ToString()))
			{
				ULSEvent.eventVsrvVectorDiagramGenerationFailed.Send(string.Empty, ex2.ToString());
			}
			else
			{
				ULSEvent.eventVsrvVectorDiagramGenerationFailed.Send(((BaseRequestContract)vectorDiagramRequest).FileUri.ToString(), ex2.ToString());
			}
			ULS.SendTraceTag(4285471u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetVectorDiagram Failed. FileId = {0}", ((BaseRequestContract)vectorDiagramRequest).FileUri.AbsoluteUri);
			throw;
		}
	}

	public static VisioGraphicsServiceFault GenerateException(FaultCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		VisioGraphicsServiceFault val = new VisioGraphicsServiceFault();
		val.Error = code;
		return val;
	}

	public IAsyncResult BeginGetRasterDiagram(RasterDiagramRequestContract rasterDiagramRequestContract, AsyncCallback callback, object asyncState)
	{
		ULS.SendTraceTag(1714893676u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetRasterDiagram AsyncBegin");
		ValidateLicense();
		GetRasterDiagramAsyncResult getRasterDiagramAsyncResult = new GetRasterDiagramAsyncResult(rasterDiagramRequestContract, callback, asyncState);
		try
		{
			ThreadPool.QueueUserWorkItem(RasterDiagramCallback, getRasterDiagramAsyncResult);
			GetRasterDiagramAsyncResult result = getRasterDiagramAsyncResult;
			getRasterDiagramAsyncResult = null;
			return result;
		}
		finally
		{
			((IDisposable)getRasterDiagramAsyncResult)?.Dispose();
		}
	}

	public RasterDiagram EndGetRasterDiagram(IAsyncResult asyncResult)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		GetRasterDiagramAsyncResult getRasterDiagramAsyncResult = asyncResult as GetRasterDiagramAsyncResult;
		SPServiceContextScope val = new SPServiceContextScope(getRasterDiagramAsyncResult.SharePointServiceContext);
		try
		{
			ULS.SendTraceTag(1714893677u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetRasterDiagram AsyncEnd");
			getRasterDiagramAsyncResult.AsyncWait.WaitOne();
			if (getRasterDiagramAsyncResult.HandledException != null)
			{
				throw getRasterDiagramAsyncResult.HandledException;
			}
			return getRasterDiagramAsyncResult.Diagram;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IAsyncResult BeginGetVectorDiagram(VectorDiagramRequestContract vectorDiagramRequest, AsyncCallback callback, object asyncState)
	{
		ULS.SendTraceTag(1714893678u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetVectorDiagram AsyncBegin");
		ValidateLicense();
		GetVectorDiagramAsyncResult getVectorDiagramAsyncResult = new GetVectorDiagramAsyncResult(vectorDiagramRequest, callback, asyncState);
		try
		{
			ThreadPool.QueueUserWorkItem(VectorDiagramCallback, getVectorDiagramAsyncResult);
			GetVectorDiagramAsyncResult result = getVectorDiagramAsyncResult;
			getVectorDiagramAsyncResult = null;
			return result;
		}
		finally
		{
			((IDisposable)getVectorDiagramAsyncResult)?.Dispose();
		}
	}

	public VectorDiagram EndGetVectorDiagram(IAsyncResult asyncResult)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		GetVectorDiagramAsyncResult getVectorDiagramAsyncResult = asyncResult as GetVectorDiagramAsyncResult;
		SPServiceContextScope val = new SPServiceContextScope(getVectorDiagramAsyncResult.SharePointServiceContext);
		try
		{
			ULS.SendTraceTag(1714893679u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetVectorDiagram AsyncEnd");
			getVectorDiagramAsyncResult.AsyncWait.WaitOne();
			if (getVectorDiagramAsyncResult.HandledException != null)
			{
				throw getVectorDiagramAsyncResult.HandledException;
			}
			return getVectorDiagramAsyncResult.Diagram;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public RasterPageResponse GetRasterPage(RasterPageRequest request)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ULS.SendTraceTag(4015234u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Entering VisioGraphicsService.GetRasterPage");
		try
		{
			StartPerformanceTracking(out var requestStartTime, out var serverProcessingDuration);
			if (request == null)
			{
				throw new FaultException<VisioGraphicsServiceFault>(GenerateException((FaultCode)105));
			}
			SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.Current);
			RasterPageResponse rasterPage;
			try
			{
				ValidateLicense();
				rasterPage = ServiceCore.GetRasterPage(request);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_VSDXREQUESTSUCCESSRATE, 100u);
			EndPerformanceTracking(requestStartTime, serverProcessingDuration);
			ULS.SendTraceTag(4285472u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetRasterPage Successful. FileId = {0}", request.FileUrl.AbsoluteUri);
			return rasterPage;
		}
		catch (Exception ex)
		{
			ULSEvent.eventVsrvVSDXDiagramGenerationFailed.Send(request.FileUrl.AbsoluteUri, request.PageId.ToString(CultureInfo.InvariantCulture), ex.ToString());
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_VSDXREQUESTSUCCESSRATE, 0u);
			ULS.SendTraceTag(4285473u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] GetRasterPage Failed. FileId = {0}", request.FileUrl.AbsoluteUri);
			throw;
		}
	}

	public RasterPageItemResponse GetRasterPageItem(RasterPageItemRequest request)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ULS.SendTraceTag(4015235u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.GetRasterPageItem");
		try
		{
			StartPerformanceTracking(out var requestStartTime, out var serverProcessingDuration);
			if (request == null)
			{
				throw new FaultException<VisioGraphicsServiceFault>(GenerateException((FaultCode)106));
			}
			SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.Current);
			RasterPageItemResponse rasterPageItem;
			try
			{
				ValidateLicense();
				rasterPageItem = ServiceCore.GetRasterPageItem(request);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_VSDXREQUESTSUCCESSRATE, 100u);
			EndPerformanceTracking(requestStartTime, serverProcessingDuration);
			return rasterPageItem;
		}
		catch (Exception ex)
		{
			ULSEvent.eventVsrvVSDXDiagramGenerationFailed.Send(request.FileUrl.AbsoluteUri, request.ItemName, ex.ToString());
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_VSDXREQUESTSUCCESSRATE, 0u);
			throw;
		}
	}

	public string SaveComments(Uri fileUrl, string comments, string fileGuid)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ULS.SendTraceTag(4015236u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.SaveComments");
		SQM.DpIncrementOne(SQMDP.DATAID_VISIOSERVER_COMMENTSAVEREQUESTS);
		try
		{
			ValidateLicense();
			SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				return ServiceCore.SaveComments(fileUrl, comments, fileGuid);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventVsrvFailedToSaveComment.Send((fileUrl == null) ? string.Empty : fileUrl.AbsoluteUri, ex.ToString());
			throw;
		}
	}

	private static void InitializeThread(Guid correlationId, CultureInfo userInterfaceCulture, CultureInfo currentCulture)
	{
		ULS.CorrelationStart(correlationId);
		Thread.CurrentThread.CurrentUICulture = userInterfaceCulture;
		Thread.CurrentThread.CurrentCulture = currentCulture;
	}

	private static void ValidateLicense()
	{
		if (Licensing.HasExpired)
		{
			ULS.SendTraceTag(4015237u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "License is expired");
			throw new FaultException<VisioGraphicsServiceFault>(GenerateException((FaultCode)27));
		}
	}

	private void RasterDiagramCallback(object state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		GetRasterDiagramAsyncResult getRasterDiagramAsyncResult = state as GetRasterDiagramAsyncResult;
		SPServiceContextScope val = new SPServiceContextScope(getRasterDiagramAsyncResult.SharePointServiceContext);
		try
		{
			InitializeThread(getRasterDiagramAsyncResult.UlsCorrelationId, getRasterDiagramAsyncResult.UICulture, getRasterDiagramAsyncResult.CurrentCulture);
			ULS.SendTraceTag(1714893680u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.RasterDiagram Callback");
			try
			{
				getRasterDiagramAsyncResult.Diagram = GetRasterDiagram(getRasterDiagramAsyncResult.RequestContract);
			}
			catch (Exception ex)
			{
				Exception ex2 = (getRasterDiagramAsyncResult.HandledException = ex);
				ULS.SendTraceTag(4015238u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Exception in VisioGraphicsService.RasterDiagramCallback: {0}", ex2);
			}
			finally
			{
				getRasterDiagramAsyncResult.Complete();
				ULS.CorrelationEnd();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void VectorDiagramCallback(object state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		GetVectorDiagramAsyncResult getVectorDiagramAsyncResult = state as GetVectorDiagramAsyncResult;
		SPServiceContextScope val = new SPServiceContextScope(getVectorDiagramAsyncResult.SharePointServiceContext);
		try
		{
			InitializeThread(getVectorDiagramAsyncResult.UlsCorrelationId, getVectorDiagramAsyncResult.UICulture, getVectorDiagramAsyncResult.CurrentCulture);
			ULS.SendTraceTag(1714893681u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering VisioGraphicsService.VectorDiagram Callback");
			try
			{
				getVectorDiagramAsyncResult.Diagram = GetVectorDiagram(getVectorDiagramAsyncResult.RequestContract);
			}
			catch (Exception ex)
			{
				Exception ex2 = (getVectorDiagramAsyncResult.HandledException = ex);
				ULS.SendTraceTag(4015239u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Exception in VisioGraphicsService.VectorDiagramCallback: {0}", ex2);
			}
			finally
			{
				getVectorDiagramAsyncResult.Complete();
				ULS.CorrelationEnd();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void StartPerformanceTracking(out SQM.DpTimer requestStartTime, out PerfmonDuration serverProcessingDuration)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SQM.DpIncrementOne(SQMDP.DATAID_VISIOSERVER_VSDXREQUESTS);
		requestStartTime = default(SQM.DpTimer);
		SQM.StartTimer(ref requestStartTime);
		ULS.PerfmonIncrement(PCID.VsrvVGSRequestsReceivedPerSecond, 1L);
		serverProcessingDuration = new PerfmonDuration();
		serverProcessingDuration.Start(PCID.VsrvVGSRequestProcessingTime, PCID.VsrvVGSRequestProcessingTimeBase);
	}

	private static void EndPerformanceTracking(SQM.DpTimer requestStartTime, PerfmonDuration serverProcessingDuration)
	{
		SQM.SqmAddTimeToAvg(SQMDP.DATAID_VISIOSERVER_VSDXELAPSEDTTLB, ref requestStartTime);
		serverProcessingDuration.End();
	}
}
