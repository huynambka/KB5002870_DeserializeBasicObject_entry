using System.CodeDom.Compiler;
using System.ServiceModel;
using Microsoft.Online.BOX.Shell.Hybrid;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(ConfigurationName = "IShellServiceHybrid")]
internal interface IShellServiceHybrid
{
	[FaultContract(typeof(ShellWebServiceFaultHybrid), Action = "http://tempuri.org/IShellServiceHybrid/GetShellInfoHybridShellWebServiceFaultHybridFault", Name = "ShellWebServiceFaultHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
	[OperationContract(Action = "http://tempuri.org/IShellServiceHybrid/GetShellInfoHybrid", ReplyAction = "http://tempuri.org/IShellServiceHybrid/GetShellInfoHybridResponse")]
	ShellInfoHybrid GetShellInfoHybrid(ShellInfoRequestHybrid shellInfoRequest);

	[FaultContract(typeof(ShellWebServiceFaultHybrid), Action = "http://tempuri.org/IShellServiceHybrid/GetServiceAvailabilityHybridShellWebServiceFaultHybridFault", Name = "ShellWebServiceFaultHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
	[OperationContract(Action = "http://tempuri.org/IShellServiceHybrid/GetServiceAvailabilityHybrid", ReplyAction = "http://tempuri.org/IShellServiceHybrid/GetServiceAvailabilityHybridResponse")]
	GetServiceAvailabilityResponseHybrid GetServiceAvailabilityHybrid();

	[FaultContract(typeof(ShellWebServiceFaultHybrid), Action = "http://tempuri.org/IShellServiceHybrid/DoNothingHybridShellWebServiceFaultHybridFault", Name = "ShellWebServiceFaultHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
	[OperationContract(Action = "http://tempuri.org/IShellServiceHybrid/DoNothingHybrid", ReplyAction = "http://tempuri.org/IShellServiceHybrid/DoNothingHybridResponse")]
	void DoNothingHybrid(NavBarDataHybrid ignored0);
}
