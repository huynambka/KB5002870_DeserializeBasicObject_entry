using System;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class GetBaseWorkbookAsyncArgs : AsyncArgsWithCallback<GetBaseWorkbookAsyncArgs>
{
	private bool m_openItemPermission;

	private bool m_hasPermissionsToSaveFile;

	private bool m_requiresCheckOut;

	private string m_clientWorkbookUri;

	private string m_privacyUri;

	private string m_termsUri;

	internal bool HasOpenItemPermission
	{
		get
		{
			return m_openItemPermission;
		}
		set
		{
			m_hasPermissionsToSaveFile = value;
		}
	}

	internal bool HasPermissionsToSaveFile
	{
		get
		{
			return m_hasPermissionsToSaveFile;
		}
		set
		{
			m_hasPermissionsToSaveFile = value;
		}
	}

	internal bool RequiresCheckOut
	{
		get
		{
			return m_requiresCheckOut;
		}
		set
		{
			m_requiresCheckOut = value;
		}
	}

	internal string ClientWorkbookUri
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

	internal string PrivacyUri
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

	internal string TermUri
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

	internal override Exception Exception
	{
		get
		{
			return new InvalidOperationException("BaseWorkbookWrapper is not supported on Ads.");
		}
		set
		{
			base.Exception = value;
		}
	}

	internal GetBaseWorkbookAsyncArgs()
	{
		m_openItemPermission = true;
		m_hasPermissionsToSaveFile = false;
		m_clientWorkbookUri = string.Empty;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
