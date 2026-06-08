using System;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Calculation;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Data;
using Microsoft.Office.Visio.Server.IO;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class DocumentManager
{
	public static RasterPageResponse GetRasterPage(RasterPageRequest request, GetRasterDiagramCallback callback, ref ReaderWriterFlags rwflags)
	{
		ULS.SendTraceTag(1443601u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.GetRasterPage(RequestId={0})", request.Id);
		if (!request.FileUrl.OriginalString.EndsWith("VSDX", StringComparison.OrdinalIgnoreCase) && !request.FileUrl.OriginalString.EndsWith("VSDM", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1946707u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "The file {0} is not a VSDX file", request.FileUrl.OriginalString);
			throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException((FaultCode)104));
		}
		if (!request.FileUrl.IsAbsoluteUri)
		{
			ULS.SendTraceTag(4015202u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "DocumentManager.GetRasterPage File Uri {0} is invalid", request.FileUrl);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)13));
		}
		object userTokenFromClaimsIdentity = SecurityUtility.GetUserTokenFromClaimsIdentity(request.FileUrl);
		AbstractFile file = AbstractFile.Implementation.GetFile(request.FileUrl, userTokenFromClaimsIdentity, request.FileGuid);
		try
		{
			string key = DocumentCache.CreateKey(file.Url);
			DocumentCacheItem documentCacheItem = DocumentCache.AddOrGetExisting(key);
			try
			{
				documentCacheItem.EnterUpgradeableReadLock(out rwflags.DciUpgradeableReadLockHeld);
				return callback(file, documentCacheItem);
			}
			finally
			{
				documentCacheItem.ExitUpgradeableReadLock(ref rwflags.DciUpgradeableReadLockHeld);
			}
		}
		finally
		{
			((IDisposable)file)?.Dispose();
		}
	}

	public static string SaveComments(string requestId, Uri fileUrl, SaveCommentsCallback callback, ReaderWriterFlags rwflags, string fileGuid)
	{
		ULS.SendTraceTag(1443602u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.SaveComments(RequestId={0})", requestId);
		if (!fileUrl.OriginalString.EndsWith("VSDX", StringComparison.OrdinalIgnoreCase) && !fileUrl.OriginalString.EndsWith("VSDM", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1946708u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "The file {0} is not a VSDX file", fileUrl.OriginalString);
			throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException((FaultCode)104));
		}
		if (!fileUrl.IsAbsoluteUri)
		{
			ULS.SendTraceTag(4015203u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "DocumentManager.SaveComments File Uri {0} is invalid", fileUrl);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)13));
		}
		object userTokenFromClaimsIdentity = SecurityUtility.GetUserTokenFromClaimsIdentity(fileUrl);
		AbstractFile file = AbstractFile.Implementation.GetFile(fileUrl, userTokenFromClaimsIdentity, fileGuid);
		try
		{
			file.AcquireLock(requestId, "29358ec1-e813-4793-8e70-ed0344e7b73c", AbstractFile.LockTimeout);
			try
			{
				string key = DocumentCache.CreateKey(file.Url);
				DocumentCacheItem documentCacheItem = DocumentCache.AddOrGetExisting(key);
				try
				{
					documentCacheItem.EnterUpgradeableReadLock(out rwflags.DciUpgradeableReadLockHeld);
					EnsureComments(requestId, file, documentCacheItem);
					return callback(file, documentCacheItem);
				}
				finally
				{
					documentCacheItem.ExitUpgradeableReadLock(ref rwflags.DciUpgradeableReadLockHeld);
				}
			}
			finally
			{
				file.ReleaseLock(requestId, "29358ec1-e813-4793-8e70-ed0344e7b73c");
			}
		}
		finally
		{
			((IDisposable)file)?.Dispose();
		}
	}

	public static DocumentCacheItem.PageInfo EnsurePageInfo(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci)
	{
		ULS.SendTraceTag(1443603u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.EnsurePageInfo(RequestId={0})", request.Id);
		if (dci.DocumentInfo == null || !ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			EnsureDocument(request, file, dci);
		}
		if (request.PageId >= 0)
		{
			for (int i = 0; i < dci.DocumentInfo.Length; i = checked(i + 1))
			{
				DocumentCacheItem.PageInfo pageInfo = dci.DocumentInfo[i];
				if (pageInfo.PageId == request.PageId)
				{
					return pageInfo;
				}
			}
		}
		else
		{
			long num = ~request.PageId;
			if (num >= 0 && num < dci.DocumentInfo.Length)
			{
				DocumentCacheItem.PageInfo pageInfo = dci.DocumentInfo[num];
				request.PageId = pageInfo.PageId;
				return pageInfo;
			}
		}
		throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)11));
	}

	public static Document EnsureDocument(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (dci.Document != null && ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			ULS.SendTraceTag(1443604u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.EnsureDocument(RequestId={0}): Document cached.", request.Id);
			return dci.Document;
		}
		Stream stream = file.OpenStream();
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSFileParsingTime, PCID.VsrvVGSFileParsingTimeBase);
		try
		{
			using Package package = Package.Open(stream, FileMode.Open, FileAccess.Read);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				dci.EnterWriteLock();
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				if (!LoadDocument(request.Id, file, dci, package))
				{
					throw new InvalidOperationException();
				}
				LoadComments(request.Id, file, dci, package);
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
				dci.ExitWriteLock();
			}
		}
		catch (FileFormatException ex)
		{
			ULSEvent.eventVsrvVSDXFileParseError.Send(file.Url.ToString(), ex.ToString());
			throw;
		}
		val.End();
		return dci.Document;
	}

	public static DocumentCacheItem.PageInfo EnsurePage(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		if (dci.Document != null && ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			DocumentCacheItem.PageInfo pageInfo = GetPageInfo(request, dci);
			if (pageInfo.Page != null && IsPageLoaded(pageInfo.Page))
			{
				ULS.SendTraceTag(1443605u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "DocumentManager.EnsurePage(RequestId={0}): Page cached.", request.Id);
				return pageInfo;
			}
		}
		ULS.SendTraceTag(4285464u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Begin loading file: {0} Available Memory: {1}", file.Url.AbsoluteUri, PerfmonMemoryCounter.AvailableMemoryInMB().ToString());
		Stream stream = file.OpenStream();
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSFileParsingTime, PCID.VsrvVGSFileParsingTimeBase);
		using (Package package = Package.Open(stream, FileMode.Open, FileAccess.Read))
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				dci.EnterWriteLock();
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				LoadDocument(request.Id, file, dci, package);
				if (!LoadPageGroup(request, file, dci, package))
				{
					throw new InvalidOperationException();
				}
				LoadComments(request.Id, file, dci, package);
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
				dci.ExitWriteLock();
			}
		}
		val.End();
		ULS.SendTraceTag(4285465u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Loading file complete: {0} Available Memory: {1} and FileSize: {2} MBytes", file.Url.AbsoluteUri, PerfmonMemoryCounter.AvailableMemoryInMB().ToString(), stream.Length);
		return GetPageInfo(request, dci);
	}

	public static CommentManager EnsureComments(string requestId, AbstractFile file, DocumentCacheItem dci)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (dci.CommentManager != null && ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			ULS.SendTraceTag(1443606u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.EnsureComments(RequestId={0}): Comments cached.", requestId);
			return dci.CommentManager;
		}
		Stream stream = file.OpenStream();
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSFileParsingTime, PCID.VsrvVGSFileParsingTimeBase);
		using (Package package = Package.Open(stream, FileMode.Open, FileAccess.Read))
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				dci.EnterWriteLock();
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				if (!LoadComments(requestId, file, dci, package))
				{
					throw new InvalidOperationException();
				}
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
				dci.ExitWriteLock();
			}
		}
		val.End();
		return dci.CommentManager;
	}

	public static DocumentCacheItem.PageInfo GetPageInfo(RasterPageRequest request, DocumentCacheItem dci)
	{
		if (dci.DocumentInfo == null || request.PageId < 0)
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < dci.DocumentInfo.Length; i = checked(i + 1))
		{
			DocumentCacheItem.PageInfo pageInfo = dci.DocumentInfo[i];
			if (pageInfo.PageId == request.PageId)
			{
				return pageInfo;
			}
		}
		throw new InvalidOperationException();
	}

	public static void UnloadPage(RasterPageRequest request, DocumentCacheItem dci)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1443607u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.UnloadPage(RequestId={0}, PageId={1})", request.Id, request.PageIdString);
		DocumentCacheItem.PageInfo pageInfo = GetPageInfo(request, dci);
		if ((int)pageInfo.DataMode != 0)
		{
			throw new InvalidOperationException();
		}
		try
		{
			dci.EnterWriteLock();
			pageInfo.UnloadPage();
			bool flag = true;
			for (int i = 0; i < dci.DocumentInfo.Length; i = checked(i + 1))
			{
				if (dci.DocumentInfo[i].Page != null)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(1443608u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.UnloadDocument(RequestId={0})", request.Id);
				dci.Document = null;
			}
		}
		finally
		{
			dci.ExitWriteLock();
		}
	}

	private static bool IsPageLoaded(Microsoft.Office.Visio.Server.Model.Page page)
	{
		return !object.ReferenceEquals(page.Shapes, ShapeContainer.Empty);
	}

	private static bool LoadDocument(string requestId, AbstractFile file, DocumentCacheItem dci, Package package)
	{
		if (dci.Document != null && ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			ULS.SendTraceTag(1443609u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadDocument(RequestId={0}): Document cached.", requestId);
			return false;
		}
		Document loadedDocument;
		try
		{
			loadedDocument = Microsoft.Office.Visio.Server.IO.MetroHandler.LoadDocumentSlim(file.ETag, file.Url.AbsoluteUri, package);
		}
		catch (Exception ex)
		{
			Logger.Current.LogEvent(LogEventType.VSDXFileParseError, file.Url.AbsoluteUri, ex.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)101));
		}
		dci.Update(file.ETag, loadedDocument);
		ULS.SendTraceTag(1443610u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadDocument(RequestId={0}): Document loaded.", requestId);
		return true;
	}

	private static bool LoadPageGroup(RasterPageRequest request, AbstractFile file, DocumentCacheItem dci, Package package)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		DocumentCacheItem.PageInfo pageInfo = GetPageInfo(request, dci);
		Microsoft.Office.Visio.Server.Model.Page item = pageInfo.Page;
		if (item != null)
		{
			if (IsPageLoaded(item))
			{
				ULS.SendTraceTag(1443611u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadPageGroup(RequestId={0}): Page group cached.", request.Id);
				return false;
			}
		}
		else
		{
			if (!dci.Document.Pages.IdTable.TryGetItem(request.PageId, out item))
			{
				throw new InvalidOperationException();
			}
			pageInfo.Page = item;
		}
		int num = 0;
		do
		{
			if (LoadOnePage(request, file, item, package))
			{
				num = checked(num + 1);
			}
			item = item.BackgroundPage;
		}
		while (item != null);
		if (num == 0)
		{
			throw new InvalidOperationException();
		}
		ResolveFormulas(request, file, pageInfo.Page);
		pageInfo.DataMode = DataRefreshEngine.GetPageDataMode(pageInfo.Page);
		ULS.SendTraceTag(1443612u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadPageGroup(RequestId={0}): Page group loaded.", request.Id);
		return true;
	}

	private static bool LoadOnePage(RasterPageRequest request, AbstractFile file, Microsoft.Office.Visio.Server.Model.Page page, Package package)
	{
		if (IsPageLoaded(page))
		{
			ULS.SendTraceTag(1443613u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadOnePage(RequestId={0}, PageId={1}): Page cached.", request.Id, page.ID);
			return false;
		}
		try
		{
			Microsoft.Office.Visio.Server.IO.MetroHandler.LoadPage(package, page);
		}
		catch (Exception ex)
		{
			Logger.Current.LogEvent(LogEventType.VSDXFileParseError, file.Url.AbsoluteUri, ex.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)101));
		}
		ULS.SendTraceTag(1443614u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadOnePage(RequestId={0}, PageId={1}): Page loaded.", request.Id, page.ID);
		return true;
	}

	private static bool LoadComments(string requestId, AbstractFile file, DocumentCacheItem dci, Package package)
	{
		if (dci.CommentManager != null && ETagHelper.MatchETags(dci.FileETag, file.ETag))
		{
			ULS.SendTraceTag(1443615u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadComments(RequestId={0}): Comments cached.", requestId);
			return false;
		}
		CommentManager loadedCommentManager;
		try
		{
			loadedCommentManager = Microsoft.Office.Visio.Server.IO.MetroHandler.LoadCommentsPart(dci.FileETag, package, dci.Document, file.Url.AbsolutePath);
		}
		catch (Exception ex)
		{
			Logger.Current.LogEvent(LogEventType.VSDXFileParseError, file.Url.AbsoluteUri, ex.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)101));
		}
		dci.Update(file.ETag, loadedCommentManager);
		ULS.SendTraceTag(1443616u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.LoadComments(RequestId={0}): Comments loaded.", requestId);
		return true;
	}

	private static void ResolveFormulas(RasterPageRequest request, AbstractFile file, Microsoft.Office.Visio.Server.Model.Page page)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ULS.SendTraceTag(1443617u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentManager.ResolveFormulas(RequestId={0})", request.Id);
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSFormulaParsingTime, PCID.VsrvVGSFormulaParsingTimeBase);
		try
		{
			CalculationEngine.ResolveFormulas(page);
		}
		catch (Exception ex)
		{
			Logger.Current.LogEvent(LogEventType.VSDXFileParseError, file.Url.AbsoluteUri, ex.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)101));
		}
		val.End();
	}
}
