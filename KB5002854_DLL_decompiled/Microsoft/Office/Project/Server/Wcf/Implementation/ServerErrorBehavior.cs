using System;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal class ServerErrorBehavior : IServiceBehavior
{
	private BaseServerFaultMap serverFaultMap;

	public ServerErrorBehavior()
		: this(null)
	{
	}

	public ServerErrorBehavior(BaseServerFaultMap serverFaultMap)
	{
		this.serverFaultMap = serverFaultMap;
	}

	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
		ServiceEndpointCollection endpoints2 = serviceDescription.Endpoints;
		foreach (ServiceEndpoint item in endpoints2)
		{
			if (item.Binding.Name.StartsWith("MetadataExchange", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			OperationDescriptionCollection operations = item.Contract.Operations;
			foreach (OperationDescription item2 in operations)
			{
				FaultDescriptionCollection faults = item2.Faults;
				faults.Clear();
				string action = GetAction(item2);
				ExceptionMap[] array = null;
				if (serverFaultMap != null)
				{
					array = serverFaultMap.GetServerFaults(action);
				}
				if (array == null || array.Length == 0)
				{
					string action2 = CreateFaultAction(item2);
					FaultDescription faultDescription = new FaultDescription(action2);
					faultDescription.DetailType = typeof(DefaultServerFault);
					faultDescription.Name = "DefaultServerFault";
					faultDescription.Namespace = item2.DeclaringContract.Namespace;
					faults.Add(faultDescription);
					continue;
				}
				ExceptionMap[] array2 = array;
				foreach (ExceptionMap exceptionMap in array2)
				{
					string action3 = CreateFaultAction(item2, exceptionMap.Name);
					FaultDescription faultDescription2 = new FaultDescription(action3);
					faultDescription2.DetailType = exceptionMap.ServerFaultType;
					faultDescription2.Name = exceptionMap.Name;
					faultDescription2.Namespace = item2.DeclaringContract.Namespace;
					faults.Add(faultDescription2);
				}
			}
		}
	}

	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		ServerErrorHandler item = new ServerErrorHandler(new ExceptionFault(serverFaultMap));
		foreach (ChannelDispatcher channelDispatcher in serviceHostBase.ChannelDispatchers)
		{
			channelDispatcher.ErrorHandlers.Add(item);
		}
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}

	private static string GetAction(OperationDescription operationDescription)
	{
		if (operationDescription == null)
		{
			throw new ArgumentNullException("operationDescription");
		}
		if (string.IsNullOrEmpty(operationDescription.DeclaringContract.Namespace))
		{
			throw new ArgumentNullException("operationDescription.DeclaringContract.Namespace");
		}
		if (string.IsNullOrEmpty(operationDescription.DeclaringContract.Name))
		{
			throw new ArgumentNullException("operationDescription.DeclaringContract.Name");
		}
		return $"{operationDescription.DeclaringContract.Namespace}{operationDescription.DeclaringContract.Name}/{operationDescription.Name}";
	}

	private static string CreateFaultAction(OperationDescription operationDescription)
	{
		return CreateFaultAction(operationDescription, null);
	}

	private static string CreateFaultAction(OperationDescription operationDescription, string faultName)
	{
		if (operationDescription == null)
		{
			throw new ArgumentNullException("operationDescription");
		}
		if (string.IsNullOrEmpty(operationDescription.DeclaringContract.Namespace))
		{
			throw new ArgumentNullException("operationDescription.DeclaringContract.Namespace");
		}
		if (string.IsNullOrEmpty(operationDescription.DeclaringContract.Name))
		{
			throw new ArgumentNullException("operationDescription.DeclaringContract.Name");
		}
		return string.Format("{0}{1}/{2}{3}", operationDescription.DeclaringContract.Namespace, operationDescription.DeclaringContract.Name, operationDescription.Name, string.IsNullOrEmpty(faultName) ? "DefaultServerFault" : faultName);
	}
}
