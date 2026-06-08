using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, ServerTypeId = "{5D93B2FA-ED48-47EB-84CE-4B6C2E10F38C}", ValueObject = true)]
public class ScriptSafeDomainEntityData
{
	[ClientCallable]
	public string DomainName { get; set; }
}
