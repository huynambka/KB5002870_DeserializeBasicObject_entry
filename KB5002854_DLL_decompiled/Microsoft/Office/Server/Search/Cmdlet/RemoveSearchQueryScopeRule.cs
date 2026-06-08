using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchQueryScopeRule : SPRemoveCmdletBase<ScopeRule>
{
	private Uri validatedUrl;

	protected override string ConfirmationMessage => string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { base.DataObject.ID });

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ScopeRulePipeBind Identity
	{
		get
		{
			return (ScopeRulePipeBind)((SPCmdlet)this).Fields["Identity"];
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
	[Parameter(Mandatory = true)]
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

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public ScopePipeBind Scope
	{
		get
		{
			return (ScopePipeBind)((SPCmdlet)this).Fields["Scope"];
		}
		set
		{
			((SPCmdlet)this).Fields["Scope"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, Url, Scope);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
		if (Scope != null)
		{
			Scope.CheckIgnored((SPCmdlet)(object)this);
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
