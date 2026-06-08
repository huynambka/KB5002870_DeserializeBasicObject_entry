using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "C85774BE-554A-4C27-9B0C-A34AB1C86B0D", SampleUrl = "{apiroot}/TranslationJob({targetLanguage})")]
public class TranslationJob : ConversionJob
{
	private SPServiceContext m_serviceContext;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new Guid JobId => base.JobId;

	public CultureInfo TargetLanguage => CultureInfo.GetCultureInfo(base.Settings.TargetLanguage);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SaveBehavior OutputSaveBehavior
	{
		get
		{
			return base.Settings.OutputSaveBehavior;
		}
		set
		{
			base.Settings.OutputSaveBehavior = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			base.Name = value;
		}
	}

	public new bool Canceled => base.Canceled;

	public new bool Started => base.Started;

	public new byte[] UserToken
	{
		get
		{
			return base.UserToken;
		}
		set
		{
			base.UserToken = value;
		}
	}

	internal override SPUserToken ContextUserToken => null;

	public TranslationJob(SPServiceContext context, CultureInfo targetLanguage)
		: base(GetProxy(context), new TranslationJobSettings())
	{
		SetTargetLanguage((TranslationServiceApplicationProxy)m_serviceAppProxy, base.Settings, targetLanguage);
		base.SubscriptionId = GetSubscriptionId(context);
		m_serviceContext = context;
	}

	[ClientCallableMethod]
	internal TranslationJob(string targetLanguage)
		: this(SPServiceContext.Current, CultureInfo.GetCultureInfo(targetLanguage))
	{
	}

	public static bool IsServiceEnabled(SPServiceContext context)
	{
		TranslationServiceApplicationProxy proxy = GetProxy(context, throwIfNotFound: false);
		if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
		{
			using IEnumerator<Uri> enumerator = proxy.Endpoints.GetEnumerator();
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return true;
			}
		}
		return false;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static bool IsServiceEnabled()
	{
		return IsServiceEnabled(SPServiceContext.Current);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new void AddFile(string inputFile, string outputFile)
	{
		if (!ValidateFileExtensions((TranslationServiceApplicationProxy)m_serviceAppProxy, inputFile, outputFile, out var _))
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmFileExtensionNotSupported, Path.GetExtension(inputFile)));
		}
		base.AddFile(inputFile, outputFile);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal Guid TranslateFile(string inputFile, string outputFile)
	{
		AddFile(GetFileAbsoluteUrl(inputFile), GetFileAbsoluteUrl(outputFile));
		Start();
		return JobId;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new bool AddFolder(SPFolder inputFolder, SPFolder outputFolder, bool recursion)
	{
		return base.AddFolder(inputFolder, outputFolder, recursion) > 0;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal Guid TranslateFolder(string inputFolder, string outputFolder, bool recursion)
	{
		AddFolder(SPContext.Current.Web.GetFolder(inputFolder), SPContext.Current.Web.GetFolder(outputFolder), recursion);
		Start();
		return JobId;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new bool AddLibrary(SPList inputList, SPList outputList)
	{
		return base.AddLibrary(inputList, outputList) > 0;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal Guid TranslateLibrary(string inputLibrary, string outputLibrary)
	{
		AddLibrary(SPContext.Current.Web.GetList(inputLibrary), SPContext.Current.Web.GetList(outputLibrary));
		Start();
		return JobId;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new void Start()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPServiceContextScope val = new SPServiceContextScope(m_serviceContext);
		try
		{
			base.Start();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public new void Cancel()
	{
		base.Cancel();
	}

	public static void CancelJob(SPServiceContext context, Guid jobId)
	{
		ConversionJob.CancelJob(GetProxy(context), jobId, GetSubscriptionId(context));
	}

	[ClientCallableMethod]
	internal static void CancelJob(Guid jobId)
	{
		CancelJob(SPServiceContext.Current, jobId);
	}

	public new IEnumerable<KeyValuePair<string, string>> EnumerateItems()
	{
		return base.EnumerateItems();
	}

	public static IEnumerable<string> EnumerateSupportedFileExtensions(SPServiceContext context)
	{
		return GetProxy(context).EnumerateSupportedFileExtensions();
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static IEnumerable<string> EnumerateSupportedFileExtensions()
	{
		return EnumerateSupportedFileExtensions(SPServiceContext.Current);
	}

	public static bool IsFileExtensionSupported(SPServiceContext context, string extension)
	{
		return GetProxy(context).IsFileExtensionSupported(extension);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static bool IsFileExtensionSupported(string extension)
	{
		return IsFileExtensionSupported(SPServiceContext.Current, extension);
	}

	public static int GetMaximumFileSize(SPServiceContext context, string extension)
	{
		return GetProxy(context).GetMaxFileSize(extension);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static int GetMaximumFileSize(string extension)
	{
		return GetMaximumFileSize(SPServiceContext.Current, extension);
	}

	public static IEnumerable<CultureInfo> EnumerateSupportedLanguages(SPServiceContext context)
	{
		return GetProxy(context).EnumerateSupportedLanguages();
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static IEnumerable<string> EnumerateSupportedLanguages()
	{
		foreach (CultureInfo culture in EnumerateSupportedLanguages(SPServiceContext.Current))
		{
			yield return culture.Name;
		}
	}

	public static bool IsLanguageSupported(SPServiceContext context, CultureInfo language)
	{
		return GetProxy(context).IsLanguageSupported(language);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static bool IsLanguageSupported(string language)
	{
		return IsLanguageSupported(SPServiceContext.Current, CultureInfo.GetCultureInfo(language));
	}

	internal static void SetTargetLanguage(TranslationServiceApplicationProxy proxy, TranslationJobSettings settings, CultureInfo targetLanguage)
	{
		if (targetLanguage == null)
		{
			throw new ArgumentNullException("targetLanguage");
		}
		settings.TargetLanguage = proxy.GetLanguageSelector().GetSupportedLanguage(targetLanguage.Name);
		if (settings.TargetLanguage == null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmInvalidTargetLanguage, targetLanguage.Name));
		}
		settings.IsExtensionSupportedCallback = proxy.IsFileExtensionSupported;
		settings.GetMaxFileSizeCallback = proxy.GetMaxFileSize;
	}

	internal static bool ValidateFileExtensions(TranslationServiceApplicationProxy proxy, string inputFile, string outputFile, out bool blocked)
	{
		if (inputFile == null)
		{
			throw new ArgumentNullException("inputFile");
		}
		if (outputFile == null)
		{
			throw new ArgumentNullException("outputFile");
		}
		string text = Path.GetExtension(inputFile).TrimStart('.');
		string text2 = Path.GetExtension(outputFile).TrimStart('.');
		if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) != 0)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmFileExtensionMismatch, text, text2));
		}
		return ValidateFileExtension(proxy, text, out blocked);
	}

	internal static bool ValidateFileExtension(TranslationServiceApplicationProxy proxy, string fileExtension, out bool blocked)
	{
		if (fileExtension == null)
		{
			throw new ArgumentNullException("fileExtension");
		}
		if (!proxy.IsFileExtensionSupported(fileExtension))
		{
			blocked = TranslationService.GetParserForFileExtension(fileExtension.ToLowerInvariant()) != null;
			return false;
		}
		blocked = false;
		return true;
	}

	internal static TranslationServiceApplicationProxy GetProxy(SPServiceContext context, bool throwIfNotFound = true)
	{
		if (context == (SPServiceContext)null)
		{
			throw new ArgumentNullException("context");
		}
		TranslationServiceApplicationProxy translationServiceApplicationProxy = (TranslationServiceApplicationProxy)(object)context.GetDefaultProxy(typeof(TranslationServiceApplicationProxy));
		if ((SPPersistedObject)(object)translationServiceApplicationProxy == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.ServiceAppProxyNotFound_ServiceContext));
		}
		if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null && context.SiteSubscriptionId != SPSiteSubscriptionIdentifier.Default)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
			bool flag = default(bool);
			if (settings.TryGetProperty("ExternServicesOff", ref flag) && flag)
			{
				if (throwIfNotFound)
				{
					throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.TranslationDisabledForSiteSubscription));
				}
				translationServiceApplicationProxy = null;
			}
		}
		return translationServiceApplicationProxy;
	}

	internal static Guid? GetSubscriptionId(SPServiceContext context)
	{
		if (context.SiteSubscriptionId.Equals(SPSiteSubscriptionIdentifier.Default))
		{
			return null;
		}
		return context.SiteSubscriptionId.Id;
	}

	internal static string GetFileAbsoluteUrl(string url)
	{
		Uri uri = new Uri(url, UriKind.RelativeOrAbsolute);
		if (uri.IsAbsoluteUri)
		{
			return url;
		}
		SPWeb web = SPContext.Current.Web;
		return SPUrlUtility.CombineUrl(web.Url, web.GetFile(url).Url);
	}

	internal override void OnItemLimitExceeded()
	{
		throw new ItemLimitExceededException(ResourceHelper.GetString(LocStringId.OmItemLimitExceeded));
	}
}
