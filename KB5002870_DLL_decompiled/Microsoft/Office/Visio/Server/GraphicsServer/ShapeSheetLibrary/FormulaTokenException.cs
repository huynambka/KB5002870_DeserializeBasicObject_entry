using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

[Serializable]
internal class FormulaTokenException : Exception
{
	public FormulaTokenException()
	{
	}

	public FormulaTokenException(string message)
		: base(message)
	{
	}

	public FormulaTokenException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected FormulaTokenException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
