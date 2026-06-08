using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC1 RID: 11457
	[Serializable]
	internal class Role
	{
		// Token: 0x17009100 RID: 37120
		// (get) Token: 0x0601BC88 RID: 113800 RVA: 0x0097319D File Offset: 0x0097139D
		public string Name
		{
			get
			{
				return this.m_roleName;
			}
		}

		// Token: 0x17009101 RID: 37121
		// (get) Token: 0x0601BC89 RID: 113801 RVA: 0x009731A5 File Offset: 0x009713A5
		// (set) Token: 0x0601BC8A RID: 113802 RVA: 0x009731AD File Offset: 0x009713AD
		public StringBuilder Permission
		{
			get
			{
				return this.m_rolePermission;
			}
			set
			{
				this.m_rolePermission = value;
			}
		}

		// Token: 0x0601BC8B RID: 113803 RVA: 0x009731B6 File Offset: 0x009713B6
		public Role(string role, StringBuilder rolePermission)
		{
			this.m_roleName = role;
			this.m_rolePermission = rolePermission;
		}

		// Token: 0x0601BC8C RID: 113804 RVA: 0x009731CC File Offset: 0x009713CC
		public bool AddPermission(StringBuilder newPermission)
		{
			if (this.Permission != null && newPermission != null && newPermission.Length != 0)
			{
				this.Permission.Append(newPermission.ToString());
				return true;
			}
			return false;
		}

		// Token: 0x0601BC8D RID: 113805 RVA: 0x009731F6 File Offset: 0x009713F6
		public bool AddPermission(string newPermission)
		{
			if (this.Permission != null && newPermission != null && newPermission.Length != 0)
			{
				this.Permission.Append(newPermission);
				return true;
			}
			return false;
		}

		// Token: 0x0601BC8E RID: 113806 RVA: 0x0097321B File Offset: 0x0097141B
		public bool GenerateSql(TextWriter tw)
		{
			if (this.Permission != null)
			{
				tw.WriteLine(this.Permission);
				tw.WriteLine("GO");
				return true;
			}
			return false;
		}

		// Token: 0x04017466 RID: 95334
		private string m_roleName;

		// Token: 0x04017467 RID: 95335
		private StringBuilder m_rolePermission;
	}
}
