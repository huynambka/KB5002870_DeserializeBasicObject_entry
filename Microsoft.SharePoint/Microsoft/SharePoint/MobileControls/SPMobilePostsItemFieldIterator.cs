using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265C RID: 9820
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x06017CD5 RID: 97493 RVA: 0x009068CD File Offset: 0x00904ACD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.IsForm)
			{
				this.CreateChildControlsForListForm();
				return;
			}
			base.CreateChildControls();
		}

		// Token: 0x06017CD6 RID: 97494 RVA: 0x009068E4 File Offset: 0x00904AE4
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null || field.InternalName == null)
			{
				return true;
			}
			bool flag = base.IsFormFieldExcluded(field);
			bool flag2 = field.Type == SPFieldType.Note && field.InternalName.Equals("Body");
			bool flag3 = field.Type == SPFieldType.DateTime && field.InternalName.Equals("PublishedDate");
			bool flag4 = field.Type == SPFieldType.Text && field.InternalName.Equals("Title");
			return flag || flag2 || flag3 || flag4;
		}

		// Token: 0x170072C8 RID: 29384
		// (get) Token: 0x06017CD7 RID: 97495 RVA: 0x00906969 File Offset: 0x00904B69
		internal override bool RenderModerationStatusField
		{
			get
			{
				return false;
			}
		}
	}
}
