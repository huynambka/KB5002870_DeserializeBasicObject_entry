using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002364 RID: 9060
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewToolBar : TemplateBasedControl
	{
		// Token: 0x170069DA RID: 27098
		// (get) Token: 0x060162DF RID: 90847 RVA: 0x0087D118 File Offset: 0x0087B318
		protected override string DefaultTemplateName
		{
			get
			{
				string text = string.Empty;
				if (base.RenderContext.ViewContext.View != null)
				{
					text = base.RenderContext.ViewContext.View.ToolbarTemplateName;
				}
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				if (base.RenderContext.List.BaseType == SPBaseType.DocumentLibrary)
				{
					return "DocumentLibraryViewToolBar";
				}
				return "ViewToolBar";
			}
		}

		// Token: 0x060162E0 RID: 90848 RVA: 0x0087D17C File Offset: 0x0087B37C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			ToolBar toolBar = (ToolBar)this.TemplateContainer.FindControl("toolBarTbl");
			if (toolBar == null)
			{
				return;
			}
			WebPart webPart = this.Parent as WebPart;
			SPCustomActionElement.AddCustomToolbarButtons(this.Web, base.RenderContext.List, null, base.RenderContext, PAGETYPE.PAGE_VIEW, toolBar, webPart, this.Page);
		}

		// Token: 0x060162E1 RID: 90849 RVA: 0x0087D1DC File Offset: 0x0087B3DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPView view = base.RenderContext.ViewContext.View;
			string text = string.Empty;
			if (view != null)
			{
				text = view.ToolbarType;
				if (base.RenderContext.List != null && text == "Standard" && ((base.RenderContext.List.BaseTemplate == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15) || base.RenderContext.List.BaseTemplate == SPListTemplateType.Survey))
				{
					text = "ShowToolbar";
				}
			}
			if (this.Web.UIVersion < 4)
			{
				base.Render(output);
				return;
			}
			if (base.InDesign)
			{
				if (view != null && text == "ShowToolbar")
				{
					base.Render(output);
				}
				if (base.RenderContext.CurrentPageComponent != null)
				{
					base.RenderContext.CurrentPageComponent.RenderOutput(output);
				}
				return;
			}
			if (base.RenderContext.CurrentPageComponent == null)
			{
				base.Render(output);
				return;
			}
			if (view != null && text == "ShowToolbar")
			{
				base.Render(output);
				base.RenderContext.CurrentPageComponent.RenderOutput(output);
				return;
			}
			base.RenderContext.CurrentPageComponent.RenderOutput(output);
		}
	}
}
