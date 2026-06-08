namespace Microsoft.OData.UriParser;

internal abstract class BinderBase
{
	protected MetadataBinder.QueryTokenVisitor bindMethod;

	protected BindingState state;

	protected ODataUriResolver Resolver => state.Configuration.Resolver;

	protected BinderBase(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
	{
		ExceptionUtils.CheckArgumentNotNull(bindMethod, "bindMethod");
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		this.bindMethod = bindMethod;
		this.state = state;
	}
}
