using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class FormulaException : ApplicationException
{
	public FormulaException()
	{
	}

	public FormulaException(string message)
		: base(message)
	{
	}

	public FormulaException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected FormulaException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
