using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class ExternalClassApiAttribute : Attribute
{
	public string FullyQualifiedName { get; private set; }

	public ExternalClassApiAttribute(string fullyQualifiedName)
	{
		FullyQualifiedName = fullyQualifiedName;
	}
}
