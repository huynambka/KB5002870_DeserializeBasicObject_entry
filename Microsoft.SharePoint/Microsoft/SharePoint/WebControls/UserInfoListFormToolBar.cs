using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002339 RID: 9017
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UserInfoListFormToolBar : FormComponent
	{
		// Token: 0x1700697E RID: 27006
		// (get) Token: 0x060161E6 RID: 90598 RVA: 0x0087657C File Offset: 0x0087477C
		protected override ITemplate ControlTemplate
		{
			get
			{
				switch (base.ControlMode)
				{
				case SPControlMode.Display:
					return SPControlTemplateManager.GetTemplateByName("UserInfoListDisplayFormToolBar");
				case SPControlMode.Edit:
					return SPControlTemplateManager.GetTemplateByName("UserInfoListEditFormToolBar");
				default:
					return null;
				}
			}
		}

		// Token: 0x1700697F RID: 27007
		// (get) Token: 0x060161E7 RID: 90599 RVA: 0x008765B9 File Offset: 0x008747B9
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}
	}
}
