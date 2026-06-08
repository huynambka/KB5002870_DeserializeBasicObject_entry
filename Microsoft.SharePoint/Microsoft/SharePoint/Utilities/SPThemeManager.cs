using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021CB RID: 8651
	[ClientCallableType(IsBeta = true, Name = "ThemeManager", ServerTypeId = "{CC9ABB80-550E-4BC4-9195-2272FDCC0C55}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPThemeManager : IThemeManager
	{
		// Token: 0x0601541D RID: 87069 RVA: 0x0082F36D File Offset: 0x0082D56D
		private SPThemeManager(SPWeb web)
		{
			this.m_web = web;
		}

		// Token: 0x0601541E RID: 87070 RVA: 0x0082F37C File Offset: 0x0082D57C
		public static SPThemeManager GetThemeManager(SPWeb web)
		{
			return new SPThemeManager(web);
		}

		// Token: 0x17006518 RID: 25880
		// (get) Token: 0x0601541F RID: 87071 RVA: 0x0082F384 File Offset: 0x0082D584
		[ClientCallable(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static SPThemeManager ContextThemeManager
		{
			get
			{
				return SPThemeManager.GetThemeManager(SPThemeManager.ContextWeb);
			}
		}

		// Token: 0x06015420 RID: 87072 RVA: 0x0082F390 File Offset: 0x0082D590
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "AddTenantTheme")]
		public bool AddTenantTheme(string name, string themeJson)
		{
			return SPThemeManager.AddTenantThemeForWeb(this.m_web, name, themeJson, false);
		}

		// Token: 0x06015421 RID: 87073 RVA: 0x0082F3A0 File Offset: 0x0082D5A0
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "UpdateTenantTheme")]
		public bool UpdateTenantTheme(string name, string themeJson)
		{
			return SPThemeManager.AddTenantThemeForWeb(this.m_web, name, themeJson, true);
		}

		// Token: 0x06015422 RID: 87074 RVA: 0x0082F478 File Offset: 0x0082D678
		internal static bool AddTenantThemeForWeb(SPWeb web, string name, string themeJson, bool overwrite = false)
		{
			SPThemeManager.<>c__DisplayClass1 CS$<>8__locals1 = new SPThemeManager.<>c__DisplayClass1();
			CS$<>8__locals1.name = name;
			CS$<>8__locals1.themeJson = themeJson;
			CS$<>8__locals1.overwrite = overwrite;
			CS$<>8__locals1.addedTheme = false;
			bool addedTheme;
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.AddTenantThemeForWeb", TaggingUtilities.ReserveTag(22327745U), TaggingUtilities.ReserveTag(22327746U), TaggingUtilities.ReserveTag(22327747U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInThemePark(web, delegate(SPFolder themePark)
					{
						SPFileCollection files = themePark.Files;
						SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(CS$<>8__locals1.name + ".sptheme");
						SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
						spfileCollectionAddParameters.Overwrite = CS$<>8__locals1.overwrite;
						if (!SPKillSwitch.IsActivated(SPThemeManager.s_themePreviewsKillSwitch, "7/17/2017", "StoreThemePreviewsForTenantThemes"))
						{
							if (spfileCollectionAddParameters.Properties == null)
							{
								spfileCollectionAddParameters.Properties = new Hashtable();
							}
							spfileCollectionAddParameters.Properties["_ThemePreviewJson"] = CS$<>8__locals1.themeJson;
						}
						SPThemeManager.AddFileWithStringContents(files, spresourcePath, CS$<>8__locals1.themeJson, spfileCollectionAddParameters);
						monitor.Success(null);
						CS$<>8__locals1.addedTheme = true;
					}, false);
					if (!CS$<>8__locals1.addedTheme)
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22327748U), "Unable to ensure storage for tenant themes.", null);
					}
				}
				catch (Exception ex)
				{
					monitor.UnexpectedFailure(ex, null);
				}
				addedTheme = CS$<>8__locals1.addedTheme;
			}
			return addedTheme;
		}

		// Token: 0x06015423 RID: 87075 RVA: 0x0082F570 File Offset: 0x0082D770
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "SetHideDefaultThemes")]
		public bool SetHideDefaultThemes(bool hideDefaultThemes)
		{
			return SPThemeManager.SetHideDefaultThemesForWeb(this.m_web, hideDefaultThemes);
		}

		// Token: 0x06015424 RID: 87076 RVA: 0x0082F5E0 File Offset: 0x0082D7E0
		internal static bool SetHideDefaultThemesForWeb(SPWeb web, bool hideDefaultThemes)
		{
			SPThemeManager.<>c__DisplayClass7 CS$<>8__locals1 = new SPThemeManager.<>c__DisplayClass7();
			CS$<>8__locals1.hideDefaultThemes = hideDefaultThemes;
			CS$<>8__locals1.updated = false;
			bool updated;
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.SetHideDefaultThemes", TaggingUtilities.ReserveTag(23864140U), TaggingUtilities.ReserveTag(23864141U), TaggingUtilities.ReserveTag(23864142U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInThemePark(web, delegate(SPFolder themePark)
					{
						themePark.ParentWeb.SetProperty("hidedefaultthemes", CS$<>8__locals1.hideDefaultThemes.ToString());
						themePark.ParentWeb.Update();
						monitor.Success(null);
						CS$<>8__locals1.updated = true;
					}, false);
					if (!CS$<>8__locals1.updated)
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23864143U), "Unable to set HideDefaultThemes.", null);
					}
				}
				catch (Exception ex)
				{
					monitor.UnexpectedFailure(ex, null);
				}
				updated = CS$<>8__locals1.updated;
			}
			return updated;
		}

		// Token: 0x06015425 RID: 87077 RVA: 0x0082F6CC File Offset: 0x0082D8CC
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetHideDefaultThemes")]
		public bool GetHideDefaultThemes()
		{
			return SPThemeManager.GetHideDefaultThemesForWeb(this.m_web);
		}

		// Token: 0x06015426 RID: 87078 RVA: 0x0082F73C File Offset: 0x0082D93C
		internal static bool GetHideDefaultThemesForWeb(SPWeb web)
		{
			bool hideDefaultThemes = false;
			bool hideDefaultThemes2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetHideDefaultThemes", TaggingUtilities.ReserveTag(24511063U), TaggingUtilities.ReserveTag(24511064U), TaggingUtilities.ReserveTag(24511065U), SPLogType.Engagement, null))
			{
				try
				{
					bool valueRetrieved = false;
					SPThemeManager.RunInElevatedThemePark(web, delegate(SPFolder themePark)
					{
						SPWeb parentWeb = themePark.ParentWeb;
						if (parentWeb.AllProperties.ContainsKey("hidedefaultthemes"))
						{
							string text = parentWeb.GetProperty("hidedefaultthemes") as string;
							bool.TryParse(text, out hideDefaultThemes);
							valueRetrieved = true;
						}
					});
					if (!valueRetrieved)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24511066U), "Unable to get HideDefaultThemes.", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
				spreliabilityMonitor.Success(null);
				hideDefaultThemes2 = hideDefaultThemes;
			}
			return hideDefaultThemes2;
		}

		// Token: 0x06015427 RID: 87079 RVA: 0x0082F80C File Offset: 0x0082DA0C
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetTenantThemingOptions", OperationType = OperationType.Read)]
		public SPThemeManager.ThemingOptions GetTenantThemingOptions()
		{
			return SPThemeManager.GetTenantThemingOptionsForWeb(this.m_web);
		}

		// Token: 0x06015428 RID: 87080 RVA: 0x0082F948 File Offset: 0x0082DB48
		internal static SPThemeManager.ThemingOptions GetTenantThemingOptionsForWeb(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPThemeManager.ThemingOptions themingOpts = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetTenantThemingOptionsForWeb", TaggingUtilities.ReserveTag(23864144U), TaggingUtilities.ReserveTag(23864145U), TaggingUtilities.ReserveTag(23864146U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInElevatedThemePark(web, delegate(SPFolder themePark)
					{
						bool flag = false;
						SPWeb spweb = ((!SPKillSwitch.IsActivated(SPThemeManager.s_hideDefaultThemeReadKillSwitch, "8/07/2017", "ReadHideDefaultThemeFromFundamentalWeb")) ? themePark.ParentWeb : web);
						if (spweb.AllProperties.ContainsKey("hidedefaultthemes"))
						{
							string text = spweb.GetProperty("hidedefaultthemes") as string;
							bool.TryParse(text, out flag);
						}
						SPQuery spquery = new SPQuery();
						spquery.Folder = themePark;
						spquery.ViewFields = "<FieldRef Name='_ThemePreviewJson' />";
						SPListItemCollection items = themePark.ParentList.GetItems(spquery);
						List<SPThemeManager.JsonTheme> list = new List<SPThemeManager.JsonTheme>(items.Count);
						foreach (object obj in items)
						{
							SPListItem splistItem = (SPListItem)obj;
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(splistItem.LeafName.DecodedUrl);
							list.Add(new SPThemeManager.JsonTheme(fileNameWithoutExtension, splistItem["_ThemePreviewJson"] as string));
						}
						themingOpts = new SPThemeManager.ThemingOptions(list.ToArray(), flag);
					});
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			return themingOpts;
		}

		// Token: 0x06015429 RID: 87081 RVA: 0x0082FA08 File Offset: 0x0082DC08
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetAvailableThemes", OperationType = OperationType.Read)]
		public SPThemeManager.JsonTheme[] GetAvailableThemes()
		{
			return SPThemeManager.GetAvailableThemesForWeb(this.m_web);
		}

		// Token: 0x0601542A RID: 87082 RVA: 0x0082FAD4 File Offset: 0x0082DCD4
		internal static SPThemeManager.JsonTheme[] GetAvailableThemesForWeb(SPWeb web)
		{
			List<SPThemeManager.JsonTheme> themes = new List<SPThemeManager.JsonTheme>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetAvailableThemesForWeb", TaggingUtilities.ReserveTag(22327749U), TaggingUtilities.ReserveTag(22327750U), TaggingUtilities.ReserveTag(22327751U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInElevatedThemePark(web, delegate(SPFolder themePark)
					{
						SPFileCollection files = themePark.Files;
						themes.Capacity = files.Count;
						foreach (object obj in files)
						{
							SPFile spfile = (SPFile)obj;
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(spfile.Name);
							using (StreamReader streamReader = new StreamReader(spfile.OpenBinaryStream()))
							{
								themes.Add(new SPThemeManager.JsonTheme(fileNameWithoutExtension, streamReader.ReadToEnd()));
							}
						}
					});
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			return themes.ToArray();
		}

		// Token: 0x0601542B RID: 87083 RVA: 0x0082FB80 File Offset: 0x0082DD80
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetTenantTheme", OperationType = OperationType.Read)]
		public SPThemeManager.JsonTheme GetTenantTheme(string name)
		{
			return SPThemeManager.GetTenantThemeForWeb(this.m_web, name);
		}

		// Token: 0x0601542C RID: 87084 RVA: 0x0082FC50 File Offset: 0x0082DE50
		internal static SPThemeManager.JsonTheme GetTenantThemeForWeb(SPWeb web, string name)
		{
			SPThemeManager.<>c__DisplayClass1a CS$<>8__locals1 = new SPThemeManager.<>c__DisplayClass1a();
			CS$<>8__locals1.name = name;
			CS$<>8__locals1.theme = null;
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.GetTenantThemeForWeb", TaggingUtilities.ReserveTag(22327752U), TaggingUtilities.ReserveTag(22327753U), TaggingUtilities.ReserveTag(22327754U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInElevatedThemePark(web, delegate(SPFolder themePark)
					{
						SPFile fileByPathNoThrow = themePark.Files.GetFileByPathNoThrow(SPResourcePath.FromDecodedUrl(CS$<>8__locals1.name + ".sptheme"), true);
						if (fileByPathNoThrow != null && fileByPathNoThrow.Exists)
						{
							using (StreamReader streamReader = new StreamReader(fileByPathNoThrow.OpenBinaryStream()))
							{
								CS$<>8__locals1.theme = new SPThemeManager.JsonTheme(CS$<>8__locals1.name, streamReader.ReadToEnd());
								monitor.Success(null);
								return;
							}
						}
						monitor.ExpectedFailure(TaggingUtilities.ReserveTag(22327755U), "Tenant theme not found.", null);
					});
				}
				catch (Exception ex)
				{
					monitor.UnexpectedFailure(ex, null);
				}
			}
			return CS$<>8__locals1.theme;
		}

		// Token: 0x0601542D RID: 87085 RVA: 0x0082FD14 File Offset: 0x0082DF14
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "DeleteTenantTheme")]
		public void DeleteTenantTheme(string name)
		{
			SPThemeManager.DeleteTenantThemeForWeb(this.m_web, name);
		}

		// Token: 0x0601542E RID: 87086 RVA: 0x0082FD64 File Offset: 0x0082DF64
		internal static void DeleteTenantThemeForWeb(SPWeb web, string name)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.DeleteTenantThemeForWeb", TaggingUtilities.ReserveTag(22327756U), TaggingUtilities.ReserveTag(22327757U), TaggingUtilities.ReserveTag(22327758U), SPLogType.Engagement, null))
			{
				try
				{
					SPThemeManager.RunInThemePark(web, delegate(SPFolder themePark)
					{
						SPFile fileByPathNoThrow = themePark.Files.GetFileByPathNoThrow(SPResourcePath.FromDecodedUrl(name + ".sptheme"), true);
						fileByPathNoThrow.Delete();
					}, false);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0601542F RID: 87087 RVA: 0x0082FE00 File Offset: 0x0082E000
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "ApplyTheme")]
		public string ApplyTheme(string name, string themeJson)
		{
			if (string.IsNullOrEmpty(themeJson))
			{
				return this.ApplyThemeSettingsToWeb(this.m_web, name, null, false, false);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			IDictionary<string, object> dictionary = javaScriptSerializer.Deserialize<IDictionary<string, object>>(themeJson);
			bool flag = false;
			bool flag2 = false;
			object obj;
			if (dictionary.TryGetValue("isInverted", out obj))
			{
				flag = Convert.ToBoolean(obj);
			}
			object obj2;
			if (dictionary.TryGetValue("applySiteThemeToSuiteNavigation", out obj2))
			{
				flag2 = Convert.ToBoolean(obj2);
			}
			IDictionary<string, object> dictionary2 = dictionary["palette"] as IDictionary<string, object>;
			Dictionary<string, ThemeColor> dictionary3 = SPThemeManager.ExtractPaletteFromThemeSlots(dictionary2);
			return this.ApplyThemeSettingsToWeb(this.m_web, name, dictionary3, flag, flag2);
		}

		// Token: 0x06015430 RID: 87088 RVA: 0x0082FE94 File Offset: 0x0082E094
		internal string ApplyThemeSettingsToWeb(SPWeb web, string name, Dictionary<string, ThemeColor> palette, bool isInverted = false, bool applySiteThemeToSuiteNavigation = false)
		{
			string text = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.ApplyThemeSettingsToWeb", TaggingUtilities.ReserveTag(22365840U), TaggingUtilities.ReserveTag(22365841U), TaggingUtilities.ReserveTag(22365842U), SPLogType.Engagement, null))
			{
				try
				{
					if (palette != null)
					{
						ULS.SendTraceTag(22365843U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: Applying theme with name: {0}", new object[] { name });
						ThemePaletteUtils.EnsureClassicThemeSlots(palette);
						SPColor spcolor = SPColor.FromColors(name, palette, isInverted);
						SPTheme sptheme = SPTheme.Open(name, spcolor, null, false, applySiteThemeToSuiteNavigation);
						text = sptheme.ApplyToInternal(web, true, true, null);
						if (SPKillSwitch.IsActivated(SPThemeManager.IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch") && !SPKillSwitch.IsActivated(SPThemeManager.IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
						{
							ThemeColor themeColor;
							if (!palette.TryGetValue("themePrimary", out themeColor))
							{
								themeColor = null;
							}
							SPThemeManager.UpdateWebThemeProperty(web, themeColor);
						}
					}
					else
					{
						SPThemeManager.UnthemeWeb(web);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return text;
		}

		// Token: 0x17006519 RID: 25881
		// (get) Token: 0x06015431 RID: 87089 RVA: 0x0082FFB0 File Offset: 0x0082E1B0
		private static SPWeb ContextWeb
		{
			get
			{
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					throw new InvalidOperationException();
				}
				return SPContext.Current.Web;
			}
		}

		// Token: 0x06015432 RID: 87090 RVA: 0x0082FFD8 File Offset: 0x0082E1D8
		private static Dictionary<string, ThemeColor> ExtractPaletteFromThemeSlots(IDictionary<string, object> themeSlots)
		{
			Dictionary<string, ThemeColor> dictionary = new Dictionary<string, ThemeColor>(themeSlots.Count);
			foreach (KeyValuePair<string, object> keyValuePair in themeSlots)
			{
				string text = keyValuePair.Value as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						Color color = ColorTranslator.FromHtml(text);
						dictionary.Add(keyValuePair.Key, new ThemeColor(color));
						continue;
					}
					catch (Exception)
					{
						continue;
					}
				}
				IDictionary<string, object> dictionary2 = keyValuePair.Value as IDictionary<string, object>;
				object obj;
				object obj2;
				object obj3;
				object obj4;
				if (dictionary2 != null && dictionary2.TryGetValue("A", out obj) && dictionary2.TryGetValue("R", out obj2) && dictionary2.TryGetValue("G", out obj3) && dictionary2.TryGetValue("B", out obj4) && obj is int && obj2 is int && obj3 is int && obj4 is int)
				{
					int num = Convert.ToInt32(obj);
					int num2 = Convert.ToInt32(obj2);
					int num3 = Convert.ToInt32(obj3);
					int num4 = Convert.ToInt32(obj4);
					dictionary.Add(keyValuePair.Key, new ThemeColor(Color.FromArgb(num, num2, num3, num4)));
				}
			}
			return dictionary;
		}

		// Token: 0x06015433 RID: 87091 RVA: 0x00830154 File Offset: 0x0082E354
		private static void UnthemeWeb(SPWeb web)
		{
			ULS.SendTraceTag(22365844U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: Reverting site to default theme.");
			web.ThemedCssFolderUrl = null;
			web.Update();
			if (!SPKillSwitch.IsActivated(SPThemeManager.IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
			{
				SPThemeManager.UpdateWebThemeProperty(web, null);
			}
			SPList catalog = web.GetCatalog(SPListTemplateType.DesignCatalog);
			SPListItemCollection items = catalog.GetItems(new SPQuery
			{
				Query = "<Where><Eq><FieldRef Name='DisplayOrder'/><Value Type='Number'>0</Value></Eq></Where>"
			});
			if (items.Count == 1)
			{
				items[0].Delete();
			}
			SPListItem splistItem = catalog.AddItem();
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryCurrentItemName", new object[0]);
			splistItem["Name"] = @string;
			splistItem["Title"] = @string;
			splistItem["DisplayOrder"] = 0;
			splistItem.Update();
		}

		// Token: 0x06015434 RID: 87092 RVA: 0x00830284 File Offset: 0x0082E484
		private static SPFolder GetThemeParkForWeb(SPWeb web, bool ensure = false)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.ThemeCatalog);
			string text = SPUrlUtility.CombineUrl(catalog.RootFolderUrl, "ThemePark");
			SPFolder spfolder = web.GetFolder(text);
			if (ensure && (spfolder == null || !spfolder.Exists))
			{
				ULS.SendTraceTag(22327759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPThemeManager: Creating tenant theme storage.");
				SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						elevatedWeb.GetCatalog(SPListTemplateType.ThemeCatalog).RootFolder.AddSubFolder("ThemePark");
					});
				});
				spfolder = web.GetFolder(text);
				if (spfolder == null || !spfolder.Exists)
				{
					ULS.SendTraceTag(22327760U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPThemeManager: Unable to create tenant theme storage.");
				}
			}
			return spfolder;
		}

		// Token: 0x06015435 RID: 87093 RVA: 0x00830340 File Offset: 0x0082E540
		private static void RunInThemePark(SPWeb web, SPThemeManager.CodeToRunInThemePark themeParkConsumer, bool elevateForRead = false)
		{
			SPSiteSubscriptionIdentifier id = web.Site.SiteSubscription.Id;
			using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(id, false))
			{
				SPWeb fundamentalWeb = sptenantStore.FundamentalWeb;
				if (elevateForRead)
				{
					SPSecurity.RunWithElevatedSiteAndWeb(fundamentalWeb, delegate(SPSite elevatedFunSite, SPWeb elevatedFunWeb)
					{
						SPThemeManager.RunInFunSiteThemePark(elevatedFunWeb, themeParkConsumer, elevateForRead);
					});
				}
				else
				{
					SPThemeManager.RunInFunSiteThemePark(fundamentalWeb, themeParkConsumer, elevateForRead);
				}
			}
		}

		// Token: 0x06015436 RID: 87094 RVA: 0x008303E0 File Offset: 0x0082E5E0
		private static void RunInElevatedThemePark(SPWeb web, SPThemeManager.CodeToRunInThemePark themeParkConsumer)
		{
			SPThemeManager.RunInThemePark(web, themeParkConsumer, true);
		}

		// Token: 0x06015437 RID: 87095 RVA: 0x00830408 File Offset: 0x0082E608
		private static void RunInFunSiteThemePark(SPWeb funWeb, SPThemeManager.CodeToRunInThemePark themeParkConsumer, bool elevateForRead)
		{
			bool flag = !elevateForRead;
			SPFolder themePark = SPThemeManager.GetThemeParkForWeb(funWeb, flag);
			if (themePark == null || !themePark.Exists)
			{
				ULS.SendTraceTag(22327761U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: No tenant theme storage available. Skipping operation.");
				return;
			}
			SPSecurity.RunWithAllowUnsafeUpdates(funWeb, delegate
			{
				themeParkConsumer(themePark);
			});
		}

		// Token: 0x06015438 RID: 87096 RVA: 0x00830474 File Offset: 0x0082E674
		private static void AddFileWithStringContents(SPFileCollection files, SPResourcePath fileName, string contents, SPFileCollectionAddParameters addParams)
		{
			using (Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(contents)))
			{
				files.Add(fileName, stream, addParams);
			}
		}

		// Token: 0x06015439 RID: 87097 RVA: 0x008304B8 File Offset: 0x0082E6B8
		private static void UpdateWebThemeProperty(SPWeb web, ThemeColor primaryThemeColor)
		{
			if (!SPKillSwitch.IsActivated(SPThemeManager.IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
			{
				string text;
				if (primaryThemeColor != null)
				{
					Color defaultColor = primaryThemeColor.DefaultColor;
					text = ThemingColors.GetColorString(primaryThemeColor.DefaultColor, false);
				}
				else
				{
					text = string.Empty;
				}
				string text2 = text;
				web.AllProperties["ThemePrimary"] = text2;
				if (!web.IndexedPropertyKeys.Contains("ThemePrimary"))
				{
					web.IndexedPropertyKeys.Add("ThemePrimary");
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					web.Update();
				}
			}
		}

		// Token: 0x0400DCB3 RID: 56499
		private const string c_TenantThemeFolderName = "ThemePark";

		// Token: 0x0400DCB4 RID: 56500
		private const string c_ThemeFileExtension = ".sptheme";

		// Token: 0x0400DCB5 RID: 56501
		private const string FieldName_ThemePreviewJson = "_ThemePreviewJson";

		// Token: 0x0400DCB6 RID: 56502
		private const string PropertyName_HideDefaultThemes = "hidedefaultthemes";

		// Token: 0x0400DCB7 RID: 56503
		private const string ThemePrimary = "ThemePrimary";

		// Token: 0x0400DCB8 RID: 56504
		private SPWeb m_web;

		// Token: 0x0400DCB9 RID: 56505
		private static readonly Guid s_themePreviewsKillSwitch = new Guid("503DAF0D-1F6A-4043-A789-8F227DD23AAD");

		// Token: 0x0400DCBA RID: 56506
		private static readonly Guid IndexWebThemePrimaryKillSwitch = new Guid("8992EC45-8BC5-414F-9F2E-845F2AC6CA09");

		// Token: 0x0400DCBB RID: 56507
		private static readonly Guid IndexWebSPThemePrimaryKillSwitch = new Guid("911A3D1C-7213-4C2F-982E-E8FC069C08ED");

		// Token: 0x0400DCBC RID: 56508
		private static readonly Guid s_hideDefaultThemeReadKillSwitch = new Guid("23EAEF4C-EF23-4ED4-9B5C-F5A1502E7858");

		// Token: 0x020021CC RID: 8652
		[ClientCallableType(IsBeta = true, Name = "JsonTheme", ServerTypeId = "{CAA8F0B6-1852-4D37-9FE7-565664BD32AB}", ValueObject = true, RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.All)]
		public class JsonTheme
		{
			// Token: 0x1700651A RID: 25882
			// (get) Token: 0x0601543C RID: 87100 RVA: 0x0083059E File Offset: 0x0082E79E
			// (set) Token: 0x0601543D RID: 87101 RVA: 0x008305A6 File Offset: 0x0082E7A6
			[ClientCallableProperty(Name = "name")]
			public string name { get; set; }

			// Token: 0x1700651B RID: 25883
			// (get) Token: 0x0601543E RID: 87102 RVA: 0x008305AF File Offset: 0x0082E7AF
			// (set) Token: 0x0601543F RID: 87103 RVA: 0x008305B7 File Offset: 0x0082E7B7
			[ClientCallableProperty(Name = "themeJson")]
			public string themeJson { get; set; }

			// Token: 0x06015440 RID: 87104 RVA: 0x008305C0 File Offset: 0x0082E7C0
			public JsonTheme(string name, string themeJson)
			{
				this.name = name;
				this.themeJson = themeJson;
			}
		}

		// Token: 0x020021CD RID: 8653
		[ClientCallableType(IsBeta = true, Name = "ThemingOptions", ServerTypeId = "{22177C35-3B3B-4E8F-BE80-97B53BE0B0B5}", ValueObject = true, RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.All)]
		public class ThemingOptions
		{
			// Token: 0x1700651C RID: 25884
			// (get) Token: 0x06015441 RID: 87105 RVA: 0x008305D6 File Offset: 0x0082E7D6
			// (set) Token: 0x06015442 RID: 87106 RVA: 0x008305DE File Offset: 0x0082E7DE
			[ClientCallableProperty(Name = "hideDefaultThemes")]
			public bool HideDefaultThemes { get; set; }

			// Token: 0x1700651D RID: 25885
			// (get) Token: 0x06015443 RID: 87107 RVA: 0x008305E7 File Offset: 0x0082E7E7
			// (set) Token: 0x06015444 RID: 87108 RVA: 0x008305EF File Offset: 0x0082E7EF
			[ClientCallableProperty(Name = "themePreviews")]
			public SPThemeManager.JsonTheme[] ThemePreviews { get; set; }

			// Token: 0x06015445 RID: 87109 RVA: 0x008305F8 File Offset: 0x0082E7F8
			public ThemingOptions(SPThemeManager.JsonTheme[] previews, bool hideDefaultThemes = false)
			{
				this.HideDefaultThemes = hideDefaultThemes;
				this.ThemePreviews = previews;
			}
		}

		// Token: 0x020021CE RID: 8654
		// (Invoke) Token: 0x06015447 RID: 87111
		private delegate void CodeToRunInThemePark(SPFolder themePark);
	}
}
