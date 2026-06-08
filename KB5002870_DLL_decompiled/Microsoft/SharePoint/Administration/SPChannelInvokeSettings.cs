using System;
using System.Configuration;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPChannelInvokeSettings
{
	internal Configuration ClientConfiguration { get; set; }

	internal Func<Uri, Uri> EndpointAddressModifier { get; set; }

	internal SPServiceLoadBalancer ServiceLoadBalancer { get; set; }

	internal bool RequireDelegation { get; set; }

	internal SPChannelInvokeSettings(Configuration clientConfiguration, SPServiceLoadBalancer serviceLoadBalancer)
	{
		if (clientConfiguration == null)
		{
			throw new ArgumentNullException("clientConfiguration");
		}
		if (serviceLoadBalancer == null)
		{
			throw new ArgumentNullException("serviceLoadBalancer");
		}
		ClientConfiguration = clientConfiguration;
		ServiceLoadBalancer = serviceLoadBalancer;
		EndpointAddressModifier = (Uri eam) => eam;
		RequireDelegation = true;
	}

	internal SPChannelInvokeSettings ShallowCopy()
	{
		return (SPChannelInvokeSettings)MemberwiseClone();
	}
}
