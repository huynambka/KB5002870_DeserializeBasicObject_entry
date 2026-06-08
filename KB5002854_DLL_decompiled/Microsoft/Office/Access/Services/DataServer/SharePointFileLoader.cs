using System;
using System.IO;
using System.Threading;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SharePointFileLoader : FileLoader
{
	private static int s_lastSPFileLoaderId;

	private IExcelServerFileLoaderHost m_hostFileLoader;

	private int m_sharePointFileLoaderId = -1;

	internal override bool HasOpenItemPermission => m_hostFileLoader.HasOpenItemPermission;

	internal override bool HasPermissionsToSaveFile => m_hostFileLoader.HasPermissionsToSaveFile;

	internal override bool RequiresCheckOut => m_hostFileLoader.RequiresCheckOut;

	internal bool MustBeCheckedOutBeforeEditing => m_hostFileLoader.MustBeCheckedOutBeforeEditing;

	internal bool CheckedOutToLocalDrafts => m_hostFileLoader.CheckedOutToLocalDrafts;

	internal SharePointFileLoader()
	{
		m_sharePointFileLoaderId = Interlocked.Increment(ref s_lastSPFileLoaderId);
		ULS.SendTraceTag(79127u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.ctor: Initialized instance with Id: {0}", m_sharePointFileLoaderId);
		m_hostFileLoader = AccessServerSettings.Host.CreateFileLoader();
	}

	internal void Save(Stream stream)
	{
		Save(stream, null);
	}

	internal void Save(Stream stream, string lockId)
	{
		try
		{
			if (string.IsNullOrEmpty(lockId))
			{
				lockId = SessionOwnershipManager.OwnerIdToLockId(ExcelServerApp.Instance.EcsId);
			}
			m_hostFileLoader.Save(stream, UserPrincipal.CurrentPrincipal.Identity, lockId);
		}
		catch (HostFileException ex)
		{
			switch (ex.ExceptionType)
			{
			case HostFileException.HostFileExceptionType.SavingWorkbookAccessDenied:
				throw new FileSaveException(AccessServerMessageId.InternalError);
			case HostFileException.HostFileExceptionType.SavingWorkbookLockingFailure:
				throw new FileSaveException(AccessServerMessageId.InternalError);
			default:
				throw new FileSaveException(AccessServerMessageId.InternalError);
			}
		}
	}

	internal override void Init(Uri uri)
	{
		Init(uri, ManagedContext.Current.Request.RequestSiteId);
	}

	internal override void Init(Uri uri, Guid requestSiteId)
	{
		base.Init(uri);
		UserPrincipal currentPrincipal = UserPrincipal.CurrentPrincipal;
		try
		{
			m_hostFileLoader.Init(uri, requestSiteId, currentPrincipal.Identity, out var fileSize, out var versionId, out var clientWorkbookUri, out var workbookFileName, out var privacyUri, out var termsUri);
			base.Size = fileSize;
			base.VersionId = versionId;
			base.ClientWorkbookUri = clientWorkbookUri;
			base.WorkbookFileName = workbookFileName;
			base.PrivacyUri = privacyUri;
			base.TermsUri = termsUri;
		}
		catch (HostFileException e)
		{
			throw TranslateHostFileException(e);
		}
	}

	internal override Stream FetchStream()
	{
		try
		{
			return m_hostFileLoader.FetchStream(UserPrincipal.CurrentIdentity);
		}
		catch (HostFileException e)
		{
			throw TranslateHostFileException(e);
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_hostFileLoader != null)
			{
				m_hostFileLoader.Dispose();
				m_hostFileLoader = null;
			}
			ULS.SendTraceTag(79128u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.Dispose: Disposing instance with Id: {0}", m_sharePointFileLoaderId);
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private Exception TranslateHostFileException(Exception e)
	{
		return new FileOpenException(AccessServerMessageId.InternalError, base.Uri, e, ULSEvent.eventAccSrvFailedToLoadWorkbook_AccessDenied_sss);
	}
}
