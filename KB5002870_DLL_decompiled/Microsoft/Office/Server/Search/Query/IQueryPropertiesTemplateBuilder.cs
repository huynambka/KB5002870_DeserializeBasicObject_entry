namespace Microsoft.Office.Server.Search.Query;

internal interface IQueryPropertiesTemplateBuilder
{
	void CheckPermissions();

	QueryPropertiesTemplate BuildTemplate();
}
