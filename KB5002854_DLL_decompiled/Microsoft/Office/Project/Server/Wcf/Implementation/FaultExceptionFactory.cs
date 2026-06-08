using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal static class FaultExceptionFactory
{
	internal static Exception ConvertContextErrorsIntoFaultException(IPSError error)
	{
		ServerExecutionFault serverExecutionFault = new ServerExecutionFault(error.GetAllErrorsXml());
		serverExecutionFault.LastError = (int)error.LastError;
		return new FaultException<ServerExecutionFault>(serverExecutionFault, "The creator of this fault did not specify a Reason.", new FaultCode("server"));
	}
}
