using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(false)]
public class LookupActivity : Activity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(object), typeof(LookupActivity));

	public static DependencyProperty LookupFunctionProperty = DependencyProperty.Register("LookupFunction", typeof(string), typeof(LookupActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(LookupActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(LookupActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(int), typeof(LookupActivity));

	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(LookupActivity));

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
	public string ListId
	{
		get
		{
			return (string)GetValue(ListIdProperty);
		}
		set
		{
			SetValue(ListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public int ListItem
	{
		get
		{
			return (int)GetValue(ListItemProperty);
		}
		set
		{
			SetValue(ListItemProperty, value);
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
		string lookupFunction = LookupFunction;
		if (lookupFunction.StartsWith("L"))
		{
			switch (lookupFunction)
			{
			case "LookupUser":
			{
				string returnValue = Helper.LookupUser(__Context, ListId, ListItem, FieldName);
				ReturnValue = returnValue;
				break;
			}
			case "LookupDateTime":
			{
				DateTime dateTime = Helper.LookupDateTime(__Context, ListId, ListItem, FieldName);
				ReturnValue = dateTime;
				break;
			}
			case "LookupString":
			{
				string returnValue = Helper.LookupString(__Context, ListId, ListItem, FieldName);
				ReturnValue = returnValue;
				break;
			}
			case "LookupInt":
			{
				int num2 = Helper.LookupInt(__Context, ListId, ListItem, FieldName);
				ReturnValue = num2;
				break;
			}
			case "LookupDouble":
			{
				double num = Helper.LookupDouble(__Context, ListId, ListItem, FieldName);
				ReturnValue = num;
				break;
			}
			case "LookupBool":
			{
				bool flag = Helper.LookupBool(__Context, ListId, ListItem, FieldName);
				ReturnValue = flag;
				break;
			}
			case "LookupFriendlyString":
			{
				string returnValue = Helper.LookupFriendlyString(__Context, ListId, ListItem, FieldName);
				ReturnValue = returnValue;
				break;
			}
			}
		}
		else if (lookupFunction.StartsWith("W"))
		{
			switch (lookupFunction)
			{
			case "WILookupUser":
			{
				string returnValue = Helper.WILookupUser(__Context, FieldName);
				ReturnValue = returnValue;
				break;
			}
			case "WILookupString":
			{
				string returnValue = Helper.WILookupString(__Context, FieldName);
				ReturnValue = returnValue;
				break;
			}
			case "WILookupFriendlyString":
			{
				string returnValue = Helper.WILookupFriendlyString(__Context, FieldName);
				ReturnValue = returnValue;
				break;
			}
			case "WILookupDateTime":
			{
				DateTime dateTime = Helper.WILookupDateTime(__Context, FieldName);
				ReturnValue = dateTime;
				break;
			}
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
