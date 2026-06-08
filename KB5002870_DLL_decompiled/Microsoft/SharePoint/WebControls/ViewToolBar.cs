using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewToolBar : TemplateBasedControl
{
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		ToolBar toolBar = (ToolBar)TemplateContainer.FindControl("toolBarTbl");
		if (toolBar != null)
		{
			WebPart webPart = Parent as WebPart;
			SPCustomActionElement.AddCustomToolbarButtons(Web, base.RenderContext.List, null, base.RenderContext, PAGETYPE.PAGE_VIEW, toolBar, webPart, Page);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPView view = base.RenderContext.ViewContext.View;
		string text = string.Empty;
		if (view != null)
		{
			text = view.ToolbarType;
			if (base.RenderContext.List != null && text == "Standard" && ((base.RenderContext.List.BaseTemplate == SPListTemplateType.PictureLibrary && Web.UIVersion < 15) || base.RenderContext.List.BaseTemplate == SPListTemplateType.Survey))
			{
				text = "ShowToolbar";
			}
		}
		if (Web.UIVersion < 4)
		{
			base.Render(output);
		}
		else if (!base.InDesign)
		{
			if (base.RenderContext.CurrentPageComponent == null)
			{
				base.Render(output);
			}
			else if (view != null && text == "ShowToolbar")
			{
				base.Render(output);
				base.RenderContext.CurrentPageComponent.RenderOutput(output);
			}
			else
			{
				base.RenderContext.CurrentPageComponent.RenderOutput(output);
			}
		}
		else
		{
			if (view != null && text == "ShowToolbar")
			{
				base.Render(output);
			}
			if (base.RenderContext.CurrentPageComponent != null)
			{
				base.RenderContext.CurrentPageComponent.RenderOutput(output);
			}
		}
	}
}
