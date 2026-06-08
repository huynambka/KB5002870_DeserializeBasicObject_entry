using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000907 RID: 2311
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPMetabaseObject : IDisposable
	{
		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x06005FE3 RID: 24547 RVA: 0x002D8EE3 File Offset: 0x002D70E3
		public virtual bool Exists
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x06005FE4 RID: 24548 RVA: 0x002D8EE6 File Offset: 0x002D70E6
		public virtual string Name
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x06005FE5 RID: 24549 RVA: 0x002D8EED File Offset: 0x002D70ED
		internal string Path
		{
			get
			{
				return this.RelativePath;
			}
		}

		// Token: 0x17001ADF RID: 6879
		// (get) Token: 0x06005FE6 RID: 24550 RVA: 0x002D8EF8 File Offset: 0x002D70F8
		internal string MetabasePath
		{
			get
			{
				if (this.m_Parent == null)
				{
					return this.m_Path;
				}
				if (this.m_Path == "/")
				{
					return this.m_Parent.MetabasePath;
				}
				return this.m_Parent.MetabasePath + "/" + this.m_Path.Trim(new char[] { '/' });
			}
		}

		// Token: 0x17001AE0 RID: 6880
		// (get) Token: 0x06005FE7 RID: 24551 RVA: 0x002D8F5F File Offset: 0x002D715F
		protected string RelativePath
		{
			get
			{
				return this.m_Path;
			}
		}

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x06005FE8 RID: 24552
		protected abstract string SchemaClassName { get; }

		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x06005FE9 RID: 24553 RVA: 0x002D8F67 File Offset: 0x002D7167
		public ServerManager CurrentServerManager
		{
			get
			{
				return this.m_ServerManager;
			}
		}

		// Token: 0x17001AE3 RID: 6883
		// (get) Token: 0x06005FEA RID: 24554 RVA: 0x002D8F6F File Offset: 0x002D716F
		// (set) Token: 0x06005FEB RID: 24555 RVA: 0x002D8F77 File Offset: 0x002D7177
		protected internal bool ParentIsDisposable
		{
			get
			{
				return this.m_ParentIsDisposable;
			}
			set
			{
				this.m_ParentIsDisposable = value;
			}
		}

		// Token: 0x06005FEC RID: 24556 RVA: 0x002D8F80 File Offset: 0x002D7180
		protected SPMetabaseObject(SPMetabaseObject parent, string path)
		{
			this.m_Parent = parent;
			this.m_Path = path;
			this.m_ServerManager = new ServerManager();
		}

		// Token: 0x06005FED RID: 24557 RVA: 0x002D8FA8 File Offset: 0x002D71A8
		public virtual void Provision()
		{
			if (this.Exists)
			{
				return;
			}
			this.CurrentServerManager.CommitChanges();
		}

		// Token: 0x06005FEE RID: 24558 RVA: 0x002D8FBE File Offset: 0x002D71BE
		public virtual void Update()
		{
			this.m_ServerManager.CommitChanges();
		}

		// Token: 0x06005FEF RID: 24559 RVA: 0x002D8FCB File Offset: 0x002D71CB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Dispose()
		{
			if (!this.m_Disposed)
			{
				this.m_Disposed = true;
				this.m_ServerManager.Dispose();
				if (this.m_ParentIsDisposable)
				{
					this.m_Parent.Dispose();
				}
			}
		}

		// Token: 0x04003994 RID: 14740
		private SPMetabaseObject m_Parent;

		// Token: 0x04003995 RID: 14741
		private string m_Path;

		// Token: 0x04003996 RID: 14742
		private bool m_ParentIsDisposable = true;

		// Token: 0x04003997 RID: 14743
		private ServerManager m_ServerManager;

		// Token: 0x04003998 RID: 14744
		private bool m_Disposed;

		// Token: 0x04003999 RID: 14745
		internal static readonly string s_W3SVC = "IIS://localhost/w3svc";

		// Token: 0x0400399A RID: 14746
		internal static readonly string s_MimeMap = "IIS://localhost/mimemap";

		// Token: 0x0400399B RID: 14747
		internal static readonly string s_SmtpSvc = "IIS://localhost/smtpsvc";
	}
}
