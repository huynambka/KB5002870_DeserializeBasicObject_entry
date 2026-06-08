using System;
using System.Collections;
using System.Globalization;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001130 RID: 4400
	internal static class HostFileHelper
	{
		// Token: 0x0600B094 RID: 45204 RVA: 0x0046FDD5 File Offset: 0x0046DFD5
		public static FileCheckOutInfo GetFileCheckOutInfo(SPFile spFile)
		{
			if (spFile.CheckOutType == SPFile.SPCheckOutType.None)
			{
				return new FileCheckOutInfo();
			}
			return new FileCheckOutInfo(CobaltUtils.GetCobaltCheckOutTypeFromSPCheckOutType(spFile.CheckOutType), spFile.CheckedOutByUserIdentity);
		}

		// Token: 0x0600B095 RID: 45205 RVA: 0x0046FDFC File Offset: 0x0046DFFC
		public static void UpdateCoauthoringStatus(SPFile file, bool isCoauthoring)
		{
			try
			{
				object property = file.GetProperty("vti_coauthStatusPropertyBag");
				bool flag = false;
				object obj = null;
				Hashtable hashtable = new Hashtable();
				if (isCoauthoring)
				{
					if (property == null)
					{
						hashtable["vti_coauthStatusPropertyBag"] = true;
						flag = true;
					}
				}
				else if (property != null)
				{
					hashtable["vti_coauthStatusPropertyBag"] = null;
					flag = true;
				}
				if (flag)
				{
					SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
					using (SPEventExecutionScope.CreateEventExecutionFiringScope(false))
					{
						string text = null;
						file.UpdateSpecificProperties(obj, false, true, false, false, null, file.LockId, out text, default(Guid), true, false);
					}
				}
			}
			catch (SPException ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "SpErrorCode:{0}\n{1}", new object[]
				{
					ex.ErrorCode.ToString("x", CultureInfo.InvariantCulture),
					ex.ToString()
				});
				ULS.SendTraceTag(24380886U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "HostFileHelper.UpdateCoauthoringStatus Threw SPException {0}\n{1}}", new object[] { text2, ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24380887U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "HostFileHelper.UpdateCoauthoringStatus Threw {0}", new object[] { ex2 });
			}
		}

		// Token: 0x0600B096 RID: 45206 RVA: 0x0046FF60 File Offset: 0x0046E160
		public static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
		{
			ErrorValue errorValue = e.Error.ErrorValue;
			if (errorValue == ErrorValue.CoherencyFailure || errorValue == ErrorValue.StoreBusyRetryLater)
			{
				spFile.Dirty();
				return;
			}
			if (errorValue != ErrorValue.FileAlreadyLockedOnServer)
			{
				throw e;
			}
			throw new ErrorExceptionTag(0U, ErrorValue.FileAlreadyLockedOnServer, (spFile.LockedByUser != null) ? spFile.LockedByUserIdentity : string.Empty);
		}

		// Token: 0x0600B097 RID: 45207 RVA: 0x0046FFB0 File Offset: 0x0046E1B0
		public static CheckOutType GetCheckoutType(SPFile.SPCheckOutType spCheckOutType)
		{
			switch (spCheckOutType)
			{
			case SPFile.SPCheckOutType.Online:
				return CheckOutType.Online;
			case SPFile.SPCheckOutType.Offline:
				return CheckOutType.Offline;
			default:
				return CheckOutType.None;
			}
		}

		// Token: 0x04006546 RID: 25926
		public const int RetryBlobLimit = 8;
	}
}
