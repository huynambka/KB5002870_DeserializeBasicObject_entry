using System;
using System.ComponentModel;

namespace Microsoft.Office.Server.WebControls.Charting;

internal class ParameterDescriptor : PropertyDescriptor
{
	private TypeCode typeCode = TypeCode.String;

	public override Type ComponentType => typeof(WebPart);

	public override bool IsReadOnly => true;

	public override Type PropertyType => typeCode switch
	{
		TypeCode.Boolean => typeof(bool), 
		TypeCode.Byte => typeof(byte), 
		TypeCode.Char => typeof(char), 
		TypeCode.DateTime => typeof(DateTime), 
		TypeCode.Decimal => typeof(decimal), 
		TypeCode.Double => typeof(double), 
		TypeCode.Int16 => typeof(short), 
		TypeCode.Int32 => typeof(int), 
		TypeCode.Int64 => typeof(long), 
		TypeCode.SByte => typeof(sbyte), 
		TypeCode.Single => typeof(float), 
		TypeCode.String => typeof(string), 
		TypeCode.UInt16 => typeof(ushort), 
		TypeCode.UInt32 => typeof(uint), 
		TypeCode.UInt64 => typeof(ulong), 
		_ => typeof(object), 
	};

	public ParameterDescriptor(string name)
		: base(name, null)
	{
	}

	public ParameterDescriptor(string name, TypeCode type)
		: base(name, null)
	{
		typeCode = type;
	}

	public override bool CanResetValue(object component)
	{
		return false;
	}

	public override object GetValue(object component)
	{
		return null;
	}

	public override void ResetValue(object component)
	{
	}

	public override void SetValue(object component, object value)
	{
	}

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}
}
