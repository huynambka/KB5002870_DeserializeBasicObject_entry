using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022BF RID: 8895
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WorkflowForm : FormComponent
	{
		// Token: 0x170067EB RID: 26603
		// (get) Token: 0x06015D60 RID: 89440 RVA: 0x0085D9AF File Offset: 0x0085BBAF
		protected override string DefaultTemplateName
		{
			get
			{
				return "GenericForm";
			}
		}

		// Token: 0x170067EC RID: 26604
		// (get) Token: 0x06015D61 RID: 89441 RVA: 0x0085D9B6 File Offset: 0x0085BBB6
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}
	}
}
