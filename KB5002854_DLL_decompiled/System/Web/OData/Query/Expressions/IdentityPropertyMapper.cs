namespace System.Web.OData.Query.Expressions;

internal class IdentityPropertyMapper : IPropertyMapper
{
	public string MapProperty(string propertyName)
	{
		return propertyName;
	}
}
