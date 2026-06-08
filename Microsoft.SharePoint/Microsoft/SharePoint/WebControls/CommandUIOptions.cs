using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002259 RID: 8793
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CommandUIOptions : SPControl
	{
		// Token: 0x0601586B RID: 88171 RVA: 0x00844060 File Offset: 0x00842260
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null && !string.IsNullOrEmpty(this.AddTabs))
			{
				string[] array = this.AddTabs.Split(new char[] { ';' });
				foreach (string text in array)
				{
					current.MakeTabAvailable(text);
				}
			}
		}

		// Token: 0x17006638 RID: 26168
		// (get) Token: 0x0601586C RID: 88172 RVA: 0x008440CC File Offset: 0x008422CC
		// (set) Token: 0x0601586D RID: 88173 RVA: 0x008440D4 File Offset: 0x008422D4
		public string AddTabs { get; set; }
	}
}
