using System;
using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface.TranslationFaults;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class ServiceUnavailableException : TranslationServiceException
{
	private ServiceUnavailableReason _003Cbacking_store_003EReason;

	private int _003Cbacking_store_003ESuggestedWaitMilliseconds;

	public int SuggestedWaitMilliseconds
	{
		get
		{
			return _003Cbacking_store_003ESuggestedWaitMilliseconds;
		}
		set
		{
			_003Cbacking_store_003ESuggestedWaitMilliseconds = value;
		}
	}

	public ServiceUnavailableReason Reason
	{
		get
		{
			return _003Cbacking_store_003EReason;
		}
		set
		{
			_003Cbacking_store_003EReason = value;
		}
	}

	public ServiceUnavailableException(string message, Exception innerException, ServiceUnavailableReason reason)
		: base(message, innerException)
	{
		Reason = reason;
		SuggestedWaitMilliseconds = -1;
	}

	public ServiceUnavailableException(string message, Exception innerException, ServiceUnavailableReason reason, int suggestedWaitMilliseconds)
		: base(message, innerException)
	{
		Reason = reason;
		SuggestedWaitMilliseconds = suggestedWaitMilliseconds;
	}

	public ServiceUnavailableException(Exception innerException, ServiceUnavailableReason reason)
		: base(null, innerException)
	{
		Reason = reason;
		SuggestedWaitMilliseconds = -1;
	}

	public ServiceUnavailableException(Exception innerException, ServiceUnavailableReason reason, int suggestedWaitMilliseconds)
		: base(null, innerException)
	{
		Reason = reason;
		SuggestedWaitMilliseconds = suggestedWaitMilliseconds;
	}

	public override string ToString()
	{
		return string.Concat(str1: (InnerException == null) ? "" : (" Inner exception: " + InnerException.Message), str0: "ServiceUnavailableException Reason: " + (ServiceUnavailableReason)(object)Reason);
	}

	public override FaultException ToFaultException()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		return new FaultException<ServiceUnavailableFault>(new ServiceUnavailableFault((ServiceUnavailableReason)Reason));
	}
}
