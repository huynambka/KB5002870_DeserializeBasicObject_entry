using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class CmsDataFormWebPart : DataFormWebPart, IDesignTimeHtmlProvider
{
	internal struct CachedCustomizedXsl
	{
		public byte[] customizedXsl;

		public string hashKey;

		public CachedCustomizedXsl(byte[] customizedXsl, string hashKey)
		{
			this.customizedXsl = customizedXsl;
			this.hashKey = hashKey;
		}
	}

	public const string XslNamespace = "http://www.w3.org/1999/XSL/Transform";

	public const string NameAttrib = "name";

	public const string CmsDfwpCacheKey = "CMSDFWP_CACHE_KEY";

	public const string CmsDfwpCacheValue = "CMSDFWP_CACHE_VALUE";

	public const string AlignmentXsltArgument = "Alignment";

	internal const string EffectiveDeviceChannel = "EffectiveDeviceChannel";

	private string mainXslLink = "";

	private string headerXslLink = "";

	private string itemXslLink = "";

	private string defaultSiteRelativeMainXslLink = "";

	private string defaultSiteRelativeHeaderXslLink = "";

	private string defaultSiteRelativeItemXslLink = "";

	private Dictionary<string, Tuple<string, DateTime, byte>> xslFiles;

	private static ReaderWriterLock fileHashLock = new ReaderWriterLock();

	private string safeXslLocation = (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/");

	private string encodedSafeXslLocation = SPHttpUtility.UrlPathEncode((string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/"), false);

	private bool hasUnsafeXsl;

	private bool? isGhostedAndShared;

	private string customizedXslHashKey;

	protected virtual string DefaultSampleData
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Empty;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[RequiresDesignerPermission(false)]
	[WebBrowsable(false)]
	public override string Xsl
	{
		get
		{
			return ((DataFormWebPart)this).Xsl;
		}
		set
		{
			((DataFormWebPart)this).Xsl = value;
		}
	}

	[Category("PublishingXslStyleSheets")]
	[DefaultValue("")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string MainXslLink
	{
		get
		{
			return mainXslLink;
		}
		set
		{
			VerifyXslInSafeLocation(value);
			mainXslLink = value;
			SetXSLLink();
		}
	}

	[Category("PublishingXslStyleSheets")]
	[DefaultValue("")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string HeaderXslLink
	{
		get
		{
			return headerXslLink;
		}
		set
		{
			VerifyXslInSafeLocation(value);
			headerXslLink = value;
			SetXSLLink();
		}
	}

	[Category("PublishingXslStyleSheets")]
	[DefaultValue("")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ItemXslLink
	{
		get
		{
			return itemXslLink;
		}
		set
		{
			VerifyXslInSafeLocation(value);
			itemXslLink = value;
			SetXSLLink();
		}
	}

	public override bool AllowXSLTEditing
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private static string CssFile
	{
		get
		{
			string text = ((SPContext.Current.Web.UIVersion < 15) ? "controls.css" : "controls15.css");
			if (SPContext.Current.Web.Site.Features[FeatureIds.PublishingLayouts] == null)
			{
				return text;
			}
			return GetStyleLibraryCssPath(text);
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[SuppressPoundPercentUnsafeRef(new string[] { "2BE36DA2-D0DE-4623-B335-3BB7E1F5B9CF" })]
	public string ServerRelativeMainXslLink
	{
		get
		{
			if (!string.IsNullOrEmpty(mainXslLink))
			{
				return mainXslLink;
			}
			if (!string.IsNullOrEmpty(defaultSiteRelativeMainXslLink) && SPContext.Current != null)
			{
				return CommonUtilities.MakeServerRelativeUrl(defaultSiteRelativeMainXslLink);
			}
			return string.Empty;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string ServerRelativeHeaderXslLink
	{
		get
		{
			if (!string.IsNullOrEmpty(headerXslLink))
			{
				return headerXslLink;
			}
			if (!string.IsNullOrEmpty(defaultSiteRelativeHeaderXslLink) && SPContext.Current != null)
			{
				return CommonUtilities.MakeServerRelativeUrl(defaultSiteRelativeHeaderXslLink);
			}
			return string.Empty;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string ServerRelativeItemXslLink
	{
		get
		{
			if (!string.IsNullOrEmpty(itemXslLink))
			{
				return itemXslLink;
			}
			if (!string.IsNullOrEmpty(defaultSiteRelativeItemXslLink) && SPContext.Current != null)
			{
				return CommonUtilities.MakeServerRelativeUrl(defaultSiteRelativeItemXslLink);
			}
			return string.Empty;
		}
	}

	public override bool IsGhosted
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CBQKnownXsl))
			{
				return !isUsingCustomizedXslFiles();
			}
			if (!isGhostedAndShared.HasValue)
			{
				isGhostedAndShared = IsGhostedAndShared(ServerRelativeHeaderXslLink) && IsGhostedAndShared(ServerRelativeMainXslLink) && IsGhostedAndShared(ServerRelativeItemXslLink);
			}
			return isGhostedAndShared.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetDesignTimeHtml()
	{
		if (((DataFormWebPart)this).AllowXSLTEditing)
		{
			return ((DataFormWebPart)this).GetDesignTimeHtml();
		}
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((Control)(object)this).RenderControl(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	protected CmsDataFormWebPart(string defaultMainXsl, string defaultHeaderXsl, string defaultItemXsl)
	{
		defaultSiteRelativeMainXslLink = defaultMainXsl;
		defaultSiteRelativeHeaderXslLink = defaultHeaderXsl;
		defaultSiteRelativeItemXslLink = defaultItemXsl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		if (string.IsNullOrEmpty(((DataFormWebPart)this).SampleData))
		{
			((DataFormWebPart)this).SampleData = DefaultSampleData;
		}
		if (!string.IsNullOrEmpty(((DataFormWebPart)this).DataSourcesString))
		{
			((DataFormWebPart)this).DataSourcesString = string.Empty;
		}
		SetXSLLink();
	}

	protected override Dictionary<string, Tuple<string, DateTime, byte>> GetKnownXsl()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CBQKnownXsl) && xslFiles == null)
		{
			Dictionary<string, Tuple<string, DateTime, byte>> dictionary = new Dictionary<string, Tuple<string, DateTime, byte>>();
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				dictionary["SiteUrl"] = new Tuple<string, DateTime, byte>(SPContext.Current.Site.Url, DateTime.UtcNow, 0);
			}
			if (!string.IsNullOrEmpty(ServerRelativeMainXslLink))
			{
				dictionary[HttpUtility.UrlPathEncode(ServerRelativeMainXslLink)] = GetXslContents(ServerRelativeMainXslLink);
			}
			if (!string.IsNullOrEmpty(ServerRelativeItemXslLink))
			{
				dictionary[HttpUtility.UrlPathEncode(ServerRelativeItemXslLink)] = GetXslContents(ServerRelativeItemXslLink);
			}
			if (!string.IsNullOrEmpty(ServerRelativeHeaderXslLink))
			{
				dictionary[HttpUtility.UrlPathEncode(ServerRelativeHeaderXslLink)] = GetXslContents(ServerRelativeHeaderXslLink);
			}
			xslFiles = dictionary;
		}
		return xslFiles;
	}

	private static Tuple<string, DateTime, byte> GetXslContents(string url)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected I4, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected I4, but got Unknown
		string item = string.Empty;
		DateTime item2 = DateTime.UtcNow;
		byte item3 = 0;
		SPFile file = SPContext.Current.Site.RootWeb.GetFile(url);
		if (file != null && file.Exists)
		{
			StreamReader streamReader = new StreamReader(file.OpenBinaryStream());
			item = streamReader.ReadToEnd();
			streamReader.Close();
			if (file.Item != null && ((SPItem)file.Item)["Modified"] is DateTime)
			{
				item2 = (DateTime)((SPItem)file.Item)["Modified"];
				item3 = (byte)(int)file.Item.Level;
			}
			else
			{
				item2 = file.TimeLastModified;
				item3 = (byte)(int)file.Level;
			}
		}
		return new Tuple<string, DateTime, byte>(item, item2, item3);
	}

	private static string GetStyleLibraryCssPath(string cssFileName)
	{
		return (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/~language/Themable/Core Styles/" + cssFileName);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		CssRegistration.Register(CssFile);
		((DataFormWebPart)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CssRegistration val = new CssRegistration();
		val.Name = CssFile;
		((Control)(object)this).Controls.Add((Control)(object)val);
		if (hasUnsafeXsl)
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<div><span>{0}</span></div>", new object[1] { Resources.GetString("CmsWebPartXslUnsafeLocation") }));
		}
		else
		{
			((BaseXsltDataWebPart)this).Render(writer);
		}
	}

	internal bool IsDesignTime()
	{
		if (!((Control)this).DesignMode)
		{
			if (SPContext.Current != null)
			{
				return SPContext.Current.IsDesignTime;
			}
			return false;
		}
		return true;
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		if (IsDesignTime())
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(((DataFormWebPart)this).SampleData)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument.CreateNavigator();
		}
		return ((DataFormWebPart)this).GetXPathNavigator(viewPath);
	}

	protected override bool PopulateFileHashDetails(Hashtable fileHashTable)
	{
		bool flag = true;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		Hashtable hashtable = new Hashtable();
		ULS.SendTraceTag(6431373u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsDataFormWebPart.PopulateFileHashDetails: Acquiring reader lock (Reader locked: {0}, Writer locked: {1})...", fileHashLock.IsReaderLockHeld, fileHashLock.IsWriterLockHeld);
		fileHashLock.AcquireReaderLock(-1);
		ULS.SendTraceTag(6431374u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsDataFormWebPart.PopulateFileHashDetails: Reader lock acquired.");
		try
		{
			IDictionaryEnumerator enumerator = fileHashTable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string text = (string)enumerator.Key;
				if (text == null)
				{
					flag = false;
					break;
				}
				Pair fileStamp = GetFileStamp(managerForContextSite, text);
				ULS.SendTraceTag(6431375u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsDataFormWebPart.PopulateFileHashDetails: Read {0} file.", text);
				if (fileStamp != null)
				{
					hashtable[text] = fileStamp;
				}
				else
				{
					flag = false;
				}
			}
		}
		finally
		{
			fileHashLock.ReleaseReaderLock();
			ULS.SendTraceTag(6431376u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsDataFormWebPart.PopulateFileHashDetails: Reader lock released.");
		}
		if (flag)
		{
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Pair pair = fileHashTable[enumerator.Key] as Pair;
				Pair pair2 = enumerator.Value as Pair;
				if (pair == null || (DateTime)pair.First != (DateTime)pair2.First || (byte)pair.Second != (byte)pair2.Second)
				{
					fileHashLock.AcquireWriterLock(-1);
					try
					{
						fileHashTable[enumerator.Key] = enumerator.Value;
					}
					finally
					{
						fileHashLock.ReleaseWriterLock();
					}
				}
			}
		}
		ULS.SendTraceTag(6431377u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsDataFormWebPart.PopulateFileHashDetails: Returning...");
		return flag;
	}

	private static Pair GetFileStamp(ICacheManager cacheManager, string absoluteUri)
	{
		Uri uri = new Uri(absoluteUri);
		string absolutePath = uri.AbsolutePath;
		ICachedListItem cachedListItem = cacheManager.ObjectFactory.CreateListItemFromUrl(absolutePath, SPContext.Current.Web);
		if (cachedListItem == null)
		{
			return null;
		}
		DateTime dateTime = (DateTime)cachedListItem["Modified"];
		return new Pair(y: (byte)(cachedListItem.IsMajorVersion ? 1 : ((!cachedListItem.IsCheckedOutVersion) ? 2 : byte.MaxValue)), x: dateTime);
	}

	private void SetXSLLink()
	{
		xslFiles = null;
		((DataFormWebPart)this).XslLink = "";
		string text = "";
		text += "<xsl:stylesheet xmlns:x=\"http://www.w3.org/2001/XMLSchema\"";
		text += " version=\"1.0\"";
		text += " xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"";
		text += " xmlns:cmswrt=\"http://schemas.microsoft.com/WebPart/v3/Publishing/runtime\"";
		text += " exclude-result-prefixes=\"xsl cmswrt x\"";
		text += " >";
		if (SPContext.Current != null)
		{
			string serverRelativeHeaderXslLink = ServerRelativeHeaderXslLink;
			if (!string.IsNullOrEmpty(serverRelativeHeaderXslLink))
			{
				text = text + " <xsl:import href=\"" + MakeSiteRelativeUrl(serverRelativeHeaderXslLink) + "\" />";
			}
			string serverRelativeItemXslLink = ServerRelativeItemXslLink;
			if (!string.IsNullOrEmpty(serverRelativeItemXslLink))
			{
				text = text + " <xsl:import href=\"" + MakeSiteRelativeUrl(serverRelativeItemXslLink) + "\" />";
			}
			string serverRelativeMainXslLink = ServerRelativeMainXslLink;
			if (!string.IsNullOrEmpty(serverRelativeMainXslLink))
			{
				text = text + " <xsl:import href=\"" + MakeSiteRelativeUrl(serverRelativeMainXslLink) + "\" />";
			}
		}
		text += " </xsl:stylesheet>";
		((DataFormWebPart)this).Xsl = text;
		customizedXslHashKey = null;
	}

	private void VerifyXslInSafeLocation(string linkUrl)
	{
		if (!string.IsNullOrEmpty(linkUrl) && !linkUrl.StartsWith(safeXslLocation, StringComparison.OrdinalIgnoreCase) && !linkUrl.StartsWith(encodedSafeXslLocation, StringComparison.OrdinalIgnoreCase))
		{
			bool flag = SPContext.Current != null && SPContext.Current.Site != null && (SPPersistedObject)(object)SPContext.Current.Site.WebApplication != (SPPersistedObject)null && SPContext.Current.Site.WebApplication.AllowContributorsToEditScriptableParts;
			hasUnsafeXsl = !flag;
		}
	}

	private static bool IsGhostedAndShared(string relativeUrl)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedListItem cachedListItem = managerForContextSite.ObjectFactory.CreateListItemFromUrl(relativeUrl, SPContext.Current.Web);
		if (cachedListItem != null)
		{
			if ((int)cachedListItem.FileCustomizedPageStatus == 1)
			{
				if ((int)cachedListItem.FileLockType != 1)
				{
					return (int)cachedListItem.FileLockType == 2;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	protected bool isUsingCustomizedXslFiles()
	{
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		if (checkXSLFileIsCustomized(managerForContextSite, rootWeb, MainXslLink, ServerRelativeMainXslLink))
		{
			return true;
		}
		if (checkXSLFileIsCustomized(managerForContextSite, rootWeb, ItemXslLink, ServerRelativeItemXslLink))
		{
			return true;
		}
		if (checkXSLFileIsCustomized(managerForContextSite, rootWeb, HeaderXslLink, ServerRelativeHeaderXslLink))
		{
			return true;
		}
		return false;
	}

	private static bool checkXSLFileIsCustomized(ICacheManager cacheManager, SPWeb web, string fileLink, string defaultFileLink)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(fileLink))
		{
			SPUserEngagement.WriteLog("CmsDfwp_CustomXslLinkUsed", (Dictionary<string, object>)null);
			return true;
		}
		if (!string.IsNullOrEmpty(defaultFileLink))
		{
			SPMonitoredScope val = new SPMonitoredScope($"ContentByQueryWebPart.checkXSLFileIsCustomized: Processing XSL file: {fileLink}, with url: {defaultFileLink}", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ICachedListItem cachedListItem = cacheManager.ObjectFactory.CreateListItemFromUrl(defaultFileLink, web);
				if (cachedListItem != null)
				{
					string fileUIVersionLabel = cachedListItem.FileUIVersionLabel;
					bool flag = !fileUIVersionLabel.Equals("1.0", StringComparison.OrdinalIgnoreCase);
					if (flag)
					{
						SPUserEngagement.WriteLog("CmsDfwp_CustomizedXslUsed", (Dictionary<string, object>)null);
					}
					return flag;
				}
				return false;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return false;
	}

	private string GetCustomizedKey()
	{
		if (customizedXslHashKey == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			GenerateKeyForFile(managerForContextSite, stringBuilder, ServerRelativeHeaderXslLink);
			GenerateKeyForFile(managerForContextSite, stringBuilder, ServerRelativeItemXslLink);
			GenerateKeyForFile(managerForContextSite, stringBuilder, ServerRelativeMainXslLink);
			customizedXslHashKey = stringBuilder.ToString();
		}
		return customizedXslHashKey;
	}

	private static void GenerateKeyForFile(ICacheManager cacheManager, StringBuilder key, string serverRelativeLink)
	{
		if (!string.IsNullOrEmpty(serverRelativeLink))
		{
			SPSite site = SPContext.GetContext(HttpContext.Current).Site;
			string text = site.Url;
			if (!site.ServerRelativeUrl.Equals("/", StringComparison.Ordinal))
			{
				text = site.Url.Substring(0, site.Url.IndexOf(site.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase));
			}
			string text2 = SPUrlUtility.CombineUrl(text, serverRelativeLink);
			Pair fileStamp = GetFileStamp(cacheManager, text2);
			key.Append(text2);
			if (fileStamp != null)
			{
				key.Append(fileStamp.First);
				key.Append(fileStamp.Second);
			}
		}
	}

	public override void FetchCustomizedXsl(out byte[] customizedXsl, out string hashKey)
	{
		object obj = HttpContext.Current.Cache.Get(GetCustomizedKey());
		if (obj != null)
		{
			CachedCustomizedXsl cachedCustomizedXsl = (CachedCustomizedXsl)obj;
			customizedXsl = cachedCustomizedXsl.customizedXsl;
			hashKey = cachedCustomizedXsl.hashKey;
		}
		else
		{
			customizedXsl = null;
			hashKey = string.Empty;
		}
	}

	public override void SaveCustomizedXsl(byte[] customizedXsl, string hashKey)
	{
		SaveToCache(GetCustomizedKey(), new CachedCustomizedXsl(customizedXsl, hashKey), ((DataFormWebPart)this).CacheXslTimeOut);
	}

	public static XmlDocument GetXslFile(string templateFileUrl)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument xmlDocument = new XmlDocument();
		string fileAsString;
		try
		{
			SPWeb rootWeb = SPContext.GetContext(HttpContext.Current).Web.Site.RootWeb;
			fileAsString = rootWeb.GetFileAsString(templateFileUrl);
		}
		catch (FileNotFoundException ex)
		{
			throw new WebPartPageUserException(Resources.GetFormattedString("CmsWebPartXslFileNotFound", ex.Message));
		}
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(fileAsString));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

	public void PopulateHeaderDropDown(DropDownList ddl, string selectedValue)
	{
		string serverRelativeHeaderXslLink = ServerRelativeHeaderXslLink;
		PopulateDropDown(ddl, selectedValue, serverRelativeHeaderXslLink, "HeaderStyle");
	}

	public void PopulateItemDropDown(DropDownList ddl, string selectedValue)
	{
		string serverRelativeItemXslLink = ServerRelativeItemXslLink;
		PopulateDropDown(ddl, selectedValue, serverRelativeItemXslLink, "ItemStyle");
	}

	private static void PopulateDropDown(DropDownList ddl, string selectedValue, string xslUrl, string resourcePrefix)
	{
		ddl.Items.Clear();
		XmlDocument xslFile = GetXslFile(xslUrl);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xslFile.NameTable);
		xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
		XmlNodeList xmlNodeList = xslFile.DocumentElement.SelectNodes("/xsl:stylesheet/xsl:template", xmlNamespaceManager);
		int count = xmlNodeList.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			XmlNode namedItem = xmlNodeList[i].Attributes.GetNamedItem("name");
			if (namedItem == null)
			{
				continue;
			}
			string value = namedItem.Value;
			if (!value.Equals("node-template", StringComparison.Ordinal) && (!value.Equals("VerticalDescriptions", StringComparison.Ordinal) || SPContext.Current.Site.CompatibilityLevel != 15))
			{
				string text = Resources.GetString(resourcePrefix + value);
				if (string.IsNullOrEmpty(text))
				{
					text = value;
				}
				ListItem listItem = new ListItem(text, value);
				if (string.Compare(value, selectedValue, StringComparison.Ordinal) == 0)
				{
					listItem.Selected = true;
				}
				if (string.Compare(value, "HiddenSlots", StringComparison.Ordinal) != 0)
				{
					ddl.Items.Add(listItem);
				}
			}
		}
	}

	private static string MakeSiteRelativeUrl(string xslServerRelativeUrl)
	{
		SPSite site = SPContext.Current.Site;
		string serverRelativeUrl = site.ServerRelativeUrl;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("http://localhost");
		stringBuilder.Append(serverRelativeUrl);
		if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			stringBuilder.Append("/");
		}
		Uri uri = new Uri(stringBuilder.ToString(), UriKind.Absolute);
		Uri uri2 = new Uri("http://localhost" + xslServerRelativeUrl, UriKind.Absolute);
		Uri uri3 = uri.MakeRelativeUri(uri2);
		string text = uri3.ToString();
		if (!text.StartsWith("/", StringComparison.Ordinal))
		{
			text = text.Insert(0, "/");
		}
		return HttpEncodingUtility.UrlPathDecode(text);
	}

	protected static string GetDisplayName(ListControl ddl, string templateName)
	{
		string result = string.Empty;
		if (ddl != null)
		{
			ListItem listItem = ddl.Items.FindByValue(templateName);
			if (listItem != null)
			{
				result = listItem.Text;
			}
		}
		return result;
	}

	protected static string GetTemplateName(ListControl ddl, string displayName)
	{
		string result = string.Empty;
		if (ddl != null)
		{
			ListItem listItem = ddl.Items.FindByText(displayName);
			if (listItem != null)
			{
				result = listItem.Value;
			}
		}
		return result;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.AddParameter("Alignment", string.Empty, (object)SPResource.GetString("AlignLeft", new object[0]).ToLower(CultureInfo.CurrentCulture));
		if (SPContext.Current.Site != null && SPContext.Current.Site.CompatibilityLevel >= 15 && PublishingInformationControl.IncludeEffectiveMobileChannel)
		{
			argList.AddParameter("EffectiveDeviceChannel", string.Empty, (object)DeviceChannel.GetEffectiveDeviceChannelSafely());
		}
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldConsumeParameters()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldProvideRows()
	{
		return false;
	}

	public static HtmlGenericControl CreateToolPartToggleSwitch(Control toolPart, string expandToolTip, string collapseToolTip, string displayText, string id, string helpTopic, bool removeUserSectionTitleBorder)
	{
		Table containerControl;
		return CreateToolPartToggleSwitch(toolPart, expandToolTip, collapseToolTip, displayText, id, helpTopic, removeUserSectionTitleBorder, out containerControl);
	}

	internal static HtmlGenericControl CreateToolPartToggleSwitch(Control toolPart, string expandToolTip, string collapseToolTip, string displayText, string id, string helpTopic, bool removeUserSectionTitleBorder, out Table containerControl)
	{
		CommonUtilities.ConfirmNotNull(toolPart, "toolPart");
		CommonUtilities.ConfirmNotNull(toolPart.Controls, "toolPart.Controls");
		CommonUtilities.ConfirmNotNull(toolPart.Page, "toolPart.Page");
		CommonUtilities.ConfirmNotNull(toolPart.Page.ClientScript, "toolPart.Page.ClientScript");
		Table table = new Table();
		table.CellSpacing = 0;
		table.CellPadding = 0;
		table.Style.Add(HtmlTextWriterStyle.Width, "100%");
		toolPart.Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Controls.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Controls.Add(tableCell);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.ID = id;
		toolPart.Controls.Add(htmlGenericControl);
		HyperLink hyperLink = new HyperLink();
		hyperLink.ID = id + "_IMAGEANCHOR";
		hyperLink.Attributes.Add("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event);");
		hyperLink.Attributes.Add("TabIndex", "0");
		hyperLink.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		Image image = new Image();
		image.ID = id + "_IMAGE";
		HyperLink hyperLink2 = new HyperLink();
		hyperLink2.Attributes.Add("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event);");
		hyperLink2.Attributes.Add("TabIndex", "-1");
		hyperLink2.ID = id + "_ANCHOR";
		hyperLink2.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		hyperLink2.Text = SPHttpUtility.HtmlEncode(" \u00a0" + displayText);
		Table table2 = new Table();
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		table2.Width = Unit.Percentage(100.0);
		table2.CellSpacing = 0;
		table2.CellPadding = 0;
		tableCell.Controls.Add(table2);
		table2.Controls.Add(tableRow2);
		tableRow2.Controls.Add(tableCell2);
		tableRow2.Controls.Add(tableCell3);
		HtmlGenericControl userSectionTitleDiv = new HtmlGenericControl("div");
		FixUserSectionTitleDivStyle(ref userSectionTitleDiv, removeUserSectionTitleBorder);
		tableCell2.Controls.Add(userSectionTitleDiv);
		userSectionTitleDiv.Controls.Add(hyperLink);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		hyperLink.Controls.Add(image);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		userSectionTitleDiv.Controls.Add(hyperLink2);
		if (!string.IsNullOrEmpty(helpTopic))
		{
			HtmlGenericControl userSectionTitleDiv2 = new HtmlGenericControl("div");
			FixUserSectionTitleDivStyle(ref userSectionTitleDiv2, removeUserSectionTitleBorder);
			tableCell3.Controls.Add(userSectionTitleDiv2);
			if (string.Compare(SPResource.GetString("AlignRight", new object[0]), "Right", StringComparison.OrdinalIgnoreCase) == 0)
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Left;
			}
			HyperLink hyperLink3 = new HyperLink();
			hyperLink3.NavigateUrl = "javascript:HelpWindowKey('" + helpTopic + "');";
			hyperLink3.Text = SPHttpUtility.NoEncode(Resources.GetString("MultiPagesHelpLinkText"));
			userSectionTitleDiv2.Controls.Add(hyperLink3);
		}
		hyperLink.Attributes.Add("name", hyperLink.ClientID);
		image.Attributes.Add("name", image.ClientID);
		string text = string.Format(CultureInfo.InvariantCulture, "function mso_onclick{0}() {{ MSOTlPn_ToggleDisplay('{1}', '{2}', '{3}', '{4}', '{5}', '{6}'); }}", id, SPHttpUtility.EcmaScriptStringLiteralEncode(htmlGenericControl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(image.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink2.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(expandToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(collapseToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink.ClientID));
		SPPageContentManager.RegisterClientScriptBlock(toolPart.Page, typeof(CmsDataFormWebPart), "mso_onclick" + id, text);
		hyperLink.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("title", expandToolTip);
		image.Attributes.Add("alt", expandToolTip);
		image.ImageUrl = "/_layouts/images/TPMax2.gif";
		htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "none");
		containerControl = table;
		return htmlGenericControl;
	}

	internal static bool ApplyToolPartToggleSwitchStateField(Control sectionContainerControl, string id, bool expandByDefault)
	{
		if (sectionContainerControl == null || sectionContainerControl.Page == null)
		{
			return false;
		}
		string text = sectionContainerControl.Page.Request.Form[sectionContainerControl.ClientID + "_STATEFIELD"];
		if ("1" == text || (expandByDefault && string.IsNullOrEmpty(text)))
		{
			text = "1";
			string text2 = string.Format(CultureInfo.InvariantCulture, "if(null != document.getElementById('{0}')) {{ mso_onclick{1}(); }}", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(sectionContainerControl.ClientID),
				id
			});
			SPPageContentManager.RegisterStartupScript(sectionContainerControl.Page, typeof(ContentByQueryToolPart), "stateFieldClick" + id, text2);
		}
		SPPageContentManager.RegisterHiddenField(sectionContainerControl.Page, sectionContainerControl.ClientID + "_STATEFIELD", text);
		return "1" == text;
	}

	private static void FixUserSectionTitleDivStyle(ref HtmlGenericControl userSectionTitleDiv, bool removeBorder)
	{
		if (userSectionTitleDiv != null)
		{
			userSectionTitleDiv.Attributes.Add("class", "UserSectionTitle");
			userSectionTitleDiv.Style.Add(HtmlTextWriterStyle.BackgroundColor, "transparent");
			if (removeBorder)
			{
				userSectionTitleDiv.Style.Add(HtmlTextWriterStyle.BorderStyle, "none");
			}
		}
	}

	protected override object DfwpCacheRead(Storage storage, string key, bool forceSharedAppCache)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope($"CmsDataFormWebPart.DfwpCacheRead: Reading from cache with key: {key}.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (key.StartsWith("DfwpXslCache", StringComparison.Ordinal))
			{
				return HttpContext.Current.Cache.Get(key);
			}
			return ((DataFormWebPart)this).DfwpCacheRead(storage, key, forceSharedAppCache);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void DfwpCacheWrite(Storage storage, string key, bool forceSharedAppCache, object value, int timeoutSecs)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope($"CmsDataFormWebPart.DfwpCacheWrite: Writing to cache with key: {key} and timeout: {timeoutSecs} s.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (key.StartsWith("DfwpXslCache", StringComparison.Ordinal))
			{
				SaveToCache(key, value, timeoutSecs);
			}
			else
			{
				((DataFormWebPart)this).DfwpCacheWrite(storage, key, forceSharedAppCache, value, timeoutSecs);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SaveToCache(string key, object value, int timeoutSecs)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(timeoutSecs);
		DateTime absoluteExpiration;
		try
		{
			absoluteExpiration = DateTime.Now + timeSpan;
		}
		catch (OverflowException)
		{
			absoluteExpiration = DateTime.MaxValue;
		}
		catch (ArgumentOutOfRangeException)
		{
			absoluteExpiration = DateTime.MaxValue;
		}
		HttpContext.Current.Cache.Insert(key, value, null, absoluteExpiration, Cache.NoSlidingExpiration);
	}
}
