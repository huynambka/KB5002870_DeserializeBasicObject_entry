using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200231D RID: 8989
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class SPListFormWebPartPageComponent : SPWebPartPageComponent
	{
		// Token: 0x06016109 RID: 90377 RVA: 0x0086F273 File Offset: 0x0086D473
		public SPListFormWebPartPageComponent(string id, WebPart webPart)
			: base(id, webPart)
		{
		}

		// Token: 0x0601610A RID: 90378 RVA: 0x0086F27D File Offset: 0x0086D47D
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
		}

		// Token: 0x0601610B RID: 90379 RVA: 0x0086F288 File Offset: 0x0086D488
		protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
		{
			output.Write("\n");
			output.Write(toolbarDataName);
			output.Write("['ViewId']='");
			if (SPContext.Current != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.Form != null)
			{
				output.Write(SPContext.Current.FormContext.Form.ID.ToString());
			}
			output.Write("';\n");
			output.Write("var listFormPageComponent = new SP.Ribbon.ListFormWebPartPageComponent(");
			output.Write("'");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Id));
			output.Write("',");
			output.Write(toolbarDataName);
			output.Write(");");
			output.Write("\n");
			output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(listFormPageComponent");
			output.Write(");");
			output.Write("\n}\n");
		}
	}
}
