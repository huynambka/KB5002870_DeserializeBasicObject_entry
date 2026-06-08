namespace Microsoft.OData.Edm.Validation;

public class ObjectLocation : EdmLocation
{
	public object Object { get; private set; }

	internal ObjectLocation(object obj)
	{
		Object = obj;
	}

	public override string ToString()
	{
		return "(" + Object.ToString() + ")";
	}
}
