namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldLookupWrapper : ISPFieldWrapper
{
	bool AllowMultipleValues { get; set; }

	string LookupFieldName { get; set; }

	string LookupListId { get; set; }

	string PrimaryFieldId { get; set; }

	bool UnlimitedLengthInDocumentLibrary { get; set; }
}
