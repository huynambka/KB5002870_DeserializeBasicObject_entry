namespace Microsoft.SharePoint.ApplicationPages;

public class SelectWebApplicationPage : SelectPage
{
	protected override string Key => "WebApplicationId";

	protected override string IdDataKeyName => "Port";
}
