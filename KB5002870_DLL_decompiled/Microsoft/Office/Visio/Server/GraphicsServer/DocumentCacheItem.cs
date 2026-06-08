using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Data;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DocumentCacheItem : IDisposable
{
	public sealed class PageInfo
	{
		private readonly long pageId;

		private DataMode dataMode;

		private Microsoft.Office.Visio.Server.Model.Page page;

		public long PageId => pageId;

		public DataMode DataMode
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return dataMode;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				dataMode = value;
			}
		}

		public Microsoft.Office.Visio.Server.Model.Page Page
		{
			get
			{
				return page;
			}
			set
			{
				if (pageId != value.ID)
				{
					throw new ArgumentException(null, "value");
				}
				page = value;
			}
		}

		private PageInfo(long pageId, DataMode dataMode)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			this.pageId = pageId;
			this.dataMode = dataMode;
		}

		public void UnloadPage()
		{
			if (page != null)
			{
				page.Clear();
				page = null;
			}
		}

		public PageInfo Clone()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			PageInfo pageInfo = new PageInfo(pageId, dataMode);
			pageInfo.page = page;
			return pageInfo;
		}

		public static PageInfo FromPage(Microsoft.Office.Visio.Server.Model.Page page)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DataMode pageDataMode = DataRefreshEngine.GetPageDataMode(page);
			PageInfo pageInfo = new PageInfo(page.ID, pageDataMode);
			pageInfo.Page = page;
			return pageInfo;
		}
	}

	private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(60.0);

	private readonly string key;

	private readonly ReaderWriterLockSlim rwlock;

	private string fileETag;

	private string etag;

	private Document document;

	private CommentManager commentManager;

	private PageInfo[] documentInfo;

	public string FileETag
	{
		get
		{
			return fileETag;
		}
		set
		{
			fileETag = value;
		}
	}

	public string ETag
	{
		get
		{
			return etag;
		}
		set
		{
			etag = value;
		}
	}

	public PageInfo[] DocumentInfo => documentInfo;

	public Document Document
	{
		get
		{
			return document;
		}
		set
		{
			document = value;
		}
	}

	public CommentManager CommentManager
	{
		get
		{
			return commentManager;
		}
		set
		{
			commentManager = value;
		}
	}

	public DocumentCacheItem(string key)
	{
		this.key = key;
		rwlock = new ReaderWriterLockSlim();
	}

	public void Update(string sourceFileETag, Document loadedDocument)
	{
		if (!ETagHelper.MatchETags(sourceFileETag, fileETag))
		{
			fileETag = sourceFileETag;
			commentManager = null;
		}
		else if (document != null)
		{
			throw new InvalidOperationException();
		}
		etag = sourceFileETag;
		document = loadedDocument;
		PageContainer pages = loadedDocument.Pages;
		List<PageInfo> list = new List<PageInfo>(pages.Count);
		for (int i = 0; i < pages.Count; i = checked(i + 1))
		{
			Microsoft.Office.Visio.Server.Model.Page page = pages[i];
			if (page.IsRenderable)
			{
				list.Add(PageInfo.FromPage(page));
			}
		}
		documentInfo = list.ToArray();
	}

	public void Update(string sourceFileETag, CommentManager loadedCommentManager)
	{
		if (!ETagHelper.MatchETags(sourceFileETag, fileETag))
		{
			fileETag = sourceFileETag;
			etag = null;
			document = null;
			documentInfo = null;
		}
		else if (commentManager != null)
		{
			throw new InvalidOperationException();
		}
		commentManager = loadedCommentManager;
	}

	public void EnterUpgradeableReadLock(out bool upgradeableReadLockHeld)
	{
		upgradeableReadLockHeld = true;
		if (rwlock.TryEnterUpgradeableReadLock(LockTimeout))
		{
			ULS.SendTraceTag(1443592u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.EnterUpgradeableReadLock(ETag={0})", etag);
			return;
		}
		upgradeableReadLockHeld = false;
		try
		{
			ULS.SendTraceTag(1443593u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DocumentCacheItem.EnterUpgradeableReadLock(ETag={0}): Timeout", etag);
		}
		finally
		{
			DocumentCache.Remove(key);
		}
		ULSEvent.eventVsrvTimeoutExceeded.Send();
		throw new TimeoutException();
	}

	public void ExitUpgradeableReadLock(ref bool upgradeableReadLockHeld)
	{
		if (upgradeableReadLockHeld)
		{
			rwlock.ExitUpgradeableReadLock();
			upgradeableReadLockHeld = false;
			ULS.SendTraceTag(1443594u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.ExitUpgradeableReadLock(ETag={0})", etag);
		}
	}

	public void EnterReadLock(out bool readLockHeld)
	{
		readLockHeld = true;
		if (rwlock.TryEnterReadLock(LockTimeout))
		{
			ULS.SendTraceTag(1443595u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.EnterReadLock(ETag={0})", etag);
			return;
		}
		readLockHeld = false;
		try
		{
			ULS.SendTraceTag(1443596u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DocumentCacheItem.EnterReadLock(ETag={0}): Timeout", etag);
		}
		finally
		{
			DocumentCache.Remove(key);
		}
		ULSEvent.eventVsrvTimeoutExceeded.Send();
		throw new TimeoutException();
	}

	public void ExitReadLock(ref bool readLockHeld)
	{
		if (readLockHeld)
		{
			rwlock.ExitReadLock();
			readLockHeld = false;
			ULS.SendTraceTag(1443597u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.ExitReadLock(ETag={0})", etag);
		}
	}

	public void EnterWriteLock()
	{
		if (rwlock.TryEnterWriteLock(LockTimeout))
		{
			ULS.SendTraceTag(1443598u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.EnterWriteLock(ETag={0})", etag);
			return;
		}
		try
		{
			ULS.SendTraceTag(1443599u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DocumentCacheItem.EnterWriteLock(ETag={0}): Timeout", etag);
		}
		finally
		{
			DocumentCache.Remove(key);
		}
		ULSEvent.eventVsrvTimeoutExceeded.Send();
		throw new TimeoutException();
	}

	public void ExitWriteLock()
	{
		rwlock.ExitWriteLock();
		ULS.SendTraceTag(1443600u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCacheItem.ExitWriteLock(ETag={0})", etag);
	}

	public void Dispose()
	{
		rwlock.Dispose();
	}
}
