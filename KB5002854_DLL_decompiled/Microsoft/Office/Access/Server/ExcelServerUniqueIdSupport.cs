using System;

namespace Microsoft.Office.Access.Server;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class ExcelServerUniqueIdSupport : Attribute
{
	internal ExcelServerUniqueIdSupport()
	{
	}
}
