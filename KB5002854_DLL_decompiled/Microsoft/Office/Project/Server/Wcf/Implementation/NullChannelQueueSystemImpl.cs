using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[ServiceBehavior(Name = "QueueSystem")]
internal class NullChannelQueueSystemImpl : QueueSystemImpl, IQueueSystem
{
	public NullChannelQueueSystemImpl()
		: base(WcfTrustedFacadeHelperMethods.GetPlatformContextFromIncomingMessageHeaders, FaultExceptionFactory.ConvertContextErrorsIntoFaultException)
	{
		InProcessServiceHost.OnServiceImplCreated();
	}
}
