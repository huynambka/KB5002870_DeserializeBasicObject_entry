using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDataEditFromDatabase
{
	public double Units(object units)
	{
		return System.Convert.ToDouble(units);
	}
}
