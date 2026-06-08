using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D33 RID: 7475
	[ClientCallableType(Name = "NavigationNodeCreationInformation", ServerTypeId = "{7aaaa605-79a9-4fda-ae1e-db952e5083e0}", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPNavigationNodeCreationInformation
	{
		// Token: 0x170059CD RID: 22989
		// (get) Token: 0x060127E2 RID: 75746 RVA: 0x0071873B File Offset: 0x0071693B
		// (set) Token: 0x060127E3 RID: 75747 RVA: 0x00718743 File Offset: 0x00716943
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
		[ClientCallable]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x170059CE RID: 22990
		// (get) Token: 0x060127E4 RID: 75748 RVA: 0x0071874C File Offset: 0x0071694C
		// (set) Token: 0x060127E5 RID: 75749 RVA: 0x00718754 File Offset: 0x00716954
		[ClientCallable]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x170059CF RID: 22991
		// (get) Token: 0x060127E6 RID: 75750 RVA: 0x0071875D File Offset: 0x0071695D
		// (set) Token: 0x060127E7 RID: 75751 RVA: 0x00718765 File Offset: 0x00716965
		[ClientCallable]
		public bool IsExternal
		{
			get
			{
				return this.m_isExternal;
			}
			set
			{
				this.m_isExternal = value;
			}
		}

		// Token: 0x170059D0 RID: 22992
		// (get) Token: 0x060127E8 RID: 75752 RVA: 0x0071876E File Offset: 0x0071696E
		// (set) Token: 0x060127E9 RID: 75753 RVA: 0x00718776 File Offset: 0x00716976
		[ClientCallable]
		public SPNavigationNode PreviousNode
		{
			get
			{
				return this.m_previousNode;
			}
			set
			{
				this.m_previousNode = value;
			}
		}

		// Token: 0x170059D1 RID: 22993
		// (get) Token: 0x060127EA RID: 75754 RVA: 0x0071877F File Offset: 0x0071697F
		// (set) Token: 0x060127EB RID: 75755 RVA: 0x00718787 File Offset: 0x00716987
		[ClientCallable]
		public bool AsLastNode
		{
			get
			{
				return this.m_asLastNode;
			}
			set
			{
				this.m_asLastNode = value;
			}
		}

		// Token: 0x0400C32E RID: 49966
		private string m_title;

		// Token: 0x0400C32F RID: 49967
		private string m_url;

		// Token: 0x0400C330 RID: 49968
		private bool m_isExternal;

		// Token: 0x0400C331 RID: 49969
		private SPNavigationNode m_previousNode;

		// Token: 0x0400C332 RID: 49970
		private bool m_asLastNode;
	}
}
