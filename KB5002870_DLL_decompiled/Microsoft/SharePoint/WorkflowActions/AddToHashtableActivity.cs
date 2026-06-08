using System;
using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(AddToHashtableActivityValidator))]
[ToolboxItem(false)]
public class AddToHashtableActivity : Activity, IDynamicPropertyTypeProvider
{
	public static DependencyProperty CollectionProperty = DependencyProperty.Register("Collection", typeof(Hashtable), typeof(AddToHashtableActivity));

	public static DependencyProperty KeyProperty = DependencyProperty.Register("Key", typeof(string), typeof(AddToHashtableActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(AddToHashtableActivity));

	private string valuetype = null;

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
	public string Key
	{
		get
		{
			return (string)GetValue(KeyProperty);
		}
		set
		{
			SetValue(KeyProperty, value);
		}
	}

	[ValidationOption(ValidationOption.None)]
	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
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
		if (propertyName == "Value" && serviceProvider != null)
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
		Hashtable hashtable = Collection;
		if (hashtable == null)
		{
			hashtable = (Collection = new Hashtable());
		}
		object value = Value;
		string key = Key;
		hashtable[key] = value;
		return ActivityExecutionStatus.Closed;
	}
}
