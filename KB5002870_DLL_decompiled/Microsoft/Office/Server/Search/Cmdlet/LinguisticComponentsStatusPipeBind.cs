using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class LinguisticComponentsStatusPipeBind : SPCmdletPipeBind<LinguisticComponentsStatusProperties>
{
	private LinguisticComponentsStatusProperties pipedObject;

	public LinguisticComponentsStatusPipeBind(LinguisticComponentsStatusProperties inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(LinguisticComponentsStatusProperties properties)
	{
		pipedObject = properties;
	}

	public override LinguisticComponentsStatusProperties Read()
	{
		return pipedObject;
	}

	public LinguisticComponentsStatusProperties Read(SPCmdletPipeBind<SearchServiceApplication> searchAppPipeBind)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = searchAppPipeBind.Read();
		}
		return new LinguisticComponentsStatusProperties(val);
	}
}
