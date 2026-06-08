using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchOwner")]
internal sealed class GetOwner : SPGetCmdletBase<SearchObjectOwner>
{
	[Parameter(Mandatory = false, Position = 0)]
	public SearchObjectOwner Identity
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SearchObjectOwner)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Alias(new string[] { "l" })]
	[Parameter(Mandatory = true)]
	public SearchObjectLevel Level { get; set; }

	[Parameter(Mandatory = false)]
	public SPWebPipeBind SPWeb
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPWebPipeBind)((SPCmdlet)this).Fields["SPWeb"];
		}
		set
		{
			((SPCmdlet)this).Fields["SPWeb"] = value;
		}
	}

	protected override void InternalValidate()
	{
	}

	protected override IEnumerable<SearchObjectOwner> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		SearchObjectLevel level = Level;
		SearchObjectOwner owner;
		if (SPWeb != null)
		{
			SPWeb sPWebObjectFromPipeBind = RichResultsUtils.GetSPWebObjectFromPipeBind(SPWeb);
			owner = new SearchObjectOwner(level, sPWebObjectFromPipeBind);
		}
		else
		{
			if ((int)level != 3)
			{
				throw new InvalidOperationException();
			}
			owner = new SearchObjectOwner(level);
		}
		yield return owner;
	}
}
