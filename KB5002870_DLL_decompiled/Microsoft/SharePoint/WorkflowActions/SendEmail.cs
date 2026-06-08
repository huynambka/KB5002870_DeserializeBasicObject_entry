using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(SendEmail), "Resources.SendEmail.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class SendEmail : CallExternalMethodActivity
{
	public static DependencyProperty WorkflowIdProperty = DependencyProperty.Register("WorkflowId", typeof(Guid), typeof(SendEmail), new PropertyMetadata(Guid.Empty));

	public static DependencyProperty IncludeStatusProperty = DependencyProperty.Register("IncludeStatus", typeof(bool), typeof(SendEmail), new PropertyMetadata(false));

	public static DependencyProperty HeadersProperty = DependencyProperty.Register("Headers", typeof(StringDictionary), typeof(SendEmail));

	public static DependencyProperty ToProperty = DependencyProperty.Register("To", typeof(string), typeof(SendEmail));

	public static DependencyProperty CCProperty = DependencyProperty.Register("CC", typeof(string), typeof(SendEmail));

	public static DependencyProperty BCCProperty = DependencyProperty.Register("BCC", typeof(string), typeof(SendEmail));

	public static DependencyProperty FromProperty = DependencyProperty.Register("From", typeof(string), typeof(SendEmail));

	public static DependencyProperty SubjectProperty = DependencyProperty.Register("Subject", typeof(string), typeof(SendEmail));

	public static DependencyProperty BodyProperty = DependencyProperty.Register("Body", typeof(string), typeof(SendEmail));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ISharePointService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "SendEmail";

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[SRDescription("EmailDescWorkflowId")]
	[ValidationOption(ValidationOption.Optional)]
	public Guid WorkflowId
	{
		get
		{
			Guid guid = (Guid)GetValue(WorkflowIdProperty);
			if (Guid.Empty == guid)
			{
				try
				{
					guid = WorkflowEnvironment.WorkflowInstanceId;
				}
				catch
				{
				}
			}
			return guid;
		}
		set
		{
			SetValue(WorkflowIdProperty, value);
		}
	}

	[SRDescription("EmailDescIncludeStatus")]
	[ValidationOption(ValidationOption.Required)]
	public bool IncludeStatus
	{
		get
		{
			return (bool)GetValue(IncludeStatusProperty);
		}
		set
		{
			SetValue(IncludeStatusProperty, value);
		}
	}

	[SRDescription("EmailDescHeaders")]
	[ValidationOption(ValidationOption.Required)]
	public StringDictionary Headers
	{
		get
		{
			return (StringDictionary)GetValue(HeadersProperty);
		}
		set
		{
			SetValue(HeadersProperty, value);
		}
	}

	[SRDescription("EmailDescTo")]
	[ValidationOption(ValidationOption.Optional)]
	public string To
	{
		get
		{
			return (string)GetValue(ToProperty);
		}
		set
		{
			SetValue(ToProperty, value);
		}
	}

	[SRDescription("EmailDescCC")]
	[ValidationOption(ValidationOption.Optional)]
	public string CC
	{
		get
		{
			return (string)GetValue(CCProperty);
		}
		set
		{
			SetValue(CCProperty, value);
		}
	}

	[SRDescription("EmailDescBCC")]
	[ValidationOption(ValidationOption.Optional)]
	public string BCC
	{
		get
		{
			return (string)GetValue(BCCProperty);
		}
		set
		{
			SetValue(BCCProperty, value);
		}
	}

	[SRDescription("EmailDescFrom")]
	[ValidationOption(ValidationOption.Optional)]
	public string From
	{
		get
		{
			return (string)GetValue(FromProperty);
		}
		set
		{
			SetValue(FromProperty, value);
		}
	}

	[SRDescription("EmailDescSubject")]
	[ValidationOption(ValidationOption.Optional)]
	public string Subject
	{
		get
		{
			return (string)GetValue(SubjectProperty);
		}
		set
		{
			SetValue(SubjectProperty, value);
		}
	}

	[SRDescription("EmailDescBody")]
	[ValidationOption(ValidationOption.Required)]
	public string Body
	{
		get
		{
			return (string)GetValue(BodyProperty);
		}
		set
		{
			SetValue(BodyProperty, value);
		}
	}

	public SendEmail()
	{
		InterfaceType = typeof(ISharePointService);
		MethodName = "SendEmail";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		StringDictionary stringDictionary = Headers;
		if (stringDictionary == null)
		{
			stringDictionary = new StringDictionary();
		}
		if (!string.IsNullOrEmpty(To))
		{
			stringDictionary["to"] = To;
		}
		if (!string.IsNullOrEmpty(From))
		{
			stringDictionary["from"] = From;
		}
		if (!string.IsNullOrEmpty(CC))
		{
			stringDictionary["cc"] = CC;
		}
		if (!string.IsNullOrEmpty(BCC))
		{
			stringDictionary["bcc"] = BCC;
		}
		if (!string.IsNullOrEmpty(Subject))
		{
			stringDictionary["subject"] = Subject;
		}
		base.ParameterBindings["workflowId"].Value = WorkflowId;
		base.ParameterBindings["includeStatus"].Value = IncludeStatus;
		base.ParameterBindings["headers"].Value = stringDictionary;
		base.ParameterBindings["body"].Value = Body;
	}
}
