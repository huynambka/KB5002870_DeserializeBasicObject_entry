using System;
using System.ServiceModel;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal abstract class TranslationServiceException : Exception
{
	public TranslationServiceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public TranslationServiceException(string message)
		: base(message)
	{
	}

	public TranslationServiceException()
	{
	}

	public abstract FaultException ToFaultException();
}
