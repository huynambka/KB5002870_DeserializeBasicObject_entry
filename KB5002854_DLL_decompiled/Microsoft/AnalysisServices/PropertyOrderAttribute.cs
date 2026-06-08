using System;

namespace Microsoft.AnalysisServices;

[AttributeUsage(AttributeTargets.Property)]
public class PropertyOrderAttribute : Attribute
{
	private int order;

	public int Order => order;

	public PropertyOrderAttribute(int order)
	{
		this.order = order;
	}
}
