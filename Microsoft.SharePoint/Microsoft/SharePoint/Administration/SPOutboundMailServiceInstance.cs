using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095A RID: 2394
	[Guid("FF859B31-F963-4683-A9E8-7CAE97A867B8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPOutboundMailServiceInstance : SPServiceInstance
	{
		// Token: 0x06006344 RID: 25412 RVA: 0x002EB445 File Offset: 0x002E9645
		public SPOutboundMailServiceInstance()
		{
		}

		// Token: 0x06006345 RID: 25413 RVA: 0x002EB450 File Offset: 0x002E9650
		public SPOutboundMailServiceInstance(string name, SPServer server)
			: base(name, server, (server == null) ? null : ((server.ConfigurationDatabase == null) ? null : ((server.ConfigurationDatabase.Farm == null) ? null : ((server.ConfigurationDatabase.Farm.Services == null) ? null : server.ConfigurationDatabase.Farm.Services.GetValue<SPOutboundMailService>()))))
		{
			this.Status = SPObjectStatus.Online;
		}

		// Token: 0x17001C13 RID: 7187
		// (get) Token: 0x06006346 RID: 25414 RVA: 0x002EB4C9 File Offset: 0x002E96C9
		public override SPActionLink ManageLink
		{
			get
			{
				return new SPActionLink("/_admin/globalemailconfig.aspx");
			}
		}

		// Token: 0x06006347 RID: 25415 RVA: 0x002EB4D8 File Offset: 0x002E96D8
		public void RemoveAllReferences()
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPOutboundMailServiceInstance outboundMailServiceInstance = local.OutboundMailServiceInstance;
			if (outboundMailServiceInstance != null && base.Id == outboundMailServiceInstance.Id)
			{
				local.OutboundMailServiceInstance = null;
				local.Update();
			}
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				SPWebApplication spwebApplication2 = spwebApplication;
				if (spwebApplication2 != null)
				{
					SPOutboundMailServiceInstance outboundMailServiceInstance2 = spwebApplication2.OutboundMailServiceInstance;
					if (outboundMailServiceInstance2 != null && base.Id == outboundMailServiceInstance2.Id)
					{
						spwebApplication2.OutboundMailServiceInstance = null;
						spwebApplication2.Update();
					}
				}
			}
		}
	}
}
