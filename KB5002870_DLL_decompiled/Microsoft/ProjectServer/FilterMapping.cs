using System;

namespace Microsoft.ProjectServer;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public sealed class FilterMapping : Attribute
{
	private string _methodName;

	public string MethodName => _methodName;

	public FilterMapping(string methodName)
	{
		if (string.IsNullOrWhiteSpace(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		_methodName = methodName;
	}
}
