namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class PutRelativeFileResult
{
	public bool FileCreated { get; set; }

	public BaseDocument NewDoc { get; set; }

	public string NewFileName { get; set; }

	public string EditUrl { get; set; }

	public string ViewUrl { get; set; }

	public bool SpecifiedFileExisted { get; set; }

	public bool SpecifiedFileNameIllegal { get; set; }
}
