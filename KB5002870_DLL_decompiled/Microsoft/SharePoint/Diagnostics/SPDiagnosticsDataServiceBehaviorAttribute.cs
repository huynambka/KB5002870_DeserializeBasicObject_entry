using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDiagnosticsDataServiceBehaviorAttribute : Attribute, IServiceBehavior
{
	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
		SPWcfServiceSettings value2 = null;
		if (value != null)
		{
			value.WcfServiceSettings.TryGetValue("DiagnosticsData.svc", out value2);
		}
		if (value2 == null)
		{
			return;
		}
		foreach (ServiceEndpoint endpoint in serviceDescription.Endpoints)
		{
			if (endpoint.Binding is WebHttpBinding webHttpBinding)
			{
				webHttpBinding.MaxReceivedMessageSize = ((value2 == null || value2.MaxReceivedMessageSize <= 0) ? 134217728 : value2.MaxReceivedMessageSize);
				webHttpBinding.ReaderQuotas.MaxArrayLength = ((value2 == null || value2.ReaderQuotasMaxArrayLength <= 0) ? 131072 : value2.ReaderQuotasMaxArrayLength);
				webHttpBinding.ReaderQuotas.MaxBytesPerRead = ((value2 == null || value2.ReaderQuotasMaxBytesPerRead <= 0) ? 33554432 : value2.ReaderQuotasMaxBytesPerRead);
				webHttpBinding.ReaderQuotas.MaxStringContentLength = ((value2 == null || value2.ReaderQuotasMaxStringContentLength <= 0) ? 33554432 : value2.ReaderQuotasMaxStringContentLength);
			}
			foreach (OperationDescription operation in endpoint.Contract.Operations)
			{
				DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
				if (dataContractSerializerOperationBehavior != null)
				{
					dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
				}
			}
		}
	}
}
