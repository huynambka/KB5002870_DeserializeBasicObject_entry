using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
public class ProjectChartException : Exception
{
	public ProjectChartException()
	{
	}

	public ProjectChartException(string message)
		: base(message)
	{
	}

	public ProjectChartException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ProjectChartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
