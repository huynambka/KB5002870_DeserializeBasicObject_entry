using System;
using System.Collections;
using System.Globalization;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal static class HostFileHelper
{
	public const int RetryBlobLimit = 8;

	public static FileCheckOutInfo GetFileCheckOutInfo(SPFile spFile)
	{
		if (spFile.CheckOutType == SPFile.SPCheckOutType.None)
		{
			return new FileCheckOutInfo();
		}
		return new FileCheckOutInfo(CobaltUtils.GetCobaltCheckOutTypeFromSPCheckOutType(spFile.CheckOutType), spFile.CheckedOutByUserIdentity);
	}

	public static void UpdateCoauthoringStatus(SPFile file, bool isCoauthoring)
	{
		try
		{
			object property = file.GetProperty("vti_coauthStatusPropertyBag");
			bool flag = false;
			object o = null;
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
			if (!flag)
			{
				return;
			}
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			using (SPEventExecutionScope.CreateEventExecutionFiringScope(eventFiringEnabled: false))
			{
				string newETag = null;
				file.UpdateSpecificProperties(o, migrationSemantics: false, systemUpdate: true, useIncomingLastModifiedTime: false, useIncomingCreatedTime: false, null, file.LockId, out newETag, default(Guid), incrementItemVersion: true, updateNoVersion: false);
			}
		}
		catch (SPException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SpErrorCode:{0}\n{1}", new object[2]
			{
				ex.ErrorCode.ToString("x", CultureInfo.InvariantCulture),
				ex.ToString()
			});
			ULS.SendTraceTag(24380886u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "HostFileHelper.UpdateCoauthoringStatus Threw SPException {0}\n{1}}", text, ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24380887u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "HostFileHelper.UpdateCoauthoringStatus Threw {0}", ex2);
		}
	}

	public static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
	{
		switch (e.Error.ErrorValue)
		{
		case ErrorValue.CoherencyFailure:
		case ErrorValue.StoreBusyRetryLater:
			spFile.Dirty();
			break;
		case ErrorValue.FileAlreadyLockedOnServer:
			throw new ErrorExceptionTag(0u, ErrorValue.FileAlreadyLockedOnServer, (spFile.LockedByUser != null) ? spFile.LockedByUserIdentity : string.Empty);
		default:
			throw e;
		}
	}

	public static CheckOutType GetCheckoutType(SPFile.SPCheckOutType spCheckOutType)
	{
		return spCheckOutType switch
		{
			SPFile.SPCheckOutType.Offline => CheckOutType.Offline, 
			SPFile.SPCheckOutType.Online => CheckOutType.Online, 
			_ => CheckOutType.None, 
		};
	}
}
