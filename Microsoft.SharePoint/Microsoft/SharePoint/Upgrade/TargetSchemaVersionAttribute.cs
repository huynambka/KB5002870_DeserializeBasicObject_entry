using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003041 RID: 12353
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TargetSchemaVersionAttribute : Attribute, IComparable
	{
		// Token: 0x170099BF RID: 39359
		// (get) Token: 0x0601DE7C RID: 122492 RVA: 0x00A52079 File Offset: 0x00A50279
		// (set) Token: 0x0601DE7D RID: 122493 RVA: 0x00A52081 File Offset: 0x00A50281
		public bool BreaksSerialization { get; set; }

		// Token: 0x170099C0 RID: 39360
		// (get) Token: 0x0601DE7E RID: 122494 RVA: 0x00A5208A File Offset: 0x00A5028A
		public Version TargetSchemaVersion
		{
			get
			{
				return this.m_verSchema;
			}
		}

		// Token: 0x170099C1 RID: 39361
		// (get) Token: 0x0601DE7F RID: 122495 RVA: 0x00A52092 File Offset: 0x00A50292
		// (set) Token: 0x0601DE80 RID: 122496 RVA: 0x00A5209F File Offset: 0x00A5029F
		public string Schema
		{
			get
			{
				return this.m_verSchema.ToString();
			}
			set
			{
				this.m_verSchema = new Version(value);
			}
		}

		// Token: 0x170099C2 RID: 39362
		// (get) Token: 0x0601DE81 RID: 122497 RVA: 0x00A520AD File Offset: 0x00A502AD
		internal Version FromBuildVersion
		{
			get
			{
				if (this.m_verFromBuild == null && this.FromBuild != null)
				{
					this.m_verFromBuild = new Version(this.FromBuild);
				}
				return this.m_verFromBuild;
			}
		}

		// Token: 0x170099C3 RID: 39363
		// (get) Token: 0x0601DE82 RID: 122498 RVA: 0x00A520DC File Offset: 0x00A502DC
		internal Version ToBuildVersion
		{
			get
			{
				if (this.m_verToBuild == null && this.ToBuild != null)
				{
					this.m_verToBuild = new Version(this.ToBuild);
				}
				return this.m_verToBuild;
			}
		}

		// Token: 0x170099C4 RID: 39364
		// (get) Token: 0x0601DE83 RID: 122499 RVA: 0x00A5210B File Offset: 0x00A5030B
		// (set) Token: 0x0601DE84 RID: 122500 RVA: 0x00A52113 File Offset: 0x00A50313
		public string FromBuild
		{
			get
			{
				return this.m_strFromBuild;
			}
			set
			{
				this.m_strFromBuild = value;
			}
		}

		// Token: 0x170099C5 RID: 39365
		// (get) Token: 0x0601DE85 RID: 122501 RVA: 0x00A5211C File Offset: 0x00A5031C
		// (set) Token: 0x0601DE86 RID: 122502 RVA: 0x00A52124 File Offset: 0x00A50324
		public string ToBuild
		{
			get
			{
				return this.m_strToBuild;
			}
			set
			{
				this.m_strToBuild = value;
			}
		}

		// Token: 0x0601DE87 RID: 122503 RVA: 0x00A5212D File Offset: 0x00A5032D
		public TargetSchemaVersionAttribute(string version)
		{
			this.m_verSchema = new Version(version);
		}

		// Token: 0x0601DE88 RID: 122504 RVA: 0x00A52141 File Offset: 0x00A50341
		internal TargetSchemaVersionAttribute()
		{
		}

		// Token: 0x0601DE89 RID: 122505 RVA: 0x00A5214C File Offset: 0x00A5034C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (typeof(TargetSchemaVersionAttribute).IsAssignableFrom(obj.GetType()))
			{
				TargetSchemaVersionAttribute targetSchemaVersionAttribute = (TargetSchemaVersionAttribute)obj;
				return this.TargetSchemaVersion.CompareTo(targetSchemaVersionAttribute.TargetSchemaVersion);
			}
			return this.TargetSchemaVersion.CompareTo(obj);
		}

		// Token: 0x0601DE8A RID: 122506 RVA: 0x00A521A3 File Offset: 0x00A503A3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			return obj is TargetSchemaVersionAttribute && this.CompareTo(obj) == 0;
		}

		// Token: 0x0601DE8B RID: 122507 RVA: 0x00A521B9 File Offset: 0x00A503B9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.TargetSchemaVersion.GetHashCode();
		}

		// Token: 0x0601DE8C RID: 122508 RVA: 0x00A521C6 File Offset: 0x00A503C6
		public static bool operator <(TargetSchemaVersionAttribute v1, TargetSchemaVersionAttribute v2)
		{
			return v1.CompareTo(v2) < 0;
		}

		// Token: 0x0601DE8D RID: 122509 RVA: 0x00A521D2 File Offset: 0x00A503D2
		public static bool operator >(TargetSchemaVersionAttribute v1, TargetSchemaVersionAttribute v2)
		{
			return v1.CompareTo(v2) > 0;
		}

		// Token: 0x0401902D RID: 102445
		private string m_strFromBuild;

		// Token: 0x0401902E RID: 102446
		private string m_strToBuild;

		// Token: 0x0401902F RID: 102447
		private Version m_verSchema;

		// Token: 0x04019030 RID: 102448
		private Version m_verFromBuild;

		// Token: 0x04019031 RID: 102449
		private Version m_verToBuild;
	}
}
