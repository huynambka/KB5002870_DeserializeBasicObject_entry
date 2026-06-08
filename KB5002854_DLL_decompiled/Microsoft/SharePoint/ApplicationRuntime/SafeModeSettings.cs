using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeModeSettings
{
	internal const string AllowedSandboxType = "AllowedSandboxType";

	internal const string AllowedIDictionaryType = "AllowedIDictionaryType";

	internal const string AllowedWCFWellKnownAssemblyType = "AllowedWCFWellKnownAssemblyType";

	private static bool s_safeModeSettingsInitialized;

	private static Exception s_configException;

	private static SafeModeDefaults s_safeModeDefaults;

	private static PageParserPathDirectoryNode s_pageParserPathDirectoryRootNode;

	private static HashSet<Type> s_allowedConvertTypeList;

	private static List<AllowedWPPropertyNode> s_allowedWPPropertyList;

	private static HashSet<Assembly> s_allowedAccessSensitivePropertiesAssemblyList;

	private static Dictionary<string, HashSet<object>> s_allowedListItems;

	internal static ReadOnlyCollection<string> SupportedAllowedItemNames = new ReadOnlyCollection<string>(new List<string> { "AllowedSandboxType", "AllowedIDictionaryType", "AllowedWCFWellKnownAssemblyType" });

	internal static List<AllowedWPPropertyNode> GetAllowedWPProperties
	{
		get
		{
			EnsureSafeModeSettingsInitialized();
			return s_allowedWPPropertyList;
		}
	}

	internal static HashSet<Type> GetAllowedConvertTypes
	{
		get
		{
			EnsureSafeModeSettingsInitialized();
			return s_allowedConvertTypeList;
		}
	}

	internal static HashSet<Assembly> GetAllowedAccessSensitivePropertiesAssemblies
	{
		get
		{
			EnsureSafeModeSettingsInitialized();
			return s_allowedAccessSensitivePropertiesAssemblyList;
		}
	}

	internal static SafeModeDefaults SafeModeDefaults
	{
		get
		{
			EnsureSafeModeSettingsInitialized();
			return s_safeModeDefaults;
		}
	}

	internal static HashSet<object> GetAllowedItems(string name)
	{
		if (!SupportedAllowedItemNames.Contains(name))
		{
			throw new ArgumentException("Unsupported Allowed Item Names", "name");
		}
		EnsureSafeModeSettingsInitialized();
		HashSet<object> value = null;
		if (s_allowedListItems != null)
		{
			s_allowedListItems.TryGetValue(name, out value);
		}
		if (value == null)
		{
			return new HashSet<object>();
		}
		return value;
	}

	internal static PageParserSettings GetPageParserSettings(string virtualPath, string physicalPath = "")
	{
		EnsureSafeModeSettingsInitialized();
		PageParserSettings pageParserSettings = null;
		ULS.SendTraceTag(578336032u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Get Page Parser Setting by virtualPath={0} and physicalPath={1}", virtualPath, physicalPath);
		if (s_pageParserPathDirectoryRootNode != null)
		{
			pageParserSettings = s_pageParserPathDirectoryRootNode.GetPageParserSettings(virtualPath, physicalPath);
			if (pageParserSettings != null)
			{
				ULS.SendTraceTag(578336031u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "pageParserSettings AllowServerSideScript={0}, AllowUnsafeControls={1}", pageParserSettings.AllowServerSideScript.ToString(), pageParserSettings.AllowUnsafeControls.ToString());
			}
		}
		return pageParserSettings;
	}

	internal static void ResetSafeModeSettings()
	{
		if (s_safeModeSettingsInitialized)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				s_configException = null;
				s_safeModeDefaults = null;
				s_pageParserPathDirectoryRootNode = null;
				s_allowedConvertTypeList = null;
				s_allowedAccessSensitivePropertiesAssemblyList = null;
				s_safeModeSettingsInitialized = false;
			}
		}
	}

	private static void EnsureSafeModeSettingsInitialized()
	{
		if (s_safeModeSettingsInitialized)
		{
			return;
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			if (!s_safeModeSettingsInitialized)
			{
				try
				{
					SafeModeConfiguration safeModeConfiguration = ConfigurationManager.GetSection("SharePoint/SafeMode") as SafeModeConfiguration;
					if (safeModeConfiguration == null)
					{
						safeModeConfiguration = new SafeModeConfiguration();
					}
					s_safeModeDefaults = new SafeModeDefaults(safeModeConfiguration);
					s_pageParserPathDirectoryRootNode = safeModeConfiguration.PageParserPathDirectoryRootNode;
					s_allowedConvertTypeList = safeModeConfiguration.AllowedConvertTypeList;
					s_allowedWPPropertyList = safeModeConfiguration.AllowedWPPropertyList;
					s_allowedAccessSensitivePropertiesAssemblyList = safeModeConfiguration.AllowedAccessSensitivePropertiesAssemblyList;
					s_allowedListItems = safeModeConfiguration.AllowedListItems;
				}
				catch (Exception ex)
				{
					if (s_configException == null)
					{
						Exception ex2 = ex;
						while (ex2 != null && !(ex2 is WebPartPageUserException))
						{
							ex2 = ex2.InnerException;
						}
						if (ex2 == null)
						{
							ex2 = ex;
						}
						string @string = SPResource.GetString("SafeModeCriticalEventHeader", ex2.Message);
						ULSEvent.eventULS6614.Send(@string);
					}
					s_configException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
					throw s_configException;
				}
				s_safeModeSettingsInitialized = true;
			}
		}
		if (s_safeModeDefaults != null)
		{
			ULS.SendTraceTag(5845835u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SafeMode ControlCompatMode is set to {0}", s_safeModeDefaults.ControlCompatMode);
		}
	}
}
