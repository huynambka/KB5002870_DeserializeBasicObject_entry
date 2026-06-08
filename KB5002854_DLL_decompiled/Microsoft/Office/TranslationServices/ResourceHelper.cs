using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.TranslationServices;

internal static class ResourceHelper
{
	private const string IntlAssemblyName = "Microsoft.Office.TranslationServices.intl";

	private static SPResourceManager ResourceManager;

	static ResourceHelper()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		Assembly assembly = Assembly.Load("Microsoft.Office.TranslationServices.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
		ResourceManager = new SPResourceManager("Microsoft.Office.TranslationServices.intl", assembly);
	}

	internal static string GetString(LocStringId locStringId)
	{
		return GetStringCore(locStringId, CultureInfo.CurrentUICulture);
	}

	internal static string GetStringCore(LocStringId locStringId, CultureInfo cultureInfo)
	{
		return ((ResourceManager)(object)ResourceManager).GetString(locStringId.ToString(), cultureInfo);
	}

	internal static string FormatString(LocStringId locStringId, params object[] args)
	{
		return FormatStringCore(locStringId, CultureInfo.CurrentUICulture, args);
	}

	internal static string FormatStringCore(LocStringId locStringId, CultureInfo cultureInfo, params object[] args)
	{
		return string.Format(cultureInfo, GetStringCore(locStringId, cultureInfo), args);
	}

	internal static LocStringId GetLocStringIdFromResult(Result result)
	{
		return result switch
		{
			Result.FileNotFoundInSharepointLibrary => LocStringId.SharepointFileNotFoundError, 
			Result.InsufficientPermissionsOnDownload => LocStringId.ChangedPermissionsDocLibDLError, 
			Result.InsufficientPermissionsOnUpload => LocStringId.ChangedPermissionsDocLibULError, 
			Result.InputFileCouldNotBeDownloaded => LocStringId.UnknownDocLibDLError, 
			Result.ConvertedFileCouldNotBeUploaded => LocStringId.UnknownDocLibULError, 
			Result.ItemExceededMaxSyncConversion => LocStringId.ItemExceededMaxSyncConversion, 
			Result.SyncConversionNotAllowed => LocStringId.SyncConversionNotAllowed, 
			Result.OutputFileReadOnly => LocStringId.OutputLocationReadOnly, 
			Result.InputFileTooLarge => LocStringId.FileTooLarge, 
			Result.InputFileTooLong => LocStringId.DocumentTooLong, 
			Result.InputFileCorrupt => LocStringId.DocumentCorruptError, 
			Result.InputFileIRMProtected => LocStringId.IrmProtectionError, 
			Result.InputFileEncrypted => LocStringId.EncryptedError, 
			Result.InputFileTypeBlocked => LocStringId.FileTypeBlockedError, 
			Result.InputFileTypeNotSupported => LocStringId.FileTypeUnsupportedError, 
			Result.InputFileHasActiveXControls => LocStringId.DocumentHasOCXError, 
			Result.InputFileCannotBeTranslated => LocStringId.DocumentCannotBeTranslated, 
			Result.TranslationServiceUnavailable => LocStringId.TranslationServiceUnavailable, 
			_ => LocStringId.UnknownTranslationServicesError, 
		};
	}
}
