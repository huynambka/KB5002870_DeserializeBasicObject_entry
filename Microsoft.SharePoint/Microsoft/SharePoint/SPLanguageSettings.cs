using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200152C RID: 5420
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPLanguageSettings
	{
		// Token: 0x0600DDE3 RID: 56803 RVA: 0x00574919 File Offset: 0x00572B19
		internal SPLanguageSettings()
		{
		}

		// Token: 0x0600DDE4 RID: 56804 RVA: 0x0057492C File Offset: 0x00572B2C
		internal SPLanguageSettings(string[] arrLanguagePreferences)
		{
			if (arrLanguagePreferences != null)
			{
				foreach (object obj in Enum.GetValues(typeof(SPLanguagePreferenceType)))
				{
					SPLanguagePreferenceType splanguagePreferenceType = (SPLanguagePreferenceType)obj;
					this.m_languagePreferences[(short)splanguagePreferenceType] = SPUtility.CreateLanguageCollectionFromBcp47String(arrLanguagePreferences[(int)splanguagePreferenceType]);
				}
			}
		}

		// Token: 0x0600DDE5 RID: 56805 RVA: 0x005749B0 File Offset: 0x00572BB0
		internal SPLanguageSettings(SPLanguageSettings languageSettings)
		{
			if (languageSettings == null)
			{
				throw new ArgumentNullException("languageSettings");
			}
			foreach (object obj in Enum.GetValues(typeof(SPLanguagePreferenceType)))
			{
				SPLanguagePreferenceType splanguagePreferenceType = (SPLanguagePreferenceType)obj;
				this[splanguagePreferenceType] = languageSettings[splanguagePreferenceType];
			}
			this.ClientLanguages = languageSettings.ClientLanguages;
			this.ClientLanguagesOverride = languageSettings.ClientLanguagesOverride;
		}

		// Token: 0x17004441 RID: 17473
		internal SPLanguageCollection this[SPLanguagePreferenceType type]
		{
			get
			{
				if (!this.m_languagePreferences.ContainsKey((short)type) || this.m_languagePreferences[(short)type] == null)
				{
					return new SPLanguageCollection(new SPLanguage[0]);
				}
				return this.m_languagePreferences[(short)type];
			}
			set
			{
				this.m_languagePreferences[(short)type] = value;
				this.m_preferredDisplayLanguages = null;
				this.m_preferredContentLanguages = null;
				this.m_preferredSearchLanguages = null;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004442 RID: 17474
		// (get) Token: 0x0600DDE8 RID: 56808 RVA: 0x00574AB1 File Offset: 0x00572CB1
		// (set) Token: 0x0600DDE9 RID: 56809 RVA: 0x00574AB9 File Offset: 0x00572CB9
		internal bool IsDirty
		{
			get
			{
				return this.m_bIsDirty;
			}
			set
			{
				this.m_bIsDirty = value;
			}
		}

		// Token: 0x17004443 RID: 17475
		// (get) Token: 0x0600DDEA RID: 56810 RVA: 0x00574AC2 File Offset: 0x00572CC2
		// (set) Token: 0x0600DDEB RID: 56811 RVA: 0x00574ACB File Offset: 0x00572CCB
		internal SPLanguageCollection MUILanguages
		{
			get
			{
				return this[SPLanguagePreferenceType.MUILanguages];
			}
			set
			{
				this[SPLanguagePreferenceType.MUILanguages] = value;
			}
		}

		// Token: 0x17004444 RID: 17476
		// (get) Token: 0x0600DDEC RID: 56812 RVA: 0x00574AD5 File Offset: 0x00572CD5
		// (set) Token: 0x0600DDED RID: 56813 RVA: 0x00574ADE File Offset: 0x00572CDE
		internal SPLanguageCollection ContentLanguages
		{
			get
			{
				return this[SPLanguagePreferenceType.ContentLanguages];
			}
			set
			{
				this[SPLanguagePreferenceType.ContentLanguages] = value;
			}
		}

		// Token: 0x17004445 RID: 17477
		// (get) Token: 0x0600DDEE RID: 56814 RVA: 0x00574AE8 File Offset: 0x00572CE8
		internal static SPFallback<uint> GlobalLanguageFallback
		{
			get
			{
				if (SPLanguageSettings.s_languageFallback == null)
				{
					lock (SPLanguageSettings.s_syncRoot)
					{
						if (SPLanguageSettings.s_languageFallback == null && SPLanguageSettings.s_languageFallbackCollection == null)
						{
							using (SPRequestAny requestAny = SPFarm.RequestAny)
							{
								SPLanguageSettings.s_languageFallbackCollection = new SPFallbackCollection<uint>();
								uint[] array = (uint[])requestAny.Request.GetSupportedLanguages();
								foreach (uint num in array)
								{
									uint num2;
									requestAny.Request.GetFallbackLanguage(num, out num2);
									if (num2 != 0U)
									{
										SPLanguageSettings.s_languageFallbackCollection.AddFallback(num, num2);
									}
								}
							}
						}
						SPLanguageSettings.s_languageFallback = new SPFallback<uint>(SPLanguageSettings.s_languageFallbackCollection);
					}
				}
				return SPLanguageSettings.s_languageFallback;
			}
		}

		// Token: 0x17004446 RID: 17478
		// (get) Token: 0x0600DDEF RID: 56815 RVA: 0x00574BC4 File Offset: 0x00572DC4
		// (set) Token: 0x0600DDF0 RID: 56816 RVA: 0x00574BF2 File Offset: 0x00572DF2
		public SPLanguageCollection ClientLanguages
		{
			get
			{
				SPLanguageCollection splanguageCollection;
				if (this.m_languagePreferences.TryGetValue(1000, out splanguageCollection))
				{
					return splanguageCollection;
				}
				return new SPLanguageCollection(new SPLanguage[0]);
			}
			internal set
			{
				this.m_languagePreferences[1000] = value;
			}
		}

		// Token: 0x17004447 RID: 17479
		// (get) Token: 0x0600DDF1 RID: 56817 RVA: 0x00574C08 File Offset: 0x00572E08
		// (set) Token: 0x0600DDF2 RID: 56818 RVA: 0x00574C36 File Offset: 0x00572E36
		public SPLanguageCollection ClientLanguagesOverride
		{
			get
			{
				SPLanguageCollection splanguageCollection;
				if (this.m_languagePreferences.TryGetValue(1001, out splanguageCollection))
				{
					return splanguageCollection;
				}
				return new SPLanguageCollection(new SPLanguage[0]);
			}
			internal set
			{
				this.m_languagePreferences[1001] = value;
			}
		}

		// Token: 0x0600DDF3 RID: 56819 RVA: 0x00574C4C File Offset: 0x00572E4C
		internal static SPLanguageCollection GetPreferredDisplayLanguages(SPLanguageCollection clientLanguagesOverride, SPLanguageCollection userMUILanguages, SPLanguageCollection clientLanguages, bool useClientLangs = true)
		{
			HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
			if (SPUtility.ContextCompatibilityLevel < 15 && clientLanguagesOverride != null)
			{
				foreach (object obj in clientLanguagesOverride)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					if (!hashSet.Contains(splanguage))
					{
						hashSet.Add(splanguage);
					}
				}
			}
			if (userMUILanguages != null)
			{
				foreach (object obj2 in userMUILanguages)
				{
					SPLanguage splanguage2 = (SPLanguage)obj2;
					if (!hashSet.Contains(splanguage2))
					{
						hashSet.Add(splanguage2);
					}
				}
			}
			if (useClientLangs && clientLanguages != null)
			{
				foreach (object obj3 in clientLanguages)
				{
					SPLanguage splanguage3 = (SPLanguage)obj3;
					if (!hashSet.Contains(splanguage3))
					{
						hashSet.Add(splanguage3);
					}
				}
			}
			return new SPLanguageCollection(hashSet.ToArray<SPLanguage>());
		}

		// Token: 0x17004448 RID: 17480
		// (get) Token: 0x0600DDF4 RID: 56820 RVA: 0x00574D80 File Offset: 0x00572F80
		public SPLanguageCollection PreferredDisplayLanguages
		{
			get
			{
				if (this.m_preferredDisplayLanguages != null)
				{
					return this.m_preferredDisplayLanguages;
				}
				this.m_preferredDisplayLanguages = SPLanguageSettings.GetPreferredDisplayLanguages(this.ClientLanguagesOverride, this.MUILanguages, this.ClientLanguages, true);
				return this.m_preferredDisplayLanguages;
			}
		}

		// Token: 0x17004449 RID: 17481
		// (get) Token: 0x0600DDF5 RID: 56821 RVA: 0x00574DB5 File Offset: 0x00572FB5
		public SPLanguageCollection PreferredDisplayLanguagesNoClient
		{
			get
			{
				if (this.m_preferredDisplayLanguages != null)
				{
					return this.m_preferredDisplayLanguages;
				}
				this.m_preferredDisplayLanguages = SPLanguageSettings.GetPreferredDisplayLanguages(this.ClientLanguagesOverride, this.MUILanguages, this.ClientLanguages, false);
				return this.m_preferredDisplayLanguages;
			}
		}

		// Token: 0x1700444A RID: 17482
		// (get) Token: 0x0600DDF6 RID: 56822 RVA: 0x00574DEC File Offset: 0x00572FEC
		public SPLanguageCollection PreferredContentLanguages
		{
			get
			{
				if (this.m_preferredContentLanguages != null)
				{
					return this.m_preferredContentLanguages;
				}
				HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
				foreach (object obj in this.ContentLanguages)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					if (!hashSet.Contains(splanguage))
					{
						hashSet.Add(splanguage);
					}
				}
				this.m_preferredContentLanguages = new SPLanguageCollection(hashSet.ToArray<SPLanguage>());
				return this.m_preferredContentLanguages;
			}
		}

		// Token: 0x1700444B RID: 17483
		// (get) Token: 0x0600DDF7 RID: 56823 RVA: 0x00574E7C File Offset: 0x0057307C
		public SPLanguageCollection PreferredSearchLanguages
		{
			get
			{
				if (this.m_preferredSearchLanguages != null)
				{
					return this.m_preferredSearchLanguages;
				}
				HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
				if (this.ContentLanguages != null)
				{
					foreach (object obj in this.ContentLanguages)
					{
						SPLanguage splanguage = (SPLanguage)obj;
						if (splanguage.LanguageTag.Equals("ui-ui", StringComparison.OrdinalIgnoreCase))
						{
							if (this[SPLanguagePreferenceType.MUILanguages] == null)
							{
								continue;
							}
							using (IEnumerator enumerator2 = this[SPLanguagePreferenceType.MUILanguages].GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									SPLanguage splanguage2 = (SPLanguage)obj2;
									if (!hashSet.Contains(splanguage2))
									{
										hashSet.Add(splanguage2);
									}
								}
								continue;
							}
						}
						if (!hashSet.Contains(splanguage))
						{
							hashSet.Add(splanguage);
						}
					}
				}
				if (hashSet.Count == 0)
				{
					if (this.MUILanguages != null)
					{
						foreach (object obj3 in this.MUILanguages)
						{
							SPLanguage splanguage3 = (SPLanguage)obj3;
							if (!hashSet.Contains(splanguage3))
							{
								hashSet.Add(splanguage3);
							}
						}
					}
					if (this.ClientLanguages != null)
					{
						foreach (object obj4 in this.ClientLanguages)
						{
							SPLanguage splanguage4 = (SPLanguage)obj4;
							if (!hashSet.Contains(splanguage4))
							{
								hashSet.Add(splanguage4);
							}
						}
					}
				}
				if (hashSet.Count == 0 && HttpContext.Current != null)
				{
					SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
					if (web != null)
					{
						int language = (int)web.Language;
						foreach (object obj5 in SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
						{
							SPLanguage splanguage5 = (SPLanguage)obj5;
							if (splanguage5.LCID == language)
							{
								hashSet.Add(splanguage5);
								break;
							}
						}
					}
				}
				this.m_preferredSearchLanguages = new SPLanguageCollection(hashSet.ToArray<SPLanguage>());
				return this.m_preferredSearchLanguages;
			}
		}

		// Token: 0x0600DDF8 RID: 56824 RVA: 0x00575168 File Offset: 0x00573368
		internal static bool TryDetermineLanguage(uint[] supportedLcids, uint[] desiredLcids, LanguageDecisionOptions options, out uint bestMatchedLcid)
		{
			if (SPLanguageSettings.GlobalLanguageFallback.TryDetermineBestMatch(supportedLcids, desiredLcids, delegate(uint supported, uint desired)
			{
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					string text;
					requestAny.Request.GetLanguageGroupTag(supported, out text);
					string text2;
					requestAny.Request.GetLanguageGroupTag(desired, out text2);
					if (!string.IsNullOrEmpty(text) && text.Equals(text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}, options, out bestMatchedLcid))
			{
				return true;
			}
			bestMatchedLcid = 0U;
			return false;
		}

		// Token: 0x0600DDF9 RID: 56825 RVA: 0x005751A8 File Offset: 0x005733A8
		internal static bool TryParseLanguageTag(string languageTag, out SPLanguage language)
		{
			bool flag = false;
			language = null;
			if (SPLanguageSettings.s_languageTagToLCIDMappings == null)
			{
				lock (SPLanguageSettings.s_syncRoot)
				{
					if (SPLanguageSettings.s_languageTagToLCIDMappings == null)
					{
						SPLanguageSettings.s_languageTagToLCIDMappings = new Dictionary<string, SPLanguage>();
						using (SPRequestAny requestAny = SPFarm.RequestAny)
						{
							uint[] array = (uint[])requestAny.Request.GetSupportedLanguages();
							foreach (uint num in array)
							{
								string text = null;
								requestAny.Request.GetLanguageTag(num, out text);
								SPLanguageSettings.s_languageTagToLCIDMappings.Add(text.ToUpperInvariant(), new SPLanguage((int)num, string.Empty, text));
							}
						}
					}
				}
			}
			if (SPLanguageSettings.s_languageTagToLCIDMappings.ContainsKey(languageTag.ToUpperInvariant()))
			{
				language = SPLanguageSettings.s_languageTagToLCIDMappings[languageTag.ToUpperInvariant()];
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600DDFA RID: 56826 RVA: 0x005752A8 File Offset: 0x005734A8
		internal static bool TryParseLanguageTagBestEffort(string languageTag, out SPLanguage language)
		{
			string text = languageTag;
			bool flag = false;
			language = null;
			while (!string.IsNullOrEmpty(text) && !(flag = SPLanguageSettings.TryParseLanguageTag(text, out language)))
			{
				int num = text.LastIndexOf('-');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				else
				{
					text = null;
				}
			}
			return flag;
		}

		// Token: 0x0600DDFB RID: 56827 RVA: 0x005752EC File Offset: 0x005734EC
		internal static bool TryGetLanguageGroup(string cultureTag, out string languageGroup)
		{
			bool flag = false;
			languageGroup = null;
			SPLanguage splanguage;
			if (SPLanguageSettings.TryParseLanguageTag(cultureTag, out splanguage))
			{
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					requestAny.Request.GetLanguageGroupTag((uint)splanguage.LCID, out languageGroup);
					if (!string.IsNullOrEmpty(languageGroup))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600DDFC RID: 56828 RVA: 0x00575348 File Offset: 0x00573548
		public static bool TryDetermineLanguage(string[] supportedLanguages, string[] desiredLanguages, out string language)
		{
			return SPLanguageSettings.TryDetermineLanguage(supportedLanguages, desiredLanguages, LanguageDecisionOptions.None, out language);
		}

		// Token: 0x0600DDFD RID: 56829 RVA: 0x00575354 File Offset: 0x00573554
		public static bool TryDetermineLanguage(string[] supportedLanguages, string[] desiredLanguages, LanguageDecisionOptions options, out string language)
		{
			bool flag = false;
			language = null;
			if (supportedLanguages == null)
			{
				throw new ArgumentNullException("supportedLanguages");
			}
			if (desiredLanguages == null)
			{
				throw new ArgumentNullException("desiredLanguages");
			}
			List<uint> list = new List<uint>();
			foreach (string text in supportedLanguages)
			{
				SPLanguage splanguage;
				if (SPLanguageSettings.TryParseLanguageTag(text, out splanguage))
				{
					list.Add((uint)splanguage.LCID);
				}
			}
			if (list.Count > 0)
			{
				List<uint> list2 = new List<uint>();
				foreach (SPLanguageSettings.TryParseLanguageTagDelegate tryParseLanguageTagDelegate in SPLanguageSettings.s_languageParserDelegates)
				{
					list2.Clear();
					foreach (string text2 in desiredLanguages)
					{
						string text3;
						using (SPRequestAny requestAny = SPFarm.RequestAny)
						{
							requestAny.Request.GetNLSLanguageTag(text2, out text3);
						}
						if (string.IsNullOrEmpty(text3))
						{
							text3 = text2;
						}
						SPLanguage splanguage;
						if (tryParseLanguageTagDelegate(text3, out splanguage))
						{
							list2.Add((uint)splanguage.LCID);
						}
					}
					uint num;
					if (list2.Count != 0 && SPLanguageSettings.TryDetermineLanguage(list.ToArray(), list2.ToArray(), options, out num))
					{
						using (SPRequestAny requestAny2 = SPFarm.RequestAny)
						{
							requestAny2.Request.GetLanguageTag(num, out language);
							if (!string.IsNullOrEmpty(language))
							{
								flag = true;
								break;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600DDFE RID: 56830 RVA: 0x005754D4 File Offset: 0x005736D4
		internal static SPLanguageCollection GetLanguages(SPRequest req, string url, int compatibilityLevel, uint lcid)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			SPLanguageCollection splanguageCollection = null;
			SPVolatileCache<uint, SPLanguageCollection> spvolatileCache = SPLanguageSettings.s_languageCache[compatibilityLevel];
			if (spvolatileCache == null)
			{
				SPLanguageSettings.s_languageCache[compatibilityLevel] = new SPVolatileCache<uint, SPLanguageCollection>();
				spvolatileCache = SPLanguageSettings.s_languageCache[compatibilityLevel];
			}
			splanguageCollection = spvolatileCache[lcid];
			if (splanguageCollection == null)
			{
				try
				{
					splanguageCollection = new SPLanguageCollection((object[,])req.ListRegionalOptions(2U, 0U, compatibilityLevel, url));
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1683712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Languages for compatibility level {0} could not be found", new object[] { compatibilityLevel });
					splanguageCollection = new SPLanguageCollection(new SPLanguage[0]);
				}
				spvolatileCache[lcid] = splanguageCollection;
			}
			return splanguageCollection;
		}

		// Token: 0x0600DDFF RID: 56831 RVA: 0x00575594 File Offset: 0x00573794
		internal static SPLanguageCollection GetInstalledLanguages(SPRequest req, string url, int compatibilityLevel, uint lcid)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			SPLanguageCollection splanguageCollection = null;
			SPVolatileCache<uint, SPLanguageCollection> spvolatileCache = SPLanguageSettings.s_installedLanguageCache[compatibilityLevel];
			if (spvolatileCache == null)
			{
				SPLanguageSettings.s_installedLanguageCache[compatibilityLevel] = new SPVolatileCache<uint, SPLanguageCollection>();
				spvolatileCache = SPLanguageSettings.s_installedLanguageCache[compatibilityLevel];
			}
			splanguageCollection = spvolatileCache[lcid];
			if (splanguageCollection == null)
			{
				try
				{
					splanguageCollection = new SPLanguageCollection((object[,])req.ListRegionalOptions(2U, 2U, compatibilityLevel, url));
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1070411U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Installed languages for compatibility level {0} could not be found", new object[] { compatibilityLevel });
					splanguageCollection = new SPLanguageCollection(new SPLanguage[0]);
				}
				spvolatileCache[lcid] = splanguageCollection;
			}
			return splanguageCollection;
		}

		// Token: 0x0600DE00 RID: 56832 RVA: 0x00575654 File Offset: 0x00573854
		public static SPLanguageCollection GetGlobalInstalledLanguages(int compatibilityLevel)
		{
			SPLanguageCollection installedLanguages;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				installedLanguages = SPLanguageSettings.GetInstalledLanguages(requestAny.Request, null, compatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return installedLanguages;
		}

		// Token: 0x0600DE01 RID: 56833 RVA: 0x0057569C File Offset: 0x0057389C
		public static SPLanguageCollection GetGlobalLanguages(int compatibilityLevel)
		{
			SPLanguageCollection languages;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				languages = SPLanguageSettings.GetLanguages(requestAny.Request, null, compatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return languages;
		}

		// Token: 0x04008BCE RID: 35790
		private const short s_ClientLanguage = 1000;

		// Token: 0x04008BCF RID: 35791
		private const short s_ClientLanguageOverride = 1001;

		// Token: 0x04008BD0 RID: 35792
		internal const string s_langFollowDisplayLanguages = "ui-ui";

		// Token: 0x04008BD1 RID: 35793
		private static object s_syncRoot = new object();

		// Token: 0x04008BD2 RID: 35794
		private static SPLanguageSettings.TryParseLanguageTagDelegate[] s_languageParserDelegates = new SPLanguageSettings.TryParseLanguageTagDelegate[]
		{
			new SPLanguageSettings.TryParseLanguageTagDelegate(SPLanguageSettings.TryParseLanguageTag),
			new SPLanguageSettings.TryParseLanguageTagDelegate(SPLanguageSettings.TryParseLanguageTagBestEffort)
		};

		// Token: 0x04008BD3 RID: 35795
		private bool m_bIsDirty;

		// Token: 0x04008BD4 RID: 35796
		private static Dictionary<string, SPLanguage> s_languageTagToLCIDMappings;

		// Token: 0x04008BD5 RID: 35797
		private static SPFallbackCollection<uint> s_languageFallbackCollection;

		// Token: 0x04008BD6 RID: 35798
		private static SPFallback<uint> s_languageFallback;

		// Token: 0x04008BD7 RID: 35799
		private Dictionary<short, SPLanguageCollection> m_languagePreferences = new Dictionary<short, SPLanguageCollection>();

		// Token: 0x04008BD8 RID: 35800
		private static SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>> s_installedLanguageCache = new SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>>();

		// Token: 0x04008BD9 RID: 35801
		private static SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>> s_languageCache = new SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>>();

		// Token: 0x04008BDA RID: 35802
		private SPLanguageCollection m_preferredDisplayLanguages;

		// Token: 0x04008BDB RID: 35803
		private SPLanguageCollection m_preferredContentLanguages;

		// Token: 0x04008BDC RID: 35804
		private SPLanguageCollection m_preferredSearchLanguages;

		// Token: 0x0200152D RID: 5421
		// (Invoke) Token: 0x0600DE05 RID: 56837
		private delegate bool TryParseLanguageTagDelegate(string cultureTag, out SPLanguage language);
	}
}
