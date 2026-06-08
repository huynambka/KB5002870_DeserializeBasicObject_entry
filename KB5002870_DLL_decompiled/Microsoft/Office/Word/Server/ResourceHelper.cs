using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.ViewerInterface;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Word.Server;

internal static class ResourceHelper
{
	private static Assembly s_intlAssembly = Assembly.Load("Microsoft.Office.Word.Server.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static SPResourceManager s_resourceManager = new SPResourceManager("Microsoft.Office.Word.Server.intl", s_intlAssembly);

	internal static string GetString(LocStringId locStringId)
	{
		return GetStringCore(locStringId, CultureInfo.CurrentUICulture);
	}

	internal static string GetStringCore(LocStringId locStringId, CultureInfo cultureInfo)
	{
		return ((ResourceManager)(object)s_resourceManager).GetString(locStringId.ToString(), cultureInfo);
	}

	internal static string FormatString(LocStringId locStringId, params object[] args)
	{
		return FormatStringCore(locStringId, CultureInfo.CurrentUICulture, args);
	}

	internal static string FormatStringCore(LocStringId locStringId, CultureInfo cultureInfo, params object[] args)
	{
		return string.Format(cultureInfo, GetStringCore(locStringId, cultureInfo), args);
	}

	private static LocStringId GetLocStringIdFromOurResult(Result result)
	{
		switch (result)
		{
		case Result.FileNotFoundInSharepointLibrary:
			return LocStringId.SharepointFileNotFoundError;
		case Result.InsufficientPermissionsOnDownload:
			return LocStringId.ChangedPermissionsDocLibDLError;
		case Result.UserTokenExpiredBeforeDownload:
			return LocStringId.ExpiredUserTokenDLError;
		case Result.InsufficientPermissionsOnUpload:
			return LocStringId.ChangedPermissionsDocLibULError;
		case Result.UserTokenExpiredBeforeUpload:
			return LocStringId.ExpiredUserTokenULError;
		case Result.InputFileCouldNotBeDownloaded:
			return LocStringId.UnknownDocLibDLError;
		case Result.ConvertedFileCouldNotBeUploaded:
		case Result.OutputFileReadOnly:
			return LocStringId.UnknownDocLibULError;
		case Result.ItemNotAssignedToWorker:
			return LocStringId.UnknownWordServicesError;
		case Result.ItemAssignedWorkerDied:
			return LocStringId.UnknownWordServicesError;
		case Result.ItemExceededMaxConversionTime:
			return LocStringId.UnknownWordServicesError;
		case Result.SyncConversionNotAllowed:
			return LocStringId.SyncConversionNotAllowedError;
		case Result.ItemExceededMaxSyncConversion:
			return LocStringId.ItemExceededMaxSyncConversionError;
		case Result.UnknownFailure:
			return LocStringId.UnknownWordServicesError;
		default:
			return LocStringId.UnknownWordServicesError;
		}
	}

	private static LocStringId GetLocStringIdFromFrameworkResult(ConversionResult conversionResult)
	{
		return conversionResult switch
		{
			ConversionResult.WorkerException => LocStringId.AppWorkerExceptionError, 
			ConversionResult.WorkerHung => LocStringId.AppWorkerHungError, 
			ConversionResult.WorkerCrashed => LocStringId.AppWorkerCrashedError, 
			_ => LocStringId.UnknownFrameworkError, 
		};
	}

	private static LocStringId GetLocStringIdFromServerResultCode(ServerResultCode serverResult)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		switch (serverResult - 100)
		{
		case 0:
			return LocStringId.GenericConversionError;
		case 1:
			return LocStringId.UnknownWordServicesError;
		case 2:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
			return LocStringId.GenericConversionError;
		case 3:
			return LocStringId.GenericConversionError;
		case 4:
			return LocStringId.UnknownWordServicesError;
		case 5:
			return LocStringId.UnknownWordServicesError;
		case 6:
			return LocStringId.GenericConversionError;
		case 7:
			return LocStringId.IrmProtectionError;
		case 8:
			return LocStringId.EncryptedError;
		case 9:
			return LocStringId.FileTypeBlockedError;
		case 10:
			return LocStringId.FileTypeUnsupportedError;
		case 11:
			return LocStringId.ThirdPartyPDFConverterError;
		case 12:
			return LocStringId.ThirdPartyXPSConverterError;
		case 13:
			return LocStringId.GatekeeperFailedError;
		case 14:
			return LocStringId.DocumentHasOCXError;
		default:
			return LocStringId.UnknownWordServicesError;
		}
	}

	internal static LocStringId GetLocStringIdFromResult(Result result)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (result < (Result)65536)
		{
			return GetLocStringIdFromOurResult(result);
		}
		if (result < (Result)131072)
		{
			return GetLocStringIdFromFrameworkResult((ConversionResult)result);
		}
		ServerResultCode serverResultCode = ConversionResultHelper.GetServerResultCode((ConversionResult)result);
		return GetLocStringIdFromServerResultCode(serverResultCode);
	}
}
