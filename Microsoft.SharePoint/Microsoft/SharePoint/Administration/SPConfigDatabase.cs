using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A1 RID: 1953
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPConfigDatabase
	{
		// Token: 0x06004BE2 RID: 19426 RVA: 0x0024DAA8 File Offset: 0x0024BCA8
		internal SPConfigDatabase(string server, string dbname, bool bNtAuth, string username, string password, Version version)
		{
			this.m_strServer = server;
			this.m_strDBName = dbname;
			this.m_strUserName = username;
			this.m_strPassword = password;
			this.m_Version = version;
			this.m_bNtAuth = bNtAuth;
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06004BE3 RID: 19427 RVA: 0x0024DADD File Offset: 0x0024BCDD
		public string Server
		{
			get
			{
				return this.m_strServer;
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06004BE4 RID: 19428 RVA: 0x0024DAE5 File Offset: 0x0024BCE5
		public string Name
		{
			get
			{
				return this.m_strDBName;
			}
		}

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x06004BE5 RID: 19429 RVA: 0x0024DAED File Offset: 0x0024BCED
		public bool WindowsAuthentication
		{
			get
			{
				return this.m_bNtAuth;
			}
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06004BE6 RID: 19430 RVA: 0x0024DAF5 File Offset: 0x0024BCF5
		public string UserName
		{
			get
			{
				return this.m_strUserName;
			}
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06004BE7 RID: 19431 RVA: 0x0024DAFD File Offset: 0x0024BCFD
		internal string Password
		{
			get
			{
				return this.m_strPassword;
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06004BE8 RID: 19432 RVA: 0x0024DB05 File Offset: 0x0024BD05
		public Version Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x04002EE1 RID: 12001
		private string m_strServer;

		// Token: 0x04002EE2 RID: 12002
		private string m_strDBName;

		// Token: 0x04002EE3 RID: 12003
		private bool m_bNtAuth;

		// Token: 0x04002EE4 RID: 12004
		private string m_strUserName;

		// Token: 0x04002EE5 RID: 12005
		private string m_strPassword;

		// Token: 0x04002EE6 RID: 12006
		private Version m_Version;
	}
}
