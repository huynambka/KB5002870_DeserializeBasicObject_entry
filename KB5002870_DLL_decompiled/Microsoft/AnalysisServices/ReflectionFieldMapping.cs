using System.Reflection;

namespace Microsoft.AnalysisServices;

internal sealed class ReflectionFieldMapping : MemberMapping
{
	private MemberInfo field;

	public ReflectionFieldMapping(string name, string ns, FieldInfo field)
		: base(field.FieldType, name, ns, isReadOnly: false)
	{
		this.field = field;
	}

	public ReflectionFieldMapping(string name, string ns, PropertyInfo field)
		: base(field.PropertyType, name, ns, !field.CanWrite)
	{
		this.field = field;
	}

	public override void SetValue(object obj, object value)
	{
		if (field is FieldInfo)
		{
			((FieldInfo)field).SetValue(obj, value);
		}
		else
		{
			((PropertyInfo)field).SetValue(obj, value, new object[0]);
		}
	}

	public override object GetValue(object obj)
	{
		if (field is FieldInfo)
		{
			return ((FieldInfo)field).GetValue(obj);
		}
		return ((PropertyInfo)field).GetValue(obj, new object[0]);
	}
}
