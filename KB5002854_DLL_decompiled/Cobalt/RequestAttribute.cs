using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class RequestAttribute : Attribute
{
	public RequestCategory RequestCategory { get; private set; }

	public RequestAttribute(RequestCategory requestCategory)
	{
		RequestCategory = requestCategory;
	}
}
