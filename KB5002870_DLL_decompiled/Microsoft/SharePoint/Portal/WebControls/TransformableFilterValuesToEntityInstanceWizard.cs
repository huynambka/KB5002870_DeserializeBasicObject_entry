using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class TransformableFilterValuesToEntityInstanceWizard : Wizard, ITransformerConfigurationControl
{
	private TransformableFilterValuesToEntityInstanceTransformer owner;

	private static readonly object EventCancelled = new object();

	private static readonly object EventSucceeded = new object();

	private DropDownList consumerEntityNames;

	private IMetadataCatalog metadataCatalog;

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	public event EventHandler Cancelled
	{
		add
		{
			base.Events.AddHandler(EventCancelled, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventCancelled, value);
		}
	}

	public event EventHandler Succeeded
	{
		add
		{
			base.Events.AddHandler(EventSucceeded, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventSucceeded, value);
		}
	}

	public TransformableFilterValuesToEntityInstanceWizard(TransformableFilterValuesToEntityInstanceTransformer owner)
	{
		this.owner = owner;
	}

	protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
	{
		string[] array = BdcUtility.SplitStrings(consumerEntityNames.SelectedValue);
		owner.SelectedConsumerEntity = BdcUtility.GetEntity(MetadataCatalog, array[1], array[0]);
		OnSucceeded(EventArgs.Empty);
		base.OnFinishButtonClick(e);
	}

	protected override void OnInit(EventArgs e)
	{
		DisplayCancelButton = true;
		DisplaySideBar = false;
		CancelButtonText = StringResourceManager.GetString((LocStringId)6311);
		FinishCompleteButtonText = StringResourceManager.GetString((LocStringId)6312);
		if (Page != null)
		{
			Page.RegisterRequiresControlState(this);
			Page.PreRenderComplete += OnPagePreRenderComplete;
		}
		base.OnInit(e);
	}

	protected override void OnCancelButtonClick(EventArgs e)
	{
		OnCancelled(EventArgs.Empty);
		base.OnCancelButtonClick(e);
	}

	protected override void LoadControlState(object savedState)
	{
		CreateWizardSteps();
		base.LoadControlState((object)null);
	}

	private void CreateWizardSteps()
	{
		WizardStep wizardStep = new WizardStep();
		wizardStep.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)6313) + "&nbsp;"));
		Label label = new Label();
		label.Text = owner.FilterValues.ParameterName;
		label.Font.Bold = true;
		wizardStep.Controls.Add(label);
		wizardStep.Controls.Add(new LiteralControl("<br>"));
		wizardStep.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)6314) + "&nbsp;"));
		consumerEntityNames = new DropDownList();
		IList<IEntity> consumerEntities = owner.GetConsumerEntities();
		foreach (IEntity item in consumerEntities)
		{
			consumerEntityNames.Items.Add(new ListItem(((IMetadataStruct)item).Name, BdcUtility.CombineStrings(new string[2]
			{
				((IMetadataStruct)item).Name,
				((IDataClass)item).Namespace
			})));
		}
		wizardStep.Controls.Add(consumerEntityNames);
		WizardSteps.Add(wizardStep);
	}

	private void OnCancelled(EventArgs e)
	{
		((EventHandler)base.Events[EventCancelled])?.Invoke(this, e);
	}

	private void OnSucceeded(EventArgs e)
	{
		((EventHandler)base.Events[EventSucceeded])?.Invoke(this, e);
	}

	private void OnPagePreRenderComplete(object sender, EventArgs e)
	{
		WizardSteps.Clear();
		ClearChildState();
		CreateWizardSteps();
		ActiveStepIndex = 0;
	}
}
