using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebControls;

internal class WorkflowDataSourcePropertyDescriptor : PropertyDescriptor
{
	private string _name;

	private int _index;

	public override Type ComponentType => typeof(InitiationParametersDescriptor);

	public override bool IsReadOnly => true;

	public override Type PropertyType => typeof(string);

	public WorkflowDataSourcePropertyDescriptor(string name, int idx)
		: base(name, null)
	{
		_name = name;
		_index = idx;
	}

	public override bool CanResetValue(object o)
	{
		return false;
	}

	public override object GetValue(object o)
	{
		if (o is InitiationParametersDescriptor initiationParametersDescriptor)
		{
			return (string)initiationParametersDescriptor.Values[_index];
		}
		return string.Empty;
	}

	public override void ResetValue(object o)
	{
	}

	public override void SetValue(object o, object value)
	{
	}

	public override bool ShouldSerializeValue(object o)
	{
		return true;
	}
}
