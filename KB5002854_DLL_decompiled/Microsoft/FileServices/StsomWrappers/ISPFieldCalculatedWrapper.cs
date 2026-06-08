using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldCalculatedWrapper : ISPFieldWrapper
{
	SPDateTimeFieldFormatType DateFormat { get; set; }

	string Formula { get; set; }

	SPFieldType OutputType { get; set; }

	object GetCalculatedFieldValue(string value);
}
