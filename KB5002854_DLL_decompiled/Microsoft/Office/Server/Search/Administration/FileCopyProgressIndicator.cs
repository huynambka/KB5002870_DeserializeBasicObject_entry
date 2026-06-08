namespace Microsoft.Office.Server.Search.Administration;

internal abstract class FileCopyProgressIndicator
{
	internal abstract ulong Processed { set; }

	internal FileCopyProgressIndicator()
	{
	}
}
