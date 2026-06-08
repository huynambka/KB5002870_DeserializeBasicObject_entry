using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

internal class NavigationSourceAndAnnotations
{
	public EdmNavigationSource NavigationSource { get; set; }

	public NavigationSourceConfiguration Configuration { get; set; }

	public NavigationSourceLinkBuilderAnnotation LinkBuilder { get; set; }

	public NavigationSourceUrlAnnotation Url { get; set; }
}
