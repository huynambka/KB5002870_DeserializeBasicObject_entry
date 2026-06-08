using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class MainStorageAdapterBase : IMainStorage
{
	public virtual void PinUser(BaseDocument baseDocument, BaseUser baseUser)
	{
		throw new NotImplementedException();
	}

	public virtual void CheckDocumentInfo(BaseDocument baseDocument)
	{
		throw new NotImplementedException();
	}

	public virtual void CheckDocumentInfo(BaseDocument baseDocument, string canary)
	{
		throw new NotImplementedException();
	}

	public virtual Task CheckDocumentInfoAsync(BaseDocument baseDocument)
	{
		throw new NotImplementedException();
	}

	public virtual Task CheckDocumentInfoAsync(BaseDocument baseDocument, string canary)
	{
		throw new NotImplementedException();
	}

	public virtual void ValidateCanary(BaseDocument baseDocument, string canary)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CreateBaseDocumentFromQuerySignature(string querySignature)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CreateBaseDocumentFromContext(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CreateTargetBaseDocumentFromContext(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual void CreateRestObjectsFromPath(string path, out BaseDocument doc, out string postDocumentPathSuffix)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CreateBaseDocumentFromContextAndRelativeId(HttpContext context, string rawHostDocumentId)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CreateBroadcastBaseDocument(HttpContext context, string rawHostDocumentId)
	{
		throw new NotImplementedException();
	}

	public virtual string GetCanary(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument DeserializeBaseDocument(byte[] serializedBaseDoc)
	{
		throw new NotImplementedException();
	}

	public bool IsDocumentUserLicensed(BaseDocument doc, BaseUser user, out DateTime licenseExpirationDateTime)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginReadRange(BaseDocument doc, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual ReadRangeResult EndReadRange(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, string expectedLockId, AsyncCallback callback, object state, HostMetadata hostMetadata)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginUncheckedDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual void EndDocumentWrite(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginPutRelativeFile(BaseDocument doc, Stream inputStream, long streamLength, string extension, string suggestedBaseName, PutRelativeOptions options, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual PutRelativeFileResult EndPutRelativeFile(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual DoesRelativeFileExistResult DoesRelativeFileExist(BaseDocument doc, string extension)
	{
		throw new NotImplementedException();
	}

	public virtual string GetLock(BaseDocument doc)
	{
		throw new NotImplementedException();
	}

	public virtual string Lock(BaseDocument doc, string newLock)
	{
		throw new NotImplementedException();
	}

	public virtual void Unlock(BaseDocument doc, string expectedLock)
	{
		throw new NotImplementedException();
	}

	public virtual void RefreshLock(BaseDocument doc, string expectedLock)
	{
		throw new NotImplementedException();
	}

	public virtual void UnlockAndRelock(BaseDocument doc, string expectedLock, string newLock)
	{
		throw new NotImplementedException();
	}

	public virtual List<Type> GetWCFKnownTypes()
	{
		return new List<Type>();
	}

	public virtual void DeleteFile(BaseDocument doc)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginExecuteCobaltRequest(BaseDocument doc, Stream inputStream, Stream outputStream, string rootOperation, AsyncCallback callback, object state, int? timeout = null)
	{
		throw new NotImplementedException();
	}

	public virtual void EndExecuteCobaltRequest(IAsyncResult result)
	{
		throw new NotImplementedException();
	}

	public virtual SuppressAccessDeniedRedirectScope CreateSuppressAccessDeniedRedirectScope()
	{
		throw new NotImplementedException();
	}

	public virtual BaseDocument CopyAndReduceCheckedBaseDocumentToMiniChecked(BaseDocument baseDoc)
	{
		throw new NotImplementedException();
	}

	public LicenseInfo CheckLicenseStatus(OfficeApplicationId applicationId, HttpContextBase context, BaseDocument baseDoc)
	{
		throw new NotImplementedException();
	}

	public BaseDocument PutUserInfo(BaseDocument baseDoc)
	{
		throw new NotImplementedException();
	}

	public string CreateUserInfoBlob(BaseDocument baseDoc, DateTime? licenseExpirationDateTime = null, string userId = null, string tenantId = null, uint? privacyNoticeVersionSeen = null)
	{
		throw new NotImplementedException();
	}

	public HostEcosystem CreateHostEcosystemFromQuerySignature(string querySignature)
	{
		throw new NotImplementedException();
	}

	public HostEcosystem CreateHostEcosystemFromContext(HttpContext context)
	{
		throw new NotImplementedException();
	}
}
