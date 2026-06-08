using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchQueryScope", SupportsShouldProcess = true)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class NewSearchQueryScope : SPNewCmdletBase<Scope>
{
	private SearchServiceApplication searchApp;

	private Uri validatedOwningSiteUrl;

	private int? compilatioType;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = true)]
	public string Description { get; set; }

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = false)]
	public Uri OwningSiteUrl
	{
		get
		{
			return validatedOwningSiteUrl;
		}
		set
		{
			if (value != null)
			{
				validatedOwningSiteUrl = new Uri(value.ToString());
			}
			else
			{
				validatedOwningSiteUrl = null;
			}
		}
	}

	[Alias(new string[] { "a" })]
	[Parameter(Mandatory = false)]
	public string AlternateResultsPage { get; set; }

	[Alias(new string[] { "disp" })]
	[Parameter(Mandatory = true)]
	public bool? DisplayInAdminUI { get; set; }

	[Alias(new string[] { "type" })]
	[Parameter(Mandatory = false)]
	public int? CompilationType
	{
		get
		{
			return compilatioType;
		}
		set
		{
			int? num = value;
			if ((num.GetValueOrDefault() == 0 && num.HasValue) || 1 == value)
			{
				compilatioType = value;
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

	[Alias(new string[] { "f" })]
	[Parameter(Mandatory = false)]
	public string ExtendedSearchFilter { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override Scope CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Scopes val = new Scopes(searchApp);
		ScopeCompilationType val2 = (ScopeCompilationType)0;
		if (CompilationType.HasValue)
		{
			val2 = (ScopeCompilationType)CompilationType.Value;
		}
		bool flag = !DisplayInAdminUI.HasValue || DisplayInAdminUI.Value;
		if (OwningSiteUrl != null)
		{
			SiteSettings.ThrowIfUpgraded(OwningSiteUrl, StringResourceManager.GetString((LocStringId)4102));
			return ((ScopesManager)val).AllScopes.Create(Name, Description, OwningSiteUrl, flag, AlternateResultsPage, val2, ExtendedSearchFilter);
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4102));
	}
}
