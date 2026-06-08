using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDatabaseFromWebProj
{
	public object Convert(MspConversionType conversionType, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ConvertToDataEditFromWebProj convertToDataEditFromWebProj = new ConvertToDataEditFromWebProj();
		return convertToDataEditFromWebProj.Convert(conversionType, value);
	}

	public double Units(object units)
	{
		return System.Convert.ToDouble(units) * 10000.0;
	}
}
