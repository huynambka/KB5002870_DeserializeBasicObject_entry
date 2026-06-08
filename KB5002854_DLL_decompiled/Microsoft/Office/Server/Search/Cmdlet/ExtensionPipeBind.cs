using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ExtensionPipeBind : SPCmdletPipeBind<Extension>
{
	private string name;

	private Extension pipedObject;

	public ExtensionPipeBind(string stringValue)
	{
		name = stringValue;
	}

	public ExtensionPipeBind(Extension inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Extension extension)
	{
		name = extension.FileExtension;
		pipedObject = extension;
	}

	public override Extension Read()
	{
		return pipedObject;
	}

	public Extension Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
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
		Content val2 = new Content(val);
		return val2.ExtensionList[name];
	}
}
