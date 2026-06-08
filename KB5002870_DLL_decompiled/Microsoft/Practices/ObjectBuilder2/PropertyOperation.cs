using System;
using System.Globalization;

namespace Microsoft.Practices.ObjectBuilder2;

public abstract class PropertyOperation : BuildOperation
{
	private readonly string propertyName;

	public string PropertyName => propertyName;

	protected PropertyOperation(Type typeBeingConstructed, string propertyName)
		: base(typeBeingConstructed)
	{
		this.propertyName = propertyName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, GetDescriptionFormat(), base.TypeBeingConstructed.Name, propertyName);
	}

	protected abstract string GetDescriptionFormat();
}
