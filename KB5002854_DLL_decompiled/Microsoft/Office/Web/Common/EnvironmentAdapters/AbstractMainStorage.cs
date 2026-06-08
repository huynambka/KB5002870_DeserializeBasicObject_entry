using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.OpenWebApplication;
using Microsoft.Office.Web.Common.Async;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public abstract class AbstractMainStorage : IMainStorage
{
	private class DocReadState
	{
		public BaseDocument Doc;

		public AsyncResult<ReadRangeResult> OuterResult;
	}

	private class CobaltRequestState
	{
		public AsyncResult<object> OuterResult;

		public BaseDocument Doc;
	}

	public void PinUser(BaseDocument doc, BaseUser user)
	{
		doc.PinUser(user);
	}

	public void CheckDocumentInfo(BaseDocument doc)
	{
		doc.CheckInfo();
	}

	public void CheckDocumentInfo(BaseDocument doc, string canary)
	{
		doc.CheckInfoWithCanary(canary);
	}

	public Task CheckDocumentInfoAsync(BaseDocument doc)
	{
		return doc.CheckInfoAsync();
	}

	public Task CheckDocumentInfoAsync(BaseDocument doc, string canary)
	{
		return doc.CheckInfoWithCanaryAsync(canary);
	}

	public void ValidateCanary(BaseDocument doc, string canary)
	{
		doc.ValidateCanary(canary);
	}

	public abstract BaseDocument CreateBaseDocumentFromQuerySignature(string querySignature);

	public abstract BaseDocument CreateBaseDocumentFromContext(HttpContext context);

	public abstract BaseDocument CreateTargetBaseDocumentFromContext(HttpContext context);

	public abstract void CreateRestObjectsFromPath(string path, out BaseDocument doc, out string postDocumentPathSuffix);

	public abstract BaseDocument CreateBaseDocumentFromContextAndRelativeId(HttpContext context, string rawHostDocumentId);

	public abstract BaseDocument CreateBroadcastBaseDocument(HttpContext context, string rawHostDocumentId);

	public abstract string GetCanary(HttpContext context);

	public abstract BaseDocument DeserializeBaseDocument(byte[] serializedBaseDoc);

	public abstract bool IsDocumentUserLicensed(BaseDocument doc, BaseUser baseUser, out DateTime licenseExpirationDateTime);

	private static void OnDocReadFinished(IAsyncResult ia)
	{
		DocReadState docReadState = (DocReadState)ia.AsyncState;
		try
		{
			ReadRangeResult completed = docReadState.Doc.EndRead(ia);
			docReadState.OuterResult.SetCompleted(completed);
		}
		catch (Exception ex)
		{
			Log.TraceTag(21542807u, (LogCategory)385, Log.Level.Error, "AbstractMainStorage::OnDocReadFinished - unhandled exception {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			docReadState.OuterResult.SetCompleted(ex, ia.CompletedSynchronously);
		}
	}

	public IAsyncResult BeginReadRange(BaseDocument doc, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state)
	{
		if (bytesToRead < 1)
		{
			throw new ArgumentException("not positive", "bytesToRead");
		}
		if (startOfRange != 0L)
		{
			throw new ArgumentException("Must be 0", "startOfRange");
		}
		AsyncResult<ReadRangeResult> asyncResult = null;
		AsyncResult<ReadRangeResult> asyncResult2 = null;
		try
		{
			asyncResult = new AsyncResult<ReadRangeResult>(callback, state);
			DocReadState state2 = new DocReadState
			{
				Doc = doc,
				OuterResult = asyncResult
			};
			doc.BeginRead(outputStream, bytesToRead, OnDocReadFinished, state2);
			asyncResult2 = asyncResult;
			asyncResult = null;
			return asyncResult2;
		}
		finally
		{
			asyncResult?.Dispose();
		}
	}

	public ReadRangeResult EndReadRange(IAsyncResult ia)
	{
		return ((AsyncResult<ReadRangeResult>)ia).WaitForCompletion();
	}

	public IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state)
	{
		return doc.BeginWrite(inputStream, string.Empty, callback, state, null);
	}

	public IAsyncResult BeginDocumentWrite(BaseDocument doc, Stream inputStream, string expectedLockId, AsyncCallback callback, object state, HostMetadata hostMetadata)
	{
		return doc.BeginWrite(inputStream, expectedLockId, callback, state, hostMetadata);
	}

	public IAsyncResult BeginUncheckedDocumentWrite(BaseDocument doc, Stream inputStream, AsyncCallback callback, object state)
	{
		return doc.BeginWrite(inputStream, string.Empty, callback, state, null);
	}

	public abstract void EndDocumentWrite(IAsyncResult asyncResult);

	public virtual IAsyncResult BeginPutRelativeFile(BaseDocument doc, Stream inputStream, long streamLength, string extension, string suggestedBaseName, PutRelativeOptions options, AsyncCallback callback, object state)
	{
		if (PutRelativeOptions.RequireExactName == (options & PutRelativeOptions.RequireExactName))
		{
			return doc.BeginPutSpecificRelativeFile(inputStream, streamLength, suggestedBaseName + "." + extension, options, callback, state);
		}
		return doc.BeginPutSuggestedRelativeFile(inputStream, streamLength, suggestedBaseName + "." + extension, options, callback, state);
	}

	public abstract PutRelativeFileResult EndPutRelativeFile(IAsyncResult asyncResult);

	public DoesRelativeFileExistResult DoesRelativeFileExist(BaseDocument doc, string extension)
	{
		return new DoesRelativeFileExistResult
		{
			Exists = false
		};
	}

	public string GetLock(BaseDocument doc)
	{
		return doc.GetLock();
	}

	public string Lock(BaseDocument doc, string newLock)
	{
		return doc.Lock(newLock);
	}

	public void Unlock(BaseDocument doc, string expectedLock)
	{
		doc.Unlock(expectedLock);
	}

	public void RefreshLock(BaseDocument doc, string expectedLock)
	{
		doc.RefreshLock(expectedLock);
	}

	public void UnlockAndRelock(BaseDocument doc, string expectedLock, string newLock)
	{
		doc.UnlockAndRelock(expectedLock, newLock);
	}

	public abstract List<Type> GetWCFKnownTypes();

	public void DeleteFile(BaseDocument doc)
	{
		doc.DeleteFromHost();
	}

	private static void OnFinishedCobaltRequest(IAsyncResult result)
	{
		CobaltRequestState cobaltRequestState = (CobaltRequestState)result.AsyncState;
		try
		{
			cobaltRequestState.Doc.EndCobaltRequest(result);
			Log.TraceTag(21542808u, (LogCategory)385, Log.Level.Info, "AbstractMainStorage::OnFinishedCobaltRequest - Completed");
			cobaltRequestState.OuterResult.SetCompleted(null);
		}
		catch (Exception ex)
		{
			Log.TraceTag(21542809u, (LogCategory)385, Log.Level.Info, "AbstractMainStorage::OnFinishedCobaltRequest - Unhandled exception - {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			cobaltRequestState.OuterResult.SetCompleted(ex);
		}
	}

	public IAsyncResult BeginExecuteCobaltRequest(BaseDocument doc, Stream inputStream, Stream outputStream, string rootOperation, AsyncCallback callback, object state, int? timeout = null)
	{
		AsyncResult<object> asyncResult = null;
		AsyncResult<object> asyncResult2 = null;
		try
		{
			asyncResult = new AsyncResult<object>(callback, state);
			doc.BeginCobaltRequest(inputStream, outputStream, rootOperation, OnFinishedCobaltRequest, new CobaltRequestState
			{
				OuterResult = asyncResult,
				Doc = doc
			}, null, timeout);
			asyncResult2 = asyncResult;
			asyncResult = null;
			return asyncResult2;
		}
		finally
		{
			asyncResult?.Dispose();
		}
	}

	public void EndExecuteCobaltRequest(IAsyncResult result)
	{
		(((AsyncResult<object>)result) ?? throw new ArgumentNullException("result")).WaitForCompletion();
	}

	public SuppressAccessDeniedRedirectScope CreateSuppressAccessDeniedRedirectScope()
	{
		return new SuppressAccessDeniedRedirectScope(null);
	}

	public BaseDocument CopyAndReduceCheckedBaseDocumentToMiniChecked(BaseDocument baseDoc)
	{
		if (!baseDoc.IsChecked)
		{
			Log.TraceTag(21542811u, (LogCategory)385, Log.Level.Warning, "baseDoc is not checked hence cannot reduce to mini-check.");
			return null;
		}
		if (!Config.GetClusterSpecificValueWithFallback("MiniCheckIsEnabled", defaultValue: false))
		{
			return baseDoc;
		}
		BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromQuerySignature(baseDoc.QuerySignatureWithoutVersion);
		baseDocument.CloneCheckedInfo(baseDoc);
		baseDocument.ReduceCheckedToMiniChecked();
		return baseDocument;
	}

	public virtual LicenseInfo CheckLicenseStatus(OfficeApplicationId applicationId, HttpContextBase context, BaseDocument baseDoc)
	{
		LicenseInfo licenseInfo = new LicenseInfo();
		if (baseDoc.LicenseTokenGoodUntil >= DateTime.UtcNow)
		{
			licenseInfo.HasValidLicense = true;
			licenseInfo.UrlToRedirect = string.Empty;
			licenseInfo.LicenseExpirationDateTime = baseDoc.LicenseTokenGoodUntil;
			Log.TraceTag(21542812u, (LogCategory)660, Log.Level.Info, "Host has informed a date for the LicenseTokenGoodUntil CFI property: {0}", baseDoc.LicenseTokenGoodUntil.ToString("O", CultureInfo.InvariantCulture));
		}
		if (licenseInfo.ShouldRenewLicenseToken())
		{
			ILicensedUserFinder licensedUserFinder = new LicensedUserFinder(context, baseDoc, this);
			string urlToRedirect;
			DateTime licenseExpirationDateTime;
			bool hasValidLicense = !LicensedUserHelper.IsLicensedUserRedirectionNecessary(applicationId, context, baseDoc, licensedUserFinder, out urlToRedirect, out licenseExpirationDateTime);
			DateTime dateTime = DateTime.UtcNow.AddDays(Config.GetValue("LicenseTokenAgeInDays", 30));
			licenseInfo.HasValidLicense = hasValidLicense;
			licenseInfo.UrlToRedirect = urlToRedirect;
			licenseInfo.LicenseExpirationDateTime = ((licenseExpirationDateTime < dateTime) ? licenseExpirationDateTime : dateTime);
			AsyncCorrelationHelper.RunInBackground(delegate
			{
				if (licenseInfo.HasValidLicense)
				{
					baseDoc.PutUserInfo(CreateUserInfoBlob(baseDoc, licenseInfo.LicenseExpirationDateTime));
				}
			});
		}
		return licenseInfo;
	}

	public string CreateUserInfoBlob(BaseDocument baseDoc, DateTime? licenseExpirationDateTime = null, string userId = null, string tenantId = null, uint? privacyNoticeVersionSeen = null)
	{
		DateTime obj = licenseExpirationDateTime ?? baseDoc.LicenseTokenGoodUntil;
		DateTime dateTime = DateTime.SpecifyKind(new DateTime(1970, 1, 1), DateTimeKind.Utc);
		long num = checked((long)Math.Floor((obj - dateTime).TotalSeconds));
		return new WopiOM.UserInfo
		{
			LicenseTokenGoodUntil = num.ToString(CultureInfo.InvariantCulture),
			UserId = (string.IsNullOrEmpty(userId) ? baseDoc.AADUserObjectId : EncryptUserInfoData(userId)),
			TenantId = (string.IsNullOrEmpty(tenantId) ? baseDoc.TenantId : EncryptUserInfoData(tenantId)),
			PrivacyNoticeVersionSeen = (privacyNoticeVersionSeen ?? baseDoc.PrivacyNoticeVersionSeen ?? 0)
		}.Serialize();
	}

	private static string EncryptUserInfoData(string data)
	{
		X509Certificate2 certificate = CertificateManager.GetCertificate("HostStorageEncryption");
		if (certificate == null)
		{
			Log.TraceTag(21570397u, (LogCategory)29, Log.Level.Error, "BaseDocument: EncryptUserInfoData could not retrieve HostStorageEncryption.");
			return string.Empty;
		}
		using (RSACryptoServiceProvider rSACryptoServiceProvider = (RSACryptoServiceProvider)certificate.PublicKey.Key)
		{
			try
			{
				byte[] bytes = new ASCIIEncoding().GetBytes(data);
				return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(bytes, fOAEP: false));
			}
			catch (Exception ex)
			{
				Log.TraceTag(21570398u, (LogCategory)29, Log.Level.Info, "BaseDocument: EncryptUserInfoData failed to encrypt data {0}. Exception: [{1}]", data, ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
			}
		}
		return string.Empty;
	}

	public virtual HostEcosystem CreateHostEcosystemFromQuerySignature(string querySignature)
	{
		throw new NotImplementedException();
	}

	public virtual HostEcosystem CreateHostEcosystemFromContext(HttpContext context)
	{
		throw new NotImplementedException();
	}
}
