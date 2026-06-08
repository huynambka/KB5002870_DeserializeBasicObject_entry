namespace Microsoft.Office.Access.Server.Data;

internal interface ISchemaProvider
{
	IObjectMetaData GetMetaData(string objectName, AccessServerObjectType objectType);
}
