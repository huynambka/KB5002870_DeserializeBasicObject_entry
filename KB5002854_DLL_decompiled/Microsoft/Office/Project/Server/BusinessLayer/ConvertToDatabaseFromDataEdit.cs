using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDatabaseFromDataEdit
{
	public double Units(object units)
	{
		return System.Convert.ToDouble(units);
	}

	public short PercentComplete(double percentComplete)
	{
		return (short)(percentComplete + 0.5);
	}
}
