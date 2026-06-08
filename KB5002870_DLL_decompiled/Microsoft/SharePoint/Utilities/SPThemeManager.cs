using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(IsBeta = true, Name = "ThemeManager", ServerTypeId = "{CC9ABB80-550E-4BC4-9195-2272FDCC0C55}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPThemeManager : IThemeManager
{
	[ClientCallableType(IsBeta = true, Name = "JsonTheme", ServerTypeId = "{CAA8F0B6-1852-4D37-9FE7-565664BD32AB}", ValueObject = true, RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.All)]
	public class JsonTheme
	{
		[ClientCallableProperty(Name = "name")]
		public string name { get; set; }

		[ClientCallableProperty(Name = "themeJson")]
		public string themeJson { get; set; }

		public JsonTheme(string name, string themeJson)
		{
			this.name = name;
			this.themeJson = themeJson;
		}
	}

	[ClientCallableType(IsBeta = true, Name = "ThemingOptions", ServerTypeId = "{22177C35-3B3B-4E8F-BE80-97B53BE0B0B5}", ValueObject = true, RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.All)]
	public class ThemingOptions
	{
		[ClientCallableProperty(Name = "hideDefaultThemes")]
		public bool HideDefaultThemes { get; set; }

		[ClientCallableProperty(Name = "themePreviews")]
		public JsonTheme[] ThemePreviews { get; set; }

		public ThemingOptions(JsonTheme[] previews, bool hideDefaultThemes = false)
		{
			HideDefaultThemes = hideDefaultThemes;
			ThemePreviews = previews;
		}
	}

	private delegate void CodeToRunInThemePark(SPFolder themePark);

	private const string c_TenantThemeFolderName = "ThemePark";

	private const string c_ThemeFileExtension = ".sptheme";

	private const string FieldName_ThemePreviewJson = "_ThemePreviewJson";

	private const string PropertyName_HideDefaultThemes = "hidedefaultthemes";

	private const string ThemePrimary = "ThemePrimary";

	private SPWeb m_web;

	private static readonly Guid s_themePreviewsKillSwitch = new Guid("503DAF0D-1F6A-4043-A789-8F227DD23AAD");

	private static readonly Guid IndexWebThemePrimaryKillSwitch = new Guid("8992EC45-8BC5-414F-9F2E-845F2AC6CA09");

	private static readonly Guid IndexWebSPThemePrimaryKillSwitch = new Guid("911A3D1C-7213-4C2F-982E-E8FC069C08ED");

	private static readonly Guid s_hideDefaultThemeReadKillSwitch = new Guid("23EAEF4C-EF23-4ED4-9B5C-F5A1502E7858");

	[ClientCallable(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static SPThemeManager ContextThemeManager => GetThemeManager(ContextWeb);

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

	private SPThemeManager(SPWeb web)
	{
		m_web = web;
	}

	public static SPThemeManager GetThemeManager(SPWeb web)
	{
		return new SPThemeManager(web);
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "AddTenantTheme")]
	public bool AddTenantTheme(string name, string themeJson)
	{
		return AddTenantThemeForWeb(m_web, name, themeJson);
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "UpdateTenantTheme")]
	public bool UpdateTenantTheme(string name, string themeJson)
	{
		return AddTenantThemeForWeb(m_web, name, themeJson, overwrite: true);
	}

	internal static bool AddTenantThemeForWeb(SPWeb web, string name, string themeJson, bool overwrite = false)
	{
		bool addedTheme = false;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.AddTenantThemeForWeb", TaggingUtilities.ReserveTag(22327745u), TaggingUtilities.ReserveTag(22327746u), TaggingUtilities.ReserveTag(22327747u));
		try
		{
			try
			{
				RunInThemePark(web, delegate(SPFolder themePark)
				{
					SPFileCollection files = themePark.Files;
					SPResourcePath fileName = SPResourcePath.FromDecodedUrl(name + ".sptheme");
					SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters
					{
						Overwrite = overwrite
					};
					if (!SPKillSwitch.IsActivated(s_themePreviewsKillSwitch, "7/17/2017", "StoreThemePreviewsForTenantThemes"))
					{
						if (sPFileCollectionAddParameters.Properties == null)
						{
							sPFileCollectionAddParameters.Properties = new Hashtable();
						}
						sPFileCollectionAddParameters.Properties["_ThemePreviewJson"] = themeJson;
					}
					AddFileWithStringContents(files, fileName, themeJson, sPFileCollectionAddParameters);
					monitor.Success();
					addedTheme = true;
				});
				if (!addedTheme)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22327748u), "Unable to ensure storage for tenant themes.");
				}
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(ex);
			}
			return addedTheme;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "SetHideDefaultThemes")]
	public bool SetHideDefaultThemes(bool hideDefaultThemes)
	{
		return SetHideDefaultThemesForWeb(m_web, hideDefaultThemes);
	}

	internal static bool SetHideDefaultThemesForWeb(SPWeb web, bool hideDefaultThemes)
	{
		bool updated = false;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.SetHideDefaultThemes", TaggingUtilities.ReserveTag(23864140u), TaggingUtilities.ReserveTag(23864141u), TaggingUtilities.ReserveTag(23864142u));
		try
		{
			try
			{
				RunInThemePark(web, delegate(SPFolder themePark)
				{
					themePark.ParentWeb.SetProperty("hidedefaultthemes", hideDefaultThemes.ToString());
					themePark.ParentWeb.Update();
					monitor.Success();
					updated = true;
				});
				if (!updated)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23864143u), "Unable to set HideDefaultThemes.");
				}
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(ex);
			}
			return updated;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetHideDefaultThemes")]
	public bool GetHideDefaultThemes()
	{
		return GetHideDefaultThemesForWeb(m_web);
	}

	internal static bool GetHideDefaultThemesForWeb(SPWeb web)
	{
		bool hideDefaultThemes = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetHideDefaultThemes", TaggingUtilities.ReserveTag(24511063u), TaggingUtilities.ReserveTag(24511064u), TaggingUtilities.ReserveTag(24511065u));
		try
		{
			bool valueRetrieved = false;
			RunInElevatedThemePark(web, delegate(SPFolder themePark)
			{
				SPWeb parentWeb = themePark.ParentWeb;
				if (parentWeb.AllProperties.ContainsKey("hidedefaultthemes"))
				{
					string value = parentWeb.GetProperty("hidedefaultthemes") as string;
					bool.TryParse(value, out hideDefaultThemes);
					valueRetrieved = true;
				}
			});
			if (!valueRetrieved)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24511066u), "Unable to get HideDefaultThemes.");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
		}
		sPReliabilityMonitor.Success();
		return hideDefaultThemes;
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetTenantThemingOptions", OperationType = OperationType.Read)]
	public ThemingOptions GetTenantThemingOptions()
	{
		return GetTenantThemingOptionsForWeb(m_web);
	}

	internal static ThemingOptions GetTenantThemingOptionsForWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ThemingOptions themingOpts = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetTenantThemingOptionsForWeb", TaggingUtilities.ReserveTag(23864144u), TaggingUtilities.ReserveTag(23864145u), TaggingUtilities.ReserveTag(23864146u)))
		{
			try
			{
				RunInElevatedThemePark(web, delegate(SPFolder themePark)
				{
					bool result = false;
					SPWeb sPWeb = ((!SPKillSwitch.IsActivated(s_hideDefaultThemeReadKillSwitch, "8/07/2017", "ReadHideDefaultThemeFromFundamentalWeb")) ? themePark.ParentWeb : web);
					if (sPWeb.AllProperties.ContainsKey("hidedefaultthemes"))
					{
						string value = sPWeb.GetProperty("hidedefaultthemes") as string;
						bool.TryParse(value, out result);
					}
					SPQuery query = new SPQuery
					{
						Folder = themePark,
						ViewFields = "<FieldRef Name='_ThemePreviewJson' />"
					};
					SPListItemCollection items = themePark.ParentList.GetItems(query);
					List<JsonTheme> list = new List<JsonTheme>(items.Count);
					foreach (SPListItem item in items)
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.LeafName.DecodedUrl);
						list.Add(new JsonTheme(fileNameWithoutExtension, item["_ThemePreviewJson"] as string));
					}
					themingOpts = new ThemingOptions(list.ToArray(), result);
				});
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return themingOpts;
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetAvailableThemes", OperationType = OperationType.Read)]
	public JsonTheme[] GetAvailableThemes()
	{
		return GetAvailableThemesForWeb(m_web);
	}

	internal static JsonTheme[] GetAvailableThemesForWeb(SPWeb web)
	{
		List<JsonTheme> themes = new List<JsonTheme>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.GetAvailableThemesForWeb", TaggingUtilities.ReserveTag(22327749u), TaggingUtilities.ReserveTag(22327750u), TaggingUtilities.ReserveTag(22327751u)))
		{
			try
			{
				RunInElevatedThemePark(web, delegate(SPFolder themePark)
				{
					SPFileCollection files = themePark.Files;
					themes.Capacity = files.Count;
					foreach (SPFile item in files)
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.Name);
						using StreamReader streamReader = new StreamReader(item.OpenBinaryStream());
						themes.Add(new JsonTheme(fileNameWithoutExtension, streamReader.ReadToEnd()));
					}
				});
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return themes.ToArray();
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetTenantTheme", OperationType = OperationType.Read)]
	public JsonTheme GetTenantTheme(string name)
	{
		return GetTenantThemeForWeb(m_web, name);
	}

	internal static JsonTheme GetTenantThemeForWeb(SPWeb web, string name)
	{
		JsonTheme theme = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPThemeManager.GetTenantThemeForWeb", TaggingUtilities.ReserveTag(22327752u), TaggingUtilities.ReserveTag(22327753u), TaggingUtilities.ReserveTag(22327754u));
		try
		{
			RunInElevatedThemePark(web, delegate(SPFolder themePark)
			{
				SPFile fileByPathNoThrow = themePark.Files.GetFileByPathNoThrow(SPResourcePath.FromDecodedUrl(name + ".sptheme"));
				if (fileByPathNoThrow != null && fileByPathNoThrow.Exists)
				{
					using (StreamReader streamReader = new StreamReader(fileByPathNoThrow.OpenBinaryStream()))
					{
						theme = new JsonTheme(name, streamReader.ReadToEnd());
						monitor.Success();
						return;
					}
				}
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(22327755u), "Tenant theme not found.");
			});
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex);
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
		return theme;
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "DeleteTenantTheme")]
	public void DeleteTenantTheme(string name)
	{
		DeleteTenantThemeForWeb(m_web, name);
	}

	internal static void DeleteTenantThemeForWeb(SPWeb web, string name)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.DeleteTenantThemeForWeb", TaggingUtilities.ReserveTag(22327756u), TaggingUtilities.ReserveTag(22327757u), TaggingUtilities.ReserveTag(22327758u));
		try
		{
			RunInThemePark(web, delegate(SPFolder themePark)
			{
				SPFile fileByPathNoThrow = themePark.Files.GetFileByPathNoThrow(SPResourcePath.FromDecodedUrl(name + ".sptheme"));
				fileByPathNoThrow.Delete();
			});
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "ApplyTheme")]
	public string ApplyTheme(string name, string themeJson)
	{
		if (string.IsNullOrEmpty(themeJson))
		{
			return ApplyThemeSettingsToWeb(m_web, name, null);
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		IDictionary<string, object> dictionary = javaScriptSerializer.Deserialize<IDictionary<string, object>>(themeJson);
		bool isInverted = false;
		bool applySiteThemeToSuiteNavigation = false;
		if (dictionary.TryGetValue("isInverted", out var value))
		{
			isInverted = Convert.ToBoolean(value);
		}
		if (dictionary.TryGetValue("applySiteThemeToSuiteNavigation", out var value2))
		{
			applySiteThemeToSuiteNavigation = Convert.ToBoolean(value2);
		}
		IDictionary<string, object> themeSlots = dictionary["palette"] as IDictionary<string, object>;
		Dictionary<string, ThemeColor> palette = ExtractPaletteFromThemeSlots(themeSlots);
		return ApplyThemeSettingsToWeb(m_web, name, palette, isInverted, applySiteThemeToSuiteNavigation);
	}

	internal string ApplyThemeSettingsToWeb(SPWeb web, string name, Dictionary<string, ThemeColor> palette, bool isInverted = false, bool applySiteThemeToSuiteNavigation = false)
	{
		string result = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPThemeManager.ApplyThemeSettingsToWeb", TaggingUtilities.ReserveTag(22365840u), TaggingUtilities.ReserveTag(22365841u), TaggingUtilities.ReserveTag(22365842u));
		try
		{
			if (palette != null)
			{
				ULS.SendTraceTag(22365843u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: Applying theme with name: {0}", name);
				ThemePaletteUtils.EnsureClassicThemeSlots(palette);
				SPColor colorPalette = SPColor.FromColors(name, palette, isInverted);
				SPTheme sPTheme = SPTheme.Open(name, colorPalette, null, isDefault: false, applySiteThemeToSuiteNavigation);
				result = sPTheme.ApplyToInternal(web, shareGenerated: true, setWebTheme: true);
				if (SPKillSwitch.IsActivated(IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch") && !SPKillSwitch.IsActivated(IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
				{
					if (!palette.TryGetValue("themePrimary", out var value))
					{
						value = null;
					}
					UpdateWebThemeProperty(web, value);
				}
			}
			else
			{
				UnthemeWeb(web);
			}
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private static Dictionary<string, ThemeColor> ExtractPaletteFromThemeSlots(IDictionary<string, object> themeSlots)
	{
		Dictionary<string, ThemeColor> dictionary = new Dictionary<string, ThemeColor>(themeSlots.Count);
		foreach (KeyValuePair<string, object> themeSlot in themeSlots)
		{
			string text = themeSlot.Value as string;
			object value2;
			object value3;
			object value4;
			object value5;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					Color value = ColorTranslator.FromHtml(text);
					dictionary.Add(themeSlot.Key, new ThemeColor(value));
				}
				catch (Exception)
				{
				}
			}
			else if (themeSlot.Value is IDictionary<string, object> dictionary2 && dictionary2.TryGetValue("A", out value2) && dictionary2.TryGetValue("R", out value3) && dictionary2.TryGetValue("G", out value4) && dictionary2.TryGetValue("B", out value5) && value2 is int && value3 is int && value4 is int && value5 is int)
			{
				int alpha = Convert.ToInt32(value2);
				int red = Convert.ToInt32(value3);
				int green = Convert.ToInt32(value4);
				int blue = Convert.ToInt32(value5);
				dictionary.Add(themeSlot.Key, new ThemeColor(Color.FromArgb(alpha, red, green, blue)));
			}
		}
		return dictionary;
	}

	private static void UnthemeWeb(SPWeb web)
	{
		ULS.SendTraceTag(22365844u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: Reverting site to default theme.");
		web.ThemedCssFolderUrl = null;
		web.Update();
		if (!SPKillSwitch.IsActivated(IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
		{
			UpdateWebThemeProperty(web, null);
		}
		SPList catalog = web.GetCatalog(SPListTemplateType.DesignCatalog);
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name='DisplayOrder'/><Value Type='Number'>0</Value></Eq></Where>";
		SPListItemCollection items = catalog.GetItems(sPQuery);
		if (items.Count == 1)
		{
			items[0].Delete();
		}
		SPListItem sPListItem = catalog.AddItem();
		string value = (string)(sPListItem["Name"] = SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryCurrentItemName"));
		sPListItem["Title"] = value;
		sPListItem["DisplayOrder"] = 0;
		sPListItem.Update();
	}

	private static SPFolder GetThemeParkForWeb(SPWeb web, bool ensure = false)
	{
		SPList catalog = web.GetCatalog(SPListTemplateType.ThemeCatalog);
		string strUrl = SPUrlUtility.CombineUrl(catalog.RootFolderUrl, "ThemePark");
		SPFolder folder = web.GetFolder(strUrl);
		if (ensure && (folder == null || !folder.Exists))
		{
			ULS.SendTraceTag(22327759u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPThemeManager: Creating tenant theme storage.");
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
				{
					elevatedWeb.GetCatalog(SPListTemplateType.ThemeCatalog).RootFolder.AddSubFolder("ThemePark");
				});
			});
			folder = web.GetFolder(strUrl);
			if (folder == null || !folder.Exists)
			{
				ULS.SendTraceTag(22327760u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPThemeManager: Unable to create tenant theme storage.");
			}
		}
		return folder;
	}

	private static void RunInThemePark(SPWeb web, CodeToRunInThemePark themeParkConsumer, bool elevateForRead = false)
	{
		SPSiteSubscriptionIdentifier id = web.Site.SiteSubscription.Id;
		using SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(id, useTenantStoreCache: false);
		SPWeb fundamentalWeb = sPTenantStore.FundamentalWeb;
		if (elevateForRead)
		{
			SPSecurity.RunWithElevatedSiteAndWeb(fundamentalWeb, delegate(SPSite elevatedFunSite, SPWeb elevatedFunWeb)
			{
				RunInFunSiteThemePark(elevatedFunWeb, themeParkConsumer, elevateForRead);
			});
		}
		else
		{
			RunInFunSiteThemePark(fundamentalWeb, themeParkConsumer, elevateForRead);
		}
	}

	private static void RunInElevatedThemePark(SPWeb web, CodeToRunInThemePark themeParkConsumer)
	{
		RunInThemePark(web, themeParkConsumer, elevateForRead: true);
	}

	private static void RunInFunSiteThemePark(SPWeb funWeb, CodeToRunInThemePark themeParkConsumer, bool elevateForRead)
	{
		bool ensure = !elevateForRead;
		SPFolder themePark = GetThemeParkForWeb(funWeb, ensure);
		if (themePark == null || !themePark.Exists)
		{
			ULS.SendTraceTag(22327761u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPThemeManager: No tenant theme storage available. Skipping operation.");
			return;
		}
		SPSecurity.RunWithAllowUnsafeUpdates(funWeb, delegate
		{
			themeParkConsumer(themePark);
		});
	}

	private static void AddFileWithStringContents(SPFileCollection files, SPResourcePath fileName, string contents, SPFileCollectionAddParameters addParams)
	{
		using Stream file = new MemoryStream(Encoding.UTF8.GetBytes(contents));
		files.Add(fileName, file, addParams);
	}

	private static void UpdateWebThemeProperty(SPWeb web, ThemeColor primaryThemeColor)
	{
		if (!SPKillSwitch.IsActivated(IndexWebThemePrimaryKillSwitch, "08/13/2017", "IndexWebThemePrimaryKillSwitch"))
		{
			string text;
			if (primaryThemeColor != null)
			{
				_ = primaryThemeColor.DefaultColor;
				text = ThemingColors.GetColorString(primaryThemeColor.DefaultColor, crunch: false);
			}
			else
			{
				text = string.Empty;
			}
			string value = text;
			web.AllProperties["ThemePrimary"] = value;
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
}
