using System;

namespace Microsoft.AnalysisServices.Turtle;

public class CompareSchemaException : Exception
{
	public CompareSchemaException(MetadataObject objLhs, MetadataObject objRhs, string message)
		: base($"{objLhs} vs {objRhs}: {message}")
	{
	}

	internal CompareSchemaException(MetadataObject objLhs, MetadataObject objRhs, string format, params object[] args)
		: this(objLhs, objRhs, string.Format(format, args))
	{
	}
}
