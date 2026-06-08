using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class QuerySpellingCorrectionPipeBind : SPCmdletPipeBind<QuerySpellingCorrectionProperties>
{
	private QuerySpellingCorrectionProperties pipedObject;

	public QuerySpellingCorrectionPipeBind(QuerySpellingCorrectionProperties inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(QuerySpellingCorrectionProperties properties)
	{
		pipedObject = properties;
	}

	public override QuerySpellingCorrectionProperties Read()
	{
		return pipedObject;
	}

	public QuerySpellingCorrectionProperties Read(SPCmdletPipeBind<SearchServiceApplication> searchAppPipeBind)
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
		return new QuerySpellingCorrectionProperties(val);
	}
}
