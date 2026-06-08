using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityValidator(typeof(FindValueActivityValidator))]
[ToolboxItem(false)]
public class FindValueActivity : Activity, IDynamicPropertyTypeProvider
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(SPItemKey), typeof(FindValueActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(FindValueActivity));

	public static DependencyProperty ExternalListIdProperty = DependencyProperty.Register("ExternalListId", typeof(string), typeof(FindValueActivity));

	public static DependencyProperty ExternalFieldNameProperty = DependencyProperty.Register("ExternalFieldName", typeof(string), typeof(FindValueActivity));

	public static DependencyProperty FindValueProperty = DependencyProperty.Register("FindValue", typeof(object), typeof(FindValueActivity));

	private string valuetype = null;

	[ValidationOption(ValidationOption.Required)]
	public SPItemKey ReturnValue
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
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
	public string ExternalListId
	{
		get
		{
			return (string)GetValue(ExternalListIdProperty);
		}
		set
		{
			SetValue(ExternalListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ExternalFieldName
	{
		get
		{
			return (string)GetValue(ExternalFieldNameProperty);
		}
		set
		{
			SetValue(ExternalFieldNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.None)]
	public object FindValue
	{
		get
		{
			return GetValue(FindValueProperty);
		}
		set
		{
			SetValue(FindValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ValueType
	{
		get
		{
			return valuetype;
		}
		set
		{
			if (!base.DesignMode)
			{
				throw new InvalidOperationException();
			}
			valuetype = value;
		}
	}

	Type IDynamicPropertyTypeProvider.GetPropertyType(IServiceProvider serviceProvider, string propertyName)
	{
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyName == "FindValue" && serviceProvider != null)
		{
			ITypeProvider typeProvider = (ITypeProvider)serviceProvider.GetService(typeof(ITypeProvider));
			if (typeProvider == null)
			{
				throw new InvalidOperationException();
			}
			if (ValueType != null && ValueType.Length > 0)
			{
				return typeProvider.GetType(ValueType, throwOnError: false);
			}
		}
		return null;
	}

	AccessTypes IDynamicPropertyTypeProvider.GetAccessType(IServiceProvider serviceProvider, string propertyName)
	{
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (serviceProvider == null)
		{
			throw new ArgumentNullException("serviceProvider");
		}
		return AccessTypes.Read;
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		try
		{
			ReturnValue = Helper.FindValueWithKey(__Context, ExternalListId, ExternalFieldName, FindValue);
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
			ReturnValue = SPItemKey.Empty;
		}
		return ActivityExecutionStatus.Closed;
	}
}
