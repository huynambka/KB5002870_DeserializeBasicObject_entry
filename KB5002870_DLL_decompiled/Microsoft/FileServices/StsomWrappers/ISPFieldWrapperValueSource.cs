namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldWrapperValueSource
{
	object GetFieldValue(string fieldName);

	object GetFieldValue(ISPFieldWrapper spFieldWrapper);
}
