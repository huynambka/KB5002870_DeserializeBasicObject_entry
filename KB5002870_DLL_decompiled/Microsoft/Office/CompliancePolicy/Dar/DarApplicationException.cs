using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.Dar;

[DataContract]
public class DarApplicationException : ApplicationException
{
	public enum ErrorType
	{
		DarAggregateDisabled,
		NotEnoughResources
	}

	public ErrorType ExceptionType { get; set; }

	public DarApplicationException(ErrorType exceptionType, string message)
		: base(message)
	{
		ExceptionType = exceptionType;
	}

	public DarApplicationException(ErrorType exceptionType)
		: this(exceptionType, exceptionType.ToString())
	{
	}
}
