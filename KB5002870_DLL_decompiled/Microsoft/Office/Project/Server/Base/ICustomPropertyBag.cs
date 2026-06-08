namespace Microsoft.Office.Project.Server.Base;

internal interface ICustomPropertyBag
{
	string[] CustomProperties { get; }

	string PropertyBagToString { get; }

	void ClearAllCustomProperties();

	void ClearCustomProperty(string propertyName);

	object GetCustomPropertyValue(string propertyName);

	void SetCustomProperty(string propertyName, object propertyValue);
}
