using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "D4826307-15E3-477D-8ECE-69F348DD37AD")]
public enum AccrueAt
{
	NotSpecified,
	Start,
	End,
	Prorated
}
