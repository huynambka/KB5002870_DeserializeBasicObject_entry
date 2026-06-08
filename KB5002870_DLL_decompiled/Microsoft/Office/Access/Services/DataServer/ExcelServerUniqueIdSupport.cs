using System;

namespace Microsoft.Office.Access.Services.DataServer;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class ExcelServerUniqueIdSupport : Attribute
{
	internal ExcelServerUniqueIdSupport()
	{
	}
}
