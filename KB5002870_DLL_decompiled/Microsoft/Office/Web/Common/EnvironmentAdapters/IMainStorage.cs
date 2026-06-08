using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IMainStorage
{
	void PinUser(BaseDocument baseDocument, BaseUser baseUser);

	void CheckDocumentInfo(BaseDocument baseDocument);

	Task CheckDocumentInfoAsync(BaseDocument baseDocument);

	void CheckDocumentInfo(BaseDocument baseDocument, string canary);

	Task CheckDocumentInfoAsync(BaseDocument baseDocument, string canary);

	void ValidateCanary(BaseDocument baseDocument, string canary);

	BaseDocument CreateBaseDocumentFromQuerySignature(string querySignature);

	BaseDocument CreateBaseDocumentFromContext(HttpContext context);

	BaseDocument CreateTargetBaseDocumentFromContext(HttpContext context);

	void CreateRestObjectsFromPath(string path, out BaseDocument doc, out string postDocumentPathSuffix);

	BaseDocument CreateBaseDocumentFromContextAndRelativeId(HttpContext context, string rawHostDocumentId);

	BaseDocument CreateBroadcastBaseDocument(HttpContext context, string rawHostDocumentId);

	string GetCanary(HttpContext context);

	BaseDocument DeserializeBaseDocument(byte[] serializedBaseDoc);

	bool IsDocumentUserLicensed(BaseDocument doc, BaseUser user, out DateTime licenseExpirationDateTime);

	IAsyncResult BeginReadRange(BaseDocument doc, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state);

	ReadRangeResult EndReadRange(IAsyncResult asyncResult);

	IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state);

	IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, string expectedLockId, AsyncCallback callback, object state, HostMetadata hostMetadata);

	IAsyncResult BeginUncheckedDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state);

	void EndDocumentWrite(IAsyncResult asyncResult);

	IAsyncResult BeginPutRelativeFile(BaseDocument doc, Stream inputStream, long streamLength, string extension, string suggestedBaseName, PutRelativeOptions options, AsyncCallback callback, object state);

	PutRelativeFileResult EndPutRelativeFile(IAsyncResult asyncResult);

	DoesRelativeFileExistResult DoesRelativeFileExist(BaseDocument doc, string extension);

	string GetLock(BaseDocument doc);

	string Lock(BaseDocument doc, string newLock);

	void Unlock(BaseDocument doc, string expectedLock);

	void RefreshLock(BaseDocument doc, string expectedLock);

	void UnlockAndRelock(BaseDocument doc, string expectedLock, string newLock);

	List<Type> GetWCFKnownTypes();

	void DeleteFile(BaseDocument doc);

	IAsyncResult BeginExecuteCobaltRequest(BaseDocument doc, Stream inputStream, Stream outputStream, string rootOperation, AsyncCallback callback, object state, int? timeout = null);

	void EndExecuteCobaltRequest(IAsyncResult result);

	SuppressAccessDeniedRedirectScope CreateSuppressAccessDeniedRedirectScope();

	BaseDocument CopyAndReduceCheckedBaseDocumentToMiniChecked(BaseDocument baseDoc);

	LicenseInfo CheckLicenseStatus(OfficeApplicationId applicationId, HttpContextBase context, BaseDocument baseDoc);

	string CreateUserInfoBlob(BaseDocument baseDoc, DateTime? licenseExpirationDateTime = null, string userId = null, string tenantId = null, uint? privacyNoticeVersionSeen = null);

	HostEcosystem CreateHostEcosystemFromQuerySignature(string querySignature);

	HostEcosystem CreateHostEcosystemFromContext(HttpContext context);
}
