using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ScopePipeBind : SPCmdletPipeBind<Scope>
{
	private string name;

	private Scope pipedObject;

	private bool ignored = true;

	public ScopePipeBind(string stringValue)
	{
		name = stringValue;
	}

	public ScopePipeBind(Scope inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Scope scope)
	{
		name = scope.Name;
		pipedObject = scope;
	}

	public override Scope Read()
	{
		ignored = false;
		return pipedObject;
	}

	public Scope Read(SearchServiceApplicationPipeBind searchAppPipeBind, Uri siteUrl)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ignored = false;
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		Scopes val2 = new Scopes(val);
		if (siteUrl != null)
		{
			return ((ScopesManager)val2).GetScope(siteUrl, name);
		}
		return ((ScopesManager)val2).GetSharedScope(name);
	}

	internal void CheckIgnored(SPCmdlet cmdlet)
	{
		if (ignored)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { "-Scope" });
			((Cmdlet)cmdlet).WriteWarning(text);
		}
	}
}
