using System.ComponentModel;

namespace Microsoft.AnalysisServices;

internal sealed class PropertyMapping : MemberMapping
{
	private PropertyDescriptor field;

	public PropertyMapping(string name, string ns, PropertyDescriptor field)
		: base(field.PropertyType, name, ns, field.IsReadOnly)
	{
		this.field = field;
	}

	public override void SetValue(object obj, object value)
	{
		field.SetValue(obj, value);
	}

	public override object GetValue(object obj)
	{
		return field.GetValue(obj);
	}
}
