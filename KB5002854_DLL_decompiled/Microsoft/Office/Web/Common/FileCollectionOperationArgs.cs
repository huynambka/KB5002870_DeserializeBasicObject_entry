using System;

namespace Microsoft.Office.Web.Common;

[CLSCompliant(true)]
public class FileCollectionOperationArgs
{
	public string CachedStateKey { get; private set; }

	public string WacUserSessionId { get; private set; }

	public string FileCollectionErrorName { get; private set; }

	public string UserComments { get; private set; }

	public FileCollectionOperationArgs(string stateKey, string wacUserSessionId, string errorName, string comments)
	{
		CachedStateKey = stateKey;
		WacUserSessionId = wacUserSessionId;
		FileCollectionErrorName = errorName;
		UserComments = comments;
	}
}
