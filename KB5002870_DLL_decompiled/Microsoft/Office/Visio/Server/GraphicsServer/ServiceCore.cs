using System;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Data;
using Microsoft.Office.Visio.Server.IO;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class ServiceCore
{
	public static RasterPageResponse GetRasterPage(RasterPageRequest request)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		request.Id = ETagHelper.CreateETag();
		ULS.SendTraceTag(1443653u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.GetRasterPage(RequestId={0}, FileUrl={1}, PageId={2})", request.Id, request.FileUrl.AbsoluteUri, request.PageIdString);
		RasterPageTag.Validate(request);
		ReaderWriterFlags rwflags = default(ReaderWriterFlags);
		GetRasterDiagramCallback callback = (AbstractFile file, DocumentCacheItem dci) => GetRasterDiagramCallback(request, file, dci, ref rwflags);
		RasterPageResponse rasterPage = DocumentManager.GetRasterPage(request, callback, ref rwflags);
		if (rwflags.DciUpgradeableReadLockHeld || rwflags.DciReadLockHeld || rwflags.OciLockHeld)
		{
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(1443654u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.GetRasterPage(RequestId={0}): ResponseCode={1}, ETag={2}", request.Id, rasterPage.ResponseCode, rasterPage.EntityTag);
		return rasterPage;
	}

	public static RasterPageItemResponse GetRasterPageItem(RasterPageItemRequest request)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected I4, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		ULS.SendTraceTag(1635802u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.GetRasterPageItem(RequestId={0}, FileUrl={1}, ItemName={2})", request.SequenceId, request.FileUrl.AbsoluteUri, request.ItemName);
		RasterPageItemTag.Validate(request);
		string sequenceId = request.SequenceId;
		string key = ResponseCache.CreateKey(sequenceId);
		ResponseCacheItem responseCacheItem = ResponseCache.Get(key);
		RasterPageItemResponse val;
		if (responseCacheItem != null)
		{
			if ((int)request.Item == 5)
			{
				CommentManager commentManager = responseCacheItem.CommentManager;
				responseCacheItem.CommentManager = null;
				responseCacheItem.ReleasePageItem();
				if (commentManager == null)
				{
					val = RasterPageItemResponse.CreateResponseNotModified(request);
				}
				else
				{
					RasterPageItemTag val2 = new RasterPageItemTag(responseCacheItem.EntityTag.DataMode, responseCacheItem.EntityTag.FileETag);
					byte[] array = AggregateComments(sequenceId, responseCacheItem.PageId, commentManager);
					val = RasterPageItemResponse.CreateResponseOK(val2, array);
				}
			}
			else
			{
				Bundle bundle = responseCacheItem.Bundle;
				if (bundle == null)
				{
					val = RasterPageItemResponse.CreateResponseNotModified(request);
				}
				else
				{
					try
					{
						bundle.AddRef();
						responseCacheItem.ReleasePageItem();
						RasterPageItemTag val3 = new RasterPageItemTag(responseCacheItem.EntityTag.DataMode, responseCacheItem.EntityTag.FileETag);
						byte[] itemData = bundle.GetItemData((int)request.Item);
						val = RasterPageItemResponse.CreateResponseOK(val3, itemData);
					}
					finally
					{
						bundle.Release();
					}
				}
			}
		}
		else
		{
			val = RasterPageItemResponse.CreateResponseNotModified(request);
		}
		ULS.SendTraceTag(1635803u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.GetRasterPageItem(RequestId={0}): ResponseCode={1}, ETag={2}", request.SequenceId, val.ResponseCode, val.EntityTag);
		return val;
	}

	public static string SaveComments(Uri fileUrl, string comments, string fileGuid)
	{
		string requestId = Guid.NewGuid().ToString();
		if (string.IsNullOrEmpty(comments))
		{
			return string.Empty;
		}
		ULS.SendTraceTag(811091u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.SaveComments(RequestId={0}, FileUrl={1}, FileGuid={2})", requestId, fileUrl.AbsoluteUri, fileGuid);
		ReaderWriterFlags rwflags = default(ReaderWriterFlags);
		SaveCommentsCallback callback = (AbstractFile file, DocumentCacheItem dci) => SaveCommentsCallback(requestId, comments, file, dci, ref rwflags);
		string result = DocumentManager.SaveComments(requestId, fileUrl, callback, rwflags, fileGuid);
		ULS.SendTraceTag(811092u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.SaveComments(RequestId={0}): Operation succeeded.", requestId);
		return result;
	}

	private static RasterPageResponse GetRasterDiagramCallback(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, ref ReaderWriterFlags rwflags)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		DocumentCacheItem.PageInfo pageInfo = DocumentManager.EnsurePageInfo(request, file, dci);
		DataMode dataMode = GetDataMode(request, dci, pageInfo.DataMode);
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(1443655u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.GetRasterDiagramCallback(RequestId={0}, DataMode={1})", request.Id, dataMode);
		string key = OutputCache.CreateKey(request.FileUrl, request.PageId, dataMode, request.HighContrastSettings);
		TimeSpan cacheAge = OutputCache.GetCacheAge(dataMode);
		OutputCacheItem outputCacheItem = OutputCache.AddOrGetExisting(key, cacheAge);
		try
		{
			outputCacheItem.EnterLock(out rwflags.OciLockHeld);
			if (!ETagHelper.MatchETags(outputCacheItem.DocumentETag, dci.ETag) || !ETagHelper.MatchETags(request.EntityTag.OutputETag, outputCacheItem.ETag))
			{
				return AggregateResponse(request, file, dci, pageInfo, outputCacheItem, ref rwflags);
			}
			if (!ETagHelper.MatchETags(request.EntityTag.FileETag, dci.FileETag))
			{
				outputCacheItem.ExitLock(ref rwflags.OciLockHeld);
				return AggregateCommentsResponse(request, file, dci, pageInfo, ref rwflags);
			}
			outputCacheItem.ExitLock(ref rwflags.OciLockHeld);
			return RasterPageResponse.CreateResponseNotModified(request);
		}
		finally
		{
			outputCacheItem.ExitLock(ref rwflags.OciLockHeld);
			TimeSpan timeSpan = DateTime.UtcNow - utcNow;
			ULS.SendTraceTag(23651746u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Document cache retrieved in {0} ms", timeSpan.TotalMilliseconds);
		}
	}

	private static string SaveCommentsCallback(string requestId, string comments, AbstractFile file, DocumentCacheItem dci, ref ReaderWriterFlags rwflags)
	{
		ULS.SendTraceTag(1443656u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.SaveCommentsCallback(RequestId={0})", requestId);
		CommentsData commentsData = new CommentsData(comments);
		CommentManager commentManager = (CommentManager)dci.CommentManager.Clone();
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			dci.CommentManager.RWLock.EnterWriteLock();
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
			string result = commentsData.updateComments(dci.CommentManager);
			Stream stream = file.OpenStream();
			using (Package package = Package.Open(stream, FileMode.Open, FileAccess.ReadWrite))
			{
				Microsoft.Office.Visio.Server.IO.MetroHandler.SaveCommentsPart(dci.CommentManager, package);
			}
			stream.Seek(0L, SeekOrigin.Begin);
			file.SaveStream();
			dci.CommentManager.ETag = file.ETag;
			dci.FileETag = file.ETag;
			return result;
		}
		catch
		{
			dci.CommentManager = commentManager;
			throw;
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
			dci.CommentManager.RWLock.ExitWriteLock();
		}
	}

	private static RasterPageResponse AggregateResponse(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, OutputCacheItem oci, ref ReaderWriterFlags rwflags)
	{
		ULS.SendTraceTag(1443657u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.AggregateResponse(RequestId={0})", request.Id);
		Bundle bundle = null;
		try
		{
			if (!TryAddOrGetBundle(request, file, dci, oci, ref pageInfo, out bundle, out var refreshEngine, out var response))
			{
				return response;
			}
			OutputCacheItem outputCacheItem = oci;
			oci = outputCacheItem.UpdateAndClone(dci.ETag, bundle.Key);
			outputCacheItem.ExitLock(ref rwflags.OciLockHeld);
			try
			{
				dci.EnterReadLock(out rwflags.DciReadLockHeld);
				dci.ExitUpgradeableReadLock(ref rwflags.DciUpgradeableReadLockHeld);
				return AggregateFullResponse(request, file, dci, pageInfo, oci, bundle, refreshEngine, ref rwflags);
			}
			finally
			{
				dci.ExitReadLock(ref rwflags.DciReadLockHeld);
			}
		}
		finally
		{
			bundle?.Release();
		}
	}

	public static bool TryAddOrGetBundle(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, OutputCacheItem oci, ref DocumentCacheItem.PageInfo pageInfo, out Bundle bundle, out Microsoft.Office.Visio.Server.Data.RefreshEngine refreshEngine, out RasterPageResponse response)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1443658u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.TryAddOrGetBundle(RequestId={0})", request.Id);
		refreshEngine = null;
		string bundleKey = oci.BundleKey;
		if (bundleKey != null && ETagHelper.MatchETags(oci.DocumentETag, dci.ETag))
		{
			bundle = DiskCache.Get(bundleKey);
			if (bundle != null)
			{
				response = null;
				return true;
			}
		}
		pageInfo = DocumentManager.EnsurePage(request, file, dci);
		file.Close();
		DataMode dataMode = GetDataMode(request, dci, pageInfo.DataMode);
		string dataTag;
		if ((dataMode & 6) != 0)
		{
			if (TryAggregateDataSourcesResponse(request, dci, pageInfo, out response))
			{
				bundle = null;
				return false;
			}
			refreshEngine = CloneAndRefreshPage(request, dci, ref pageInfo);
			dataTag = DataRefreshEngine.CalculateLinkedDataHashCode(pageInfo.Page);
		}
		else if ((dataMode & 1) != 0)
		{
			refreshEngine = CloneAndRefreshPage(request, dci, ref pageInfo);
			dataTag = string.Empty;
		}
		else
		{
			if ((int)dataMode != 0)
			{
				throw new InvalidOperationException();
			}
			dataTag = string.Empty;
		}
		bundleKey = DiskCache.CreateKey(dci.ETag, pageInfo.PageId, dataTag, request.HighContrastSettings);
		TimeSpan cacheAge = OutputCache.GetCacheAge(dataMode);
		bundle = DiskCache.AddOrGetExisting(bundleKey, cacheAge);
		response = null;
		return true;
	}

	private static RasterPageResponse AggregateFullResponse(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, OutputCacheItem oci, Bundle bundle, Microsoft.Office.Visio.Server.Data.RefreshEngine refreshEngine, ref ReaderWriterFlags rwflags)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ULS.SendTraceTag(1443659u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.AggregateFullResponse(RequestId={0})", request.Id);
		RasterPageResponse val = null;
		DataMode dataMode = GetDataMode(request, dci, pageInfo.DataMode);
		RasterPageTag val2 = new RasterPageTag(dataMode, dci.FileETag, oci.ETag, request.Id);
		CommentManager commentManager = dci.CommentManager;
		if (bundle.BeginAggregate())
		{
			Exception workerException = null;
			try
			{
				AggregateBundle(request, file, dci, pageInfo, bundle, refreshEngine, ref rwflags, out workerException);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680514u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "ServiceCore.AggregateBundle(RequestId={0}): Exception={1}", request.Id, ex.ToString());
				bundle.EndAggregate();
				throw;
			}
			if (workerException != null)
			{
				if (workerException is FaultException)
				{
					throw workerException;
				}
				ULS.SendTraceTag(2373844u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "ServiceCore.AggregateFullResponse(RequestId={0}): RenderingWorker Exception={1}", request.Id, workerException.ToString());
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)117));
			}
		}
		else
		{
			dci.ExitReadLock(ref rwflags.DciReadLockHeld);
		}
		string key = ResponseCache.CreateKey(val2.SequenceId);
		ResponseCacheItem rci = new ResponseCacheItem(key, pageInfo.PageId, val2, bundle, commentManager);
		ResponseCache.Insert(key, rci);
		return RasterPageResponse.CreateResponseOK(val2, RasterPageInfo.CreateDefault());
	}

	private static void AggregateBundle(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, Bundle bundle, Microsoft.Office.Visio.Server.Data.RefreshEngine refreshEngine, ref ReaderWriterFlags rwflags, out Exception workerException)
	{
		ULS.SendTraceTag(1443660u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.AggregateBundle(RequestId={0})", request.Id);
		if (pageInfo.Page == null)
		{
			throw new ArgumentException(null, "pageInfo");
		}
		refreshEngine?.Recalculate();
		ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
		RenderingWorker renderingWorker = new RenderingWorker(ULS.CorrelationGetVisibleID(), request, file, dci, pageInfo, bundle, manualResetEvent);
		renderingWorker.Start();
		if (!manualResetEvent.WaitOne(RenderingWorker.ModelReadyTimeout))
		{
			ULSEvent.eventVsrvTimeoutExceeded.Send();
			throw new TimeoutException("Rendering model ready timeout.");
		}
		dci.ExitReadLock(ref rwflags.DciReadLockHeld);
		workerException = renderingWorker.Exception;
	}

	private static bool TryAggregateDataSourcesResponse(RasterPageRequest request, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, out RasterPageResponse response)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		DataMode dataMode = GetDataMode(request, dci, pageInfo.DataMode);
		if ((dataMode & 6) == 0)
		{
			throw new InvalidOperationException();
		}
		if (request.DataSources == null || request.DataSources.Length == 0)
		{
			ULS.SendTraceTag(1443661u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.TryAggregateDataSourcesResponse(RequestId={0})", request.Id);
			AddonDataSource[] addonDataSources = DataRefreshEngine.GetAddonDataSources(pageInfo.Page);
			if (addonDataSources != null && addonDataSources.Length > 0)
			{
				response = RasterPageResponse.CreateDataSourcesResponse(addonDataSources);
				return true;
			}
		}
		response = null;
		return false;
	}

	private static RasterPageResponse AggregateCommentsResponse(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, DocumentCacheItem.PageInfo pageInfo, ref ReaderWriterFlags rwflags)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		ULS.SendTraceTag(1443662u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.AggregateCommentsResponse(RequestId={0})", request.Id);
		CommentManager commentManager = DocumentManager.EnsureComments(request.Id, file, dci);
		file.Close();
		RasterPageTag val = new RasterPageTag(request.EntityTag.DataMode, dci.FileETag, request.EntityTag.OutputETag, request.EntityTag.SequenceId);
		dci.ExitUpgradeableReadLock(ref rwflags.DciUpgradeableReadLockHeld);
		string key = ResponseCache.CreateKey(val.SequenceId);
		ResponseCacheItem rci = new ResponseCacheItem(key, pageInfo.PageId, val, null, commentManager);
		ResponseCache.Insert(key, rci);
		return RasterPageResponse.CreateResponseOK(val, RasterPageInfo.CreateDefault());
	}

	private static byte[] AggregateComments(string requestId, long pageId, CommentManager commentManager)
	{
		ULS.SendTraceTag(1443663u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.AggregateComments(RequestId={0})", requestId);
		string s = null;
		try
		{
			commentManager.RWLock.EnterReadLock();
			s = CommentsData.SerializeXmlData(commentManager, pageId);
		}
		finally
		{
			commentManager.RWLock.ExitReadLock();
		}
		return Encoding.UTF8.GetBytes(s);
	}

	private static Microsoft.Office.Visio.Server.Data.RefreshEngine CloneAndRefreshPage(RasterPageRequest request, DocumentCacheItem dci, ref DocumentCacheItem.PageInfo pageInfo)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		DataMode dataMode = GetDataMode(request, dci, pageInfo.DataMode);
		if ((dataMode & 7) == 0)
		{
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(1443664u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ServiceCore.CloneAndRefreshPage(RequestId={0})", request.Id);
		Microsoft.Office.Visio.Server.Model.Page item = pageInfo.Page;
		Document document = Document.CloneAssociatedPages(item);
		if (!document.Pages.IdTable.TryGetItem(item.ID, out item))
		{
			throw new InvalidOperationException();
		}
		pageInfo = pageInfo.Clone();
		pageInfo.Page = item;
		Microsoft.Office.Visio.Server.Data.RefreshEngine refreshEngine = new Microsoft.Office.Visio.Server.Data.RefreshEngine(disableConfigChecks: false, pageInfo.Page);
		if ((dataMode & 6) != 0)
		{
			refreshEngine.Refresh(request.DataSources);
		}
		return refreshEngine;
	}

	private static DataMode GetDataMode(RasterPageRequest request, DocumentCacheItem dci, DataMode pageDataMode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		DataMode dataMode = request.DataMode;
		if ((int)dataMode != 0)
		{
			if ((int)dataMode == 3)
			{
				if ((pageDataMode & 4) == 0 || DataRefreshEngine.ForceRefresh || MatchRefreshCookie(request.RefreshCookie, dci.ETag))
				{
					return pageDataMode;
				}
				return (DataMode)0;
			}
			throw new ArgumentException(null, "requestDataMode");
		}
		return (DataMode)0;
	}

	private static bool MatchRefreshCookie(string cookie, string etag)
	{
		if (string.IsNullOrEmpty(cookie))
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
