namespace Microsoft.Office.Web.Common.RequestPipe;

public interface IOutputValidator
{
	ValidationResult SanitizeFile(FileItem fileItem, OutputFormat outputFormat, string culture);
}
