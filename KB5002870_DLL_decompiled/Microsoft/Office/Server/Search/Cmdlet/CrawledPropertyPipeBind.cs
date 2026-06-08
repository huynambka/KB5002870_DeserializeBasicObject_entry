using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class CrawledPropertyPipeBind : SPCmdletPipeBind<CrawledProperty>
{
	private CrawledProperty pipedObject;

	public CrawledPropertyPipeBind()
	{
	}

	public CrawledPropertyPipeBind(CrawledProperty inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(CrawledProperty crawledProperty)
	{
		pipedObject = crawledProperty;
	}

	public override CrawledProperty Read()
	{
		if (pipedObject == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2096));
		}
		return pipedObject;
	}
}
