namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal abstract class XmlElementValue
{
	internal string Name { get; private set; }

	internal CsdlLocation Location { get; private set; }

	internal abstract object UntypedValue { get; }

	internal abstract bool IsUsed { get; }

	internal virtual bool IsText => false;

	internal virtual string TextValue => ValueAs<string>();

	internal XmlElementValue(string elementName, CsdlLocation elementLocation)
	{
		Name = elementName;
		Location = elementLocation;
	}

	internal virtual TValue ValueAs<TValue>() where TValue : class
	{
		return UntypedValue as TValue;
	}
}
internal class XmlElementValue<TValue> : XmlElementValue
{
	private readonly TValue value;

	private bool isUsed;

	internal override bool IsText => false;

	internal override bool IsUsed => isUsed;

	internal override object UntypedValue => value;

	internal TValue Value
	{
		get
		{
			isUsed = true;
			return value;
		}
	}

	internal XmlElementValue(string name, CsdlLocation location, TValue newValue)
		: base(name, location)
	{
		value = newValue;
	}

	internal override T ValueAs<T>()
	{
		return Value as T;
	}
}
