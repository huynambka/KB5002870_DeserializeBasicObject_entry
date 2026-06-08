using System.ComponentModel;

namespace System.Web.OData.Builder;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ODataConventionModelBuilderExtensions
{
	public static ODataConventionModelBuilder EnableLowerCamelCase(this ODataConventionModelBuilder builder)
	{
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		return builder.EnableLowerCamelCase(NameResolverOptions.ProcessReflectedPropertyNames | NameResolverOptions.ProcessDataMemberAttributePropertyNames | NameResolverOptions.ProcessExplicitPropertyNames);
	}

	public static ODataConventionModelBuilder EnableLowerCamelCase(this ODataConventionModelBuilder builder, NameResolverOptions options)
	{
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		builder.OnModelCreating = (Action<ODataConventionModelBuilder>)Delegate.Combine(builder.OnModelCreating, new Action<ODataConventionModelBuilder>(new LowerCamelCaser(options).ApplyLowerCamelCase));
		return builder;
	}
}
