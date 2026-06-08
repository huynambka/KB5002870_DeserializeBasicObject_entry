using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToWebProjFromDatabase
{
	public double Units(object units)
	{
		return System.Convert.ToDouble(units) / 10000.0;
	}
}
