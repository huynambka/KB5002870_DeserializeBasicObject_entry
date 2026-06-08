using System;
using System.ComponentModel;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties;

internal abstract class Property : PropertyDescriptor
{
	protected PropertyAttribute Props;

	private string _dispname;

	public string SQLName => Props.SQLName;

	public uint PID => Props.PID;

	public int Entity => Props.Entity;

	public ConversionType ConvType => Props.ConvType;

	public Security.FieldGroupID Groups => Props.Groups;

	public override Type PropertyType => Props.PropType;

	public override bool IsReadOnly => false;

	public override string DisplayName => _dispname;

	public override string Category => Props.Entity switch
	{
		3 => "Assignment", 
		1 => "Task", 
		2 => "Resource", 
		0 => "Project", 
		4 => "Calendar", 
		_ => null, 
	};

	public override Type ComponentType => Props.Entity switch
	{
		3 => typeof(IAssnData), 
		1 => typeof(ITaskData), 
		2 => typeof(IRscData), 
		0 => typeof(IProjData), 
		4 => typeof(ICalData), 
		_ => null, 
	};

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}

	public override bool CanResetValue(object component)
	{
		return true;
	}

	public Property(string displayname, PropertyAttribute prop)
		: base(prop.SQLName, new Attribute[1] { prop })
	{
		_dispname = displayname;
		Props = Attributes[0] as PropertyAttribute;
		if (Props == null)
		{
			throw new Exception("Node Consistency property descriptors must be given a PropertyAttribute object as the first attribute.");
		}
	}

	public override void ResetValue(object component)
	{
		if (Props.PropType != null && !Props.PropType.IsAbstract)
		{
			SetValue(component, Props.PropType.GetConstructor(new Type[0]).Invoke(null));
		}
	}
}
