namespace System.Web.OData.Builder;

[Flags]
public enum NameResolverOptions
{
	ProcessReflectedPropertyNames = 1,
	ProcessDataMemberAttributePropertyNames = 2,
	ProcessExplicitPropertyNames = 4
}
