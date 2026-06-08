using System;
using System.IO;
using System.Security.Principal;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class FileLoader : MandatoryDisposeObject
{
	private string m_cachedVersionId = string.Empty;

	private string m_versionId = string.Empty;

	private string m_clientWorkbookUri = string.Empty;

	private string m_privacyUri = string.Empty;

	private string m_termsUri = string.Empty;

	private string m_workbookFileName = string.Empty;

	private Uri m_uri;

	private long m_size;

	private FileAccessMethod m_fileAccessMethod;

	private ITrustedLocation m_trustedLocationSettings;

	internal virtual bool HasOpenItemPermission => true;

	internal virtual bool HasPermissionsToSaveFile => true;

	internal virtual bool RequiresCheckOut => false;

	internal Uri Uri => m_uri;

	internal string CachedVersionId
	{
		get
		{
			return m_cachedVersionId;
		}
		set
		{
			m_cachedVersionId = value;
		}
	}

	internal bool HasNewVersion => !string.Equals(VersionId, CachedVersionId, StringComparison.Ordinal);

	internal FileAccessMethod FileAccessMethod
	{
		get
		{
			return m_fileAccessMethod;
		}
		set
		{
			m_fileAccessMethod = value;
		}
	}

	internal ITrustedLocation TrustedLocationSettings
	{
		get
		{
			return m_trustedLocationSettings;
		}
		set
		{
			m_trustedLocationSettings = value;
		}
	}

	protected internal string VersionId
	{
		get
		{
			return m_versionId;
		}
		set
		{
			m_versionId = value;
		}
	}

	protected internal string ClientWorkbookUri
	{
		get
		{
			return m_clientWorkbookUri;
		}
		set
		{
			m_clientWorkbookUri = value;
		}
	}

	protected internal string PrivacyUri
	{
		get
		{
			return m_privacyUri;
		}
		set
		{
			m_privacyUri = value;
		}
	}

	protected internal string TermsUri
	{
		get
		{
			return m_termsUri;
		}
		set
		{
			m_termsUri = value;
		}
	}

	protected internal string WorkbookFileName
	{
		get
		{
			return m_workbookFileName;
		}
		set
		{
			m_workbookFileName = value;
		}
	}

	protected internal long Size
	{
		get
		{
			return m_size;
		}
		set
		{
			m_size = value;
		}
	}

	internal static FileLoader CreateFromTrustedLocationAndInit(Uri uri, ITrustedLocation trustedLocationSettings, Guid requestSiteId)
	{
		FileLoader fileLoader = null;
		try
		{
			ExceptionHelper.VerifyArgumentNonNull(uri, "uri");
			fileLoader = new SharePointFileLoader();
			fileLoader.Init(uri, requestSiteId);
			fileLoader.TrustedLocationSettings = trustedLocationSettings;
			return fileLoader;
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			if (fileLoader != null)
			{
				fileLoader.Dispose();
				fileLoader = null;
			}
			throw;
		}
	}

	internal abstract Stream FetchStream();

	internal virtual void Init(Uri uri)
	{
		ExceptionHelper.VerifyArgumentNonNull(uri, "uri");
		m_uri = uri;
	}

	internal virtual void Init(Uri uri, Guid requestSiteId)
	{
		Init(uri);
	}

	internal virtual void AuditOpen()
	{
	}

	internal virtual void AuditAutoSave(IIdentity[] users)
	{
	}
}
