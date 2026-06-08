namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldMultiChoiceWrapper : ISPFieldWrapper
{
	string[] Choices { get; set; }

	bool FillInChoice { get; set; }
}
