using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071D RID: 1821
	[Guid("983C4B09-FBC0-4f4b-92BC-42FABF556ED5")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPServiceInstance : SPPersistedUpgradableObject
	{
		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x060046D9 RID: 18137 RVA: 0x0022F544 File Offset: 0x0022D744
		public override string TypeName
		{
			get
			{
				return this.Service.TypeName;
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x060046DA RID: 18138 RVA: 0x0022F551 File Offset: 0x0022D751
		public SPServer Server
		{
			get
			{
				return (SPServer)base.Parent;
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x060046DB RID: 18139 RVA: 0x0022F55E File Offset: 0x0022D75E
		public SPService Service
		{
			get
			{
				return this.m_Service;
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x060046DC RID: 18140 RVA: 0x0022F566 File Offset: 0x0022D766
		// (set) Token: 0x060046DD RID: 18141 RVA: 0x0022F56E File Offset: 0x0022D76E
		public string Instance
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x060046DE RID: 18142 RVA: 0x0022F577 File Offset: 0x0022D777
		[Obsolete("Roles have been deprecated.")]
		public virtual ICollection<string> Roles
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x060046DF RID: 18143 RVA: 0x0022F57A File Offset: 0x0022D77A
		public virtual bool Hidden
		{
			get
			{
				return this.Service != null && this.Service.Hidden;
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x060046E0 RID: 18144 RVA: 0x0022F597 File Offset: 0x0022D797
		public virtual bool SystemService
		{
			get
			{
				return this.Service != null && this.Service.SystemService;
			}
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x060046E1 RID: 18145 RVA: 0x0022F5B4 File Offset: 0x0022D7B4
		public virtual string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x060046E2 RID: 18146 RVA: 0x0022F5BB File Offset: 0x0022D7BB
		// (set) Token: 0x060046E3 RID: 18147 RVA: 0x0022F5C3 File Offset: 0x0022D7C3
		internal bool TimerJobError
		{
			get
			{
				return this.m_timerJobError;
			}
			set
			{
				this.m_timerJobError = value;
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x060046E4 RID: 18148 RVA: 0x0022F5CC File Offset: 0x0022D7CC
		public virtual SPActionLink ManageLink
		{
			get
			{
				if (this.m_ManageLink == null)
				{
					this.m_ManageLink = new SPActionLink(SPActionLinkType.None);
				}
				return this.m_ManageLink;
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x0022F5E8 File Offset: 0x0022D7E8
		public virtual SPActionLink ProvisionLink
		{
			get
			{
				if (this.m_ProvisionLink == null)
				{
					this.m_ProvisionLink = new SPActionLink(SPActionLinkType.ObjectModel);
				}
				return this.m_ProvisionLink;
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x0022F604 File Offset: 0x0022D804
		public virtual SPActionLink UnprovisionLink
		{
			get
			{
				string @string = SPResource.GetString("UnprovisioningServiceInstancePrompt", new object[]
				{
					this.TypeName,
					this.Server.DisplayName
				});
				return new SPActionLink(SPActionLinkType.ObjectModel, null, @string);
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x0022F644 File Offset: 0x0022D844
		public virtual SPActionLink ReprovisionLink
		{
			get
			{
				string @string = SPResource.GetString("ReprovisionServiceInstancePrompt", new object[]
				{
					this.TypeName,
					this.Server.DisplayName
				});
				return new SPActionLink(SPActionLinkType.ObjectModel, null, @string);
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x060046E8 RID: 18152 RVA: 0x0022F683 File Offset: 0x0022D883
		protected virtual bool ProvisionUpdateStatus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x0022F686 File Offset: 0x0022D886
		public SPServiceInstance()
		{
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x0022F68E File Offset: 0x0022D88E
		protected SPServiceInstance(string name, SPServer server, SPService service)
			: base(name, server)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			this.Status = SPObjectStatus.Disabled;
			this.m_Service = service;
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x0022F6D8 File Offset: 0x0022D8D8
		public override void Provision()
		{
			if (this.Server.Id != SPServer.Local.Id)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ServiceInstanceProvisionMismatch", new object[0]), new object[]
				{
					this.TypeName,
					SPServer.Local.DisplayName,
					this.Server.DisplayName
				}));
			}
			base.Provision();
			base.RunWithConcurrencyRetries(delegate
			{
				if (this.ProvisionUpdateStatus)
				{
					this.Status = SPObjectStatus.Online;
				}
				this.TimerJobError = false;
				this.Update();
			});
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x0022F77B File Offset: 0x0022D97B
		public override void Unprovision()
		{
			base.Unprovision();
			base.RunWithConcurrencyRetries(delegate
			{
				this.Status = SPObjectStatus.Disabled;
				this.TimerJobError = false;
				this.Update();
			});
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x0022F795 File Offset: 0x0022D995
		public virtual bool ShouldProvision(SPServerRole serverRole)
		{
			if (serverRole == SPServerRole.Invalid)
			{
				ULS.SendTraceTag(8247523U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPServiceInstnace.ShouldProvision is receiving SPServerRole.Invalid as parameter");
			}
			return false;
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x0022F7B4 File Offset: 0x0022D9B4
		internal bool ShouldProvisionInternal(SPServerRole serverRole)
		{
			if (serverRole == SPServerRole.ApplicationWithSearch)
			{
				return this.ShouldProvision(SPServerRole.ApplicationWithSearch) || this.ShouldProvision(SPServerRole.Application) || this.ShouldProvision(SPServerRole.Search);
			}
			if (serverRole == SPServerRole.WebFrontEndWithDistributedCache)
			{
				return this.ShouldProvision(SPServerRole.WebFrontEndWithDistributedCache) || this.ShouldProvision(SPServerRole.WebFrontEnd) || this.ShouldProvision(SPServerRole.DistributedCache);
			}
			return this.ShouldProvision(serverRole);
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x0022F80C File Offset: 0x0022DA0C
		public virtual bool IsReadyForRoleConversion(SPServerRole newRole, out IEnumerable<string> errorMessages)
		{
			errorMessages = new List<string>();
			return true;
		}

		// Token: 0x04002CB4 RID: 11444
		[Persisted]
		private SPService m_Service;

		// Token: 0x04002CB5 RID: 11445
		[Persisted]
		private bool m_timerJobError;

		// Token: 0x04002CB6 RID: 11446
		private SPActionLink m_ManageLink;

		// Token: 0x04002CB7 RID: 11447
		private SPActionLink m_ProvisionLink;
	}
}
