using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(EditModePanelDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:EditModePanel runat=server></{0}:EditModePanel>")]
public sealed class EditModePanel : Panel, INamingContainer, IParserAccessor
{
	private bool shouldRender;

	[Category("Appearance")]
	[DefaultValue(false)]
	public bool SuppressTag
	{
		get
		{
			object obj = ViewState["RenderTag"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["RenderTag"] = value;
		}
	}

	[Category("Important")]
	[DefaultValue(PageDisplayMode.Edit)]
	public PageDisplayMode PageDisplayMode
	{
		get
		{
			object obj = ViewState["PageDisplayMode"];
			if (obj != null)
			{
				return (PageDisplayMode)obj;
			}
			return PageDisplayMode.Edit;
		}
		set
		{
			ViewState["PageDisplayMode"] = value;
		}
	}

	private void calculateShouldRender()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between I4 and Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between I4 and Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between I4 and Unknown
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			shouldRender = false;
			if (PageDisplayMode.Display == PageDisplayMode)
			{
				SPControlMode contextualFormModeFromPostedForm = ConsoleUtilities.GetContextualFormModeFromPostedForm();
				if (1 == (int)contextualFormModeFromPostedForm)
				{
					shouldRender = true;
				}
			}
		}
		else
		{
			SPControlMode contextualFormModeFromPostedForm2 = ConsoleUtilities.GetContextualFormModeFromPostedForm();
			if (1 == (int)contextualFormModeFromPostedForm2 && PageDisplayMode.Display == PageDisplayMode)
			{
				shouldRender = true;
			}
			else if (2 == (int)contextualFormModeFromPostedForm2 && PageDisplayMode.Edit == PageDisplayMode)
			{
				shouldRender = true;
			}
			else
			{
				shouldRender = false;
			}
		}
		Visible = shouldRender;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddParsedSubObject(object obj)
	{
		calculateShouldRender();
		if (shouldRender)
		{
			base.AddParsedSubObject(obj);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (!SuppressTag)
		{
			base.RenderBeginTag(writer);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (!SuppressTag)
		{
			base.RenderEndTag(writer);
		}
	}
}
