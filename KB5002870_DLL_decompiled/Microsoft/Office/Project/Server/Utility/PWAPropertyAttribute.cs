using System;

namespace Microsoft.Office.Project.Server.Utility;

[AttributeUsage(AttributeTargets.Property)]
public sealed class PWAPropertyAttribute : Attribute
{
	private PersistenceType _type;

	public PersistenceType Type => _type;

	public PWAPropertyAttribute(PersistenceType type)
	{
		_type = type;
	}
}
