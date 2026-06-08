using System;
using System.IO;
using System.Security.Principal;

namespace Microsoft.Office.Access.Server.Host;

internal interface IExcelServerFileLoaderHost : IDisposable
{
	bool HasPermissionsToSaveFile { get; }

	bool HasOpenItemPermission { get; }

	string CheckedOutBy { get; }

	bool MustBeCheckedOutBeforeEditing { get; }

	bool RequiresCheckOut { get; }

	bool CheckedOutToLocalDrafts { get; }

	void Init(Uri uri, Guid requestSiteId, IIdentity currentIdentity, out long fileSize, out string versionId, out string clientWorkbookUri, out string workbookFileName, out string privacyUri, out string termsUri);

	void AuditOpen();

	void AuditAutoSave(IIdentity[] users);

	Stream FetchStream(IIdentity currentIdentity);

	void Save(Stream stream, IIdentity currentIdentity, string sessionOwnershipLockId);
}
