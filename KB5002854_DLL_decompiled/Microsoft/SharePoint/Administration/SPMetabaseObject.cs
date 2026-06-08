using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPMetabaseObject : IDisposable
{
	private SPMetabaseObject m_Parent;

	private string m_Path;

	private bool m_ParentIsDisposable = true;

	private ServerManager m_ServerManager;

	private bool m_Disposed;

	internal static readonly string s_W3SVC = "IIS://localhost/w3svc";

	internal static readonly string s_MimeMap = "IIS://localhost/mimemap";

	internal static readonly string s_SmtpSvc = "IIS://localhost/smtpsvc";

	public virtual bool Exists => false;

	public virtual string Name => string.Empty;

	internal string Path => RelativePath;

	internal string MetabasePath
	{
		get
		{
			if (m_Parent == null)
			{
				return m_Path;
			}
			if (m_Path == "/")
			{
				return m_Parent.MetabasePath;
			}
			return m_Parent.MetabasePath + "/" + m_Path.Trim('/');
		}
	}

	protected string RelativePath => m_Path;

	protected abstract string SchemaClassName { get; }

	public ServerManager CurrentServerManager => m_ServerManager;

	protected internal bool ParentIsDisposable
	{
		get
		{
			return m_ParentIsDisposable;
		}
		set
		{
			m_ParentIsDisposable = value;
		}
	}

	protected SPMetabaseObject(SPMetabaseObject parent, string path)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		m_Parent = parent;
		m_Path = path;
		m_ServerManager = new ServerManager();
	}

	public virtual void Provision()
	{
		if (!Exists)
		{
			CurrentServerManager.CommitChanges();
		}
	}

	public virtual void Update()
	{
		m_ServerManager.CommitChanges();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Dispose()
	{
		if (!m_Disposed)
		{
			m_Disposed = true;
			m_ServerManager.Dispose();
			if (m_ParentIsDisposable)
			{
				m_Parent.Dispose();
			}
		}
	}
}
