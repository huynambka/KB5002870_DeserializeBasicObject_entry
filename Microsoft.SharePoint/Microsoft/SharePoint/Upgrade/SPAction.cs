using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200305E RID: 12382
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPAction
	{
		// Token: 0x17009A16 RID: 39446
		// (get) Token: 0x0601DF39 RID: 122681 RVA: 0x00A5705F File Offset: 0x00A5525F
		internal TargetSchemaVersionAttribute VersionAttribute
		{
			get
			{
				if (this.m_verAttribute == null)
				{
					this.m_verAttribute = SPUtility.GetAttribute(this.Type, typeof(TargetSchemaVersionAttribute), true) as TargetSchemaVersionAttribute;
				}
				return this.m_verAttribute;
			}
		}

		// Token: 0x17009A17 RID: 39447
		// (get) Token: 0x0601DF3A RID: 122682 RVA: 0x00A57090 File Offset: 0x00A55290
		protected SPManager Manager
		{
			get
			{
				return SPManager.Instance;
			}
		}

		// Token: 0x17009A18 RID: 39448
		// (get) Token: 0x0601DF3B RID: 122683 RVA: 0x00A57097 File Offset: 0x00A55297
		protected SPSequence SPSequence
		{
			get
			{
				return this.m_sequence;
			}
		}

		// Token: 0x17009A19 RID: 39449
		// (get) Token: 0x0601DF3C RID: 122684 RVA: 0x00A5709F File Offset: 0x00A5529F
		protected object UpgradableObject
		{
			get
			{
				return this.m_oUpgradable;
			}
		}

		// Token: 0x17009A1A RID: 39450
		// (get) Token: 0x0601DF3D RID: 122685 RVA: 0x00A570A7 File Offset: 0x00A552A7
		protected internal Version TargetSchemaVersion
		{
			get
			{
				if (this.m_verSchema == null)
				{
					this.m_verSchema = this.VersionAttribute.TargetSchemaVersion;
				}
				return this.m_verSchema;
			}
		}

		// Token: 0x17009A1B RID: 39451
		// (get) Token: 0x0601DF3E RID: 122686 RVA: 0x00A570CE File Offset: 0x00A552CE
		protected internal Version FromBuildVersion
		{
			get
			{
				if (this.m_verFromBuild == null)
				{
					this.m_verFromBuild = this.VersionAttribute.FromBuildVersion;
				}
				return this.m_verFromBuild;
			}
		}

		// Token: 0x17009A1C RID: 39452
		// (get) Token: 0x0601DF3F RID: 122687 RVA: 0x00A570F5 File Offset: 0x00A552F5
		protected internal Version ToBuildVersion
		{
			get
			{
				if (this.m_verToBuild == null)
				{
					this.m_verToBuild = this.VersionAttribute.ToBuildVersion;
				}
				return this.m_verToBuild;
			}
		}

		// Token: 0x17009A1D RID: 39453
		// (get) Token: 0x0601DF40 RID: 122688 RVA: 0x00A5711C File Offset: 0x00A5531C
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		protected internal bool HonorTargetSchemaVersion
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009A1E RID: 39454
		// (get) Token: 0x0601DF41 RID: 122689 RVA: 0x00A57120 File Offset: 0x00A55320
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[]
					{
						this.Type.Name,
						this.TargetSchemaVersion
					}));
				}
				return this.m_log;
			}
		}

		// Token: 0x17009A1F RID: 39455
		// (get) Token: 0x0601DF42 RID: 122690 RVA: 0x00A57174 File Offset: 0x00A55374
		protected internal Type Type
		{
			get
			{
				if (this.m_type == null)
				{
					this.m_type = base.GetType();
				}
				return this.m_type;
			}
		}

		// Token: 0x17009A20 RID: 39456
		// (get) Token: 0x0601DF43 RID: 122691 RVA: 0x00A57196 File Offset: 0x00A55396
		public virtual bool ShouldRun
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009A21 RID: 39457
		// (get) Token: 0x0601DF44 RID: 122692 RVA: 0x00A57199 File Offset: 0x00A55399
		public virtual string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0601DF45 RID: 122693 RVA: 0x00A571A0 File Offset: 0x00A553A0
		public virtual void Initialize(object o, SPSequence sequence)
		{
			this.m_oUpgradable = o;
			this.m_sequence = sequence;
		}

		// Token: 0x0601DF46 RID: 122694
		public abstract void Upgrade();

		// Token: 0x0601DF47 RID: 122695
		public abstract void Commit();

		// Token: 0x0601DF48 RID: 122696
		public abstract void Rollback();

		// Token: 0x0601DF49 RID: 122697 RVA: 0x00A571B0 File Offset: 0x00A553B0
		public virtual void Dispose()
		{
		}

		// Token: 0x04019085 RID: 102533
		private SPLog m_log;

		// Token: 0x04019086 RID: 102534
		private SPSequence m_sequence;

		// Token: 0x04019087 RID: 102535
		private object m_oUpgradable;

		// Token: 0x04019088 RID: 102536
		private TargetSchemaVersionAttribute m_verAttribute;

		// Token: 0x04019089 RID: 102537
		private Version m_verSchema;

		// Token: 0x0401908A RID: 102538
		private Version m_verFromBuild;

		// Token: 0x0401908B RID: 102539
		private Version m_verToBuild;

		// Token: 0x0401908C RID: 102540
		private Type m_type;
	}
}
