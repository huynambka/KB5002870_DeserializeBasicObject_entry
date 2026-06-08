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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002338 RID: 9016
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormToolBar : FormComponent
	{
		// Token: 0x1700697B RID: 27003
		// (get) Token: 0x060161DB RID: 90587 RVA: 0x00875C8C File Offset: 0x00873E8C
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
				else
				{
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
		}

		// Token: 0x1700697C RID: 27004
		// (get) Token: 0x060161DC RID: 90588 RVA: 0x00875D70 File Offset: 0x00873F70
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060161DD RID: 90589 RVA: 0x00875D74 File Offset: 0x00873F74
		private void InitializeTrimIds()
		{
			int num = FormToolBar.ribbonIdCmds.Length;
			for (int i = 0; i < num; i++)
			{
				this.TrimRibbonIds.Add(FormToolBar.ribbonIdCmds[i][1], FormToolBar.ribbonIdCmds[i][0]);
			}
			this.enabledToolbarButtons.Clear();
		}

		// Token: 0x060161DE RID: 90590 RVA: 0x00875DC0 File Offset: 0x00873FC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			if (this.Web.UIVersion <= 3)
			{
				return;
			}
			if (SPRibbon.GetCurrent(this.Page) == null)
			{
				return;
			}
			this.GetEnabledToolbarButtons(this);
			ListFormWebPart listFormWebPart = this.CurrentListFormWebPart as ListFormWebPart;
			DataFormWebPart dataFormWebPart = this.CurrentListFormWebPart as DataFormWebPart;
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (listFormWebPart != null)
			{
				nameValueCollection = listFormWebPart.ToolbarTrimmedRibbonIds;
			}
			else if (dataFormWebPart != null)
			{
				nameValueCollection = dataFormWebPart.ToolbarTrimmedRibbonIds;
			}
			if (nameValueCollection != null)
			{
				foreach (object obj in this.enabledToolbarButtons)
				{
					FormButton formButton = (FormButton)obj;
					if (formButton.Visible && !string.IsNullOrEmpty(formButton.RibbonCommand))
					{
						string[] values = this.TrimRibbonIds.GetValues(formButton.RibbonCommand);
						if (values != null)
						{
							foreach (string text in values)
							{
								nameValueCollection.Remove(text);
							}
						}
					}
				}
			}
		}

		// Token: 0x060161DF RID: 90591 RVA: 0x00875ED8 File Offset: 0x008740D8
		private void GetEnabledToolbarButtons(Control rootControl)
		{
			foreach (object obj in rootControl.Controls)
			{
				Control control = (Control)obj;
				FormButton formButton = control as FormButton;
				if (formButton != null)
				{
					this.enabledToolbarButtons.Add(formButton);
				}
				if (control.HasControls())
				{
					this.GetEnabledToolbarButtons(control);
				}
			}
		}

		// Token: 0x060161E0 RID: 90592 RVA: 0x00875F50 File Offset: 0x00874150
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Web.UIVersion <= 3)
			{
				return;
			}
			this.InitializeTrimIds();
		}

		// Token: 0x060161E1 RID: 90593 RVA: 0x00875F70 File Offset: 0x00874170
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			ListFormWebPart listFormWebPart = this.CurrentListFormWebPart as ListFormWebPart;
			DataFormWebPart dataFormWebPart = this.CurrentListFormWebPart as DataFormWebPart;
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

		// Token: 0x1700697D RID: 27005
		// (get) Token: 0x060161E2 RID: 90594 RVA: 0x00876008 File Offset: 0x00874208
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

		// Token: 0x060161E3 RID: 90595 RVA: 0x0087604C File Offset: 0x0087424C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.CurrentListFormWebPart != null)
			{
				string text = null;
				ListFormWebPart listFormWebPart = this.CurrentListFormWebPart as ListFormWebPart;
				DataFormWebPart dataFormWebPart = this.CurrentListFormWebPart as DataFormWebPart;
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
			ToolBar toolBar = (ToolBar)this.TemplateContainer.FindControl("toolBarTbl");
			if (toolBar == null)
			{
				return;
			}
			PAGETYPE pagetype = PAGETYPE.PAGE_INVALID;
			switch (base.ControlMode)
			{
			case SPControlMode.Display:
				pagetype = PAGETYPE.PAGE_DISPLAYFORM;
				break;
			case SPControlMode.Edit:
				pagetype = PAGETYPE.PAGE_EDITFORM;
				break;
			case SPControlMode.New:
				pagetype = PAGETYPE.PAGE_NEWFORM;
				break;
			}
			SPCustomActionElement.AddCustomToolbarButtons(this.Web, base.List, (base.ControlMode == SPControlMode.New) ? null : this.ListItem, base.RenderContext, pagetype, toolBar, this.CurrentListFormWebPart, this.Page);
			if (base.ControlMode != SPControlMode.Display && !SPUtility.IsCompatibilityLevel15Up)
			{
				RequiredFieldMessage requiredFieldMessage = new RequiredFieldMessage();
				toolBar.RightButtons.Controls.Add(requiredFieldMessage);
			}
		}

		// Token: 0x0400E33F RID: 58175
		private NameValueCollection TrimRibbonIds = new NameValueCollection();

		// Token: 0x0400E340 RID: 58176
		internal static string[][] ribbonIdCmds = new string[][]
		{
			new string[] { "Ribbon.ListForm.Display.Manage.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" },
			new string[] { "Ribbon.ListForm.Display.Manage.EnterFolder", "Ribbon.ListForm.Display.Manage.EnterFolder" },
			new string[] { "Ribbon.ListForm.Display.Manage.ClaimReleaseTask", "Ribbon.ListForm.Display.Manage.ClaimReleaseTask" },
			new string[] { "Ribbon.ListForm.Display.Manage.ManageCopies", "Ribbon.ListForm.Display.Manage.ManageCopies" },
			new string[] { "Ribbon.ListForm.Display.Manage.CheckIn", "Ribbon.ListForm.Display.Manage.CheckIn" },
			new string[] { "Ribbon.ListForm.Display.Manage.CheckOut", "Ribbon.ListForm.Display.Manage.CheckOut" },
			new string[] { "Ribbon.ListForm.Display.Manage.ApproveReject", "Ribbon.ListForm.Display.Manage.ApproveReject" },
			new string[] { "Ribbon.ListForm.Display.Manage.Workflows", "Ribbon.ListForm.Display.Manage.Workflows" },
			new string[] { "Ribbon.ListForm.Display.Manage.Alert", "Ribbon.ListForm.Display.Manage.Alert" },
			new string[] { "Ribbon.ListForm.Display.Manage.DistributionListsApproval", "Ribbon.ListForm.Display.Manage.DistributionListsApproval" },
			new string[] { "Ribbon.ListForm.Display.Manage.DeleteItemVersion", "Ribbon.ListForm.Display.Manage.DeleteItemVersion" },
			new string[] { "Ribbon.ListForm.Display.Manage.RestoreItemVersion", "Ribbon.ListForm.Display.Manage.RestoreItemVersion" },
			new string[] { "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow", "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow" },
			new string[] { "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow", "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow" },
			new string[] { "Ribbon.ListForm.Display.HealthActions.HealthReportRepair", "Ribbon.ListForm.Display.HealthActions.HealthReportRepair" },
			new string[] { "Ribbon.ListForm.Display.Solution.Activate", "Ribbon.ListForm.Display.Solution.ActivateSolution" },
			new string[] { "Ribbon.ListForm.Display.Solution.Deactivate", "Ribbon.ListForm.Display.Solution.DeactivateSolution" },
			new string[] { "Ribbon.ListForm.Display.Solution.Upgrade", "Ribbon.ListForm.Display.Solution.UpgradeSolution" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.CheckIn", "Ribbon.ListForm.Display.Manage.CheckIn" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.CheckOut", "Ribbon.ListForm.Display.Manage.CheckOut" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.VersionHistory", "Ribbon.ListForm.Display.Manage.VersionHistory" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart", "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml", "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml" },
			new string[] { "Ribbon.DocLibListForm.Edit.Actions.ManagePermissions", "Ribbon.ListForm.Display.Manage.ManagePermissions" },
			new string[] { "Ribbon.ListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
			new string[] { "Ribbon.ListForm.Edit.Actions.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" },
			new string[] { "Ribbon.ListForm.Edit.Actions.ClaimReleaseTask", "Ribbon.ListForm.Display.Manage.ClaimReleaseTask" },
			new string[] { "Ribbon.ListForm.Edit.Actions.DistributionListsApproval", "Ribbon.ListForm.Display.Manage.DistributionListsApproval" },
			new string[] { "Ribbon.ListForm.Edit.Actions.AttachFile", "Ribbon.ListForm.Edit.Actions.AttachFile" },
			new string[] { "Ribbon.PostListForm.Edit.Actions.DeleteItem", "Ribbon.ListForm.Display.Manage.DeleteItem" },
			new string[] { "Ribbon.PostListForm.Edit.Actions.EditSeries", "Ribbon.ListForm.Display.Manage.EditSeries" }
		};

		// Token: 0x0400E341 RID: 58177
		private ArrayList enabledToolbarButtons = new ArrayList();
	}
}
