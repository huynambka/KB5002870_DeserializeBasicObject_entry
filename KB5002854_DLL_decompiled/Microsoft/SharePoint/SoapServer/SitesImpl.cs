using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

internal class SitesImpl : SPBaseImpl, ISites
{
	protected TemplateInfo GetTemplateInfo(SPWebTemplate spt)
	{
		TemplateInfo templateInfo = new TemplateInfo();
		templateInfo.ID = spt.ID;
		templateInfo.Title = spt.Title;
		templateInfo.Name = spt.Name;
		templateInfo.IsUnique = false;
		templateInfo.IsHidden = spt.IsHidden;
		templateInfo.IsCustom = true;
		templateInfo.IsSubWebOnly = spt.IsSubWebOnly;
		templateInfo.IsRootWebOnly = spt.IsRootWebOnly;
		templateInfo.Description = spt.Description;
		templateInfo.ImageUrl = spt.ImageUrl;
		templateInfo.DisplayCategory = spt.DisplayCategory;
		templateInfo.FilterCategories = spt.FilterCategories;
		templateInfo.HasProvisionClass = !string.IsNullOrEmpty(spt.ProvisionClass);
		return templateInfo;
	}

	public SitesImpl(WebService webService)
		: base(webService)
	{
	}

	public string GetSite(string siteUrl)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, siteUrl))
		{
			throw new InvalidOperationException();
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, base.Web.Locale)))
		{
			xmlTextWriter.WriteStartElement("Site");
			SPSite val = new SPSite(siteUrl);
			try
			{
				xmlTextWriter.WriteAttributeString("Url", val.Url);
				xmlTextWriter.WriteAttributeString("Id", val.ID.ToString("B"));
				if (((SPSecurableObject)val.RootWeb).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					xmlTextWriter.WriteAttributeString("UserCodeEnabled", val.UserCodeEnabled.ToString(CultureInfo.InvariantCulture));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	public uint GetSiteTemplates(uint LCID, out TemplateCollection TemplateList)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		SPWebTemplateCollection webTemplates = base.Site.GetWebTemplates(LCID);
		TemplateList = new TemplateCollection();
		IEnumerator enumerator = ((IEnumerable)webTemplates).GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPWebTemplate spt = (SPWebTemplate)enumerator.Current;
			TemplateList.Add(GetTemplateInfo(spt));
		}
		return 0u;
	}

	public string GetUpdatedFormDigest()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FormDigest val = new FormDigest();
		return val.DigestValue;
	}

	public FormDigestInformation GetUpdatedFormDigestInformation(string url)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_005b: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		string digestValue;
		int timeoutSeconds;
		string url2;
		if (string.IsNullOrEmpty(url))
		{
			SPSecurity.ValidateApplicationPrincipalAgainstContextSite(base.Site);
			FormDigest val = new FormDigest();
			digestValue = val.DigestValue;
			timeoutSeconds = (int)base.Site.WebApplication.FormDigestSettings.Timeout.TotalSeconds;
			url2 = base.Web.Url;
		}
		else
		{
			SPSite val2 = new SPSite(url);
			SPSite val3 = val2;
			SPSite val4 = val2;
			try
			{
				SPSecurity.ValidateApplicationPrincipalAgainstContextSite(val3);
				SPWeb val6;
				SPWeb val5 = (val6 = val3.OpenWeb());
				try
				{
					SPStringCallback val7 = new SPStringCallback();
					val6.Request.RenderFormDigest(url, (ISPDataCallback)(object)val7);
					digestValue = val7.StringResult;
					timeoutSeconds = (int)val3.WebApplication.FormDigestSettings.Timeout.TotalSeconds;
					url2 = val6.Url;
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		FormDigestInformation result = new FormDigestInformation
		{
			DigestValue = digestValue,
			TimeoutSeconds = timeoutSeconds,
			WebFullUrl = url2,
			LibraryVersion = SPVersion.FullBuildVersion
		};
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Version supportedRequestSchemaVersion in SchemaVersions.SupportedRequestSchemaVersions)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(supportedRequestSchemaVersion.ToString());
		}
		result.SupportedSchemaVersions = stringBuilder.ToString();
		return result;
	}

	public bool[] IsScriptSafeUrlUsingCustomizedDomain(string[] urls)
	{
		return IsScriptSafeUrlImpl(urls, forceUseCustomizedExternalDomain: true);
	}

	public bool[] IsScriptSafeUrl(string[] urls)
	{
		return IsScriptSafeUrlImpl(urls, forceUseCustomizedExternalDomain: false);
	}

	public int ExportWeb(string jobName, string webUrl, string dataPath, bool includeSubwebs, bool includeUserSecurity, bool overWrite, int cabSize)
	{
		WebExport webExport = new WebExport(jobName, webUrl, dataPath, includeSubwebs, includeUserSecurity, overWrite, cabSize);
		return (int)webExport.Run(backgroundThread: true);
	}

	public int ImportWeb(string jobName, string webUrl, string[] dataFiles, string logPath, bool includeUserSecurity, bool overWrite)
	{
		WebImport webImport = new WebImport(jobName, webUrl, dataFiles, logPath, includeUserSecurity, overWrite);
		return (int)webImport.Run(backgroundThread: true);
	}

	public string ExportSolution(string solutionFileName, string title, string description, bool fullReuseExportMode, bool includeWebContent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ExportMode val = (ExportMode)(!fullReuseExportMode);
		return SPSolutionExporter.ExportWebToGallery(SPContext.Current.Web, solutionFileName, title, description, val, includeWebContent);
	}

	public string ExportWorkflowTemplate(string solutionFileName, string title, string description, string workflowTemplateName, string destinationListUrl)
	{
		return SPSolutionExporter.ExportWorkflowToList(SPContext.Current.Web, solutionFileName, title, description, workflowTemplateName, destinationListUrl);
	}

	public SoapXmlElement CreateWeb(string url, string title, string description, string templateName, uint language, uint locale, uint collationLocale, bool uniquePermissions, bool anonymous, bool presence)
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (string.IsNullOrEmpty(title))
		{
			throw new ArgumentNullException("title");
		}
		if (string.IsNullOrEmpty(templateName))
		{
			throw new ArgumentNullException("templateName");
		}
		StringBuilder stringBuilder = new StringBuilder(url.Length * 2 + 200);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("CreateWeb");
		SPWeb web = base.Web;
		SPWeb val = null;
		uint num = 0u;
		if (language != 0)
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(base.Web.Site.CompatibilityLevel);
			foreach (SPLanguage item in (SPBaseCollection)globalInstalledLanguages)
			{
				SPLanguage val2 = item;
				if (val2.LCID == language)
				{
					num = language;
					break;
				}
			}
		}
		if (num == 0)
		{
			num = web.Language;
		}
		try
		{
			SPWeb val3 = (val = web.Webs.Add(url, title, description, num, templateName, uniquePermissions, false));
			try
			{
				if (anonymous)
				{
					val.AnonymousState = (WebAnonymousState)2;
				}
				val.PresenceEnabled = presence;
				uint localeId = ((locale == 0) ? web.RegionalSettings.LocaleId : locale);
				val.RegionalSettings.LocaleId = localeId;
				int defaultCollation = val.RegionalSettings.GetDefaultCollation((int)collationLocale);
				val.RegionalSettings.Collation = (short)defaultCollation;
				GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					val.Update();
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
				xmlTextWriter.WriteAttributeString("Url", val.Url);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ArgumentException ex)
		{
			if (ex.ParamName == "WebTemplate")
			{
				throw new SPException(ex.Message, -2130575201);
			}
			throw;
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Close();
		return SoapXml.String2SoapXmlElement(stringBuilder.ToString());
	}

	public void DeleteWeb(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		SPWeb web = base.Web;
		SPWeb val = web.Webs[url];
		try
		{
			val.Delete();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool[] IsScriptSafeUrlImpl(string[] urls, bool forceUseCustomizedExternalDomain)
	{
		if (urls == null || urls.Length == 0)
		{
			return new bool[0];
		}
		bool[] array = new bool[urls.Length];
		SPSecurity.ValidateApplicationPrincipalAgainstContextSite(base.Site);
		for (int i = 0; i < urls.Length; i++)
		{
			if (!forceUseCustomizedExternalDomain)
			{
				array[i] = base.Site.IsScriptSafe(urls[i]);
			}
			else
			{
				array[i] = base.Site.IsScriptSafeUsingCustomizedDomain(urls[i]);
			}
		}
		return array;
	}
}
