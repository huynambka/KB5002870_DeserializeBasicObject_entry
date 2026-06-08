using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NoteField : BaseTextField
{
	protected override string DefaultTemplateName => "NoteField";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!base.IsFieldValueCached && base.ControlMode == SPControlMode.Display)
			{
				SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
				if (sPFieldMultiLineText != null && sPFieldMultiLineText.AppendOnly && base.List != null && base.List.EnableVersioning)
				{
					return false;
				}
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
		if (sPFieldMultiLineText == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display && base.HandleTextField)
		{
			textBox.Rows = sPFieldMultiLineText.NumberOfLines;
			if (DisplaySize > 0)
			{
				textBox.CssClass = "ms-input";
				textBox.Columns = DisplaySize;
			}
			if (!string.IsNullOrEmpty(sPFieldMultiLineText.Direction))
			{
				textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(sPFieldMultiLineText.Direction);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (base.IsFieldValueCached)
		{
			base.OnPreRender(e);
			return;
		}
		SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
		if (sPFieldMultiLineText != null)
		{
			base.OnPreRender(e);
			if (!Page.IsPostBack && base.ControlMode != SPControlMode.Display && sPFieldMultiLineText.AppendOnly && base.List != null && base.List.EnableVersioning)
			{
				Text = string.Empty;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (Field != null && !((SPFieldMultiLineText)Field).UnlimitedLengthInDocumentLibrary && SPUtility.InvalidLengthForDocumentLibrary(base.List, Text))
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", 255L);
				base.IsValid = false;
			}
		}
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
		if (sPFieldMultiLineText == null || !sPFieldMultiLineText.AppendOnly || base.List == null || !base.List.EnableVersioning)
		{
			base.RenderFieldForDisplay(output);
		}
	}
}
