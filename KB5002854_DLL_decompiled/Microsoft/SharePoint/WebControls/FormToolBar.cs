using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FormToolBar : FormComponent
{
	private NameValueCollection TrimRibbonIds = new NameValueCollection();

	internal static string[][] ribbonIdCmds = new string[32][]
	{
		new string[2] { "Ribbon.ListForm.Display.Manage.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" },
		new string[2] { "Ribbon.ListForm.Display.Manage.EnterFolder", "Ribbon.ListForm.Display.Manage.EnterFolder" },
		new string[2] { "Ribbon.ListForm.Display.Manage.ClaimReleaseTask", "Ribbon.ListForm.Display.Manage.ClaimReleaseTask" },
		new string[2] { "Ribbon.ListForm.Display.Manage.ManageCopies", "Ribbon.ListForm.Display.Manage.ManageCopies" },
		new string[2] { "Ribbon.ListForm.Display.Manage.CheckIn", "Ribbon.ListForm.Display.Manage.CheckIn" },
		new string[2] { "Ribbon.ListForm.Display.Manage.CheckOut", "Ribbon.ListForm.Display.Manage.CheckOut" },
		new string[2] { "Ribbon.ListForm.Display.Manage.ApproveReject", "Ribbon.ListForm.Display.Manage.ApproveReject" },
		new string[2] { "Ribbon.ListForm.Display.Manage.Workflows", "Ribbon.ListForm.Display.Manage.Workflows" },
		new string[2] { "Ribbon.ListForm.Display.Manage.Alert", "Ribbon.ListForm.Display.Manage.Alert" },
		new string[2] { "Ribbon.ListForm.Display.Manage.DistributionListsApproval", "Ribbon.ListForm.Display.Manage.DistributionListsApproval" },
		new string[2] { "Ribbon.ListForm.Display.Manage.DeleteItemVersion", "Ribbon.ListForm.Display.Manage.DeleteItemVersion" },
		new string[2] { "Ribbon.ListForm.Display.Manage.RestoreItemVersion", "Ribbon.ListForm.Display.Manage.RestoreItemVersion" },
		new string[2] { "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow", "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow" },
		new string[2] { "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow", "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow" },
		new string[2] { "Ribbon.ListForm.Display.HealthActions.HealthReportRepair", "Ribbon.ListForm.Display.HealthActions.HealthReportRepair" },
		new string[2] { "Ribbon.ListForm.Display.Solution.Activate", "Ribbon.ListForm.Display.Solution.ActivateSolution" },
		new string[2] { "Ribbon.ListForm.Display.Solution.Deactivate", "Ribbon.ListForm.Display.Solution.DeactivateSolution" },
		new string[2] { "Ribbon.ListForm.Display.Solution.Upgrade", "Ribbon.ListForm.Display.Solution.UpgradeSolution" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.CheckIn", "Ribbon.ListForm.Display.Manage.CheckIn" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.CheckOut", "Ribbon.ListForm.Display.Manage.CheckOut" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.VersionHistory", "Ribbon.ListForm.Display.Manage.VersionHistory" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart", "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml", "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml" },
		new string[2] { "Ribbon.DocLibListForm.Edit.Actions.ManagePermissions", "Ribbon.ListForm.Display.Manage.ManagePermissions" },
		new string[2] { "Ribbon.ListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
		new string[2] { "Ribbon.ListForm.Edit.Actions.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" },
		new string[2] { "Ribbon.ListForm.Edit.Actions.ClaimReleaseTask", "Ribbon.ListForm.Display.Manage.ClaimReleaseTask" },
		new string[2] { "Ribbon.ListForm.Edit.Actions.DistributionListsApproval", "Ribbon.ListForm.Display.Manage.DistributionListsApproval" },
		new string[2] { "Ribbon.ListForm.Edit.Actions.AttachFile", "Ribbon.ListForm.Edit.Actions.AttachFile" },
		new string[2] { "Ribbon.PostListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
		new string[2] { "Ribbon.PostListForm.Edit.Actions.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" }
	};

	private ArrayList enabledToolbarButtons = new ArrayList();

	protected override string DefaultTemplateName
	{
		get
		{
			string text = null;
			if (base.ItemContext.FormContext.Form != null)
			{
				text = base.ItemContext.FormContext.Form.ToolbarTemplateName;
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			if (base.List == null)
			{
				return string.Empty;
			}
			if (base.List.BaseType == SPBaseType.DocumentLibrary)
			{
				switch (base.ControlMode)
				{
				case SPControlMode.Display:
					if (!base.ItemContext.IsCurrentItemVersion)
					{
						return "DocLibDisplayFormVersionToolBar";
					}
					return "DocLibDisplayFormToolBar";
				case SPControlMode.Edit:
					return "DocLibEditFormToolBar";
				case SPControlMode.New:
					return "UploadFormToolBar";
				default:
					return null;
				}
			}
			switch (base.ControlMode)
			{
			case SPControlMode.Display:
				if (!base.ItemContext.IsCurrentItemVersion)
				{
					return "DisplayFormVersionToolBar";
				}
				return "DisplayFormToolBar";
			case SPControlMode.Edit:
				return "EditFormToolBar";
			case SPControlMode.New:
				return "NewFormToolBar";
			default:
				return null;
			}
		}
	}

	public override bool ComponentRequiresPostback => false;

	private WebPart CurrentListFormWebPart
	{
		get
		{
			Control control = this;
			WebPart webPart = null;
			while (control != null && !(control is HtmlForm))
			{
				if (webPart != null)
				{
					return webPart;
				}
				control = control.Parent;
				webPart = control as ListFormWebPart;
				if (webPart == null)
				{
					webPart = control as DataFormWebPart;
				}
			}
			if (webPart != null)
			{
				return webPart;
			}
			return null;
		}
	}

	private void InitializeTrimIds()
	{
		int num = ribbonIdCmds.Length;
		for (int i = 0; i < num; i++)
		{
			TrimRibbonIds.Add(ribbonIdCmds[i][1], ribbonIdCmds[i][0]);
		}
		enabledToolbarButtons.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs args)
	{
		base.OnPreRender(args);
		if (Web.UIVersion <= 3)
		{
			return;
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null)
		{
			return;
		}
		GetEnabledToolbarButtons(this);
		ListFormWebPart listFormWebPart = CurrentListFormWebPart as ListFormWebPart;
		DataFormWebPart dataFormWebPart = CurrentListFormWebPart as DataFormWebPart;
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (listFormWebPart != null)
		{
			nameValueCollection = listFormWebPart.ToolbarTrimmedRibbonIds;
		}
		else if (dataFormWebPart != null)
		{
			nameValueCollection = dataFormWebPart.ToolbarTrimmedRibbonIds;
		}
		if (nameValueCollection == null)
		{
			return;
		}
		foreach (FormButton enabledToolbarButton in enabledToolbarButtons)
		{
			if (!enabledToolbarButton.Visible || string.IsNullOrEmpty(enabledToolbarButton.RibbonCommand))
			{
				continue;
			}
			string[] values = TrimRibbonIds.GetValues(enabledToolbarButton.RibbonCommand);
			if (values != null)
			{
				string[] array = values;
				foreach (string name in array)
				{
					nameValueCollection.Remove(name);
				}
			}
		}
	}

	private void GetEnabledToolbarButtons(Control rootControl)
	{
		foreach (Control control in rootControl.Controls)
		{
			if (control is FormButton value)
			{
				enabledToolbarButtons.Add(value);
			}
			if (control.HasControls())
			{
				GetEnabledToolbarButtons(control);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Web.UIVersion > 3)
		{
			InitializeTrimIds();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		ListFormWebPart listFormWebPart = CurrentListFormWebPart as ListFormWebPart;
		DataFormWebPart dataFormWebPart = CurrentListFormWebPart as DataFormWebPart;
		if (base.RenderContext.CurrentPageComponent == null)
		{
			base.Render(output);
			return;
		}
		if ((listFormWebPart != null && listFormWebPart.ShowToolbarWithRibbon) || (dataFormWebPart != null && dataFormWebPart.ShowToolbarWithRibbon))
		{
			base.Render(output);
			base.RenderContext.CurrentPageComponent.RenderOutput(output);
			return;
		}
		output.Write("<span style=\"display:none\">");
		base.Render(output);
		output.Write("</span>");
		base.RenderContext.CurrentPageComponent.RenderOutput(output);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (CurrentListFormWebPart != null)
		{
			string text = null;
			ListFormWebPart listFormWebPart = CurrentListFormWebPart as ListFormWebPart;
			DataFormWebPart dataFormWebPart = CurrentListFormWebPart as DataFormWebPart;
			if (listFormWebPart != null)
			{
				text = listFormWebPart.Toolbar;
			}
			else if (dataFormWebPart != null)
			{
				text = dataFormWebPart.Toolbar;
			}
			if (!string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings(text, "None"))
			{
				return;
			}
		}
		base.CreateChildControls();
		ToolBar toolBar = (ToolBar)TemplateContainer.FindControl("toolBarTbl");
		if (toolBar != null)
		{
			PAGETYPE pgtype = PAGETYPE.PAGE_INVALID;
			switch (base.ControlMode)
			{
			case SPControlMode.Display:
				pgtype = PAGETYPE.PAGE_DISPLAYFORM;
				break;
			case SPControlMode.Edit:
				pgtype = PAGETYPE.PAGE_EDITFORM;
				break;
			case SPControlMode.New:
				pgtype = PAGETYPE.PAGE_NEWFORM;
				break;
			}
			SPCustomActionElement.AddCustomToolbarButtons(Web, base.List, (base.ControlMode == SPControlMode.New) ? null : ListItem, base.RenderContext, pgtype, toolBar, CurrentListFormWebPart, Page);
			if (base.ControlMode != SPControlMode.Display && !SPUtility.IsCompatibilityLevel15Up)
			{
				RequiredFieldMessage child = new RequiredFieldMessage();
				toolBar.RightButtons.Controls.Add(child);
			}
		}
	}
}
