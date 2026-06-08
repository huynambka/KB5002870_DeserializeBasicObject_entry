using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223B RID: 8763
	[Obsolete("This class has been deprecated.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class OWSControl : SPControl
	{
		// Token: 0x17006618 RID: 26136
		// (get) Token: 0x060157E1 RID: 88033 RVA: 0x008421AC File Offset: 0x008403AC
		public OWSForm ParentOWSForm
		{
			get
			{
				if (this.m_parentOWSFrm != null)
				{
					return this.m_parentOWSFrm;
				}
				for (Control control = this.Parent; control != null; control = control.Parent)
				{
					if (control is OWSForm)
					{
						this.m_parentOWSFrm = (OWSForm)control;
						return this.m_parentOWSFrm;
					}
				}
				return null;
			}
		}

		// Token: 0x060157E2 RID: 88034 RVA: 0x008421F8 File Offset: 0x008403F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("OWSControl Control Render"))
			{
				if (this.ParentOWSForm == null)
				{
					throw new SPException(SPResource.GetString("InvalidOWSControlUse", new object[0]));
				}
			}
		}

		// Token: 0x0400DE79 RID: 56953
		private OWSForm m_parentOWSFrm;
	}
}
