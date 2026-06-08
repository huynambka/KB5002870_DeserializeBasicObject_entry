using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class WriteStatusToXClientErrorCodeMapping
{
	private static Dictionary<WriteStatus, string> mappingDictionary = new Dictionary<WriteStatus, string>
	{
		{
			WriteStatus.AccessDenied,
			SyncConstants.XClientErrorCodes.AccessDenied.ToString()
		},
		{
			WriteStatus.BadArgument,
			SyncConstants.XClientErrorCodes.BadArgument.ToString()
		},
		{
			WriteStatus.ChildItemCountExceeded,
			SyncConstants.XClientErrorCodes.ChildItemCountExceeded.ToString()
		},
		{
			WriteStatus.InsufficientSpaceAvailable,
			SyncConstants.XClientErrorCodes.InsufficientSpaceAvailable.ToString()
		},
		{
			WriteStatus.ItemAlreadyExists,
			SyncConstants.XClientErrorCodes.ItemAlreadyExists.ToString()
		},
		{
			WriteStatus.ItemDoesNotExist,
			SyncConstants.XClientErrorCodes.ItemDoesNotExist.ToString()
		},
		{
			WriteStatus.LockMismatch,
			SyncConstants.XClientErrorCodes.LockMismatch.ToString()
		},
		{
			WriteStatus.MaxDocumentCountExceeded,
			SyncConstants.XClientErrorCodes.MaxDocumentCountExceeded.ToString()
		},
		{
			WriteStatus.MaxItemCountExceeded,
			SyncConstants.XClientErrorCodes.MaxItemCountExceeded.ToString()
		},
		{
			WriteStatus.ParentDidNotSucceed,
			SyncConstants.XClientErrorCodes.ParentFailed.ToString()
		},
		{
			WriteStatus.PathIsTooLong,
			SyncConstants.XClientErrorCodes.PathTooLong.ToString()
		},
		{
			WriteStatus.RelationshipNameAlreadyExists,
			SyncConstants.XClientErrorCodes.RelationshipNameAlreadyExists.ToString()
		},
		{
			WriteStatus.UploadSessionIncomplete,
			SyncConstants.XClientErrorCodes.UploadSessionIncomplete.ToString()
		},
		{
			WriteStatus.UploadSessionNotFound,
			SyncConstants.XClientErrorCodes.UploadSessionNotFound.ToString()
		},
		{
			WriteStatus.UploadSessionInProgress,
			SyncConstants.XClientErrorCodes.UploadSessionInProgress.ToString()
		},
		{
			WriteStatus.VersionNumberDoesNotMatch,
			SyncConstants.XClientErrorCodes.VersionNumberDoesNotMatch.ToString()
		},
		{
			WriteStatus.Retry,
			SyncConstants.XClientErrorCodes.UploadSessionRetry.ToString()
		},
		{
			WriteStatus.InvalidCharactersInRelationshipName,
			SyncConstants.XClientErrorCodes.InvalidCharactersInRelationshipName.ToString()
		},
		{
			WriteStatus.DocumentCheckedOut,
			SyncConstants.XClientErrorCodes.DocumentCheckedOut.ToString()
		},
		{
			WriteStatus.ServiceReadOnly,
			SyncConstants.XClientErrorCodes.ServiceReadOnly.ToString()
		},
		{
			WriteStatus.FileAlreadyExists,
			SyncConstants.XClientErrorCodes.FileAlreadyExists.ToString()
		},
		{
			WriteStatus.InvalidFileType,
			SyncConstants.XClientErrorCodes.InvalidFileType.ToString()
		},
		{
			WriteStatus.FileTooLarge,
			SyncConstants.XClientErrorCodes.FileTooLarge.ToString()
		},
		{
			WriteStatus.MinorVersionLimitExceeded,
			SyncConstants.XClientErrorCodes.MinorVersionLimitExceeded.ToString()
		},
		{
			WriteStatus.IrmRejected,
			SyncConstants.XClientErrorCodes.IrmRejected.ToString()
		},
		{
			WriteStatus.HashMismatch,
			SyncConstants.XClientErrorCodes.HashMismatch.ToString()
		}
	};

	internal static void AddXClientErrorCodeForWriteStatus(WriteStatus status, NameValueCollection headers)
	{
		string value = null;
		if (!mappingDictionary.TryGetValue(status, out value))
		{
			value = "Unknown";
		}
		headers.Add("X-ClientErrorCode", value);
	}
}
