using System;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200039F RID: 927
	[Guid("CF95E84F-06C4-4983-BB4F-86DD7B45D1F4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServiceApplicationProxy : SPPersistedUpgradableObject
	{
		// Token: 0x06002CA7 RID: 11431 RVA: 0x001F0944 File Offset: 0x001EEB44
		protected SPServiceApplicationProxy()
		{
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x001F094C File Offset: 0x001EEB4C
		protected SPServiceApplicationProxy(string name, SPServiceProxy serviceProxy)
			: base(name, serviceProxy)
		{
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x001F095D File Offset: 0x001EEB5D
		public override void Provision()
		{
			base.Provision();
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x001F0974 File Offset: 0x001EEB74
		public override void Delete()
		{
			if (!SPKillSwitch.IsActivated(SPServiceApplicationProxy.KillSwitchServiceApplicationProxyLogDeletion, "8/3/2016", "Log service application proxy deletion."))
			{
				ULS.SendTraceTag(19776666U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting service application proxy. Id: '{0}'. Name: '{1}'. Display name: '{2}'. Type: '{3}'.", new object[] { base.Id, this.Name, this.DisplayName, this.TypeName });
			}
			base.Farm.ServiceApplicationProxyGroups.Remove(this);
			base.Delete();
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x001F09F5 File Offset: 0x001EEBF5
		public sealed override void Unprovision()
		{
			this.Unprovision(false);
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x001F0A00 File Offset: 0x001EEC00
		public virtual void Unprovision(bool deleteData)
		{
			if (!SPKillSwitch.IsActivated(SPServiceApplicationProxy.KillSwitchServiceApplicationProxyLogDeletion, "8/3/2016", "Log service application proxy deletion."))
			{
				ULS.SendTraceTag(19776667U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service application proxy. Id: '{0}'. Name: '{1}'. Display name: '{2}'. Type: '{3}'.", new object[] { base.Id, this.Name, this.DisplayName, this.TypeName });
			}
			base.Unprovision();
			this.Status = SPObjectStatus.Disabled;
			this.Update();
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x001F0A7D File Offset: 0x001EEC7D
		protected virtual Configuration OpenClientConfiguration(string filePath)
		{
			return ClientConfigurationManager.OpenClientConfiguration(filePath, this.Name);
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x001F0A8B File Offset: 0x001EEC8B
		public virtual SPAdministrationLink ManageLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x001F0A8E File Offset: 0x001EEC8E
		public virtual SPAdministrationLink PropertiesLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400208F RID: 8335
		private static Guid KillSwitchServiceApplicationProxyLogDeletion = new Guid("15A88B73-B726-4638-AF37-2DCA988C4B2C");
	}
}
