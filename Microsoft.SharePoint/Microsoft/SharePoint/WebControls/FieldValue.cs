using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002271 RID: 8817
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FieldValue : BaseFieldControl
	{
		// Token: 0x060159D9 RID: 88537 RVA: 0x0084BAA6 File Offset: 0x00849CA6
		public FieldValue()
		{
			base.DisableInputFieldLabel = true;
			base.ControlMode = SPControlMode.Display;
		}

		// Token: 0x060159DA RID: 88538 RVA: 0x0084BABC File Offset: 0x00849CBC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderFieldForDisplay(HtmlTextWriter output)
		{
			output.Write(this.Field.GetFieldValueAsHtml(this.ItemFieldValue));
		}
	}
}
