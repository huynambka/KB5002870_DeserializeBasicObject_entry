using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExtendedStatus
{
	private const string IsCompleteProperty = "complete";

	private const string IsSuccessProperty = "success";

	private const string HeartbeatProperty = "heartbeatticks";

	private const string PercentCompleteProperty = "percentcomplete";

	private const string ErrorDescriptionProperty = "errordescription";

	private const string UserDefinedErrorCodeProperty = "userdefinederrorcode";

	private const string StackTraceProperty = "stacktrace";

	private SmartXmlNode m_Root;

	private PortalSite m_PortalSite;

	public bool IsComplete
	{
		get
		{
			return (bool)m_Root.Attributes["complete"].GetValue(typeof(bool), false);
		}
		set
		{
			m_Root.Attributes["complete"].SetValue(value);
			m_PortalSite.MakeDirty();
		}
	}

	public bool IsSuccess
	{
		get
		{
			return (bool)m_Root.Attributes["success"].GetValue(typeof(bool), false);
		}
		set
		{
			m_Root.Attributes["success"].SetValue(value);
			m_PortalSite.MakeDirty();
		}
	}

	public int PercentComplete
	{
		get
		{
			return (int)m_Root.Attributes["percentcomplete"].GetValue(typeof(int), -1);
		}
		set
		{
			m_Root.Attributes["percentcomplete"].SetValue(value);
			m_PortalSite.MakeDirty();
		}
	}

	public long Heartbeat
	{
		get
		{
			return (long)m_Root.Attributes["heartbeatticks"].GetValue(typeof(long), 0L);
		}
		set
		{
			m_Root.Attributes["heartbeatticks"].SetValue(value);
			m_PortalSite.MakeDirty();
		}
	}

	public long UserDefinedErrorCode
	{
		get
		{
			return (long)m_Root.Attributes["userdefinederrorcode"].GetValue(typeof(long), 0L);
		}
		set
		{
			m_Root.Attributes["userdefinederrorcode"].SetValue(value);
			m_PortalSite.MakeDirty();
		}
	}

	public string ErrorDescription
	{
		get
		{
			return (string)m_Root["errordescription"].GetValue(typeof(string), "");
		}
		set
		{
			m_Root["errordescription"].Value = value;
			m_PortalSite.MakeDirty();
		}
	}

	internal string StackTrace
	{
		get
		{
			return (string)m_Root["stacktrace"].GetValue(typeof(string), "");
		}
		set
		{
			m_Root["stacktrace"].Value = value;
			m_PortalSite.MakeDirty();
		}
	}

	internal ExtendedStatus(SmartXmlNode root, PortalSite site)
	{
		if (root == null)
		{
			throw new ArgumentNullException("root");
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_Root = root;
		m_PortalSite = site;
	}

	public void Clear()
	{
		m_Root.Remove();
		m_PortalSite.MakeDirty();
	}
}
