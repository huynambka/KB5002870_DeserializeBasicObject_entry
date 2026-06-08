namespace Microsoft.SharePoint;

internal struct AppPrincipalDefinition
{
	public string AppId { get; set; }

	public string Title { get; set; }

	public string AppRealm { get; set; }

	public string AppRedirectUrl { get; set; }

	public bool InternalApp { get; set; }

	public bool AutoDeployedApp { get; set; }

	public string AppSecret { get; set; }

	public bool AllowAppOnlyPolicy { get; set; }
}
