namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal interface IModifiableItemStackEntry
{
	void SetFieldValue(string fieldName, object value);
}
