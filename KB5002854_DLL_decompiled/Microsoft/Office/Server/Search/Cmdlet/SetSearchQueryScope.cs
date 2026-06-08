using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchQueryScope", SupportsShouldProcess = true)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class SetSearchQueryScope : SPSetCmdletBase<Scope>
{
	private Uri validatedUrl;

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

	[Alias(new string[] { "u" })]
	[Parameter(Mandatory = true)]
	public string AlternateResultsPage
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["AlternateResultsPage"];
		}
		set
		{
			((SPCmdlet)this).Fields["AlternateResultsPage"] = value;
		}
	}

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
		}
	}

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Description"];
		}
		set
		{
			((SPCmdlet)this).Fields["Description"] = value;
		}
	}

	[Alias(new string[] { "disp" })]
	[Parameter(Mandatory = false)]
	public bool? DisplayInAdminUI
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["DisplayInAdminUI"];
		}
		set
		{
			((SPCmdlet)this).Fields["DisplayInAdminUI"] = value;
		}
	}

	[Alias(new string[] { "type" })]
	[Parameter(Mandatory = false)]
	public int? CompilationType
	{
		get
		{
			return (int?)((SPCmdlet)this).Fields["CompilationType"];
		}
		set
		{
			int? num = value;
			if ((num.GetValueOrDefault() == 0 && num.HasValue) || 1 == value)
			{
				((SPCmdlet)this).Fields["CompilationType"] = value;
				return;
			}
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2084), new object[2]
			{
				0.ToString(),
				1.ToString()
			});
			throw new ArgumentException(message);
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

	protected override void UpdateDataObject()
	{
		if (Url != null)
		{
			SiteSettings.ThrowIfUpgraded(Url, StringResourceManager.GetString((LocStringId)4102));
			bool flag = false;
			if (!string.IsNullOrEmpty(Description))
			{
				base.DataObject.Description = Description;
				flag = true;
			}
			if (!string.IsNullOrEmpty(Name))
			{
				base.DataObject.Name = Name;
				flag = true;
			}
			if (DisplayInAdminUI.HasValue)
			{
				base.DataObject.DisplayInAdminUI = DisplayInAdminUI.Value;
				flag = true;
			}
			if (!string.IsNullOrEmpty(AlternateResultsPage))
			{
				base.DataObject.AlternateResultsPage = AlternateResultsPage;
				flag = true;
			}
			if (CompilationType.HasValue)
			{
				base.DataObject.CompilationType = (ScopeCompilationType)CompilationType.Value;
				flag = true;
			}
			if (flag)
			{
				base.DataObject.Update();
			}
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4102));
	}
}
