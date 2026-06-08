using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200198D RID: 6541
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDiagnosticsDataServiceBehaviorAttribute : Attribute, IServiceBehavior
	{
		// Token: 0x06010887 RID: 67719 RVA: 0x00658034 File Offset: 0x00656234
		public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06010888 RID: 67720 RVA: 0x00658036 File Offset: 0x00656236
		public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
		}

		// Token: 0x06010889 RID: 67721 RVA: 0x00658038 File Offset: 0x00656238
		public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
			SPWcfServiceSettings spwcfServiceSettings = null;
			if (value != null)
			{
				value.WcfServiceSettings.TryGetValue("DiagnosticsData.svc", out spwcfServiceSettings);
			}
			if (spwcfServiceSettings != null)
			{
				foreach (ServiceEndpoint serviceEndpoint in serviceDescription.Endpoints)
				{
					WebHttpBinding webHttpBinding = serviceEndpoint.Binding as WebHttpBinding;
					if (webHttpBinding != null)
					{
						webHttpBinding.MaxReceivedMessageSize = (long)((spwcfServiceSettings == null || spwcfServiceSettings.MaxReceivedMessageSize <= 0) ? 134217728 : spwcfServiceSettings.MaxReceivedMessageSize);
						webHttpBinding.ReaderQuotas.MaxArrayLength = ((spwcfServiceSettings == null || spwcfServiceSettings.ReaderQuotasMaxArrayLength <= 0) ? 131072 : spwcfServiceSettings.ReaderQuotasMaxArrayLength);
						webHttpBinding.ReaderQuotas.MaxBytesPerRead = ((spwcfServiceSettings == null || spwcfServiceSettings.ReaderQuotasMaxBytesPerRead <= 0) ? 33554432 : spwcfServiceSettings.ReaderQuotasMaxBytesPerRead);
						webHttpBinding.ReaderQuotas.MaxStringContentLength = ((spwcfServiceSettings == null || spwcfServiceSettings.ReaderQuotasMaxStringContentLength <= 0) ? 33554432 : spwcfServiceSettings.ReaderQuotasMaxStringContentLength);
					}
					foreach (OperationDescription operationDescription in serviceEndpoint.Contract.Operations)
					{
						DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operationDescription.Behaviors.Find<DataContractSerializerOperationBehavior>();
						if (dataContractSerializerOperationBehavior != null)
						{
							dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
						}
					}
				}
			}
		}
	}
}
