using System;

namespace Microsoft.Office.Access.Services;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class ExcelServerUniqueIdSupport : Attribute
{
	internal ExcelServerUniqueIdSupport()
	{
	}
}
