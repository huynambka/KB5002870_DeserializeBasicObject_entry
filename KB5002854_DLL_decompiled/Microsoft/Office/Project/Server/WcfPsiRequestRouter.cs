using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.PerCall, Name = "ProjectServer", ValidateMustUnderstand = false, Namespace = "http://Microsoft.Office.Project.Server")]
public sealed class WcfPsiRequestRouter : IWcfPsiRequestRouter
{
	[OperationBehavior(Impersonation = ImpersonationOption.Allowed)]
	public Message ProcessMessage(Message message)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Processing incoming WCF message");
		try
		{
			return WcfPsiRequestRouterImplementation.ProcessMessage(message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
