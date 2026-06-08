using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal class ServerErrorHandler : IErrorHandler
{
	private ExceptionFault exceptionFault;

	internal ServerErrorHandler(ExceptionFault exceptionFault)
	{
		this.exceptionFault = exceptionFault;
	}

	public bool HandleError(Exception error)
	{
		return true;
	}

	public void ProvideFault(Exception error, MessageVersion version, ref Message fault)
	{
		string text = null;
		string text2 = null;
		MessageFault messageFault;
		if (error.GetType() == typeof(FaultException))
		{
			FaultException ex = error as FaultException;
			FaultException<DefaultServerFault> ex2 = new FaultException<DefaultServerFault>(new DefaultServerFault(error));
			messageFault = ex2.CreateMessageFault();
			FaultCode code = new FaultCode("Infrastructure failure");
			FaultReason reason = new FaultReason((!string.IsNullOrEmpty(error.Message)) ? error.Message : "Unknown");
			text2 = ((!string.IsNullOrEmpty(ex.Action)) ? ex.Action : "Unknown");
			messageFault = MessageFault.CreateFault(code, reason);
		}
		else if (error.GetType() == typeof(FaultException<ServerExecutionFault>))
		{
			FaultException<ServerExecutionFault> ex3 = error as FaultException<ServerExecutionFault>;
			text2 = OperationContext.Current.RequestContext.RequestMessage.Headers.Action;
			messageFault = ex3.CreateMessageFault();
		}
		else
		{
			text = OperationContext.Current.RequestContext.RequestMessage.Headers.Action;
			ExceptionMap serverFault = exceptionFault.GetServerFault(text, error);
			Type type = null;
			Type type2 = null;
			if (serverFault == null)
			{
				type = typeof(DefaultServerFault);
				type2 = typeof(FaultException<DefaultServerFault>);
			}
			else
			{
				type = serverFault.ServerFaultType;
				type2 = serverFault.FaultExceptionType;
				text2 = text + serverFault.Name;
			}
			object[] args = new object[1] { error };
			ServerFault serverFault2 = (ServerFault)Activator.CreateInstance(type, args);
			object[] args2 = new object[1] { serverFault2 };
			FaultException ex4 = (FaultException)Activator.CreateInstance(type2, args2);
			messageFault = ex4.CreateMessageFault();
		}
		fault = Message.CreateMessage(version, messageFault, string.IsNullOrEmpty(text2) ? "urn:Unknown" : text2);
	}
}
