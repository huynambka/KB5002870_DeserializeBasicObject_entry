using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[ServiceBehavior(Name = "CustomFields")]
internal class NullChannelCustomFieldsImpl : CustomFieldsImpl, ICustomFields
{
	public NullChannelCustomFieldsImpl()
		: base(WcfTrustedFacadeHelperMethods.GetPlatformContextFromIncomingMessageHeaders, FaultExceptionFactory.ConvertContextErrorsIntoFaultException)
	{
		InProcessServiceHost.OnServiceImplCreated();
	}
}
