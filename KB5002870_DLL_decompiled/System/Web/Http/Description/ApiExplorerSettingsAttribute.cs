namespace System.Web.Http.Description;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class ApiExplorerSettingsAttribute : Attribute
{
	public bool IgnoreApi { get; set; }
}
