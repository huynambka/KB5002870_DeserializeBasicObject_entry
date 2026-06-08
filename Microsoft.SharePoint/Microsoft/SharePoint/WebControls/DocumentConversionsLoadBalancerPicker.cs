using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002241 RID: 8769
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DocumentConversionsLoadBalancerPicker : DropDownList
	{
		// Token: 0x0601580A RID: 88074 RVA: 0x00842A00 File Offset: 0x00840C00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs eventArgs)
		{
			base.OnInit(eventArgs);
			this.Items.Clear();
			this.Items.Add(new ListItem(SPResource.GetString("DocConvLoadBalancerPickerNoneSelected", new object[0]), Guid.Empty.ToString().ToLower(CultureInfo.InvariantCulture)));
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
				{
					SPLoadBalancerServiceInstance sploadBalancerServiceInstance = spserviceInstance as SPLoadBalancerServiceInstance;
					if (sploadBalancerServiceInstance != null && sploadBalancerServiceInstance.Status == SPObjectStatus.Online)
					{
						this.Items.Add(new ListItem(spserver.Name, spserver.Id.ToString().ToLower(CultureInfo.InvariantCulture)));
					}
				}
			}
		}

		// Token: 0x0601580B RID: 88075 RVA: 0x00842B2C File Offset: 0x00840D2C
		public void SelectCurrentLoadBalancer(Guid idServer)
		{
			string text = idServer.ToString().ToLower(CultureInfo.InvariantCulture);
			for (int i = 0; i < this.Items.Count; i++)
			{
				if (this.Items[i].Value == text)
				{
					this.SelectedIndex = i;
					return;
				}
			}
		}
	}
}
