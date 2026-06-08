using System;

namespace Microsoft.Office.Web.Common;

[CLSCompliant(true)]
public abstract class FileCollectionErrorState
{
	public string FileName { get; set; }

	public string WacUserSessionId { get; set; }

	public string FileCollectionErrorName { get; set; }

	public string UserComments { get; set; }

	public DateTime CreatedTime { get; private set; }

	protected FileCollectionErrorState(string fileName, string wacUserSessionId, string errorName)
	{
		FileName = fileName;
		WacUserSessionId = wacUserSessionId;
		FileCollectionErrorName = errorName;
		CreatedTime = DateTime.Now;
	}

	public abstract void ReportFileCollected();

	public abstract void UpdateState(FileCollectionOperationArgs args);

	public abstract string GenerateTargetFileName();
}
