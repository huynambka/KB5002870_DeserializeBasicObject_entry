using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

public class SubmitFileActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(SubmitFileActivity));

	public static DependencyProperty ActionProperty = DependencyProperty.Register("Action", typeof(string), typeof(SubmitFileActivity));

	public static DependencyProperty DestinationProperty = DependencyProperty.Register("Destination", typeof(string), typeof(SubmitFileActivity));

	public static DependencyProperty ExplanationProperty = DependencyProperty.Register("Explanation", typeof(string), typeof(SubmitFileActivity));

	public static DependencyProperty ReturnResultProperty = DependencyProperty.Register("ReturnResult", typeof(string), typeof(SubmitFileActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(SubmitFileActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(SPItemKey), typeof(SubmitFileActivity));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("OFSubmitAction")]
	[ValidationOption(ValidationOption.Optional)]
	public string Action
	{
		get
		{
			return (string)GetValue(ActionProperty);
		}
		set
		{
			SetValue(ActionProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("OFSubmitDestination")]
	[ValidationOption(ValidationOption.Required)]
	public string Destination
	{
		get
		{
			return (string)GetValue(DestinationProperty);
		}
		set
		{
			SetValue(DestinationProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRDescription("OFSubmitExplanation")]
	[ValidationOption(ValidationOption.Optional)]
	public string Explanation
	{
		get
		{
			return (string)GetValue(ExplanationProperty);
		}
		set
		{
			SetValue(ExplanationProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string ReturnResult
	{
		get
		{
			return (string)GetValue(ReturnResultProperty);
		}
		set
		{
			SetValue(ReturnResultProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string __ListId
	{
		get
		{
			return (string)GetValue(__ListIdProperty);
		}
		set
		{
			SetValue(__ListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public SPItemKey __ListItem
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(__ListItemProperty);
		}
		set
		{
			SetValue(__ListItemProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		ReturnResult = Helper.SubmitFile(Helper.GetHostInterface<ISharePointService>(context), __Context, Action, Destination, Explanation, __ListId, __ListItem, base.WorkflowInstanceId);
		return ActivityExecutionStatus.Closed;
	}
}
