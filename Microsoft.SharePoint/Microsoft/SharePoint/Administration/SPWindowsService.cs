using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071B RID: 1819
	[Guid("914E6AD5-6504-4691-AFEE-ABDB42520258")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWindowsService : SPService
	{
		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x060046CC RID: 18124 RVA: 0x0022F448 File Offset: 0x0022D648
		public SPProcessIdentity ProcessIdentity
		{
			get
			{
				if (this.m_CreationTimeProcessIdentity != null)
				{
					return this.m_CreationTimeProcessIdentity;
				}
				return base.GetChild<SPProcessIdentity>();
			}
		}

		// Token: 0x060046CD RID: 18125 RVA: 0x0022F465 File Offset: 0x0022D665
		public SPWindowsService()
		{
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x0022F46D File Offset: 0x0022D66D
		protected SPWindowsService(string name, SPFarm farm)
			: base(name, farm)
		{
			this.m_CreationTimeProcessIdentity = new SPProcessIdentity(string.Empty, this);
		}

		// Token: 0x060046CF RID: 18127 RVA: 0x0022F488 File Offset: 0x0022D688
		public override void Update()
		{
			bool wasCreated = base.WasCreated;
			base.Update();
			if (!wasCreated)
			{
				if (base.Id != this.m_CreationTimeProcessIdentity.ParentId)
				{
					this.m_CreationTimeProcessIdentity = null;
				}
				else
				{
					this.m_CreationTimeProcessIdentity.Update();
				}
				this.m_CreationTimeProcessIdentity = null;
			}
		}

		// Token: 0x060046D0 RID: 18128 RVA: 0x0022F4D8 File Offset: 0x0022D6D8
		protected internal virtual void OnPasswordChange(SPManagedAccount.EventType eventType)
		{
		}

		// Token: 0x060046D1 RID: 18129 RVA: 0x0022F4DA File Offset: 0x0022D6DA
		internal virtual void ProvisionCredentials()
		{
		}

		// Token: 0x060046D2 RID: 18130 RVA: 0x0022F4DC File Offset: 0x0022D6DC
		public virtual void UpdateCredentials(string formerUsername)
		{
		}

		// Token: 0x04002CB3 RID: 11443
		private SPProcessIdentity m_CreationTimeProcessIdentity;
	}
}
