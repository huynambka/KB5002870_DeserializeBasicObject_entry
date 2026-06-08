using System;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server;

internal class ServiceWrapper
{
	internal static RasterDiagram GetRasterDiagram(string fileGuid, string visioFileUrl, int pageNumber, int resolution, bool disableRefresh, AddonDataSource[] dataSources, HighContrastSettings hcSettings)
	{
		try
		{
			ULS.SendTraceTag(963407728u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Raster Diagram Request triggered");
			Validate(pageNumber, visioFileUrl, fileGuid);
			if (resolution < 1)
			{
				ULS.SendTraceTag(963407729u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Invalid Resolution : {0} specified", resolution);
				throw new ArgumentException(StringResourceManager.GetString("InvalidRasterizedImageResolution"));
			}
			Uri fileUri = new Uri(visioFileUrl);
			RasterDiagramRequestContract rasterDiagramRequestContract = new RasterDiagramRequestContract();
			rasterDiagramRequestContract.FileUri = fileUri;
			rasterDiagramRequestContract.FileGuid = fileGuid;
			rasterDiagramRequestContract.TimeLastModified = VisioProxyContext.Default.CurrentFileLastModifiedDateTime;
			rasterDiagramRequestContract.PageNumber = pageNumber;
			rasterDiagramRequestContract.Resolution = resolution;
			rasterDiagramRequestContract.DataSources = dataSources;
			rasterDiagramRequestContract.DisableRefresh = disableRefresh;
			rasterDiagramRequestContract.HcSettings = hcSettings;
			RasterDiagram rasterDiagram = VisioProxyContext.Default.Proxy.GetRasterDiagram(rasterDiagramRequestContract);
			VwaUtility.ValidateRasterDiagram(rasterDiagram);
			return rasterDiagram;
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(visioFileUrl, pageNumber.ToString(CultureInfo.InvariantCulture));
			}
			throw;
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(4015314u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "GetRasterDiagram Failed: Exception={0}", ex2);
			if (ex2 is ServiceActivationException || ex2 is ServerTooBusyException)
			{
				ULSEvent.eventVsrvServiceUnavailable.Send(ex2.Message);
			}
			else
			{
				ULSEvent.eventVsrvFailedToGetRasterDiagram.Send(null, null, ex2.Message);
			}
			if (ex2.InnerException is QuotaExceededException)
			{
				throw new QuotaExceededException(StringResourceManager.GetString("QuotaExceededExceptionMessage"));
			}
			if (!(ex2 is FaultException))
			{
				throw new OperationCanceledException(StringResourceManager.GetString("InternalServerError"), ex2);
			}
			throw;
		}
	}

	internal static VectorDiagram GetVectorDiagram(string fileGuid, string visioFileUrl, int pageNumber, bool disableRefresh, AddonDataSource[] dataSources)
	{
		try
		{
			ULS.SendTraceTag(963407731u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Vector Diagram Request triggered");
			Validate(pageNumber, visioFileUrl, fileGuid);
			Uri fileUri = new Uri(visioFileUrl);
			VectorDiagramRequestContract vectorDiagramRequestContract = new VectorDiagramRequestContract();
			vectorDiagramRequestContract.FileUri = fileUri;
			vectorDiagramRequestContract.FileGuid = fileGuid;
			vectorDiagramRequestContract.TimeLastModified = VisioProxyContext.Default.CurrentFileLastModifiedDateTime;
			vectorDiagramRequestContract.PageNumber = pageNumber;
			vectorDiagramRequestContract.DataSources = dataSources;
			vectorDiagramRequestContract.DisableRefresh = disableRefresh;
			VectorDiagram vectorDiagram = VisioProxyContext.Default.Proxy.GetVectorDiagram(vectorDiagramRequestContract);
			VwaUtility.ValidateVectorDiagram(vectorDiagram);
			return vectorDiagram;
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(visioFileUrl, pageNumber.ToString(CultureInfo.InvariantCulture));
			}
			throw;
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(4015315u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "GetVectorDiagram Failed: Exception={0}", ex2);
			if (ex2 is ServiceActivationException || ex2 is ServerTooBusyException)
			{
				ULSEvent.eventVsrvServiceUnavailable.Send(ex2.Message);
			}
			else
			{
				ULSEvent.eventVsrvFailedToGetVectorDiagram.Send(null, null, ex2.Message);
			}
			if (ex2.InnerException is QuotaExceededException)
			{
				throw new QuotaExceededException(StringResourceManager.GetString("QuotaExceededExceptionMessage"));
			}
			if (!(ex2 is FaultException))
			{
				throw new OperationCanceledException(StringResourceManager.GetString("InternalServerError"), ex2);
			}
			throw;
		}
	}

	internal static RasterPageResponse GetRasterPage(RasterPageRequest request)
	{
		ULS.SendTraceTag(804962u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.GetRasterPage({0}, {1})", request.FileUrl.AbsoluteUri, request.PageIdString);
		RasterPageTag.Validate(request);
		if (!request.EntityTag.IsEmpty && request.DataMode == DataMode.Static && ETagHelper.MatchETags(request.EntityTag.FileETag, VisioProxyContext.Default.CurrentFileETag))
		{
			return RasterPageResponse.CreateResponseNotModified(request);
		}
		try
		{
			return VisioProxyContext.Default.Proxy.GetRasterPage(request);
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(request.FileUrl.AbsoluteUri, request.PageIdString);
			}
			throw;
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(4015316u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "GetRasterPage Failed: Exception={0}", ex2);
			if (ex2 is ServiceActivationException || ex2 is ServerTooBusyException)
			{
				ULSEvent.eventVsrvServiceUnavailable.Send(ex2.Message);
			}
			else
			{
				ULSEvent.eventVsrvVSDXFailedToGetDiagram.Send(request.FileUrl.AbsoluteUri, request.PageIdString, ex2.ToString());
			}
			if (ex2.InnerException is QuotaExceededException)
			{
				throw new QuotaExceededException(StringResourceManager.GetString("QuotaExceededExceptionMessage"));
			}
			if (!(ex2 is FaultException))
			{
				throw new OperationCanceledException(StringResourceManager.GetString("InternalServerError"), ex2);
			}
			throw;
		}
	}

	internal static RasterPageItemResponse GetRasterPageItem(RasterPageItemRequest request)
	{
		ULS.SendTraceTag(1590557u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.GetRasterPageItem({0}, {1}, {2})", request.FileUrl.AbsoluteUri, request.SequenceId, request.ItemName);
		RasterPageItemTag.Validate(request);
		if (!request.EntityTag.IsEmpty && request.EntityTag.DataMode == DataMode.Static && ETagHelper.MatchETags(request.EntityTag.FileETag, VisioProxyContext.Default.CurrentFileETag))
		{
			return RasterPageItemResponse.CreateResponseNotModified(request);
		}
		try
		{
			return VisioProxyContext.Default.Proxy.GetRasterPageItem(request);
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(request.FileUrl.AbsoluteUri, string.Empty);
			}
			throw;
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(4015317u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "GetRasterPageItem Failed: Exception={0}", ex2);
			if (ex2 is ServiceActivationException || ex2 is ServerTooBusyException)
			{
				ULSEvent.eventVsrvServiceUnavailable.Send(ex2.Message);
			}
			else
			{
				ULSEvent.eventVsrvVSDXFailedToGetDiagram.Send(request.FileUrl.AbsoluteUri, string.Empty, ex2.ToString());
			}
			if (ex2.InnerException is QuotaExceededException)
			{
				throw new QuotaExceededException(StringResourceManager.GetString("QuotaExceededExceptionMessage"));
			}
			if (!(ex2 is FaultException))
			{
				throw new OperationCanceledException(StringResourceManager.GetString("InternalServerError"), ex2);
			}
			throw;
		}
	}

	internal static string SaveComments(Uri fileUrl, string comments, string fileGuid)
	{
		ULS.SendTraceTag(804963u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.SaveComments({0}, {1})", fileUrl.AbsoluteUri, fileGuid);
		try
		{
			return VisioProxyContext.Default.Proxy.SaveComments(fileUrl, comments, fileGuid);
		}
		catch (HttpException ex)
		{
			if (ex.GetHttpCode() == 404)
			{
				ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(fileUrl.AbsoluteUri, string.Empty);
			}
			throw;
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(4015318u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "SaveComments Failed: Exception={0}", ex2);
			if (ex2 is ServiceActivationException || ex2 is ServerTooBusyException)
			{
				ULSEvent.eventVsrvServiceUnavailable.Send(ex2.Message);
			}
			else
			{
				ULSEvent.eventVsrvFailedToSaveComment.Send(fileUrl.AbsoluteUri, ex2.Message);
			}
			if (ex2.InnerException is QuotaExceededException)
			{
				throw new QuotaExceededException(StringResourceManager.GetString("QuotaExceededExceptionMessage"));
			}
			if (!(ex2 is FaultException))
			{
				throw new OperationCanceledException(StringResourceManager.GetString("InternalServerError"), ex2);
			}
			throw;
		}
	}

	internal static bool CheckUserAccess(string fileUrl, string fileGuid = null)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		ULS.SendTraceTag(2184029u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.CheckUserAccess(fileUrl={0}, fileGuid={0})", fileUrl, fileGuid);
		if (string.IsNullOrEmpty(fileGuid))
		{
			ULS.SendTraceTag(22373911u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "ServiceWrapper.CheckUserAccess: file GUID is empty.");
		}
		if (!CheckDomainCompatability(fileUrl))
		{
			ULS.SendTraceTag(2184030u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "ServiceWrapper.CheckUserAccess: Incompatible domain. File URL is {0}", fileUrl);
			return false;
		}
		SPWeb val = null;
		SPSite val2 = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			val2 = new SPSite(fileUrl);
			val = val2.OpenWeb();
			val.BypassUseRemoteApis();
			SPFile file;
			if (Guid.TryParse(fileGuid, out var result))
			{
				file = val.GetFile(result);
			}
			else
			{
				ULS.SendTraceTag(22373912u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.CheckUserAccess: File guid is invalid");
				file = val.GetFile(fileUrl);
			}
			if (file.Exists)
			{
				VisioProxyContext.Default.CurrentFileLastModifiedDateTime = file.TimeLastModified;
				VisioProxyContext.Default.CurrentFileUniqueID = file.UniqueId;
				VisioProxyContext.Default.CurrentFileRequiresCheckout = file.RequiresCheckout;
				VisioProxyContext.Default.CurrentFileETag = file.ETag;
				ULS.SendTraceTag(2184031u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.CheckUserAccess: Success");
				return true;
			}
			ULS.SendTraceTag(2184032u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "ServiceWrapper.CheckUserAccess: File does not exist");
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(2184033u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "ServiceWrapper.CheckUserAccess: Unauthorized access");
			return false;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(2184034u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "ServiceWrapper.CheckUserAccess: File not found");
			return false;
		}
		finally
		{
			try
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		}
	}

	internal static bool CheckDomainCompatability(string visioFilePath)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(visioFilePath);
		try
		{
			return SPSite.ValidateDomainCompatibility(val, SPContext.Current.Site);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool CheckIfModifiedSince(DateTime lastModified)
	{
		return DateTime.Compare(VisioProxyContext.Default.CurrentFileLastModifiedDateTime, lastModified) > 0;
	}

	internal static bool CheckUserLicensing()
	{
		if (SPContext.Current.Site.CompatibilityLevel == 14 || SPContext.Current.Site.WebApplication.IsUserLicensedForEntity("VisioServices"))
		{
			return true;
		}
		return false;
	}

	internal static bool CheckVisioGraphicsServiceProxy()
	{
		if (SPContext.Current.Site.CompatibilityLevel == 14)
		{
			return true;
		}
		return VisioProxyContext.HasVisioGraphicsServiceApplicationProxy;
	}

	private static void Validate(int pageNumber, string visioFileUrl, string fileGuid)
	{
		if (pageNumber < 1)
		{
			ULS.SendTraceTag(897087081u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Invalid Page Number: {0} specified", pageNumber);
			throw new ArgumentException(StringResourceManager.GetString("InvalidVisioFilePage"));
		}
		if (string.IsNullOrEmpty(visioFileUrl) || !Uri.IsWellFormedUriString(visioFileUrl, UriKind.Absolute) || (!visioFileUrl.EndsWith("VDW", StringComparison.OrdinalIgnoreCase) && !visioFileUrl.EndsWith("VSDX", StringComparison.OrdinalIgnoreCase) && !visioFileUrl.EndsWith("VSDM", StringComparison.OrdinalIgnoreCase)))
		{
			ULS.SendTraceTag(897087082u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Invalid File Url : {0} specified", visioFileUrl);
			throw new ArgumentException(StringResourceManager.GetString((SPUtility.ContextCompatibilityLevel == 14) ? "InvalidVisioFileURL" : "InvalidVisioFileURL_15"));
		}
		if (!CheckUserAccess(visioFileUrl, fileGuid))
		{
			ULS.SendTraceTag(1635280953u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "The requested file {0} does not exist or access denied.", visioFileUrl);
			throw new ArgumentException(StringResourceManager.GetString("FileNotExistOrNoPermission"));
		}
	}
}
