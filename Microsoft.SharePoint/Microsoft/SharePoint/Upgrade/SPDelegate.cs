using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200305F RID: 12383
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDelegate : StopEventReceiver
	{
		// Token: 0x17009A22 RID: 39458
		// (get) Token: 0x0601DF4B RID: 122699 RVA: 0x00A571BA File Offset: 0x00A553BA
		// (set) Token: 0x0601DF4C RID: 122700 RVA: 0x00A571D0 File Offset: 0x00A553D0
		internal static SPDelegate Current
		{
			get
			{
				return SPThreadContext.Items["CURRENT_UPGRADE_DELEGATE"] as SPDelegate;
			}
			set
			{
				SPThreadContext.Items["CURRENT_UPGRADE_DELEGATE"] = value;
			}
		}

		// Token: 0x17009A23 RID: 39459
		// (get) Token: 0x0601DF4D RID: 122701 RVA: 0x00A571E2 File Offset: 0x00A553E2
		protected internal object Object
		{
			get
			{
				return this.m_obj;
			}
		}

		// Token: 0x17009A24 RID: 39460
		// (get) Token: 0x0601DF4E RID: 122702 RVA: 0x00A571EA File Offset: 0x00A553EA
		internal Type ObjectType
		{
			get
			{
				if (this.m_tpObj == null)
				{
					this.m_tpObj = (SPUtility.GetAttribute(this.Type, typeof(TargetUpgradableObjectAttribute), true) as TargetUpgradableObjectAttribute).TargetUpgradableObjectType;
				}
				return this.m_tpObj;
			}
		}

		// Token: 0x17009A25 RID: 39461
		// (get) Token: 0x0601DF4F RID: 122703 RVA: 0x00A57226 File Offset: 0x00A55426
		protected internal Type Type
		{
			get
			{
				if (this.m_tpDelegate == null)
				{
					this.m_tpDelegate = base.GetType();
				}
				return this.m_tpDelegate;
			}
		}

		// Token: 0x17009A26 RID: 39462
		// (get) Token: 0x0601DF50 RID: 122704 RVA: 0x00A57248 File Offset: 0x00A55448
		public SPLog Log
		{
			get
			{
				return SPLog.GetInstance(this.Type);
			}
		}

		// Token: 0x17009A27 RID: 39463
		// (get) Token: 0x0601DF51 RID: 122705 RVA: 0x00A57255 File Offset: 0x00A55455
		protected SPManager Manager
		{
			get
			{
				return SPManager.Instance;
			}
		}

		// Token: 0x17009A28 RID: 39464
		// (get) Token: 0x0601DF52 RID: 122706 RVA: 0x00A5725C File Offset: 0x00A5545C
		protected SPUpgradeSession Session
		{
			get
			{
				return this.Manager.Session;
			}
		}

		// Token: 0x17009A29 RID: 39465
		// (get) Token: 0x0601DF53 RID: 122707 RVA: 0x00A57269 File Offset: 0x00A55469
		public virtual bool IsApplicable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601DF54 RID: 122708 RVA: 0x00A5726C File Offset: 0x00A5546C
		public virtual void Initialize(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (o.GetType().GetCustomAttributes(typeof(UpgradableAttribute), true).Length == 0)
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			if (!o.GetType().Equals(this.ObjectType) && !o.GetType().IsSubclassOf(this.ObjectType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentDelegateTypeException", new object[0]));
			}
			this.m_obj = o;
		}

		// Token: 0x0401908D RID: 102541
		private object m_obj;

		// Token: 0x0401908E RID: 102542
		private Type m_tpObj;

		// Token: 0x0401908F RID: 102543
		private Type m_tpDelegate;
	}
}
