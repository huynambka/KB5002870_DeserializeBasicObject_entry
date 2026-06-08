using System;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

public class ExceptionMap
{
	private string name;

	private Type exceptionType;

	private Type faultExceptionType;

	public string Name => name;

	public Type ExceptionType => exceptionType;

	public Type ServerFaultType
	{
		get
		{
			if (faultExceptionType.IsGenericType)
			{
				Type[] genericArguments = faultExceptionType.GetGenericArguments();
				return genericArguments[0];
			}
			return null;
		}
	}

	public Type FaultExceptionType => faultExceptionType;

	public ExceptionMap(string name, Type exceptionType, Type faultExceptionType)
	{
		this.name = name;
		this.exceptionType = exceptionType;
		this.faultExceptionType = faultExceptionType;
	}
}
