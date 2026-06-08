using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class SelectedProperty
{
	private PropertyInfo property;

	private string key;

	public PropertyInfo Property => property;

	public string Key => key;

	public SelectedProperty(PropertyInfo property, string key)
	{
		this.property = property;
		this.key = key;
	}
}
