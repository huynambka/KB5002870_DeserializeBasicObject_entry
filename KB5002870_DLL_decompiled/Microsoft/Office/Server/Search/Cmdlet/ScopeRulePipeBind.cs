using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ScopeRulePipeBind : SPCmdletPipeBind<ScopeRule>
{
	private int id;

	private ScopeRule pipedObject;

	public ScopeRulePipeBind(string stringValue)
	{
		id = Convert.ToInt32(stringValue);
	}

	public ScopeRulePipeBind(ScopeRule inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(ScopeRule scopeRule)
	{
		id = scopeRule.ID;
		pipedObject = scopeRule;
	}

	public override ScopeRule Read()
	{
		return pipedObject;
	}

	public ScopeRule Read(SearchServiceApplicationPipeBind searchAppPipeBind, Uri siteUrl, ScopePipeBind scopePipeBind)
	{
		if (pipedObject != null)
		{
			return pipedObject;
		}
		Scope val = scopePipeBind.Read(searchAppPipeBind, siteUrl);
		return val.Rules[id];
	}
}
