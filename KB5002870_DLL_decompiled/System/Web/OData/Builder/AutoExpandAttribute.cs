namespace System.Web.OData.Builder;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class AutoExpandAttribute : Attribute
{
	public bool DisableWhenSelectPresent { get; set; }
}
