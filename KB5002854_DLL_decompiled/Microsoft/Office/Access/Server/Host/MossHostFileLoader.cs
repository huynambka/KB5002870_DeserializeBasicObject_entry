using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server.Host;

internal sealed class MossHostFileLoader : IExcelServerFileLoaderHost, IDisposable
{
	private SPFile m_file;

	private int m_fileVersion;

	private string m_lastModifiedTime;

	private SPSite m_site;

	private SPWeb m_web;

	private SPAudit m_auditContext;

	private int m_managedThreadId;

	private Guid m_requestSiteId;

	private Uri m_uri;

	private bool m_hasOpenItemsPermission;

	private bool m_hasEditListItemsPermission;

	private bool m_hasClientIntegrationPermission;

	private bool m_mustBeCheckedOutBeforeEditing;

	private bool m_requiresCheckOut;

	private bool m_checkedOutToLocalDrafts;

	private bool m_disposed;

	public bool HasOpenItemPermission => m_hasOpenItemsPermission;

	public bool HasPermissionsToSaveFile
	{
		get
		{
			if (!m_hasOpenItemsPermission)
			{
				ULS.SendTraceTag(5276867u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLoader.HasPermissionsToSaveFile: No OpenItems permissions to {0}", m_uri.OriginalString);
				return false;
			}
			if (!m_hasEditListItemsPermission)
			{
				ULS.SendTraceTag(5276868u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLoader.HasPermissionsToSaveFile: No EditListItems permissions to {0}", m_uri.OriginalString);
				return false;
			}
			return true;
		}
	}

	public string CheckedOutBy => ((object)m_file.CheckedOutByUser).ToString();

	public bool MustBeCheckedOutBeforeEditing => m_mustBeCheckedOutBeforeEditing;

	public bool RequiresCheckOut => m_requiresCheckOut;

	public bool CheckedOutToLocalDrafts => m_checkedOutToLocalDrafts;

	private bool HasClientIntegrationPermission => m_hasClientIntegrationPermission;

	private Uri Uri => m_uri;

	private SPFile File
	{
		get
		{
			return m_file;
		}
		set
		{
			m_file = value;
		}
	}

	private int FileVersion
	{
		get
		{
			return m_fileVersion;
		}
		set
		{
			m_fileVersion = value;
		}
	}

	private string LastTimeModified
	{
		get
		{
			return m_lastModifiedTime;
		}
		set
		{
			m_lastModifiedTime = value;
		}
	}

	private SPAudit AuditContext => m_auditContext;

	public void Dispose()
	{
		if (!m_disposed)
		{
			VerifyThread();
			if (m_web != null)
			{
				m_web.Dispose();
				m_web = null;
			}
			if (m_site != null)
			{
				m_site.Dispose();
				m_site = null;
			}
		}
		m_disposed = true;
		GC.SuppressFinalize(this);
	}

	public void Init(Uri uri, Guid requestSiteId, IIdentity currentIdentity, out long fileSize, out string versionId, out string clientWorkbookUri, out string workbookFileName, out string privacyUri, out string termsUri)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		m_uri = uri;
		m_managedThreadId = Thread.CurrentThread.ManagedThreadId;
		m_requestSiteId = requestSiteId;
		if (!MossHostHelperMethods.TryExecuteWithUserContext(currentIdentity, CheckForPermissions))
		{
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, "Failed to impersonate user: " + currentIdentity.Name);
		}
		if (HasOpenItemPermission)
		{
			ULS.SendTraceTag(5276870u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.CheckBrowseAndViewPermission: user {0} has OpenItems permission to file {1}", currentIdentity.Name, Uri.OriginalString);
		}
		else
		{
			try
			{
				try
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							File = GetSPFile(null);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				catch (Win32Exception ex)
				{
					ULS.SendTraceTag(5276871u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SharePointFileLoader.Init(): Process impersonation failed. Exception: {0}", ex);
					throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, "Failed to impersonate process:" + WindowsIdentity.GetCurrent().Name);
				}
			}
			catch (HostFileException)
			{
				ULSEvent.eventAccSrv14ProcessIdentityCantRetrieveFile_s.Send(WindowsIdentity.GetCurrent().Name);
				throw;
			}
		}
		versionId = LastTimeModified;
		fileSize = m_file.Length;
		clientWorkbookUri = (HasClientIntegrationPermission ? uri.OriginalString : string.Empty);
		privacyUri = string.Empty;
		termsUri = string.Empty;
		workbookFileName = HelperMethods.GetFileName(uri);
	}

	public void AuditOpen()
	{
	}

	public void AuditAutoSave(IIdentity[] users)
	{
	}

	public Stream FetchStream(IIdentity currentIdentity)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		VerifyThread();
		if (HasOpenItemPermission)
		{
			AuditOpen();
			if (!(currentIdentity is WindowsIdentity windowsIdentity))
			{
				return FetchStreamInternal();
			}
			Stream stream = null;
			if (!Credentials.TryExecuteImpersonated(windowsIdentity, delegate
			{
				stream = FetchStreamInternal();
			}))
			{
				throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, "Failed to impersonate user:" + windowsIdentity.Name);
			}
			return stream;
		}
		CodeToRunElevated val = null;
		AuditOpen();
		Stream stream2 = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					stream2 = FetchStreamInternal();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Win32Exception ex)
		{
			ULS.SendTraceTag(5276880u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SharePointFileLoader.FetchStream(): Process impersonation failed. Exception: {0}", ex);
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, "Failed to impersonate process:" + WindowsIdentity.GetCurrent().Name);
		}
		return stream2;
	}

	public void Save(Stream stream, IIdentity currentIdentity, string sessionOwnershipLockId)
	{
		VerifyThread();
		if (!HasPermissionsToSaveFile)
		{
			throw new HostFileException(HostFileException.HostFileExceptionType.SavingWorkbookAccessDenied);
		}
		if (!(currentIdentity is WindowsIdentity windowsIdentity))
		{
			SaveInternal(stream, sessionOwnershipLockId);
		}
		else if (!Credentials.TryExecuteImpersonated(windowsIdentity, delegate
		{
			SaveInternal(stream, sessionOwnershipLockId);
		}))
		{
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileSaveError, "Failed to impersonate user:" + windowsIdentity.Name);
		}
	}

	private void SaveInternal(Stream stream, string sessionOwnershipLockId)
	{
		//IL_0111: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ExcelServerRegionalSettings current = ExcelServerRegionalSettings.Current.Clone();
		try
		{
			if ((int)m_file.LockType == 1)
			{
				ULS.SendTraceTag(5276882u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLoader.SaveInternal: About to call SPFile.SaveBinary on a document that is shared lock, with sessionOwnershipLockId: {0}", sessionOwnershipLockId);
				string text = default(string);
				m_file.SaveBinary(stream, false, false, (string)null, sessionOwnershipLockId, (Stream)null, ref text);
				return;
			}
			if ((int)m_file.LockType == 0)
			{
				ULS.SendTraceTag(5276883u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLoader.SaveInternal: About to call SPFile.SaveBinary on a document that is exclusively locked: {0}", sessionOwnershipLockId);
				if (!string.Equals(m_file.LockId, sessionOwnershipLockId, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(5276884u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostFileLoader.SaveInternal: The current lockid on the file doesn't match the excpected lockid. file.LockId: {0}, file.LockedBy: {1}, sessionOwnershipLockId: {2}", m_file.LockId, m_file.LockedByUser, sessionOwnershipLockId);
					throw new HostFileException(HostFileException.HostFileExceptionType.SavingWorkbookLockingFailure, "MossHostFileLoader.SaveInternal: File locked by a different lock id. Bail.");
				}
				m_file.SaveBinary(stream);
				return;
			}
			throw new HostFileException(HostFileException.HostFileExceptionType.SavingWorkbookLockingFailure, "MossHostFileLoader.SaveInternal: Not supported. Save on the server can only be to a document that is either shared locked or exclusively locked");
		}
		catch (HostFileException)
		{
			throw;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SPFileLockException ex3)
		{
			SPFileLockException ex4 = ex3;
			ULS.SendTraceTag(5276886u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLoader.SaveInternal: Caught an SPFileLockException. Type: {0}, Exception: {1}", ex4.Type, ex4);
			throw new HostFileException(HostFileException.HostFileExceptionType.SavingWorkbookLockingFailure);
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(5276887u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLoader.SaveInternal: Sharepoint threw a handled exception - turning it into a File Save exception. Exception is: {0}", ex5);
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileSaveError);
		}
		finally
		{
			ExcelServerRegionalSettings.Current = current;
		}
	}

	private SPFile GetSPFile(IClaimsIdentity claimsIdentity)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		ExcelServerRegionalSettings current = ExcelServerRegionalSettings.Current.Clone();
		try
		{
			SPUrlZone zone = ((claimsIdentity == null) ? ((SPUrlZone)0) : MossHostHelperMethods.GetUserZone(claimsIdentity));
			string originalString = MossHostHelperMethods.RebaseUriToUserZone(Uri, zone).OriginalString;
			SPSecurity.CatchAccessDeniedException = false;
			m_site = SharePointHelperMethods.GetSite(originalString, claimsIdentity);
			MossHostHelperMethods.VerifySiteZone(m_site, zone);
			m_web = m_site.OpenWeb();
			m_web.BypassUseRemoteApis();
			m_web.AllowUnsafeUpdates = true;
			SPFile file = m_web.GetFile(originalString);
			if (!file.Exists)
			{
				try
				{
					_ = file.Properties;
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(5276888u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLoader.CheckBrowseAndViewPermission: UnauthorizedAccessException on file: {0}", file.Url);
					throw;
				}
				throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenNotFound);
			}
			if (file.IsIRMed)
			{
				throw new HostFileException(HostFileException.HostFileExceptionType.IRMedWorkbook);
			}
			if (file.InDocumentLibrary)
			{
				SPListItem item = file.Item;
				if (item == null)
				{
					ULS.SendTraceTag(5276889u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointFileLoader.GetSPFile: Failed to get the SPListItem object for file '{0}'", originalString);
					throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, "SPListItem");
				}
				_ = ((SPSecurableObject)item).EffectiveBasePermissions;
			}
			else
			{
				_ = ((SPSecurableObject)m_web).EffectiveBasePermissions;
			}
			_ = file.Properties;
			return file;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (HostFileException)
		{
			throw;
		}
		catch (UnauthorizedAccessException ex4)
		{
			ULS.SendTraceTag(5276890u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLoader.GetSPFile: Sharepoint threw a handled exception - turning it into a FileOpen exception. Exception is: {0}", ex4);
			throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenAccessDenied);
		}
		catch (FileNotFoundException ex5)
		{
			ULS.SendTraceTag(5276891u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.GetSPFile: Sharepoint threw a handled exception - turning it into a FileOpen exception. Exception is: {0}", ex5);
			throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenNotFound);
		}
		catch (Exception ex6)
		{
			if (ExceptionHelper.IsUnrecoverable(ex6))
			{
				throw;
			}
			ULS.SendTraceTag(5276892u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointFileLoader.GetSPFile: Sharepoint threw a handled exception - turning it into a FileOpen exception. Exception is: {0}", ex6);
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, ex6);
		}
		finally
		{
			ExcelServerRegionalSettings.Current = current;
		}
	}

	private void CheckBrowseAndViewPermission(SPFile file, IClaimsIdentity claimsIdentity)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		SPSecurableObject val = (SPSecurableObject)((!file.InDocumentLibrary) ? ((object)m_web) : ((object)file.Item));
		if (!val.DoesUserHavePermissions((SPBasePermissions)1))
		{
			ULS.SendTraceTag(5276893u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLoader.CheckBrowseAndViewPermission: No ViewListItems permissions on file: {0}", file.Url);
			throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenAccessDenied);
		}
		bool flag = val.DoesUserHavePermissions((SPBasePermissions)32);
		if (flag)
		{
			File = file;
		}
		FileVersion = file.UIVersion;
		LastTimeModified = file.TimeLastModified.ToString("U", CultureInfo.InvariantCulture);
		m_hasOpenItemsPermission = flag;
		m_hasEditListItemsPermission = val.DoesUserHavePermissions((SPBasePermissions)4) && !MossUserAdapterHelper.IsEditDisabled(claimsIdentity);
		m_hasClientIntegrationPermission = val.DoesUserHavePermissions((SPBasePermissions)68719476736L);
		if (file.InDocumentLibrary)
		{
			m_requiresCheckOut = file.Item.ParentList.ForceCheckout;
			if (m_requiresCheckOut && (int)file.CheckOutType == 2)
			{
				m_mustBeCheckedOutBeforeEditing = true;
			}
			if ((int)file.CheckOutType == 1)
			{
				m_checkedOutToLocalDrafts = true;
			}
		}
	}

	private void CheckForPermissions(IClaimsIdentity claimsIdentity)
	{
		//IL_0063: Expected O, but got Unknown
		SPFile sPFile = GetSPFile(claimsIdentity);
		CheckBrowseAndViewPermission(sPFile, claimsIdentity);
		if (!AccessServicesHost.AdsSettings.EcsSettings.AllowCrossWebAppAccess.Value)
		{
			bool flag = false;
			try
			{
				flag = m_requestSiteId == ExcelServerHost.SkipDomainValidation || SharePointHelperMethods.ValidateDomainCompatibility(m_requestSiteId, m_site, m_site.UserToken);
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(5276894u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.ValidateDomainCompatibility: Sharepoint threw an exception - turning it into a HostFileException exception. Exception is: {0}", ex3);
				throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, (Exception)(object)ex3);
			}
			catch (Exception ex4)
			{
				if (ExceptionHelper.IsUnrecoverable(ex4))
				{
					throw;
				}
				ULS.SendTraceTag(5276895u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.ValidateDomainCompatibility: An exception was caught - turning it into a HostFileException exception. Exception is: {0}", ex4);
				throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, ex4);
			}
			if (!flag)
			{
				throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenAccessDenied);
			}
		}
		if (sPFile.InDocumentLibrary)
		{
			m_auditContext = sPFile.Item.Audit;
		}
		else
		{
			m_auditContext = m_web.Audit;
		}
	}

	private Stream FetchStreamInternal()
	{
		ExcelServerRegionalSettings current = ExcelServerRegionalSettings.Current.Clone();
		try
		{
			int uIVersion = File.UIVersion;
			ULS.SendTraceTag(5276897u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLoader.FetchStreamInternal: Fetching version {0} from File.Versions collection. The latest version available is: {1}", FileVersion, uIVersion);
			if (uIVersion != FileVersion)
			{
				SPFileVersion versionFromID = File.Versions.GetVersionFromID(FileVersion);
				return versionFromID.OpenBinaryStream();
			}
			return File.OpenBinaryStream();
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(5276899u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.FetchStreamInternal: Sharepoint threw a handled exception - turning it into a FileOpen exception. Exception is: {0}", ex2);
			throw new HostFileException(HostFileException.HostFileExceptionType.FileOpenNotFound);
		}
		catch (Exception ex3)
		{
			if (ExceptionHelper.IsUnrecoverable(ex3))
			{
				throw;
			}
			ULS.SendTraceTag(5276928u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointFileLoader.FetchStreamInternal: Sharepoint threw a handled exception - turning it into a HostFileException exception. Exception is: {0}", ex3);
			throw new HostFileException(HostFileException.HostFileExceptionType.GenericFileOpenError, ex3);
		}
		finally
		{
			ExcelServerRegionalSettings.Current = current;
		}
	}

	private void VerifyThread()
	{
		if (!m_managedThreadId.Equals(Thread.CurrentThread.ManagedThreadId))
		{
			ULS.SendTraceTag(5276930u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SharePointFileLoader.VerifyThread: SP objects are used by different threads. Uri: {0}.", Uri);
		}
	}
}
