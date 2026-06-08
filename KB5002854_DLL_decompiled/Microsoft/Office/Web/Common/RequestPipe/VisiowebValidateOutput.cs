using System;
using System.IO;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class VisiowebValidateOutput : IOutputValidator
{
	public ValidationResult SanitizeFile(FileItem fileItem, OutputFormat outputFormat, string culture)
	{
		if (fileItem == null)
		{
			throw new ArgumentNullException("fileItem");
		}
		ValidationResult validationResult = ValidationResult.Success;
		string extension = Path.GetExtension(fileItem.FileName);
		if (string.Compare(".png", extension, StringComparison.OrdinalIgnoreCase) == 0)
		{
			validationResult = ValidateOutputUtil.IsValidImage(fileItem);
			Log.TraceTag(19265122u, (LogCategory)684, Log.Level.Verbose, "Sanitize file result : {0}", validationResult.ToString());
		}
		return validationResult;
	}
}
