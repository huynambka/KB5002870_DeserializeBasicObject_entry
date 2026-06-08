using System;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmPropertyValue : IEdmPropertyValue, IEdmDelayedValue
{
	private readonly string name;

	private IEdmValue value;

	public string Name => name;

	public IEdmValue Value
	{
		get
		{
			return value;
		}
		set
		{
			EdmUtil.CheckArgumentNull(value, "value");
			if (this.value != null)
			{
				throw new InvalidOperationException(Strings.ValueHasAlreadyBeenSet);
			}
			this.value = value;
		}
	}

	public EdmPropertyValue(string name)
	{
		EdmUtil.CheckArgumentNull(name, "name");
		this.name = name;
	}

	public EdmPropertyValue(string name, IEdmValue value)
	{
		EdmUtil.CheckArgumentNull(name, "name");
		EdmUtil.CheckArgumentNull(value, "value");
		this.name = name;
		this.value = value;
	}
}
