using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C8F RID: 3215
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPVssComponentDefinition
	{
		// Token: 0x06008A24 RID: 35364 RVA: 0x003D1DE7 File Offset: 0x003CFFE7
		public SPVssComponentDefinition(Guid id, string server, string path, string name, string description)
		{
			this.m_id = id;
			this.m_name = name;
			this.m_path = path;
			this.m_server = server;
			this.m_desc = description;
			this.m_dependencyPath = string.Empty;
		}

		// Token: 0x06008A25 RID: 35365 RVA: 0x003D1E1F File Offset: 0x003D001F
		public SPVssComponentDefinition(Guid id, string server, string path, string name, string description, string dependencyPath)
		{
			this.m_id = id;
			this.m_name = name;
			this.m_path = path;
			this.m_server = server;
			this.m_desc = description;
			this.m_dependencyPath = dependencyPath;
		}

		// Token: 0x17002944 RID: 10564
		// (get) Token: 0x06008A26 RID: 35366 RVA: 0x003D1E54 File Offset: 0x003D0054
		public virtual Guid WriterId
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17002945 RID: 10565
		// (get) Token: 0x06008A27 RID: 35367 RVA: 0x003D1E5C File Offset: 0x003D005C
		public virtual string ServerName
		{
			get
			{
				return this.m_server;
			}
		}

		// Token: 0x17002946 RID: 10566
		// (get) Token: 0x06008A28 RID: 35368 RVA: 0x003D1E64 File Offset: 0x003D0064
		public virtual string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x17002947 RID: 10567
		// (get) Token: 0x06008A29 RID: 35369 RVA: 0x003D1E6C File Offset: 0x003D006C
		public string ComponentName
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17002948 RID: 10568
		// (get) Token: 0x06008A2A RID: 35370 RVA: 0x003D1E74 File Offset: 0x003D0074
		public virtual string Description
		{
			get
			{
				return this.m_desc;
			}
		}

		// Token: 0x17002949 RID: 10569
		// (get) Token: 0x06008A2B RID: 35371 RVA: 0x003D1E7C File Offset: 0x003D007C
		public virtual string DependencyPath
		{
			get
			{
				return this.m_dependencyPath;
			}
		}

		// Token: 0x04004DAA RID: 19882
		private Guid m_id;

		// Token: 0x04004DAB RID: 19883
		private string m_name;

		// Token: 0x04004DAC RID: 19884
		private string m_path;

		// Token: 0x04004DAD RID: 19885
		private string m_desc;

		// Token: 0x04004DAE RID: 19886
		private string m_server;

		// Token: 0x04004DAF RID: 19887
		private string m_dependencyPath;
	}
}
