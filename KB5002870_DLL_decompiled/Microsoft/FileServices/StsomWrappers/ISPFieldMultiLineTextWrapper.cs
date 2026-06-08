namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldMultiLineTextWrapper : ISPFieldWrapper
{
	bool AppendOnly { get; set; }

	int NumberOfLines { get; set; }

	bool RichText { get; set; }
}
