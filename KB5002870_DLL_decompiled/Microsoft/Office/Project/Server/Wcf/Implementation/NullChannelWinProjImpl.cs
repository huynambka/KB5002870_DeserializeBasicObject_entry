using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[ServiceBehavior(Name = "WinProj")]
internal class NullChannelWinProjImpl : WinProjImpl, IWinProj
{
	public NullChannelWinProjImpl()
		: base(WcfTrustedFacadeHelperMethods.GetPlatformContextFromIncomingMessageHeaders, FaultExceptionFactory.ConvertContextErrorsIntoFaultException)
	{
		InProcessServiceHost.OnServiceImplCreated();
	}
}
