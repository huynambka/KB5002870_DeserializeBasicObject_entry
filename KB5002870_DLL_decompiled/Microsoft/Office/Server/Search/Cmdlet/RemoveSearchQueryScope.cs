using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchQueryScope : SPRemoveCmdletBase<Scope>
{
	private Uri validatedUrl;

	protected override string ConfirmationMessage => base.DataObject.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ScopePipeBind Identity
	{
		get
		{
			return (ScopePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Alias(new string[] { "u" })]
	[Parameter(Mandatory = false)]
	public Uri Url
	{
		get
		{
			return validatedUrl;
		}
		set
		{
			if (value != null)
			{
				validatedUrl = new Uri(value.ToString());
			}
			else
			{
				validatedUrl = null;
			}
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, Url);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void DeleteDataObject()
	{
		if (Url != null)
		{
			SiteSettings.ThrowIfUpgraded(Url, StringResourceManager.GetString((LocStringId)4102));
			base.DataObject.Delete();
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4102));
	}
}
