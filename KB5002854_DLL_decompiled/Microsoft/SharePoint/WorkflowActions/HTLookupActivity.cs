using System;
using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(false)]
public class HTLookupActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(HTLookupActivity));

	public static DependencyProperty LookupFunctionProperty = DependencyProperty.Register("LookupFunction", typeof(string), typeof(HTLookupActivity));

	public static DependencyProperty CollectionProperty = DependencyProperty.Register("Collection", typeof(Hashtable), typeof(HTLookupActivity));

	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(HTLookupActivity));

	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(object), typeof(HTLookupActivity));

	[ValidationOption(ValidationOption.Required)]
	public object ReturnValue
	{
		get
		{
			return GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string LookupFunction
	{
		get
		{
			return (string)GetValue(LookupFunctionProperty);
		}
		set
		{
			SetValue(LookupFunctionProperty, value);
		}
	}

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

	[ValidationOption(ValidationOption.Required)]
	public Hashtable Collection
	{
		get
		{
			return (Hashtable)GetValue(CollectionProperty);
		}
		set
		{
			SetValue(CollectionProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string FieldName
	{
		get
		{
			return (string)GetValue(FieldNameProperty);
		}
		set
		{
			SetValue(FieldNameProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		switch (LookupFunction)
		{
		case "HTLookupUser":
		{
			string returnValue = Helper.HTLookupUser(__Context, Collection, FieldName);
			ReturnValue = returnValue;
			break;
		}
		case "HTLookupDateTime":
		{
			DateTime dateTime = Helper.HTLookupDateTime(__Context, Collection, FieldName);
			ReturnValue = dateTime;
			break;
		}
		case "HTLookupString":
		{
			string returnValue = Helper.HTLookupString(__Context, Collection, FieldName);
			ReturnValue = returnValue;
			break;
		}
		case "HTLookupInt":
		{
			int num2 = Helper.HTLookupInt(__Context, Collection, FieldName);
			ReturnValue = num2;
			break;
		}
		case "HTLookupDouble":
		{
			double num = Helper.HTLookupDouble(__Context, Collection, FieldName);
			ReturnValue = num;
			break;
		}
		case "HTLookupBool":
		{
			bool flag = Helper.HTLookupBool(__Context, Collection, FieldName);
			ReturnValue = flag;
			break;
		}
		case "HTLookupFriendlyString":
		{
			string returnValue = Helper.HTLookupFriendlyString(__Context, Collection, FieldName);
			ReturnValue = returnValue;
			break;
		}
		}
		return ActivityExecutionStatus.Closed;
	}
}
