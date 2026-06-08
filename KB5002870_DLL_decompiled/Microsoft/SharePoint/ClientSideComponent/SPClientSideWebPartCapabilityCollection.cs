using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.ClientSideComponent.Capability;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
[JsonConverter(typeof(SPClientSideWebPartCapabilityCollectionSerializer))]
public class SPClientSideWebPartCapabilityCollection
{
	private static readonly Guid CapabilityModelKillSwitch = new Guid("{2F91070A-8ACD-4BCC-9C62-BD472ABAF13A}");

	public Dictionary<string, ICapability> Capabilities { get; set; }

	internal static bool IsCapabilityModelKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(CapabilityModelKillSwitch, "1/28/2017", "SOX_CapabilityModelKillSwitch");
	}

	internal SPClientSideWebPartCapabilityCollection DeepCopy()
	{
		SPClientSideWebPartCapabilityCollection sPClientSideWebPartCapabilityCollection = new SPClientSideWebPartCapabilityCollection();
		if (Capabilities != null)
		{
			sPClientSideWebPartCapabilityCollection.Capabilities = new Dictionary<string, ICapability>();
			foreach (KeyValuePair<string, ICapability> capability in Capabilities)
			{
				sPClientSideWebPartCapabilityCollection.Capabilities.Add(capability.Key, capability.Value.DeepCopy());
			}
		}
		return sPClientSideWebPartCapabilityCollection;
	}

	internal bool CheckRequirements(SPWeb web)
	{
		foreach (KeyValuePair<string, ICapability> capability in Capabilities)
		{
			if (!capability.Value.CheckRequirements(web))
			{
				ULS.SendTraceTag(33576975u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"The capability {capability.Key} does not meet requirement");
				return false;
			}
		}
		return true;
	}
}
