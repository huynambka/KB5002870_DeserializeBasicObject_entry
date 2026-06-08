using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:WebPartAdder runat=\"server\"></{0}:WebPartAdder>")]
public sealed class WebPartAdder : WebControl, ICallbackEventHandler, IPostBackEventHandler
{
	public struct Selector
	{
		private readonly string major;

		private readonly string minor;

		private readonly bool negated;

		private static readonly Regex selectorRe = new Regex("^\\s*(?<not>!)?\\s*(?<major>[^,!:\\s]+)\\s*(?::\\s*(?<minor>[^,!:\\s]+)\\s*)?$", RegexOptions.Compiled | RegexOptions.Singleline);

		public bool Negated => negated;

		public string Major => major;

		public string MajorPlusMinor
		{
			get
			{
				if (Minor != null)
				{
					return Major + ":" + Minor;
				}
				return Major;
			}
		}

		public string Minor => minor;

		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public Selector(bool negated, string major, string minor)
		{
			if (string.IsNullOrEmpty(major) || invalidSelectorChars.IsMatch(major) || (!string.IsNullOrEmpty(minor) && invalidSelectorChars.IsMatch(minor)))
			{
				throw new ArgumentException(Text(false, false, "WebPartAdder_InvalidSelector", (negated ? "!" : null) + "NULL:" + minor));
			}
			this.major = major;
			this.minor = (string.IsNullOrEmpty(minor) ? null : minor);
			this.negated = negated;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is Selector))
			{
				return false;
			}
			return this == (Selector)obj;
		}

		public override int GetHashCode()
		{
			return ToString().GetHashCode();
		}

		public bool PositivelyMatches(Selector other)
		{
			if (!other.Negated && string.Equals(Major, other.Major, StringComparison.Ordinal))
			{
				if (Minor != null)
				{
					return string.Equals(Minor, other.Minor, StringComparison.Ordinal);
				}
				return true;
			}
			return false;
		}

		public bool NegativelyMatches(Selector other)
		{
			if (Negated)
			{
				return PositivelyMatches(other);
			}
			return false;
		}

		public override string ToString()
		{
			string majorPlusMinor = MajorPlusMinor;
			if (!Negated)
			{
				return majorPlusMinor;
			}
			return "!" + majorPlusMinor;
		}

		public static bool operator ==(Selector a, Selector b)
		{
			if (a.Negated == b.Negated && string.Equals(a.Major, b.Major, StringComparison.Ordinal))
			{
				return string.Equals(a.Minor, b.Minor, StringComparison.Ordinal);
			}
			return false;
		}

		public static bool operator !=(Selector a, Selector b)
		{
			return !(a == b);
		}

		public static Selector Parse(string selectorString)
		{
			if (selectorString == null)
			{
				throw new ArgumentNullException("selectorString");
			}
			if (!TryParse(selectorString, out var selector))
			{
				throw new FormatException();
			}
			return selector;
		}

		public static bool TryParse(string selectorString, out Selector selector)
		{
			Match match = selectorRe.Match(selectorString);
			if (match.Success)
			{
				selector = new Selector(match.Groups["not"].Success, match.Groups["major"].Value, match.Groups["minor"].Value);
				return true;
			}
			selector = default(Selector);
			return false;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SelectorCollection : Collection<Selector>
	{
		public void Add(string selectorString)
		{
			Add(ParseItem(selectorString));
		}

		public bool Remove(string selectorString)
		{
			return Remove(ParseItem(selectorString));
		}

		public Selector[] ToArray()
		{
			Selector[] array = new Selector[base.Count];
			CopyTo(array, 0);
			return array;
		}

		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void InsertItem(int index, Selector item)
		{
			ValidateItem(item);
			base.InsertItem(index, item);
		}

		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void SetItem(int index, Selector item)
		{
			ValidateItem(item);
			base.SetItem(index, item);
		}

		private static Selector ParseItem(string selectorString)
		{
			if (!Selector.TryParse(selectorString, out var selector))
			{
				throw new FormatException(Text(false, false, "WebPartAdder_InvalidSelector", selectorString));
			}
			return selector;
		}

		private static void ValidateItem(Selector item)
		{
			if (item.Major == null)
			{
				throw new ArgumentException(Text(false, false, "WebPartAdder_InvalidSelector", ""));
			}
		}
	}

	private sealed class SelectorCollectionTypeConverter : TypeConverter
	{
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (!(sourceType == typeof(string)))
			{
				return base.CanConvertFrom(context, sourceType);
			}
			return true;
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string text)
			{
				SelectorCollection selectorCollection = new SelectorCollection();
				string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string selectorString in array)
				{
					selectorCollection.Add(Selector.Parse(selectorString));
				}
				return selectorCollection;
			}
			return base.ConvertFrom(context, culture, value);
		}

		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.CanConvertTo(context, destinationType);
			}
			return true;
		}

		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is SelectorCollection selectorCollection && destinationType == typeof(string))
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				foreach (Selector item in selectorCollection)
				{
					if (flag)
					{
						stringBuilder.Append(',');
					}
					else
					{
						flag = true;
					}
					stringBuilder.Append(item.ToString());
				}
				return stringBuilder.ToString();
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}

	private sealed class ItemComparer : IComparer<WebPartGalleryItem>
	{
		public static readonly IComparer<WebPartGalleryItem> SortByTitle = new ItemComparer();

		private ItemComparer()
		{
		}

		public int Compare(WebPartGalleryItem a, WebPartGalleryItem b)
		{
			return string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase);
		}
	}

	private sealed class ClosedWebPartProvider : WebPartGallerySourceBase
	{
		private sealed class ClosedWebPartItem : WebPartGalleryItemBase
		{
			private readonly System.Web.UI.WebControls.WebParts.WebPart part;

			public override string Category => Text(htmlEscape: false, versioned: true, "WebPartAdder_ClosedWebParts");

			public override string Description
			{
				get
				{
					string description = part.Description;
					if (!string.IsNullOrEmpty(description))
					{
						return description;
					}
					return Text(htmlEscape: false, versioned: true, "WebPartAdder_ClosedDescription");
				}
			}

			public override string IconUrl => part.CatalogIconImageUrl;

			public override string Id => part.ID;

			public override bool IsRecommended => false;

			public override bool IsSafeAgainstScript => true;

			public override string Title => part.Title;

			public ClosedWebPartItem(WebPartGallerySource source, Page page, System.Web.UI.WebControls.WebParts.WebPart part)
				: base(source, page)
			{
				if (part == null)
				{
					throw new ArgumentNullException("part");
				}
				this.part = part;
			}

			public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
			{
				return part;
			}
		}

		private readonly SPWebPartManager manager;

		public override bool InvalidateAfterAdd => true;

		public ClosedWebPartProvider(Page page, SPWebPartManager manager)
			: base(page)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			this.manager = manager;
		}

		protected override void AddItemToPage(WebPartZoneBase zone, int zoneIndex, System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			SPLayoutProperties sPLayoutProperties = new SPLayoutProperties(manager, webPart);
			if (manager.GetEffectiveAllowZoneChange(webPart))
			{
				sPLayoutProperties.SetZoneID(zone.ID, validate: true);
			}
			sPLayoutProperties.ZoneIndex = manager.MakeSpaceForWebPart(webPart, zoneIndex, zone.ID, storeInPendingChangesList: false);
			sPLayoutProperties.SetIsClosed(isClosed: false, validate: true);
			manager.WPSaveIsIncludedToStore(sPLayoutProperties);
			manager.OpenClosedPart(webPart, zone, zoneIndex);
			manager.RemoveFromClosedWebParts(webPart);
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart in manager.ClosedWebParts)
			{
				list.Add(new ClosedWebPartItem(this, base.Page, closedWebPart));
			}
			return list.ToArray();
		}
	}

	private sealed class ListsAndLibrariesProvider : WebPartGallerySourceBase
	{
		private sealed class ListsAndLibrariesItem : WebPartGalleryItemBase
		{
			private readonly SPList list;

			private readonly string description;

			public override string Category => Text(htmlEscape: false, versioned: true, "WebPartAdder_ListsAndLibraries");

			public override string Description => description;

			public override string IconUrl => list.ImageUrl;

			public override string Id => list.ID.ToString();

			public override bool IsRecommended => false;

			public override bool IsSafeAgainstScript => true;

			public override string V3PickerKey => list.ListViewWebPartKey;

			internal override string ListTemplate => list.BaseTemplate.ToString();

			public override string Title => list.Title;

			public ListsAndLibrariesItem(WebPartGallerySource source, Page page, SPList list)
				: base(source, page)
			{
				this.list = list;
				description = list.Description;
			}

			public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
			{
				return SearchSTS.CreateWebPartFromList(list, list.ParentWeb);
			}
		}

		public override string Id => SPContext.Current.Web.ID.ToString();

		public ListsAndLibrariesProvider(Page page)
			: base(page)
		{
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			foreach (SPList list2 in SPContext.Current.Web.Lists)
			{
				if (ShouldShowList(list2))
				{
					list.Add(new ListsAndLibrariesItem(this, base.Page, list2));
				}
			}
			return list.ToArray();
		}

		private static bool ShouldShowList(SPList list)
		{
			if (list.Hidden)
			{
				return false;
			}
			if (list is SPDocumentLibrary sPDocumentLibrary)
			{
				return !sPDocumentLibrary.IsCatalog;
			}
			return true;
		}
	}

	private sealed class ServerWebPartProvider : WebPartGallerySourceBase
	{
		private sealed class ServerWebPartItem : WebPartGalleryXmlItemBase
		{
			private readonly string path;

			public override string Category => Text(htmlEscape: false, "WebPartAdder_UncategorizedItems");

			public override string Id => path.ToLowerInvariant();

			public override string V3PickerKey => "virtualserverwp:" + path.Replace('\\', '/') + ";" + SPHttpUtility.UrlKeyValueEncode(Title);

			public ServerWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string path)
				: base(source, page, doc)
			{
				this.path = path;
			}
		}

		public ServerWebPartProvider(Page page)
			: base(page)
		{
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> items = new List<WebPartGalleryItemBase>();
			SPWeb web = SPContext.Current.Web;
			string wpFolder = Path.Combine(SPAssemblyLoader.FindWebApplicationPath(web.Site), "wpcatalog");
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
			fileIOPermission.AllLocalFiles = FileIOPermissionAccess.Read;
			try
			{
				fileIOPermission.Assert();
				try
				{
					if (Directory.Exists(wpFolder))
					{
						Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
						{
							foreach (string file in GetFiles(wpFolder, web.LanguageCulture))
							{
								WebPartGalleryItemBase webPartGalleryItemBase = CreateItem(file);
								if (webPartGalleryItemBase != null)
								{
									items.Add(webPartGalleryItemBase);
								}
							}
						});
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch (SecurityException)
			{
			}
			return items.ToArray();
		}

		private WebPartGalleryItemBase CreateItem(string file)
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(file))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				return new ServerWebPartItem(this, base.Page, xmlDocument, file);
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1953198439u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, false, "WebPartAdder_InvalidWebPartData", file, ex2));
				return null;
			}
		}

		private static IEnumerable<string> GetFiles(string wpFolder, CultureInfo culture)
		{
			List<string> list = new List<string>();
			list.AddRange(Directory.GetFiles(wpFolder, "*.dwp"));
			list.AddRange(Directory.GetFiles(wpFolder, "*.webpart"));
			if (culture != null && !culture.Equals(CultureInfo.InvariantCulture))
			{
				string[] directories = Directory.GetDirectories(wpFolder);
				foreach (string text in directories)
				{
					CultureInfo cultureInfo;
					try
					{
						cultureInfo = CultureInfo.GetCultureInfo(new DirectoryInfo(text).Name);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1953198440u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, false, "WebPartAdder_InvalidDirectoryCulture", text));
						cultureInfo = null;
					}
					if (cultureInfo != null && IsCultureMatch(cultureInfo, culture))
					{
						list.AddRange(Directory.GetFiles(text, "*.dwp"));
						list.AddRange(Directory.GetFiles(text, "*.webpart"));
					}
				}
			}
			return list;
		}

		private static bool IsCultureMatch(CultureInfo a, CultureInfo b)
		{
			do
			{
				if (a.Equals(b))
				{
					return true;
				}
				b = b.Parent;
			}
			while (!b.Equals(CultureInfo.InvariantCulture));
			return false;
		}
	}

	private sealed class SiteWebPartGalleryProvider : WebPartGallerySourceBase
	{
		private sealed class SiteWebPartGalleryItem : WebPartGalleryItemBase
		{
			private readonly string category;

			private readonly string description;

			private readonly string id;

			private readonly string title;

			private readonly string iconUrl;

			private readonly string dwpUrl;

			private readonly string assemblyFullName;

			private readonly string typeName;

			private readonly bool recommended;

			public override string Category => category;

			public override string Description => description;

			public override string IconUrl => iconUrl;

			public override string Id => id;

			public override bool IsRecommended => recommended;

			public override bool IsSafeAgainstScript => true;

			public override string V3PickerKey => SPHttpUtility.UrlKeyValueEncode(dwpUrl) + ";" + SPHttpUtility.UrlKeyValueEncode(Title);

			public override string Title => title;

			public override string RibbonCommand
			{
				get
				{
					string text = dwpUrl.Substring(dwpUrl.LastIndexOf("/") + 1).ToLowerInvariant();
					string result = null;
					switch (text)
					{
					case "mscontenteditor.dwp":
						result = "insertTextWebPart";
						break;
					case "msimage.dwp":
						result = "insertImageWebPart";
						break;
					case "silverlight.webpart":
						result = "insertSilverlightWebPart";
						break;
					}
					return result;
				}
			}

			public override string OnClientAdd
			{
				get
				{
					string text = dwpUrl.Substring(dwpUrl.LastIndexOf("/") + 1).ToLowerInvariant();
					if (text == "silverlight.webpart")
					{
						return "AddSilverlightWebPart";
					}
					return null;
				}
			}

			public SiteWebPartGalleryItem(WebPartGallerySource source, Page page, SPListItem item, bool isRecommended)
				: base(source, page)
			{
				category = SPUtility.GetLocalizedString(item.GetValue("Group") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
				description = SPUtility.GetLocalizedString(item.GetValue("WebPartDescription") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
				id = item.UniqueId.ToString();
				title = SPUtility.GetLocalizedString(item.GetValue("Title") as string, null, (uint)CultureInfo.CurrentUICulture.LCID);
				iconUrl = GetIconUrl(item);
				dwpUrl = item.GetValue("EncodedAbsUrl") as string;
				recommended = isRecommended;
				assemblyFullName = item.GetValue("WebPartAssembly") as string;
				typeName = item.GetValue("WebPartTypeName") as string;
				if (string.IsNullOrEmpty(dwpUrl))
				{
					string text = Text(false, false, "WebPartAdder_InvalidDwpUrl", title, "", "");
					ULS.SendTraceTag(1953198441u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", text);
					throw new ArgumentException(text, "item");
				}
				dwpUrl = SPHttpUtility.UrlKeyValueDecode(dwpUrl);
				if (string.IsNullOrEmpty(title) && Uri.TryCreate(dwpUrl, UriKind.RelativeOrAbsolute, out var result) && !string.IsNullOrEmpty(result.AbsolutePath))
				{
					title = Path.GetFileName(result.AbsolutePath);
				}
			}

			public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
			{
				string fileAsString;
				try
				{
					fileAsString = SPContext.Current.Site.RootWeb.GetFileAsString(dwpUrl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1953198442u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, false, "WebPartAdder_InvalidDwpUrl", title, dwpUrl, ex));
					throw;
				}
				System.Web.UI.WebControls.WebParts.WebPart webPart = InstantiateFromXml(fileAsString);
				if (!string.IsNullOrEmpty(WebPartContent))
				{
					if (webPart is ContentEditorWebPart)
					{
						ContentEditorWebPart contentEditorWebPart = webPart as ContentEditorWebPart;
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.LoadXml("<Content></Content>");
						xmlDocument.DocumentElement.InnerText = WebPartContent;
						contentEditorWebPart.Content = xmlDocument.DocumentElement;
						webPart.ChromeType = PartChromeType.None;
					}
					else if (webPart is SilverlightWebPart)
					{
						SilverlightWebPart silverlightWebPart = webPart as SilverlightWebPart;
						if (WebPartContent.StartsWith("<"))
						{
							SPExternalApplication sPExternalApplication = null;
							try
							{
								sPExternalApplication = SPExternalApplication.ParseFromXml(WebPartContent);
							}
							catch (Exception)
							{
								throw new SPExternalApplicationRegistrationException(SPResource.GetString("InvalidApplicationXml"));
							}
							silverlightWebPart.ApplicationXml = SPExternalApplication.RemoveWebPartProperties(WebPartContent);
							SetSilverlightWebPartPropsFromApplicationInfo(silverlightWebPart, sPExternalApplication);
						}
						else
						{
							SPExternalApplication defaultValues = SPExternalApplication.GetDefaultValues();
							silverlightWebPart.Url = WebPartContent;
							SetSilverlightWebPartPropsFromApplicationInfo(silverlightWebPart, defaultValues);
						}
					}
				}
				return webPart;
			}

			private static void SetSilverlightWebPartPropsFromApplicationInfo(SilverlightWebPart slwp, SPExternalApplication appInfo)
			{
				if (!string.IsNullOrEmpty(appInfo.Title))
				{
					slwp.Title = appInfo.Title;
				}
				if (!string.IsNullOrEmpty(appInfo.Description))
				{
					slwp.Description = appInfo.Description;
				}
				Unit unit = appInfo.Height;
				if (unit == Unit.Empty)
				{
					unit = new Unit(SPResource.GetString("SilverlightWebPartDefaultHeight"), CultureInfo.InvariantCulture);
				}
				slwp.Height = unit;
				Unit unit2 = appInfo.Width;
				if (unit2 == Unit.Empty)
				{
					unit2 = new Unit(SPResource.GetString("SilverlightWebPartDefaultWidth"), CultureInfo.InvariantCulture);
				}
				slwp.Width = unit2;
				slwp.HelpUrl = appInfo.HelpUrl;
				slwp.HelpMode = appInfo.HelpMode;
				slwp.Direction = appInfo.Direction;
				slwp.WindowlessMode = appInfo.WindowlessMode;
				slwp.MinRuntimeVersion = appInfo.MinRuntimeVersion;
			}

			private static string GetIconUrl(SPListItem item)
			{
				string text = item.GetValue("WebPartPartImageLarge") as string;
				string result = null;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						string assembly = item.GetValue("WebPartAssembly") as string;
						string text2 = item.GetValue("WebPartTypeName") as string;
						result = Utility.ReplaceClassResourcePathTokens(text, assembly, text2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1953198443u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, true, "WebPartAdder_InvalidIconUrl", item.GetValue("Title"), text, ex));
					}
				}
				return result;
			}

			internal override bool IsSafeToAdd()
			{
				if (SafeControlCheckEnabled && !string.IsNullOrWhiteSpace(assemblyFullName) && !string.IsNullOrWhiteSpace(typeName))
				{
					SPWeb currentWeb = CurrentWeb;
					string unsafeErrorMessage = null;
					Type type = LoadWebpartType(assemblyFullName, typeName);
					if (type == null)
					{
						ULS.SendTraceTag(6374150u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Warnning: Fail to load the Type for webpart {0} in assembly {1}. Did not apply webpart filter.", typeName, assemblyFullName);
						return true;
					}
					if (!currentWeb.SafeControls.IsSafeControl(currentWeb.IsAppWeb, type, out unsafeErrorMessage))
					{
						ULS.SendTraceTag(6374151u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Warnning: Webpart {0} is unsafe, Assembly: {1} IsAppWeb: {2} It's supposed to not show in Webpart adder.", typeName, assemblyFullName, currentWeb.IsAppWeb.ToString());
						return true;
					}
					if (!currentWeb.AllowContributorsToEditScriptableParts && !currentWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) && !currentWeb.SafeControls.SafeAgainstScript(type, out unsafeErrorMessage))
					{
						return false;
					}
				}
				return true;
			}

			private Type LoadWebpartType(string assemblyName, string typeName)
			{
				Assembly assembly = null;
				if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(typeName))
				{
					ULS.SendTraceTag(6374152u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Invalid assembly name = {0} or Type Name = {1} are passed when try to load Type.", assemblyName, typeName);
					return null;
				}
				try
				{
					assembly = (SafeControlCheckEnabled ? SPAssemblyLoader.LoadForObjectModel(CurrentWeb.Site, assemblyFullName) : SPAssemblyLoader.Load(assemblyFullName));
				}
				catch
				{
					ULS.SendTraceTag(6374153u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SPAssemblyLoader cannot load assembly {0}.", assemblyFullName);
				}
				return WebPartImporter.GetTypeForObjectModel(assembly, typeName, CurrentWeb, SafeControlCheckEnabled);
			}
		}

		private const string Fields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";

		private readonly Selector[] included;

		private readonly Selector[] recommended;

		private SPDocumentLibrary catalog;

		private bool catalogRetrieved;

		public override string Id
		{
			get
			{
				if (Catalog != null)
				{
					return Catalog.ID.ToString();
				}
				return base.Id;
			}
		}

		private SPDocumentLibrary Catalog
		{
			get
			{
				if (!catalogRetrieved)
				{
					catalogRetrieved = true;
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							catalog = (SPDocumentLibrary)SPContext.Current.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
				}
				return catalog;
			}
		}

		public SiteWebPartGalleryProvider(Page page, Selector[] included, Selector[] recommended)
			: base(page)
		{
			this.included = ((included == null || included.Length == 0) ? null : included);
			this.recommended = ((recommended == null || recommended.Length == 0) ? null : recommended);
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				SPWebApplication sPWebApplication = null;
				SPSite sPSite = null;
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					sPSite = SPContext.Current.Site;
					sPWebApplication = SPContext.Current.Site.WebApplication;
				}
				try
				{
					if (Catalog != null)
					{
						SPQuery sPQuery = new SPQuery();
						sPQuery.ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";
						foreach (SPListItem item in Catalog.GetItems(sPQuery))
						{
							Selector[] itemSelectors = GetItemSelectors(item);
							if (!ShouldShowItem(itemSelectors))
							{
								continue;
							}
							string text = item.Properties["WebPartTypeName"] as string;
							if (sPSite == null || sPWebApplication == null || sPSite.CompatibilityLevel < 15 || string.IsNullOrEmpty(text) || sPWebApplication.IsUserLicensedForEntity(text))
							{
								WebPartGalleryItemBase webPartGalleryItemBase = CreateItem(item, itemSelectors);
								if (webPartGalleryItemBase != null && webPartGalleryItemBase.IsSafeToAdd())
								{
									list.Add(webPartGalleryItemBase);
								}
								else if (webPartGalleryItemBase != null)
								{
									ULS.SendTraceTag(6374148u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Filter out Webpart name:{0} Id:{1} to not show in Webpart ribbon.", webPartGalleryItemBase.Title, webPartGalleryItemBase.Id);
								}
								else
								{
									ULS.SendTraceTag(6374149u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Error: Fail to create WebPartGalleryItem for webpart: {0}.", text);
								}
							}
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			return list.ToArray();
		}

		private WebPartGalleryItemBase CreateItem(SPListItem listItem, Selector[] selectors)
		{
			bool isRecommended = false;
			if (recommended != null && selectors.Length != 0)
			{
				Selector[] array = recommended;
				for (int i = 0; i < array.Length; i++)
				{
					Selector selector = array[i];
					int num = 0;
					while (num < selectors.Length)
					{
						Selector other = selectors[num];
						if (!selector.PositivelyMatches(other))
						{
							num++;
							continue;
						}
						goto IL_004c;
					}
					continue;
					IL_004c:
					isRecommended = true;
					break;
				}
			}
			try
			{
				return new SiteWebPartGalleryItem(this, base.Page, listItem, isRecommended);
			}
			catch
			{
				return null;
			}
		}

		private bool ShouldShowItem(Selector[] selectors)
		{
			if (included != null)
			{
				bool flag = false;
				bool flag2 = false;
				Selector[] array = included;
				for (int i = 0; i < array.Length; i++)
				{
					Selector other = array[i];
					if (!other.Negated)
					{
						flag = true;
					}
					for (int j = 0; j < selectors.Length; j++)
					{
						Selector other2 = selectors[j];
						if (other.PositivelyMatches(other2))
						{
							if (other.Negated)
							{
								return false;
							}
							flag2 = true;
						}
						else if (other2.NegativelyMatches(other))
						{
							return false;
						}
					}
				}
				if (flag && !flag2)
				{
					return false;
				}
			}
			return true;
		}

		private static Selector[] GetItemSelectors(SPListItem item)
		{
			string text = item.GetValue("QuickAddGroups") as string;
			if (!string.IsNullOrEmpty(text))
			{
				return ParseSelectors(text.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries));
			}
			return new Selector[0];
		}

		private static Selector[] ParseSelectors(string[] selectorStrings)
		{
			List<Selector> list = new List<Selector>(selectorStrings.Length);
			foreach (string selectorString in selectorStrings)
			{
				if (Selector.TryParse(selectorString, out var selector))
				{
					list.Add(selector);
				}
			}
			return list.ToArray();
		}
	}

	internal sealed class SPAppsWebPartGalleryProvider : WebPartGallerySourceBase
	{
		internal sealed class SPAppsWebPartItem : WebPartGalleryItemBase
		{
			private SPUserSolutionWebPartData.WebPartItem m_webPartItem;

			private Guid m_productId;

			private Guid? m_productWebId;

			private string m_id;

			public override string Category => Text(htmlEscape: false, versioned: true, "WebPartAdder_ListsAndLibraries");

			public override string Title => m_webPartItem.Title;

			public override string Description => m_webPartItem.Description;

			public override string IconUrl
			{
				get
				{
					if (SPUtility.ContextCompatibilityLevel >= 15)
					{
						return SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "SPStoreFrontAppDefault.16x16x32.png");
					}
					return "";
				}
			}

			public override string Id => m_id;

			public override bool IsRecommended => false;

			public override bool IsSafeAgainstScript => true;

			internal string Name => m_webPartItem.Name;

			internal Guid ProductId => m_productId;

			internal Guid FeatureId => m_webPartItem.FeatureId;

			internal Guid ComponentId => ClientWebPartComponentIdGenerator.GenerateComponentId(this);

			public SPAppsWebPartItem(SPAppsWebPartGalleryProvider source, Page page, SPUserSolutionWebPartData.WebPartItem webPartItem, Guid productId, Guid? productWebId)
				: base(source, page)
			{
				if (!productWebId.HasValue)
				{
					throw SPUtility.GetStandardArgumentNullException("productWebId");
				}
				m_webPartItem = webPartItem;
				m_productId = productId;
				m_productWebId = productWebId;
				string webPartFile = webPartItem.GetWebPartFile();
				m_id = string.Concat(m_productId.ToString("D"), webPartItem.FeatureId, webPartFile.GetHashCode());
			}

			public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
			{
				string webPartFile = m_webPartItem.GetWebPartFile();
				System.Web.UI.WebControls.WebParts.WebPart webPart = InstantiateFromXml(webPartFile);
				if (webPart is ClientWebPart clientWebPart)
				{
					clientWebPart.ProductWebId = m_productWebId.Value;
					return clientWebPart;
				}
				return webPart;
			}

			internal ClientWebPart StandaloneInstantiate()
			{
				string webPartFile = m_webPartItem.GetWebPartFile();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(webPartFile));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				SPWebPartManager sPWebPartManager = new SPWebPartManager();
				WebPartImporter webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, sPWebPartManager.Web);
				System.Web.UI.WebControls.WebParts.WebPart importedWebPart = webPartImporter.ImportedWebPart;
				return importedWebPart as ClientWebPart;
			}
		}

		private SPWeb m_web;

		public SPAppsWebPartGalleryProvider(Page page, SPWeb web)
			: base(page)
		{
			m_web = web;
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			SPWeb web = m_web;
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			if (web.Site.UserSolutionActivated)
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
				{
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionWebPartData(web.Site.ID, web.ID, 1);
					using SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(sPSqlCommand);
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(1);
						Guid? guid2 = (sqlDataReader.IsDBNull(2) ? ((Guid?)null) : new Guid?(sqlDataReader.GetGuid(2)));
						byte[] array = null;
						if (sqlDataReader.IsDBNull(5))
						{
							continue;
						}
						long bytes = sqlDataReader.GetBytes(5, 0L, null, 0, 0);
						if (0 >= bytes)
						{
							continue;
						}
						array = new byte[bytes];
						bytes = sqlDataReader.GetBytes(5, 0L, array, 0, (int)bytes);
						SPUserSolutionWebPartData sPUserSolutionWebPartData = new SPUserSolutionWebPartData(array);
						List<SPUserSolutionWebPartData.WebPartItem> webPartItems = sPUserSolutionWebPartData.GetWebPartItems();
						if (webPartItems == null)
						{
							continue;
						}
						foreach (SPUserSolutionWebPartData.WebPartItem item in webPartItems)
						{
							Guid featureId = item.FeatureId;
							if (!Guid.Empty.Equals(featureId))
							{
								SPFeature sPFeature = m_web.Features[featureId];
								if (sPFeature != null && sPFeature.IsFeatureFromSolution(guid, guid2, SPSolutionLevel.Active, ignoreSolutionLevel: false))
								{
									list.Add(new SPAppsWebPartItem(this, base.Page, item, guid, guid2));
								}
							}
						}
					}
				}
			}
			return list.ToArray();
		}
	}

	private sealed class UploadedFileProvider : WebPartGallerySourceBase
	{
		private sealed class UploadedWebPartItem : WebPartGalleryXmlItemBase
		{
			private readonly string title;

			private readonly int index;

			public override string Category => Text(htmlEscape: false, "WebPartAdder_ImportedWebParts");

			public override string Id => index.ToString(CultureInfo.InvariantCulture);

			public override string Title => title;

			private Page Page { get; set; }

			public UploadedWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string path, int index)
				: base(source, page, doc)
			{
				this.index = index;
				Page = page;
				title = base.Title;
				if (string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(path))
				{
					title = Path.GetFileName(path);
				}
			}

			public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = base.Instantiate();
				if (Page != null)
				{
					SPWeb web = SPContext.Current.Web;
					WebPartManager currentWebPartManager = System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
					if (currentWebPartManager is SPWebPartManager sPWebPartManager && !SPWebPartManager.CanUserScript(web))
					{
						sPWebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
					}
				}
				return webPart;
			}
		}

		private readonly UploadedItem[] uploadedItems;

		public UploadedFileProvider(Page page, UploadedItem[] uploadedItems)
			: base(page)
		{
			if (uploadedItems == null || uploadedItems.Length == 0)
			{
				throw new ArgumentException();
			}
			this.uploadedItems = uploadedItems;
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			for (int i = 0; i < uploadedItems.Length; i++)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(uploadedItems[i].Content)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				list.Add(new UploadedWebPartItem(this, base.Page, xmlDocument, uploadedItems[i].Filename, i));
			}
			return list.ToArray();
		}
	}

	private sealed class ClientSideWebPartProvider : WebPartGallerySourceBase
	{
		private class ClientSideWebPartItem : WebPartGalleryXmlItemBase
		{
			private string id;

			private string entryIdAsString;

			private string icon;

			private string m_category;

			public override string Category => m_category;

			public override string Id => id + entryIdAsString;

			public override string IconUrl => icon;

			public ClientSideWebPartItem(WebPartGallerySource source, Page page, XmlDocument doc, string category, int entryId)
				: base(source, page, doc)
			{
				if (string.IsNullOrEmpty(id))
				{
					throw new ArgumentNullException("ClientSideWebPartId");
				}
				m_category = category;
				if (!SPKillSwitch.IsActivated(SupportPreconfiguredEntriesKillSwitch, "5/18/2017", "Support preconfigured entries in classic pages"))
				{
					entryIdAsString = "-" + entryId;
				}
				else
				{
					entryIdAsString = string.Empty;
				}
			}

			protected override void ProcessWebPartProperty(string name, string innerText)
			{
				base.ProcessWebPartProperty(name, innerText);
				switch (name)
				{
				case "ClientSideWebPartId":
					id = innerText;
					break;
				case "IconUrl":
					icon = innerText;
					break;
				}
			}
		}

		private const string ClientSideWebPartXmlFormatString = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>Cannot Import WebPart</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">{0}</property>\r\n        <property name=\"Description\" type=\"string\">{1}</property>\r\n        <property name=\"IconUrl\" type=\"string\">{2}</property>\r\n        <property name=\"ClientSideWebPartId\">{3}</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\">{4}</property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";

		private const string DefaultLanguageKey = "default";

		private static readonly string ClientSideComponentManifestReaderClassName = "SPClientSideComponentManifestReader";

		private static Guid WebPartPersistanceToHtmlKillSwitch = new Guid("{CF5D8FCA-2080-4c8c-ACA2-410CD0A866CE}");

		private static readonly Guid FlightFirstPartyWebPartsOnClassicPages = new Guid("{2B3846E2-952E-4fb4-B1DB-D6DA61FF67F1}");

		public ClientSideWebPartProvider(Page page)
			: base(page)
		{
		}

		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				bool loadFirstPartyWebParts = true;
				if (!SPKillSwitch.IsActivated(FlightFirstPartyWebPartsOnClassicPages, "1/23/2017", "Flight first party web parts on classic pages"))
				{
					loadFirstPartyWebParts = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATFirstPartyClientSideWebPartsOnClassicPages) || SPClientSideFrameworkFlights.IsDebuggingEnabled();
				}
				IClientSideComponentManifestReader clientSideComponentManifestReader = null;
				clientSideComponentManifestReader = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestReader() : RacerUtility.Instantiate<IClientSideComponentManifestReader>(ClientSideComponentManifestReaderClassName, "ClientSideWebPartProvider.GetItemsCore"));
				IList<SPClientSideComponentQueryResult> clientSideWebParts = clientSideComponentManifestReader.GetClientSideWebParts(SPContext.Current.Web, includeErrors: false, excludeAppParts: true, loadFirstPartyWebParts);
				foreach (SPClientSideComponentQueryResult item in clientSideWebParts)
				{
					if (!(item.ManifestObject is SPClientSideWebPartManifest { DisabledOnClassicSharePoint: false } sPClientSideWebPartManifest))
					{
						continue;
					}
					int num = 0;
					SPClientSideWebPartManifestEntry[] preConfiguredEntries = sPClientSideWebPartManifest.PreConfiguredEntries;
					foreach (SPClientSideWebPartManifestEntry sPClientSideWebPartManifestEntry in preConfiguredEntries)
					{
						try
						{
							SPWebPartData webPartData = BuildWebPartData(sPClientSideWebPartManifest, sPClientSideWebPartManifestEntry);
							XmlDocument doc = BuildWebPartXmlDocument(webPartData, sPClientSideWebPartManifestEntry);
							string localizedProperty = GetLocalizedProperty(JsonConvert.SerializeObject((object)sPClientSideWebPartManifestEntry.Group));
							list.Add(new ClientSideWebPartItem(this, base.Page, doc, localizedProperty, num));
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20795922u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[ClientSideWebPartProvider.GetItemsCore] Webpart with id '{0}' and entry name '{1}' failed with error: {2}", sPClientSideWebPartManifest.Id, sPClientSideWebPartManifestEntry.Title["default"], ex);
						}
						num++;
					}
				}
			}
			return list.ToArray();
		}

		private static SPWebPartData BuildWebPartData(SPClientSideWebPartManifest manifest, SPClientSideWebPartManifestEntry entry)
		{
			SPWebPartData sPWebPartData = new SPWebPartData();
			sPWebPartData.Id = manifest.Id;
			sPWebPartData.Title = GetLocalizedProperty(JsonConvert.SerializeObject((object)entry.Title));
			sPWebPartData.Description = GetLocalizedProperty(JsonConvert.SerializeObject((object)entry.Description));
			sPWebPartData.Version = manifest.Version;
			sPWebPartData.Properties = entry.Properties;
			return sPWebPartData;
		}

		private static XmlDocument BuildWebPartXmlDocument(SPWebPartData webPartData, SPClientSideWebPartManifestEntry webPartManifestEntry)
		{
			string text = null;
			text = (SPKillSwitch.IsActivated(WebPartPersistanceToHtmlKillSwitch, "1/16/2017  ", "Enable web part persistance to html") ? SPHttpUtility.EcmaScriptStringLiteralEncode(JsonConvert.SerializeObject((object)webPartData)) : SPClientSideWebPartDataConverter.ToHtml(webPartData));
			if (!string.IsNullOrWhiteSpace(text))
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>Cannot Import WebPart</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">{0}</property>\r\n        <property name=\"Description\" type=\"string\">{1}</property>\r\n        <property name=\"IconUrl\" type=\"string\">{2}</property>\r\n        <property name=\"ClientSideWebPartId\">{3}</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\">{4}</property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>", SecurityElement.Escape(webPartData.Title), SecurityElement.Escape(webPartData.Description), GetCategoryItemIconUrl(webPartManifestEntry), SecurityElement.Escape(webPartData.Id), SecurityElement.Escape(text)));
				return xmlDocument;
			}
			ULS.SendTraceTag(21291798u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[WebPartAdder::BuildWebPartXmlDocument] Web part data is null. Perhaps failed to convert web part data to json/html. Id = {0}, Data json = {1}.", webPartData.Id, JsonConvert.SerializeObject((object)webPartData));
			return null;
		}

		private static string GetCategoryItemIconUrl(SPClientSideWebPartManifestEntry webPartManifestEntry)
		{
			if (!string.IsNullOrEmpty(webPartManifestEntry.OfficeFabricIconFontName))
			{
				return "officeFabricIconFontName::" + webPartManifestEntry.OfficeFabricIconFontName;
			}
			if (!string.IsNullOrEmpty(webPartManifestEntry.IconImageUrl))
			{
				return webPartManifestEntry.IconImageUrl;
			}
			return SPUtility.ContextImagesRoot + "webpart.gif";
		}

		private static string GetLocalizedProperty(string jsonFormattedLocales)
		{
			string result = string.Empty;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, string> dictionary = (Dictionary<string, string>)javaScriptSerializer.Deserialize(jsonFormattedLocales, typeof(Dictionary<string, string>));
			if (dictionary != null)
			{
				if (dictionary.ContainsKey(CultureInfo.CurrentUICulture.Name))
				{
					result = dictionary[CultureInfo.CurrentUICulture.Name];
				}
				else if (dictionary.ContainsKey("default"))
				{
					result = dictionary["default"];
				}
				else
				{
					ULS.SendTraceTag(20795923u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Webpart encountered with no localization defaults");
				}
			}
			return result;
		}
	}

	[Serializable]
	private struct UploadedItem
	{
		public string Filename;

		public string Content;

		public UploadedItem(string filename, string content)
		{
			Filename = filename;
			Content = content;
		}
	}

	private const string DefaultAppIcon = "SPStoreFrontAppDefault.16x16x32.png";

	private const string DefaultItemIcon = "webpart.gif";

	private const string DefaultCategoryIcon = "ofolder.gif";

	private const string RecommendedItemsIcon = "starfolder.gif";

	private const string ListsAndLibrariesIcon = "llfolder.gif";

	private const string LoadingProgressImage = "crperspc.gif";

	private static readonly Guid WebPartGalleryAccessibilityKillSwitch = new Guid("{84AD2230-87CF-4078-BBDB-0C30774557E7}");

	private static readonly Guid SupportPreconfiguredEntriesKillSwitch = new Guid("{E5865BBA-D29D-42B1-8F49-C93AA1147D39}");

	private bool m_containsWebPartsInRichContent;

	private bool m_containsWebPartsInRichContentSet;

	private List<string> RibbonCmdToItemId = new List<string>();

	private readonly SelectorCollection included = new SelectorCollection();

	private readonly SelectorCollection recommended = new SelectorCollection();

	private List<WebPartGallerySource> sources;

	private List<WebPartGalleryItem> items;

	private string callbackArgument;

	private string errorMessage;

	private bool showClosedParts = true;

	private bool showListsAndLibraries = true;

	private bool showGalleryParts = true;

	private bool showServerParts = true;

	private bool recommendSiteTemplate = true;

	private bool allowImport = true;

	private bool readUploadedFiles;

	private bool fileWasUploaded;

	private static readonly Regex invalidSelectorChars = new Regex("[,!:\\s]+", RegexOptions.Compiled | RegexOptions.Singleline);

	[TypeConverter(typeof(SelectorCollectionTypeConverter))]
	public SelectorCollection Included => included;

	[TypeConverter(typeof(SelectorCollectionTypeConverter))]
	public SelectorCollection Recommended => recommended;

	public bool AllowWebPartImport
	{
		get
		{
			return allowImport;
		}
		set
		{
			allowImport = value;
		}
	}

	public bool RecommendSiteTemplate
	{
		get
		{
			return recommendSiteTemplate;
		}
		set
		{
			recommendSiteTemplate = value;
		}
	}

	public bool ShowClosedWebParts
	{
		get
		{
			return showClosedParts;
		}
		set
		{
			showClosedParts = value;
		}
	}

	public bool ShowListsAndLibraries
	{
		get
		{
			return showListsAndLibraries;
		}
		set
		{
			showListsAndLibraries = value;
		}
	}

	public bool ShowSiteGalleryWebParts
	{
		get
		{
			return showGalleryParts;
		}
		set
		{
			showGalleryParts = value;
		}
	}

	public bool ShowServerGalleryWebParts
	{
		get
		{
			return showServerParts;
		}
		set
		{
			showServerParts = value;
		}
	}

	private string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	private bool HasImportedItems
	{
		get
		{
			foreach (WebPartGallerySource source in Sources)
			{
				if (source is UploadedFileProvider uploadedFileProvider)
				{
					return uploadedFileProvider.GetItems().Length != 0;
				}
			}
			return false;
		}
	}

	private bool IsActive
	{
		get
		{
			if (WebPartManager != null && WebPartManager.InDesignMode)
			{
				foreach (WebPartZoneBase zone in WebPartManager.Zones)
				{
					if (IsEditableZone(zone))
					{
						return true;
					}
				}
			}
			return ContainsWebPartsInRichContent;
		}
	}

	internal bool ContainsWebPartsInRichContent
	{
		get
		{
			if (!m_containsWebPartsInRichContentSet)
			{
				string serverRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
				if (serverRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					serverRelativeUrl = serverRelativeUrl.Substring(0, serverRelativeUrl.Length - 1);
				}
				try
				{
					ArrayList fieldControlCollection = SPContext.Current.FormContext.FieldControlCollection;
					foreach (object item in fieldControlCollection)
					{
						if (item is BaseFieldControl { WpcmEnabled: not false } baseFieldControl && SPControlMode.Display != baseFieldControl.ControlMode)
						{
							m_containsWebPartsInRichContent = true;
							break;
						}
					}
				}
				catch (HttpException)
				{
				}
				m_containsWebPartsInRichContentSet = true;
			}
			return m_containsWebPartsInRichContent;
		}
	}

	private List<WebPartGalleryItem> Items
	{
		get
		{
			if (items == null)
			{
				items = new List<WebPartGalleryItem>();
				foreach (WebPartGallerySource source in Sources)
				{
					items.AddRange(GetItems(source));
				}
				items.Sort(ItemComparer.SortByTitle);
			}
			return items;
		}
	}

	private ICollection<WebPartGallerySource> Sources
	{
		get
		{
			if (sources == null)
			{
				sources = new List<WebPartGallerySource>();
				AddSources(sources);
			}
			return sources;
		}
	}

	private string UploadId => ClientID + "_upload";

	private UploadedItem[] UploadedFiles
	{
		get
		{
			ReadUploadedFiles();
			return ViewState["UploadedFiles"] as UploadedItem[];
		}
	}

	private SPWebPartManager WebPartManager
	{
		get
		{
			if (Page != null)
			{
				return (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
			}
			return null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(WebPartAdder)] = this;
	}

	internal static WebPartAdder GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(WebPartAdder)] as WebPartAdder;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand(this, Page, "WPAdderClass", "wpadder.js", localizable: false);
		if (!IsActive)
		{
			return;
		}
		SPWebPartManager.RegisterOWSScript(this, Page, SPContext.Current.Web);
		Utility.RegisterBrowserScriptFile(this, Page);
		string[] array = new string[8] { "selCat", "selItem", "selTab", "selZone", "layout", "visible", "catColVisible", "wpVal" };
		foreach (string text in array)
		{
			string text2 = ClientID + "_" + text;
			if (text != "wpVal")
			{
				ScriptManager.RegisterHiddenField(DeltaPage.FilterControl(this), text2, SPRequestParameterUtility.GetValue<string>(Page.Request, text2, SPRequestParameterSource.Form));
			}
			else
			{
				ScriptManager.RegisterHiddenField(DeltaPage.FilterControl(this), text2, "");
			}
		}
		if (AllowWebPartImport)
		{
			Page.Form.Enctype = "multipart/form-data";
			ReadUploadedFiles();
		}
		string format = "\r\nvar _spExternalApplicationRegistrationInformation = new Object();\r\n_spExternalApplicationRegistrationInformation.dialogUrl = '{0}';\r\n_spExternalApplicationRegistrationInformation.dialogWidth = {1};\r\n_spExternalApplicationRegistrationInformation.dialogHeight = {2};\r\n";
		SPExternalApplicationProvider provider = SPExternalApplicationProvider.Provider;
		SPExternalApplicationRegistrationInformation registrationInformation = provider.GetRegistrationInformation(SPContext.Current.Web);
		SPPageContentManager.RegisterStartupScript(Page, typeof(SPExternalApplicationRegistrationInformation), "_spExternalApplicationRegistrationInformation", string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(registrationInformation.HyperlinkUrl),
			registrationInformation.DialogWidth,
			registrationInformation.DialogHeight
		}));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (IsActive && !SPUtility.ExcludedFromPartialRendering(Page, this))
		{
			RenderJavascript();
			RenderHtmlSkeleton(writer);
		}
	}

	internal static string GetWebPartGalleryItemIdForList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return SPHttpUtility.UrlKeyValueEncode(list.ParentWeb.ID.ToString()) + "=" + SPHttpUtility.UrlKeyValueEncode(list.ID.ToString());
	}

	private void AddSources(ICollection<WebPartGallerySource> webpartgallerysources)
	{
		if (SPContext.Current == null || WebPartManager == null)
		{
			return;
		}
		if (ShowSiteGalleryWebParts)
		{
			string text = invalidSelectorChars.Replace(SPContext.Current.Web.WebTemplate, "");
			Selector[] array;
			if (RecommendSiteTemplate && !string.IsNullOrEmpty(text))
			{
				array = new Selector[Recommended.Count + 1];
				Recommended.CopyTo(array, 1);
				ref Selector reference = ref array[0];
				reference = Selector.Parse(text);
			}
			else
			{
				array = Recommended.ToArray();
			}
			webpartgallerysources.Add(new SiteWebPartGalleryProvider(Page, Included.ToArray(), array));
		}
		if (ShowListsAndLibraries)
		{
			webpartgallerysources.Add(new ListsAndLibrariesProvider(Page));
		}
		if (ShowServerGalleryWebParts)
		{
			webpartgallerysources.Add(new ServerWebPartProvider(Page));
		}
		if (ShowClosedWebParts)
		{
			webpartgallerysources.Add(new ClosedWebPartProvider(Page, WebPartManager));
		}
		if (UploadedFiles != null)
		{
			webpartgallerysources.Add(new UploadedFileProvider(Page, UploadedFiles));
		}
		if (WebPartManager != null && WebPartManager.Web != null)
		{
			webpartgallerysources.Add(new SPAppsWebPartGalleryProvider(Page, WebPartManager.Web));
		}
		foreach (WebPartAdderExtensionElement item in SPElementProvider.QueryForElements<WebPartAdderExtensionElement>(SPContext.Current.Web))
		{
			WebPartGallerySource webPartGallerySource = item.Instantiate(Page);
			if (webPartGallerySource != null)
			{
				webpartgallerysources.Add(webPartGallerySource);
			}
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATClientSideWebPartsOnClassicPages) || SPClientSideFrameworkFlights.IsDebuggingEnabled() || SPClientSideFrameworkFlights.IsTenantDevSite())
		{
			webpartgallerysources.Add(new ClientSideWebPartProvider(Page));
		}
	}

	private WebPartGalleryItem GetItem(string compositeId)
	{
		if (!SplitId(compositeId, out var sourceId, out var itemId))
		{
			return null;
		}
		return GetItem(sourceId, itemId);
	}

	private WebPartGalleryItem GetItem(string sourceId, string itemId)
	{
		WebPartGallerySource source = GetSource(sourceId);
		foreach (WebPartGalleryItem item in Items)
		{
			if (item.Source == source && string.Equals(item.Id, itemId, StringComparison.Ordinal))
			{
				return item;
			}
		}
		return null;
	}

	private string GetPostBackEventReference(string jsExpression)
	{
		string text = UniqueID.Replace(':', '$');
		return "__doPostBack('" + text + "',String(" + jsExpression + "))";
	}

	private WebPartGallerySource GetSource(string sourceId)
	{
		foreach (WebPartGallerySource source in Sources)
		{
			if (string.Equals(sourceId, source.Id, StringComparison.Ordinal))
			{
				return source;
			}
		}
		return null;
	}

	private void InvalidateItemsFromSource(WebPartGallerySource source)
	{
		if (items == null)
		{
			return;
		}
		List<WebPartGalleryItem> list = new List<WebPartGalleryItem>(items.Count);
		foreach (WebPartGalleryItem item in items)
		{
			if (item.Source != source)
			{
				list.Add(item);
			}
		}
		list.AddRange(GetItems(source));
		list.Sort(ItemComparer.SortByTitle);
		items = list;
	}

	private void ReadUploadedFiles()
	{
		if (readUploadedFiles)
		{
			return;
		}
		HttpPostedFile httpPostedFile = HttpContext.Current.Request.Files[UploadId];
		if (httpPostedFile != null && httpPostedFile.ContentLength > 0)
		{
			using StreamReader streamReader = new StreamReader(httpPostedFile.InputStream);
			string text = streamReader.ReadToEnd();
			if (!IsWebPartXml(text))
			{
				ErrorMessage = Text("CanNotParseDWP");
			}
			else
			{
				UploadedItem[] array = ViewState["UploadedFiles"] as UploadedItem[];
				UploadedItem[] array2 = new UploadedItem[(array == null) ? 1 : (array.Length + 1)];
				if (array != null)
				{
					Array.Copy(array, array2, array.Length);
				}
				ref UploadedItem reference = ref array2[array2.Length - 1];
				reference = new UploadedItem(httpPostedFile.FileName, text);
				fileWasUploaded = true;
				ViewState["UploadedFiles"] = array2;
			}
		}
		readUploadedFiles = true;
	}

	private void RenderRibbonMap(StringBuilder scriptBuilder)
	{
		scriptBuilder.Append("{");
		scriptBuilder.Append("insertExistingList:'");
		scriptBuilder.Append(EcmaScriptEncode(Text(htmlEscape: true, versioned: true, "WebPartAdder_ListsAndLibraries")));
		scriptBuilder.Append("'");
		if (RibbonCmdToItemId.Count > 0)
		{
			for (int i = 0; i < RibbonCmdToItemId.Count - 1; i += 2)
			{
				scriptBuilder.Append(",");
				scriptBuilder.Append(RibbonCmdToItemId[i]);
				scriptBuilder.Append(":'");
				scriptBuilder.Append(RibbonCmdToItemId[i + 1]);
				scriptBuilder.Append("'");
			}
		}
		scriptBuilder.Append("}");
	}

	private void RenderHtmlSkeleton(HtmlTextWriter writer)
	{
		string contextImagesRoot = SPUtility.ContextImagesRoot;
		string text;
		string text2;
		if (SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID))
		{
			text = "Left";
			text2 = "Right";
		}
		else
		{
			text = "Right";
			text2 = "Left";
		}
		string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(contextImagesRoot + "blank.gif");
		string format = string.Empty;
		string format2 = string.Empty;
		if (!SPKillSwitch.IsActivated(WebPartGalleryAccessibilityKillSwitch, "4/16/2017", "Fix for O15:3629250"))
		{
			_ = string.Empty;
			format = " onkeydown=\"return WPAdder.pageTransitionFromKeyboard(event)\" role=\"button\" aria-label=\"{0}\" ";
			format2 = " role=\"navigation\" aria-label=\"{0}\" ";
		}
		writer.Write("<div id=\"wpadder_foofoo\" style=\"font-size:9pt\" class=\"ms-hide ms-rtefocus-invalid\"><button accesskey=\"w\" onclick=\"WPAdder.show();return false\">Click to add a Web Part</button></div>\r\n                <table id=\"" + SPHttpUtility.NoEncode(ClientID) + "_tbl\" class=\"ms-wpadder ms-rtefocus-invalid\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" style=\"position:absolute;visibility:hidden;display:none\">\r\n                <tr>\r\n                  <td/><td id=\"wpadder_categorysectionhead\"><div class=\"ms-wpadder-sectionhead\">" + Text("WebPartAdder_Section_Categories") + "</div></td>\r\n                  <td/><td><div class=\"ms-wpadder-sectionhead\">" + Text(htmlEscape: true, versioned: true, "WebPartAdder_Section_Webparts") + "</div></td>\r\n                  <td/><td><div class=\"ms-wpadder-sectionhead\">" + Text(htmlEscape: true, versioned: true, "WebPartAdder_Section_About") + "</div></td><td/>\r\n                </tr>\r\n                <tr>\r\n                <td class=\"ms-wpadder-leftPad\" style=\"width:4px\"><img src=\"" + imageUrlWithRevision + "\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-categoryColumn\" style=\"width:1px\">\r\n                <div class=\"ms-wpadder-categories\" tabindex=\"0\" " + string.Format(format2, Text("WebPartAdder_Section_Categories")) + " accesskey=\"" + Text("WebPartAdder_NavAccessKey") + "\" onfocus=\"WPAdder._resetSearch()\" onkeydown=\"return WPAdder._handleCategoryKeydown(event)\" onkeypress=\"return WPAdder._handleCategoryKeypress(event)\"></div>\r\n                <div class=\"ms-wpadder-upload\">\r\n                <table cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">\r\n                <tr>\r\n                <td class=\"ms-alignleft\" style=\"white-space:nowrap\" valign=\"top\">" + Text("WebPartAdder_Upload") + "<span>&nbsp;<a href=\"#\" onclick=\"WPAdder._showUpload();return false\"><img src=\"" + contextImagesRoot + "dlmenu.gif\" align=\"absmiddle\" alt=\"" + Text("WebPartAdder_Upload") + "\" /></a></span>\r\n                </td>\r\n                <td class=\"ms-alignright\" style=\"width:1px\" valign=\"top\"><a style=\"display:none\" href=\"#\" onclick=\"WPAdder._hideUpload();return false\"><img src=\"" + contextImagesRoot + "closea.gif\" alt=\"" + Text("Close") + "\" /></a></td>\r\n                </tr>\r\n                <tr><td colspan=\"2\">\r\n                <div style=\"display:none;white-space:nowrap\">\r\n                <input type=\"file\" size=\"10\" name=\"" + SPHttpUtility.NoEncode(UploadId) + "\"/>&nbsp;<button onclick=\"WPAdder._uploadFile(event)\">" + Text("Upload") + "</button>\r\n                </div>\r\n                </td></tr>\r\n                </table>\r\n                </div>\r\n                </td>\r\n                <td class=\"ms-wpadder-spacing\"><img src=\"" + imageUrlWithRevision + "\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-itemColumn\" style=\"width:1px\">\r\n                <table class=\"ms-wpadder-itemTable\" tabindex=\"0\" " + string.Format(format2, Text("WebPartAdder_Section_Webparts")) + " accesskey=\"" + Text("WebPartAdder_NavAccessKey") + "\" onfocus=\"WPAdder._resetSearch()\" onkeydown=\"return WPAdder._handleItemKeydown(event)\" onkeypress=\"return WPAdder._handleItemKeypress(event)\" cellspacing=\"0\" cellpadding=\"0\" height=\"100%\">\r\n                <tr><td class=\"ms-wpadder-cell ms-wpadder-itemCell\">\r\n                <div class=\"ms-wpadder-items\"></div>\r\n                </td></tr>\r\n                <tr style=\"height:1px\"><td>\r\n                <table class=\"ms-wpadder-navArea\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\">\r\n                <tr>\r\n                <td class=\"ms-alignleft\" " + string.Format(format, Text("Previous")) + "><img src=\"" + contextImagesRoot + "Arr" + text2 + "I.gif\" onclick=\"WPAdder.previousPage()\" alt=\"" + Text("Previous") + "\" role=\"button\" /></td>\r\n                <td class=\"ms-alignright\" " + string.Format(format, Text("Next")) + "><img src=\"" + contextImagesRoot + "Arr" + text + "I.gif\" onclick=\"WPAdder.nextPage()\" alt=\"" + Text("Next") + "\" role=\"button\" /></td>\r\n                </tr>\r\n                </table>\r\n                </td></tr>\r\n                </table>\r\n                </td>\r\n                <td class=\"ms-wpadder-spacing\"><img src=\"" + imageUrlWithRevision + "\" alt=\"\" /></td>\r\n                <td class=\"ms-wpadder-cell ms-wpadder-descriptionColumn\">\r\n                <table cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" height=\"100%\">\r\n                <tr style=\"height:1px\"><td><div class=\"ms-wpadder-wpname\"></div></td></tr>\r\n                <tr><td class=\"\">\r\n                <div style=\"padding:0px;margin:0px;border:none;height:100%\">\r\n                <div class=\"ms-wpadder-descriptionArea\" style=\"overflow:auto\">\r\n                <div class=\"ms-WPBody\"><center>\r\n                " + Text("LoadingText") + "<br/><img src=\"" + SPHttpUtility.NoEncode(contextImagesRoot + "crperspc.gif") + "\" alt=\"\" />\r\n                </center></div>\r\n                </div>\r\n                </div>\r\n                </td></tr>\r\n                <tr style=\"height:1px\"><td class=\"ms-wpadder-zoneArea\">" + Text(htmlEscape: true, versioned: true, "WebPartAdder_AddToZone") + "<select accesskey=\"" + Text("WebPartAdder_NavAccessKey") + "\" onkeypress=\"WPAdder._handleZoneKeypress(event)\"></select>\r\n                </td></tr>\r\n                </table>\r\n                </td>\r\n                <td class=\"ms-wpadder-leftpad ms-wpadder-cell\"></td>\r\n                </tr>\r\n                <tr class=\"ms-wpadder-bottomPad\" colspan=\"7\">\r\n                <td colspan=\"7\"/>\r\n                <div class=\"ms-wpadder-buttonArea ms-wpadder-zoneArea\">\r\n                    <button style=\"width:100px\" onclick=\"WPAdder.addSelectedItemToPage();return false\">&nbsp;" + Text("WebPartAdder_Add") + "&nbsp;</button>\r\n                    <button style=\"width:100px\" onclick=\"WPAdder.hide();return false;return false\">&nbsp;" + Text("Cancel") + "&nbsp;</button>\r\n                </div></td>\r\n                </tr>\r\n                </table>");
	}

	private void RenderItems(StringBuilder scriptBuilder, StringBuilder hasher)
	{
		Dictionary<string, List<WebPartGalleryItem>> dictionary = new Dictionary<string, List<WebPartGalleryItem>>(StringComparer.CurrentCultureIgnoreCase);
		foreach (WebPartGalleryItem item in Items)
		{
			string category = GetCategory(item);
			if (!dictionary.TryGetValue(category, out var value))
			{
				value = (dictionary[category] = new List<WebPartGalleryItem>());
			}
			value.Add(item);
		}
		scriptBuilder.Append("new Array(\n");
		bool flag = false;
		string text = Text(htmlEscape: false, "WebPartAdder_ImportedWebParts");
		if (dictionary.TryGetValue(text, out var value2))
		{
			RenderCategory(scriptBuilder, text, SPUtility.ContextImagesRoot + "ofolder.gif", value2, hasher, RibbonCmdToItemId);
			dictionary.Remove(text);
			flag = true;
		}
		List<WebPartGalleryItem> list2 = Items.FindAll((WebPartGalleryItem item) => item.IsRecommended);
		if (list2.Count != 0)
		{
			if (flag)
			{
				scriptBuilder.Append(",\n");
			}
			flag = true;
			RenderCategory(scriptBuilder, Text(htmlEscape: false, "WebPartAdder_RecommendedItems"), SPUtility.ContextImagesRoot + "starfolder.gif", list2, hasher, RibbonCmdToItemId);
		}
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(1);
		dictionary2[Text(htmlEscape: false, versioned: true, "WebPartAdder_ListsAndLibraries")] = SPUtility.ContextImagesRoot + "llfolder.gif";
		List<string> list3 = new List<string>(dictionary.Keys);
		list3.Sort(StringComparer.CurrentCultureIgnoreCase);
		MoveToFront(list3, Text(htmlEscape: false, versioned: true, "WebPartAdder_ListsAndLibraries"));
		MoveToBack(list3, Text(htmlEscape: false, "WebPartAdder_UncategorizedItems"), Text(htmlEscape: false, versioned: true, "WebPartAdder_ClosedWebParts"));
		foreach (string item2 in list3)
		{
			if (flag)
			{
				scriptBuilder.Append(",\n");
			}
			flag = true;
			if (!dictionary2.TryGetValue(item2, out var value3))
			{
				value3 = SPUtility.ContextImagesRoot + "ofolder.gif";
			}
			RenderCategory(scriptBuilder, item2, value3, dictionary[item2], hasher, RibbonCmdToItemId);
		}
		scriptBuilder.Append("\n)");
	}

	private void RenderJavascript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("if ('undefined' != typeof(WPAdder) && WPAdder) { DetachEvent('resize', WPAdder._onResizeDelegate); }\n");
		stringBuilder.Append("var WPAdder;\n");
		stringBuilder.Append("var WPAdderLoading = false;\n");
		stringBuilder.Append("function WPAdderCallback" + ClientID + "(arg, handler, context){");
		stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "arg", "handler", "context", useAsync: true));
		stringBuilder.Append("; }");
		stringBuilder.Append("function loadWPAdderCallback() {\n");
		stringBuilder.Append("if (WPAdderLoading) return;\nelse WPAdderLoading = true;\n");
		stringBuilder.Append("WPAdderCallback" + ClientID);
		stringBuilder.Append("(\r\n                'categories',\r\n                function(strResult, context){\r\n                    var result = eval(strResult);\r\n                    var categories = result.categories;\r\n                    var ribbonMap = result.ribbonMap;\r\n                    var hash = result.hash;");
		stringBuilder.Append("WPAdder = new _WPAdder('" + EcmaScriptEncode(ClientID) + "',\n");
		stringBuilder.Append("categories");
		stringBuilder.Append(",\n");
		RenderZones(stringBuilder);
		stringBuilder.Append(",\nfunction(arg) { ");
		stringBuilder.Append(GetPostBackEventReference("arg"));
		stringBuilder.Append("; },\n");
		stringBuilder.Append("WPAdderCallback" + ClientID);
		stringBuilder.Append(",ribbonMap");
		stringBuilder.Append(");\n");
		string text = "WPAdder.initialize(hash, " + (AllowWebPartImport ? "true" : "false") + ");";
		if (fileWasUploaded && HasImportedItems)
		{
			text += "WPAdder.selectCategory(0);";
		}
		if (!string.IsNullOrEmpty(ErrorMessage))
		{
			text = text + "WPAdder.showError('" + EcmaScriptEncode(ErrorMessage) + "');";
		}
		stringBuilder.Append(text);
		stringBuilder.Append("if (window.RefreshCommandUI) RefreshCommandUI();\n");
		stringBuilder.Append("}, null);");
		stringBuilder.Append("}\n");
		SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WebPartAdder), "WebPartAdderInitScript", stringBuilder.ToString());
	}

	private void RenderZones(StringBuilder scriptBuilder)
	{
		scriptBuilder.Append("new Array(");
		bool flag = false;
		if (ContainsWebPartsInRichContent)
		{
			flag = true;
			scriptBuilder.Append("'");
			scriptBuilder.Append(EcmaScriptAndHtmlEncode("wpz"));
			scriptBuilder.Append("', '");
			scriptBuilder.Append(EcmaScriptAndHtmlEncode(SPResource.GetString("RichContentWebPartZone")));
			scriptBuilder.Append("', true");
		}
		if (WebPartManager.InDesignMode)
		{
			foreach (WebPartZoneBase zone in WebPartManager.Zones)
			{
				if (IsEditableZone(zone))
				{
					if (flag)
					{
						scriptBuilder.Append(", ");
					}
					else
					{
						flag = true;
					}
					scriptBuilder.Append("'");
					scriptBuilder.Append(EcmaScriptAndHtmlEncode(zone.ID));
					scriptBuilder.Append("', '");
					scriptBuilder.Append(EcmaScriptAndHtmlEncode(zone.DisplayTitle));
					scriptBuilder.Append("', false");
				}
			}
		}
		scriptBuilder.Append(")");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICallbackEventHandler.GetCallbackResult()
	{
		string result = string.Empty;
		if (callbackArgument == "categories")
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			StringBuilder stringBuilder2 = new StringBuilder(2048);
			RenderItems(stringBuilder2, stringBuilder);
			string str = stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
			StringBuilder stringBuilder3 = new StringBuilder(2048);
			stringBuilder3.Append("({hash:'");
			stringBuilder3.Append(EcmaScriptEncode(str));
			stringBuilder3.Append("',categories:");
			stringBuilder3.Append(stringBuilder2.ToString());
			stringBuilder3.Append(",ribbonMap:");
			RenderRibbonMap(stringBuilder3);
			stringBuilder3.Append("})");
			result = stringBuilder3.ToString();
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		callbackArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == null || !eventArgument.StartsWith("addItem&", StringComparison.Ordinal))
		{
			return;
		}
		string[] array = SplitEventArguments(eventArgument);
		if (array.Length != 4 && array.Length != 5)
		{
			return;
		}
		string text = "";
		if (array.Length == 5 && SPUtility.IsGuid(array[4]))
		{
			text = Utility.StorageKeyToID(new Guid(array[4]));
			if (WebPartManager.WebParts[text] != null)
			{
				text = null;
			}
		}
		WebPartZoneBase webPartZoneBase = WebPartManager.Zones[array[1]];
		if (webPartZoneBase == null)
		{
			return;
		}
		if (!int.TryParse(array[2], out var result))
		{
			result = 0;
		}
		if (result < 0)
		{
			result = 0;
		}
		result = WebPartManager.DetermineZoneIndexFromDroppedPartLocation(result, webPartZoneBase.ID);
		WebPartGalleryItem item = GetItem(array[3]);
		if (item == null)
		{
			return;
		}
		Exception ex = null;
		try
		{
			item.WebPartContent = SPRequestParameterUtility.GetValue<string>(Page.Request, ClientID + "_wpVal", SPRequestParameterSource.Form);
			item.Source.AddItemToPage(webPartZoneBase, result, item, text);
			if (item.Source.InvalidateAfterAdd)
			{
				InvalidateItemsFromSource(item.Source);
			}
		}
		catch (FileNotFoundException ex2)
		{
			ErrorMessage = Text("WebPartAdder_ItemRemoved");
			ex = ex2;
		}
		catch (Exception ex3)
		{
			ErrorMessage = SPUtility.GetErrorMessageFromException(ex3, renderForEdit: false, Text("WebPartAdder_ItemCannotBeAdded"), out var _);
			ex = ex3;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(1953198445u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, false, "WebPartAdder_ItemCannotBeAddedULS", GetErrorTitle(item), ex));
			if (Page != null)
			{
				string script = "alert(\"" + EcmaScriptEncode(ErrorMessage) + "\");";
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "PopUp", script);
			}
		}
	}

	private static string EcmaScriptEncode(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		return SPHttpUtility.EcmaScriptStringLiteralEncode(str);
	}

	private static string EcmaScriptAndHtmlEncode(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		return SPHttpUtility.HtmlEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(str));
	}

	private static string GetCategory(WebPartGalleryItem item)
	{
		string category = item.Category;
		if (!string.IsNullOrEmpty(category))
		{
			return category;
		}
		return Text(htmlEscape: false, "WebPartAdder_UncategorizedItems");
	}

	private static string GetDescription(WebPartGalleryItem item)
	{
		string description = item.Description;
		if (!string.IsNullOrEmpty(description))
		{
			return description;
		}
		return string.Empty;
	}

	private static string GetIconUrl(WebPartGalleryItem item)
	{
		string iconUrl = item.IconUrl;
		if (!string.IsNullOrEmpty(iconUrl))
		{
			return iconUrl;
		}
		return SPUtility.ContextImagesRoot + "webpart.gif";
	}

	private static string GetErrorTitle(WebPartGalleryItem item)
	{
		return "[" + GetCategory(item) + "] " + GetTitle(item);
	}

	private static WebPartGalleryItem[] GetItems(WebPartGallerySource source)
	{
		WebPartGalleryItem[] array = null;
		try
		{
			array = source.GetItems();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1953198446u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", Text(false, true, "WebPartAdder_ItemRetrievalError", source.GetType().FullName, ex));
		}
		if (array != null)
		{
			return array;
		}
		return new WebPartGalleryItem[0];
	}

	private static string GetTitle(WebPartGalleryItem item)
	{
		string title = item.Title;
		if (!string.IsNullOrEmpty(title))
		{
			return title;
		}
		return Text(htmlEscape: false, "Untitled");
	}

	private static bool IsWebPartXml(string str)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(str)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (string.Equals(xmlDocument.DocumentElement.LocalName, "WebPart", StringComparison.Ordinal) && string.Equals(xmlDocument.DocumentElement.NamespaceURI, "http://schemas.microsoft.com/WebPart/v2", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (string.Equals(xmlDocument.DocumentElement.LocalName, "webParts", StringComparison.Ordinal))
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
				if (xmlDocument.DocumentElement.SelectSingleNode("wp:webPart", xmlNamespaceManager) != null)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool IsEditableZone(WebPartZoneBase zone)
	{
		WebPartZone webPartZone = zone as WebPartZone;
		if (zone.Enabled && zone.Visible && zone.AllowLayoutChange)
		{
			if (webPartZone != null && (!webPartZone.AllowCustomization || !WebPartManager.CustomizationMode))
			{
				if (webPartZone.AllowPersonalization)
				{
					return WebPartManager.PersonalizationMode;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static void MoveToFront(List<string> list, string item)
	{
		int num = list.IndexOf(item);
		if (num > 0)
		{
			list.RemoveAt(num);
			list.Insert(0, item);
		}
	}

	private static void MoveToBack(List<string> list, params string[] items)
	{
		foreach (string item in items)
		{
			int num = list.IndexOf(item);
			if (num != -1 && num < list.Count - 1)
			{
				list.RemoveAt(num);
				list.Add(item);
			}
		}
	}

	private static string JoinIds(string sourceId, string itemId)
	{
		return SPHttpUtility.UrlKeyValueEncode(sourceId) + "=" + SPHttpUtility.UrlKeyValueEncode(itemId);
	}

	private static bool SplitId(string compositeId, out string sourceId, out string itemId)
	{
		int num = compositeId.IndexOf('=');
		if (num == -1)
		{
			sourceId = (itemId = null);
		}
		else
		{
			sourceId = SPHttpUtility.UrlKeyValueDecode(compositeId.Substring(0, num));
			itemId = SPHttpUtility.UrlKeyValueDecode(compositeId.Substring(num + 1));
		}
		return sourceId != null;
	}

	private static void RenderCategory(StringBuilder scriptBuilder, string category, string icon, IEnumerable<WebPartGalleryItem> items, StringBuilder hasher, List<string> RibbonCmdToItemId)
	{
		scriptBuilder.Append("  new _WPAdder_category('");
		scriptBuilder.Append(EcmaScriptAndHtmlEncode(category));
		scriptBuilder.Append("', '");
		scriptBuilder.Append(EcmaScriptEncode(icon));
		scriptBuilder.Append("', new Array(\n");
		int num = 0;
		bool flag = false;
		foreach (WebPartGalleryItem item in items)
		{
			if (flag)
			{
				scriptBuilder.Append(",\n");
			}
			else
			{
				flag = true;
			}
			scriptBuilder.Append("    new _WPAdder_item('");
			string text = EcmaScriptEncode(JoinIds(item.Source.Id, item.Id));
			scriptBuilder.Append(text);
			scriptBuilder.Append("', '");
			scriptBuilder.Append(EcmaScriptAndHtmlEncode(GetTitle(item)));
			scriptBuilder.Append("', '");
			scriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(GetDescription(item), allowHtmlTags: false)));
			scriptBuilder.Append("', '");
			scriptBuilder.Append(EcmaScriptEncode(GetIconUrl(item)));
			if (!string.IsNullOrEmpty(item.RibbonCommand))
			{
				RibbonCmdToItemId.Add(item.RibbonCommand);
				RibbonCmdToItemId.Add(text);
			}
			if (string.IsNullOrEmpty(item.OnClientAdd))
			{
				scriptBuilder.Append("', null");
			}
			else
			{
				scriptBuilder.Append("', '");
				scriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(item.OnClientAdd));
				scriptBuilder.Append("'");
			}
			scriptBuilder.Append(", '");
			scriptBuilder.Append(item.V3PickerKey);
			if (string.IsNullOrEmpty(item.ListTemplate))
			{
				scriptBuilder.Append("', null");
			}
			else
			{
				scriptBuilder.Append("', '");
				scriptBuilder.Append(item.ListTemplate);
				scriptBuilder.Append("'");
			}
			scriptBuilder.Append(")");
			hasher.Append(GetTitle(item));
			num++;
		}
		scriptBuilder.Append("))");
		hasher.Append(num.ToString(CultureInfo.InvariantCulture));
	}

	private static string[] SplitEventArguments(string eventArgument)
	{
		string[] array = eventArgument.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = SPHttpUtility.UrlKeyValueDecode(array[i]);
		}
		return array;
	}

	private static string Text(string stringId)
	{
		return Text(htmlEscape: true, stringId);
	}

	private static string Text(bool htmlEscape, string stringId)
	{
		return Text(htmlEscape, versioned: false, stringId);
	}

	private static string Text(bool htmlEscape, bool versioned, string stringId)
	{
		string text = ((!versioned) ? WebPartPageResource.GetString(stringId, null) : WebPartPageResource.GetVersionedString15(stringId, null));
		if (!htmlEscape)
		{
			return text;
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	private static string Text(bool htmlEscape, bool version, string formatStringId, params object[] args)
	{
		string text = Text(htmlEscape: false, version, formatStringId);
		if (text != null)
		{
			string text2 = string.Format(CultureInfo.CurrentCulture, text, args);
			if (!htmlEscape)
			{
				return text2;
			}
			return SPHttpUtility.HtmlEncode(text2);
		}
		return null;
	}
}
