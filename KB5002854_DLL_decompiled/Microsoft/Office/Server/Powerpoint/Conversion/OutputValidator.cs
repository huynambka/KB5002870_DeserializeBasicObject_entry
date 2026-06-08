using System;
using System.IO;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

public class OutputValidator : IOutputValidator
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
