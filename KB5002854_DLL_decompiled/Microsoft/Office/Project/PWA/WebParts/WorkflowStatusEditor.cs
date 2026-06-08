using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.PWA.WebParts;

public class WorkflowStatusEditor : EditorPart
{
	private PJContext _pjContext;

	private ITemplate _template;

	private HiddenField hdnDisplayTitleAndDescription;

	private HiddenField hdnDisplayTimeline;

	private HiddenField hdnDisplayStage;

	private HiddenField hdnDisplayAllStages;

	private HiddenField hdnAllowExpandCollapse;

	private HiddenField hdnCollapseByDefault;

	private HtmlInputCheckBox idTitleCBox;

	private HtmlInputCheckBox idTimelineCBox;

	private HtmlInputCheckBox idCurrentStageCBox;

	private HtmlInputCheckBox idAllStagesCBox;

	private HtmlInputCheckBox idExpandCollapseCBox;

	private HtmlInputCheckBox idCollapseCBox;

	public WorkflowStatusEditor(PJContext ctx, ITemplate template)
	{
		ID = "WSEditor";
		Title = "Display";
		_pjContext = ctx;
		_template = template;
	}

	protected override void OnInit(EventArgs e)
	{
		Controls.Clear();
		PlaceHolder placeHolder = new PlaceHolder();
		_template.InstantiateIn(placeHolder);
		Controls.Add(placeHolder);
		base.OnInit(e);
		hdnDisplayTitleAndDescription = (HiddenField)FindControl("hdnDisplayTitleAndDescription");
		hdnDisplayTimeline = (HiddenField)FindControl("hdnDisplayTimeline");
		hdnDisplayStage = (HiddenField)FindControl("hdnDisplayStage");
		hdnDisplayAllStages = (HiddenField)FindControl("hdnDisplayAllStages");
		hdnAllowExpandCollapse = (HiddenField)FindControl("hdnAllowExpandCollapse");
		hdnCollapseByDefault = (HiddenField)FindControl("hdnCollapseByDefault");
	}

	protected override void OnLoad(EventArgs e)
	{
		WorkflowStatusPart part = base.WebPartToEdit as WorkflowStatusPart;
		LookupCheckBoxControls();
		idTitleCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnDisplayTitleAndDescription.ClientID + "');";
		idTimelineCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnDisplayTimeline.ClientID + "');";
		idCurrentStageCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnDisplayStage.ClientID + "');";
		idAllStagesCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnDisplayAllStages.ClientID + "');";
		idExpandCollapseCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnAllowExpandCollapse.ClientID + "');";
		idCollapseCBox.Attributes["onclick"] = "ShowStagesClick(event, '" + hdnCollapseByDefault.ClientID + "');";
		InitializeCheckBoxesFromWebPart(part);
	}

	private void LookupCheckBoxControls()
	{
		LookupCheckBoxControl(ref idTitleCBox, "idTitleCBox");
		LookupCheckBoxControl(ref idTimelineCBox, "idTimelineCBox");
		LookupCheckBoxControl(ref idCurrentStageCBox, "idCurrentStageCBox");
		LookupCheckBoxControl(ref idAllStagesCBox, "idAllStagesCBox");
		LookupCheckBoxControl(ref idExpandCollapseCBox, "idExpandCollapseCBox");
		LookupCheckBoxControl(ref idCollapseCBox, "idCollapseCBox");
	}

	private void LookupCheckBoxControl(ref HtmlInputCheckBox control, string controlId)
	{
		if (control == null)
		{
			control = (HtmlInputCheckBox)FindControl(controlId);
		}
	}

	private void InitializeCheckBoxesFromWebPart(WorkflowStatusPart part)
	{
		idTitleCBox.Checked = part.DisplayTitleAndDescription;
		idTimelineCBox.Checked = part.DisplayTimeline;
		idCurrentStageCBox.Checked = part.DisplayStage;
		idAllStagesCBox.Checked = part.DisplayAllStages;
		idExpandCollapseCBox.Checked = part.AllowExpandCollapse;
		idCollapseCBox.Checked = part.CollapseByDefault;
	}

	public override bool ApplyChanges()
	{
		EnsureChildControls();
		if (base.WebPartToEdit is WorkflowStatusPart workflowStatusPart)
		{
			workflowStatusPart.DisplayTitleAndDescription = !string.IsNullOrEmpty(hdnDisplayTitleAndDescription.Value) && Convert.ToBoolean(hdnDisplayTitleAndDescription.Value, CultureInfo.InvariantCulture);
			workflowStatusPart.DisplayTimeline = !string.IsNullOrEmpty(hdnDisplayTimeline.Value) && Convert.ToBoolean(hdnDisplayTimeline.Value, CultureInfo.InvariantCulture);
			workflowStatusPart.DisplayStage = !string.IsNullOrEmpty(hdnDisplayStage.Value) && Convert.ToBoolean(hdnDisplayStage.Value, CultureInfo.InvariantCulture);
			workflowStatusPart.DisplayAllStages = !string.IsNullOrEmpty(hdnDisplayAllStages.Value) && Convert.ToBoolean(hdnDisplayAllStages.Value, CultureInfo.InvariantCulture);
			workflowStatusPart.AllowExpandCollapse = !string.IsNullOrEmpty(hdnAllowExpandCollapse.Value) && Convert.ToBoolean(hdnAllowExpandCollapse.Value, CultureInfo.InvariantCulture);
			workflowStatusPart.CollapseByDefault = !string.IsNullOrEmpty(hdnCollapseByDefault.Value) && Convert.ToBoolean(hdnCollapseByDefault.Value, CultureInfo.InvariantCulture);
			LookupCheckBoxControls();
			InitializeCheckBoxesFromWebPart(workflowStatusPart);
			workflowStatusPart.ApplyWSDisplaySettings();
			return true;
		}
		return false;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		if (base.WebPartToEdit is WorkflowStatusPart workflowStatusPart)
		{
			hdnDisplayTitleAndDescription.Value = workflowStatusPart.DisplayTitleAndDescription.ToString();
			hdnDisplayTimeline.Value = workflowStatusPart.DisplayTimeline.ToString();
			hdnDisplayStage.Value = workflowStatusPart.DisplayStage.ToString();
			hdnDisplayAllStages.Value = workflowStatusPart.DisplayAllStages.ToString();
			hdnAllowExpandCollapse.Value = workflowStatusPart.AllowExpandCollapse.ToString();
			hdnCollapseByDefault.Value = workflowStatusPart.CollapseByDefault.ToString();
		}
	}
}
