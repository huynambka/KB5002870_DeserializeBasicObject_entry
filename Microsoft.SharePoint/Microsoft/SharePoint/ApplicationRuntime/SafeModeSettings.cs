using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC1 RID: 4033
	internal class SafeModeSettings
	{
		// Token: 0x0600A3AE RID: 41902 RVA: 0x004215E4 File Offset: 0x0041F7E4
		internal static HashSet<object> GetAllowedItems(string name)
		{
			if (!SafeModeSettings.SupportedAllowedItemNames.Contains(name))
			{
				throw new ArgumentException("Unsupported Allowed Item Names", "name");
			}
			SafeModeSettings.EnsureSafeModeSettingsInitialized();
			HashSet<object> hashSet = null;
			if (SafeModeSettings.s_allowedListItems != null)
			{
				SafeModeSettings.s_allowedListItems.TryGetValue(name, out hashSet);
			}
			if (hashSet == null)
			{
				return new HashSet<object>();
			}
			return hashSet;
		}

		// Token: 0x170031DB RID: 12763
		// (get) Token: 0x0600A3AF RID: 41903 RVA: 0x00421634 File Offset: 0x0041F834
		internal static List<AllowedWPPropertyNode> GetAllowedWPProperties
		{
			get
			{
				SafeModeSettings.EnsureSafeModeSettingsInitialized();
				return SafeModeSettings.s_allowedWPPropertyList;
			}
		}

		// Token: 0x170031DC RID: 12764
		// (get) Token: 0x0600A3B0 RID: 41904 RVA: 0x00421640 File Offset: 0x0041F840
		internal static HashSet<Type> GetAllowedConvertTypes
		{
			get
			{
				SafeModeSettings.EnsureSafeModeSettingsInitialized();
				return SafeModeSettings.s_allowedConvertTypeList;
			}
		}

		// Token: 0x170031DD RID: 12765
		// (get) Token: 0x0600A3B1 RID: 41905 RVA: 0x0042164C File Offset: 0x0041F84C
		internal static HashSet<Assembly> GetAllowedAccessSensitivePropertiesAssemblies
		{
			get
			{
				SafeModeSettings.EnsureSafeModeSettingsInitialized();
				return SafeModeSettings.s_allowedAccessSensitivePropertiesAssemblyList;
			}
		}

		// Token: 0x0600A3B2 RID: 41906 RVA: 0x00421658 File Offset: 0x0041F858
		internal static PageParserSettings GetPageParserSettings(string virtualPath, string physicalPath = "")
		{
			SafeModeSettings.EnsureSafeModeSettingsInitialized();
			PageParserSettings pageParserSettings = null;
			ULS.SendTraceTag(578336032U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Get Page Parser Setting by virtualPath={0} and physicalPath={1}", new object[] { virtualPath, physicalPath });
			if (SafeModeSettings.s_pageParserPathDirectoryRootNode != null)
			{
				pageParserSettings = SafeModeSettings.s_pageParserPathDirectoryRootNode.GetPageParserSettings(virtualPath, physicalPath);
				if (pageParserSettings != null)
				{
					ULS.SendTraceTag(578336031U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "pageParserSettings AllowServerSideScript={0}, AllowUnsafeControls={1}", new object[]
					{
						pageParserSettings.AllowServerSideScript.ToString(),
						pageParserSettings.AllowUnsafeControls.ToString()
					});
				}
			}
			return pageParserSettings;
		}

		// Token: 0x170031DE RID: 12766
		// (get) Token: 0x0600A3B3 RID: 41907 RVA: 0x004216EB File Offset: 0x0041F8EB
		internal static SafeModeDefaults SafeModeDefaults
		{
			get
			{
				SafeModeSettings.EnsureSafeModeSettingsInitialized();
				return SafeModeSettings.s_safeModeDefaults;
			}
		}

		// Token: 0x0600A3B4 RID: 41908 RVA: 0x004216F8 File Offset: 0x0041F8F8
		internal static void ResetSafeModeSettings()
		{
			if (SafeModeSettings.s_safeModeSettingsInitialized)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					SafeModeSettings.s_configException = null;
					SafeModeSettings.s_safeModeDefaults = null;
					SafeModeSettings.s_pageParserPathDirectoryRootNode = null;
					SafeModeSettings.s_allowedConvertTypeList = null;
					SafeModeSettings.s_allowedAccessSensitivePropertiesAssemblyList = null;
					SafeModeSettings.s_safeModeSettingsInitialized = false;
				}
			}
		}

		// Token: 0x0600A3B5 RID: 41909 RVA: 0x00421754 File Offset: 0x0041F954
		private static void EnsureSafeModeSettingsInitialized()
		{
			if (!SafeModeSettings.s_safeModeSettingsInitialized)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (!SafeModeSettings.s_safeModeSettingsInitialized)
					{
						try
						{
							SafeModeConfiguration safeModeConfiguration = ConfigurationManager.GetSection("SharePoint/SafeMode") as SafeModeConfiguration;
							if (safeModeConfiguration == null)
							{
								safeModeConfiguration = new SafeModeConfiguration();
							}
							SafeModeSettings.s_safeModeDefaults = new SafeModeDefaults(safeModeConfiguration);
							SafeModeSettings.s_pageParserPathDirectoryRootNode = safeModeConfiguration.PageParserPathDirectoryRootNode;
							SafeModeSettings.s_allowedConvertTypeList = safeModeConfiguration.AllowedConvertTypeList;
							SafeModeSettings.s_allowedWPPropertyList = safeModeConfiguration.AllowedWPPropertyList;
							SafeModeSettings.s_allowedAccessSensitivePropertiesAssemblyList = safeModeConfiguration.AllowedAccessSensitivePropertiesAssemblyList;
							SafeModeSettings.s_allowedListItems = safeModeConfiguration.AllowedListItems;
						}
						catch (Exception ex)
						{
							if (SafeModeSettings.s_configException == null)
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
								string @string = SPResource.GetString("SafeModeCriticalEventHeader", new object[] { ex2.Message });
								ULSEvent.eventULS6614.Send(@string);
							}
							SafeModeSettings.s_configException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
							throw SafeModeSettings.s_configException;
						}
						SafeModeSettings.s_safeModeSettingsInitialized = true;
					}
				}
				if (SafeModeSettings.s_safeModeDefaults != null)
				{
					ULS.SendTraceTag(5845835U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SafeMode ControlCompatMode is set to {0}", new object[] { SafeModeSettings.s_safeModeDefaults.ControlCompatMode });
				}
			}
		}

		// Token: 0x04005DF9 RID: 24057
		internal const string AllowedSandboxType = "AllowedSandboxType";

		// Token: 0x04005DFA RID: 24058
		internal const string AllowedIDictionaryType = "AllowedIDictionaryType";

		// Token: 0x04005DFB RID: 24059
		internal const string AllowedWCFWellKnownAssemblyType = "AllowedWCFWellKnownAssemblyType";

		// Token: 0x04005DFC RID: 24060
		private static bool s_safeModeSettingsInitialized;

		// Token: 0x04005DFD RID: 24061
		private static Exception s_configException;

		// Token: 0x04005DFE RID: 24062
		private static SafeModeDefaults s_safeModeDefaults;

		// Token: 0x04005DFF RID: 24063
		private static PageParserPathDirectoryNode s_pageParserPathDirectoryRootNode;

		// Token: 0x04005E00 RID: 24064
		private static HashSet<Type> s_allowedConvertTypeList;

		// Token: 0x04005E01 RID: 24065
		private static List<AllowedWPPropertyNode> s_allowedWPPropertyList;

		// Token: 0x04005E02 RID: 24066
		private static HashSet<Assembly> s_allowedAccessSensitivePropertiesAssemblyList;

		// Token: 0x04005E03 RID: 24067
		private static Dictionary<string, HashSet<object>> s_allowedListItems;

		// Token: 0x04005E04 RID: 24068
		internal static ReadOnlyCollection<string> SupportedAllowedItemNames = new ReadOnlyCollection<string>(new List<string> { "AllowedSandboxType", "AllowedIDictionaryType", "AllowedWCFWellKnownAssemblyType" });
	}
}
