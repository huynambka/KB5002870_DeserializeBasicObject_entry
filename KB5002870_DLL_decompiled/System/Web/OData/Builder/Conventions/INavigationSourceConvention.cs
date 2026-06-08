namespace System.Web.OData.Builder.Conventions;

internal interface INavigationSourceConvention : IConvention
{
	void Apply(NavigationSourceConfiguration configuration, ODataModelBuilder model);
}
