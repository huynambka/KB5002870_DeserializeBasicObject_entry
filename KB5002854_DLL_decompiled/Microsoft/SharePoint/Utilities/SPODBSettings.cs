using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.Utilities;

[Guid("77E3E502-AC8B-421D-9C96-1D555A1B5E3A")]
public class SPODBSettings : SPPersistedObject
{
	private const string ODBClientBlockedErrorMsg = "UserAgentBanned";

	private const int ODBClientBlockedErrorCode = 400;

	[Persisted]
	private SPClientVersionBlockingSettings m_clientVersionBlockingSettings = new SPClientVersionBlockingSettings();

	public SPClientVersionBlockingSettings ClientVersionBlockingSettings
	{
		get
		{
			if (m_clientVersionBlockingSettings == null)
			{
				return null;
			}
			return m_clientVersionBlockingSettings;
		}
	}

	public static SPODBSettings Current
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current == null)
			{
				throw new ArgumentNullException("SPContext");
			}
			SPSite site = current.Site;
			SPWebApplication webApplication = site.WebApplication;
			return webApplication.ODBSettings;
		}
	}

	public SPODBSettings()
	{
	}

	public SPODBSettings(SPWebApplication parent)
		: base(string.Empty, parent)
	{
	}

	internal void CheckCurrentClientVersion()
	{
		if (m_clientVersionBlockingSettings != null && m_clientVersionBlockingSettings.IsCurrentClientBlockedByRules())
		{
			SoapServerException.ThrowSoapException("UserAgentBanned", 400);
		}
	}
}
