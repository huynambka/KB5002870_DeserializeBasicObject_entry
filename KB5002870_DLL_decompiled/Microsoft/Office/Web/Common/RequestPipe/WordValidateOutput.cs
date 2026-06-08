using System;
using System.IO;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class WordValidateOutput : IOutputValidator
{
	public ValidationResult SanitizeFile(FileItem fileItem, OutputFormat outputFormat, string culture)
	{
		if (fileItem == null)
		{
			throw new ArgumentNullException("fileItem");
		}
		ValidationResult result = ValidationResult.Success;
		string extension = Path.GetExtension(fileItem.FileName);
		if (string.Compare(".img", extension, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(".jpg", extension, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(".png", extension, StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = ValidateOutputUtil.IsValidImage(fileItem);
		}
		else if (string.Compare(".pdf", extension, StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = ValidateOutputUtil.IsValidPdfDocument(fileItem);
		}
		return result;
	}
}
