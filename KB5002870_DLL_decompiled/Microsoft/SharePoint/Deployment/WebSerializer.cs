using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class WebSerializer : DeploymentSerializationSurrogate
{
	internal class ExportFeatureComparer : IComparer<ExportObject>
	{
		private static SPFeatureDefinitionCollection s_FeatureDefinitions;

		private static SPFeatureDefinition.ActivationDependencyComparer s_FeatureComparer;

		private static SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				if (s_FeatureDefinitions == null)
				{
					s_FeatureDefinitions = SPFarm.Local.FeatureDefinitions;
				}
				return s_FeatureDefinitions;
			}
		}

		private static SPFeatureDefinition.ActivationDependencyComparer FeatureComparer
		{
			get
			{
				if (s_FeatureComparer == null)
				{
					s_FeatureComparer = new SPFeatureDefinition.ActivationDependencyComparer(null, null);
				}
				return s_FeatureComparer;
			}
		}

		int IComparer<ExportObject>.Compare(ExportObject exportObject1, ExportObject exportObject2)
		{
			int num = ((IComparer<SPFeatureDefinition>)FeatureComparer).Compare(FeatureDefinitions[exportObject1.Id], FeatureDefinitions[exportObject2.Id]);
			if (num == 0)
			{
				SPFeature sPFeature = exportObject1.SPObject as SPFeature;
				SPFeature sPFeature2 = exportObject2.SPObject as SPFeature;
				if (sPFeature.TimeActivated < sPFeature2.TimeActivated)
				{
					num = -1;
				}
				else if (sPFeature.TimeActivated > sPFeature2.TimeActivated)
				{
					num = 1;
				}
			}
			return num;
		}
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		DeploymentObject deploymentObject = obj as DeploymentObject;
		if (HandleDelete(deploymentObject))
		{
			return null;
		}
		if (deploymentObject != null && deploymentObject.IsSiteRename)
		{
			InitializeLoggerObject(SPDeploymentObjectType.Web, deploymentObject.Id, deploymentObject.Url);
			return RenameObject(deploymentObject);
		}
		ImportObjectManager importObjectManager = base.ImportObjectManager;
		SPWeb sPWeb = null;
		bool flag = false;
		bool flag2 = false;
		bool isPreSubElement = false;
		bool isPostSubElement = false;
		string customCJUrl = null;
		string customizedCss = null;
		string alternateCssUrl = null;
		string securityProviderId = null;
		string themeComposite = null;
		string text = null;
		DateTime timeCreated = DateTime.MinValue;
		SerializationInfoHelper infoHelper = base.InfoHelper;
		CommonInfo.GetFlags(info, ref isPreSubElement, ref isPostSubElement);
		if (isPreSubElement)
		{
			InitializeLoggerObject(SPDeploymentObjectType.Web, "ServerRelativeUrl");
			sPWeb = GetWeb(infoHelper, base.ImportObjectManager);
			if (!SecurityCheck.OnWebImport(base.ImportContext, null, sPWeb))
			{
				return null;
			}
			if (sPWeb == null)
			{
				sPWeb = CreateWeb(infoHelper, importObjectManager);
				flag = true;
			}
			else
			{
				if (infoHelper.Contains("WebTemplate"))
				{
					string text2 = infoHelper.Info.GetString("WebTemplate");
					int num = sPWeb.Configuration;
					if (infoHelper.Contains("Configuration"))
					{
						num = infoHelper.Info.GetInt32("Configuration");
					}
					IsWebTemplateCompatible(text2 + "#" + num, sPWeb.WebTemplateConfiguration);
				}
				if (infoHelper.Contains("Language"))
				{
					uint uInt = infoHelper.Info.GetUInt32("Language");
					if (sPWeb.Language != uInt)
					{
						throw new SPException(SPResource.GetString("LanguageMisMatch", uInt, sPWeb.Language));
					}
				}
			}
		}
		else
		{
			sPWeb = (SPWeb)obj;
		}
		if (sPWeb == null)
		{
			return null;
		}
		string text3 = info.GetString("ServerRelativeUrl");
		if (isPreSubElement)
		{
			importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("WebImportExport", SPResource.GetString("Importing"), sPWeb.Url));
			if (!flag && importObjectManager.ImportSettings.RetainObjectIdentity)
			{
				string text4 = importObjectManager.ConvertToDestinationServerRelativeUrl(text3);
				if (!sPWeb.ServerRelativeUrl.Equals(text4, StringComparison.OrdinalIgnoreCase))
				{
					sPWeb.ServerRelativeUrl = text4;
				}
			}
			CultureInfo locale = Thread.CurrentThread.CurrentUICulture;
			if (infoHelper.Contains("Locale"))
			{
				try
				{
					locale = (CultureInfo)TypeDescriptor.GetConverter(typeof(CultureInfo)).ConvertFrom(info.GetString("Locale"));
				}
				catch (ArgumentException)
				{
					locale = sPWeb.Locale;
				}
			}
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SerializationEntry current = enumerator.Current;
				if (current.Name == "Name" && !sPWeb.IsRootWeb && importObjectManager.ImportSettings.RetainObjectIdentity)
				{
					sPWeb.Name = info.GetString("Name");
				}
				else if (current.Name == "Description")
				{
					using (new ThreadCultureScope(sPWeb))
					{
						sPWeb.Description = (string)current.Value;
					}
				}
				else if (current.Name == "Locale")
				{
					try
					{
						sPWeb.Locale = locale;
					}
					catch (ArgumentException)
					{
					}
				}
				else if (current.Name == "CurrencyLocaleId")
				{
					sPWeb.CurrencyLocaleID = info.GetInt32(current.Name);
				}
				else if (current.Name == "TimeZoneId")
				{
					sPWeb.RegionalSettings.TimeZone.ID = (ushort)info.GetInt32(current.Name);
				}
				else if (current.Name == "Time24")
				{
					sPWeb.RegionalSettings.Time24 = info.GetBoolean(current.Name);
				}
				else if (current.Name == "CalendarType")
				{
					sPWeb.RegionalSettings.CalendarType = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "AdjustHijriDays")
				{
					sPWeb.RegionalSettings.AdjustHijriDays = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "Collation")
				{
					sPWeb.RegionalSettings.Collation = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "RegionalSettingsLocaleId")
				{
					sPWeb.RegionalSettings.LocaleId = (uint)info.GetInt32(current.Name);
				}
				else if (current.Name == "AlternateCalendarType")
				{
					sPWeb.RegionalSettings.AlternateCalendarType = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "ShowWeeks")
				{
					sPWeb.RegionalSettings.ShowWeeks = info.GetBoolean(current.Name);
				}
				else if (current.Name == "FirstWeekOfYear")
				{
					sPWeb.RegionalSettings.FirstWeekOfYear = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "WorkDays")
				{
					sPWeb.RegionalSettings.WorkDays = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "WorkDayStartHour")
				{
					sPWeb.RegionalSettings.WorkDayStartHour = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "WorkDayEndHour")
				{
					sPWeb.RegionalSettings.WorkDayEndHour = (short)info.GetInt32(current.Name);
				}
				else if (current.Name == "FirstDayOfWeek")
				{
					sPWeb.RegionalSettings.FirstDayOfWeek = info.GetUInt32(current.Name);
				}
				else if (current.Name == "AlternateHeader")
				{
					sPWeb.AlternateHeader = (string)current.Value;
				}
				else if (current.Name == "Title")
				{
					using (new ThreadCultureScope(sPWeb))
					{
						sPWeb.Title = (string)current.Value;
					}
				}
				else if (current.Name == "NoCrawl")
				{
					sPWeb.NoCrawl = info.GetBoolean(current.Name);
				}
				else if (current.Name == "AllowAutomaticASPXPageIndexing")
				{
					sPWeb.AllowAutomaticASPXPageIndexing = info.GetBoolean(current.Name);
				}
				else if (current.Name == "PresenceEnabled")
				{
					sPWeb.PresenceEnabled = info.GetBoolean(current.Name);
				}
				else if (current.Name == "SyndicationEnabled")
				{
					sPWeb.SyndicationEnabled = info.GetBoolean(current.Name);
				}
				else if (current.Name == "QuickLaunchEnabled")
				{
					sPWeb.QuickLaunchEnabled = info.GetBoolean(current.Name);
				}
				else if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2") && current.Name == "HorizontalQuickLaunch")
				{
					sPWeb.HorizontalQuickLaunch = info.GetBoolean(current.Name);
				}
				else if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension") && current.Name == "HasPendingWebTemplateExtension")
				{
					sPWeb.HasPendingWebTemplateExtension = info.GetBoolean(current.Name);
				}
				else if (current.Name == "TreeViewEnabled")
				{
					sPWeb.TreeViewEnabled = info.GetBoolean(current.Name);
				}
				else if (current.Name == "ParserEnabled")
				{
					sPWeb.ParserEnabled = info.GetBoolean(current.Name);
				}
				else if (current.Name == "Provisioned")
				{
					sPWeb.Provisioned = info.GetBoolean(current.Name);
				}
				else if (current.Name == "CacheAllSchema")
				{
					sPWeb.CacheAllSchema = info.GetBoolean(current.Name);
				}
				else if (current.Name == "HideSiteContentsLink")
				{
					sPWeb.HideSiteContentsLink = info.GetBoolean(current.Name);
				}
				else if (current.Name == "ASPXPageIndexMode")
				{
					sPWeb.ASPXPageIndexMode = (WebASPXPageIndexMode)Enum.Parse(typeof(WebASPXPageIndexMode), (string)current.Value);
				}
				else if (current.Name == "ExcludeFromOfflineClient")
				{
					sPWeb.ExcludeFromOfflineClient = info.GetBoolean(current.Name);
				}
				else if (current.Name == "EnableMinimalDownload")
				{
					sPWeb.EnableMinimalDownload = info.GetBoolean(current.Name);
				}
				else if (current.Name == "DisableAppViews")
				{
					sPWeb.DisableAppViews = info.GetBoolean(current.Name);
				}
				else if (current.Name == "DisableFlows")
				{
					sPWeb.DisableFlows = info.GetBoolean(current.Name);
				}
				else if (current.Name == "CommentsOnSitePagesDisabled")
				{
					sPWeb.CommentsOnSitePagesDisabled = info.GetBoolean(current.Name);
				}
				else if (current.Name == "ThemedCssFolderUrl")
				{
					string text5 = (string)current.Value;
					string value = SPUrlUtility.CombineUrl(text3, "_themes");
					if (text5.StartsWith(value, StringComparison.CurrentCultureIgnoreCase))
					{
						text = importObjectManager.ConvertToDestinationServerRelativeUrl(text5, sPWeb, text3);
						continue;
					}
					string text6 = importObjectManager.ConvertToDestinationServerRelativeUrl(text5);
					SPFolder sPFolder = new SPFolder(sPWeb.Site.RootWeb, text6);
					if (sPFolder.Exists || info.GetBoolean("IsRootWeb"))
					{
						text = text6;
					}
				}
				else if (current.Name == "IncludeSupportingFolders")
				{
					sPWeb.IncludeSupportingFolders = info.GetBoolean(current.Name);
				}
				else if (current.Name == "Author" && importObjectManager.ShouldImportUser() && flag)
				{
					int num2 = importObjectManager.ConvertToDestUserId(info.GetInt32(current.Name));
					if (num2 > 0)
					{
						SPUser user = importObjectManager.GetUser(infoHelper, sPWeb, "SetupPathUser");
						sPWeb.SetAuthor(user);
					}
				}
				else if (current.Name == "Created" && importObjectManager.ShouldImportUser() && flag)
				{
					timeCreated = info.GetDateTime(current.Name);
					flag2 = true;
				}
				else if (current.Name == "AlternateCssUrl")
				{
					string text7 = (string)current.Value;
					if (text7.Length > 0 && '/' == text7[0])
					{
						text7 = importObjectManager.ConvertToDestinationServerRelativeUrl(text7);
					}
					alternateCssUrl = text7;
					flag2 = true;
				}
				else if (current.Name == "CustomizedCssFiles")
				{
					customizedCss = (string)current.Value;
					flag2 = true;
				}
				else if (current.Name == "CustomJSUrl")
				{
					customCJUrl = (string)current.Value;
					flag2 = true;
				}
				else if (current.Name == "SecurityProvider")
				{
					securityProviderId = (string)current.Value;
					flag2 = true;
				}
				else if (current.Name == "MasterUrl")
				{
					if (current.Value != null)
					{
						sPWeb.MasterUrl = importObjectManager.ConvertToDestinationServerRelativeUrl((string)current.Value, sPWeb, text3);
					}
				}
				else if (current.Name == "CustomMasterUrl")
				{
					string text8 = current.Value as string;
					if (!string.IsNullOrEmpty(text8))
					{
						sPWeb.CustomMasterUrl = importObjectManager.ConvertToDestinationServerRelativeUrl(text8, sPWeb, text3);
					}
				}
				else if (current.Name == "RequestAccessEmail")
				{
					if (string.Compare(sPWeb.RequestAccessEmail, (string)current.Value, StringComparison.OrdinalIgnoreCase) != 0)
					{
						sPWeb.SetRequestAccessEmailOnImport((string)current.Value);
					}
				}
				else if (current.Name == "SiteLogoUrl")
				{
					sPWeb.SiteLogoUrl = (string)current.Value;
				}
				else if (current.Name == "SiteLogoDescription")
				{
					sPWeb.SiteLogoDescription = (string)current.Value;
				}
				else if (current.Name == "UIVersion")
				{
					sPWeb.SetUIVersion((int)current.Value, setMasterPage: false);
				}
				else if (current.Name == "ClientTag")
				{
					if (sPWeb.ClientTag == 0)
					{
						sPWeb.ClientTag = (short)current.Value;
					}
					else
					{
						sPWeb.ClientTag++;
					}
				}
				else if (current.Name == "IsMultilingual")
				{
					if (info.GetBoolean(current.Name))
					{
						sPWeb.IsMultilingual = true;
					}
				}
				else if (current.Name == "OverwriteTranslationsOnChange")
				{
					sPWeb.OverwriteTranslationsOnChange = info.GetBoolean(current.Name);
				}
				else if (current.Name == "AlternateUICultures")
				{
					sPWeb.AlternateUICultures = (string)current.Value;
				}
				else if (current.Name == "DesignPackageId")
				{
					sPWeb.DesignPackageId = new Guid((string)current.Value);
				}
			}
			sPWeb.Update();
			if (importObjectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None && !sPWeb.IsRootWeb && !flag)
			{
				bool flag3 = false;
				bool flag4 = false;
				if (infoHelper.Contains("HasUniqueRoleDefinitions"))
				{
					flag3 = infoHelper.Info.GetBoolean("HasUniqueRoleDefinitions");
				}
				if (infoHelper.Contains("HasUniqueRoleAssignments"))
				{
					flag4 = infoHelper.Info.GetBoolean("HasUniqueRoleAssignments");
				}
				if (flag3 || flag4)
				{
					if (flag3 && !sPWeb.HasUniqueRoleDefinitions)
					{
						sPWeb.BreakRoleDefinitionsInheritance(CopyRoleDefinitions: false, KeepRoleAssignments: false);
					}
					else if (flag4 && !sPWeb.HasUniqueRoleAssignments)
					{
						sPWeb.BreakRoleInheritance(copyRoleAssignments: false);
					}
				}
				else if (sPWeb.HasUniqueRoleDefinitions || sPWeb.HasUniqueRoleAssignments)
				{
					sPWeb.ResetRoleInheritance();
				}
			}
		}
		if (isPostSubElement && infoHelper.Contains("Properties"))
		{
			ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
			if (arrayList != null)
			{
				Hashtable allProperties = sPWeb.AllProperties;
				foreach (object item in arrayList)
				{
					DictionarySerializer dictionarySerializer = new DictionarySerializer();
					DictionaryEntry property = (DictionaryEntry)dictionarySerializer.SetObjectData(null, (SerializationInfo)item, context, selector);
					if (DealWithGroupsOnImport(importObjectManager, property))
					{
						string key = (string)property.Key;
						if (allProperties.ContainsKey(key))
						{
							allProperties[key] = ((MetaInfoProperty)property.Value).ValueForWebProperties;
						}
						else
						{
							allProperties.Add(key, ((MetaInfoProperty)property.Value).ValueForWebProperties);
						}
					}
				}
			}
			sPWeb.UpdatePropertiesOnImport();
		}
		int num3 = -1;
		int provisionConfig = -1;
		if (isPreSubElement && infoHelper.Contains("WebTemplate"))
		{
			string webTemplateName = infoHelper.Info.GetString("WebTemplate");
			num3 = GetWebTemplateId(sPWeb, webTemplateName, importObjectManager);
			if (num3 == 3 && sPWeb.WebTemplateId != num3)
			{
				SPException ex3 = new SPException(SPResource.GetString("CentralAdminTemplateMisMatch"));
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex3, throwNewException: false);
				throw ex3;
			}
			if (sPWeb.WebTemplateId == 3 && num3 != 3)
			{
				SPException ex4 = new SPException(SPResource.GetString("CentralAdminTemplateMisMatch"));
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex4, throwNewException: false);
				throw ex4;
			}
			provisionConfig = (infoHelper.Contains("Configuration") ? infoHelper.Info.GetInt32("Configuration") : 0);
			flag2 = true;
		}
		UpdateEventReceivers("SiteEventReceivers", sPWeb, infoHelper, context, selector);
		UpdateEventReceivers("EventReceivers", sPWeb, infoHelper, context, selector);
		UpdateUserCustomActions("UserCustomActions", sPWeb, infoHelper, context, selector);
		UpdateWebUserResources("Resources", sPWeb, infoHelper, context, selector);
		UpdateWebUserSolutions("UserSolutions", sPWeb, infoHelper, context, selector);
		if (isPreSubElement && flag2)
		{
			UpdatePropertiesInDatabase(sPWeb, importObjectManager, alternateCssUrl, customizedCss, customCJUrl, securityProviderId, themeComposite, timeCreated, num3, provisionConfig);
			string serverRelativeUrl = sPWeb.ServerRelativeUrl;
			sPWeb.Close();
			sPWeb = importObjectManager.Site.OpenWeb(serverRelativeUrl);
			importObjectManager.SetCurrentWeb(sPWeb);
		}
		if (!string.IsNullOrEmpty(text))
		{
			sPWeb.ThemedCssFolderUrl = text;
			sPWeb.Update();
		}
		return sPWeb;
	}

	internal void SetRequirements(ExportStreamingContext exportContext, SPWeb web)
	{
		ExportRequirementsManager requirementsManager = exportContext.RequirementsManager;
		requirementsManager.AddLanguage(web.Language);
		if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
		{
			string[] array = web.AlternateUICultures.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				uint lcid = Convert.ToUInt32(array[i], CultureInfo.InvariantCulture);
				requirementsManager.AddLanguage(lcid);
			}
		}
		requirementsManager.AddWebTemplate(web.WebTemplateId, web.WebTemplate, web.Language);
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		SPExportSettings settings = ((ExportStreamingContext)context.Context).Settings;
		ExportStreamingContext exportStreamingContext = context.Context as ExportStreamingContext;
		SPWeb sPWeb = exportObject.SPObject as SPWeb;
		if (!SecurityCheck.OnWebExport((ExportStreamingContext)context.Context, sPWeb))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("WebImportExport", SPResource.GetString("Exporting"), sPWeb.Url));
		SetRequirements(exportStreamingContext, sPWeb);
		info.AddValue("Id", sPWeb.ID.ToString());
		info.AddValue("Name", sPWeb.Name);
		if (settings.AllowApps)
		{
			info.AddValue("AppInstanceId", sPWeb.AppInstanceId);
			info.AddValue("AppWebDomainId", sPWeb.AppWebDomainId);
		}
		info.AddValue("Locale", TypeDescriptor.GetConverter(sPWeb.Locale).ConvertTo(sPWeb.Locale, typeof(string)));
		info.AddValue("CurrencyLocaleId", sPWeb.CurrencyLocaleID);
		info.AddValue("Language", sPWeb.Language);
		info.AddValue("TimeZoneId", sPWeb.RegionalSettings.TimeZone.ID);
		info.AddValue("Time24", sPWeb.RegionalSettings.Time24);
		info.AddValue("CalendarType", sPWeb.RegionalSettings.CalendarType);
		info.AddValue("AdjustHijriDays", sPWeb.RegionalSettings.AdjustHijriDays);
		info.AddValue("Collation", sPWeb.RegionalSettings.Collation);
		info.AddValue("RegionalSettingsLocaleId", sPWeb.RegionalSettings.LocaleId);
		info.AddValue("AlternateCalendarType", sPWeb.RegionalSettings.AlternateCalendarType);
		info.AddValue("ShowWeeks", sPWeb.RegionalSettings.ShowWeeks);
		info.AddValue("FirstWeekOfYear", sPWeb.RegionalSettings.FirstWeekOfYear);
		info.AddValue("WorkDays", sPWeb.RegionalSettings.WorkDays);
		info.AddValue("WorkDayStartHour", sPWeb.RegionalSettings.WorkDayStartHour);
		info.AddValue("WorkDayEndHour", sPWeb.RegionalSettings.WorkDayEndHour);
		info.AddValue("FirstDayOfWeek", sPWeb.RegionalSettings.FirstDayOfWeek);
		info.AddValue("AlternateHeader", sPWeb.AlternateHeader);
		info.AddValue("Configuration", sPWeb.Configuration);
		if (settings.IncludeSecurity != SPIncludeSecurity.None)
		{
			info.AddValue("AllowAutomaticASPXPageIndexing", sPWeb.AllowAutomaticASPXPageIndexing);
		}
		info.AddValue("ASPXPageIndexMode", sPWeb.ASPXPageIndexMode);
		info.AddValue("NoCrawl", sPWeb.NoCrawl);
		info.AddValue("PresenceEnabled", sPWeb.PresenceEnabled);
		info.AddValue("SyndicationEnabled", sPWeb.SyndicationEnabled);
		info.AddValue("QuickLaunchEnabled", sPWeb.QuickLaunchEnabled);
		if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
		{
			info.AddValue("HorizontalQuickLaunch", sPWeb.HorizontalQuickLaunch);
		}
		if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
		{
			info.AddValue("HasPendingWebTemplateExtension", sPWeb.HasPendingWebTemplateExtension);
		}
		info.AddValue("TreeViewEnabled", sPWeb.TreeViewEnabled);
		info.AddValue("ParserEnabled", sPWeb.ParserEnabled);
		info.AddValue("Provisioned", sPWeb.Provisioned);
		info.AddValue("CacheAllSchema", sPWeb.CacheAllSchema);
		info.AddValue("ExcludeFromOfflineClient", sPWeb.ExcludeFromOfflineClient);
		info.AddValue("EnableMinimalDownload", sPWeb.EnableMinimalDownload);
		info.AddValue("DisableAppViews", sPWeb.InternalDisableAppViews);
		info.AddValue("DisableFlows", sPWeb.InternalDisableFlows);
		info.AddValue("CommentsOnSitePagesDisabled", sPWeb.CommentsOnSitePagesDisabled);
		info.AddValue("ParentId", exportObject.ParentId.ToString());
		info.AddValue("IsRootWeb", sPWeb.IsRootWeb);
		using (new ThreadCultureScope(sPWeb))
		{
			info.AddValue("Title", sPWeb.Title);
			info.AddValue("Description", sPWeb.Description);
		}
		info.AddValue("ServerRelativeUrl", sPWeb.ServerRelativeUrl);
		info.AddValue("WebTemplate", sPWeb.WebTemplate);
		info.AddValue("AlternateCssUrl", sPWeb.AlternateCssUrl);
		info.AddValue("CustomizedCssFiles", sPWeb.CustomizedCssFiles);
		info.AddValue("CustomJSUrl", sPWeb.CustomJSUrl);
		info.AddValue("IncludeSupportingFolders", sPWeb.IncludeSupportingFolders);
		info.AddValue("RootFolderId", sPWeb.RootFolder.UniqueId);
		info.AddValue("SystemCatalogsIncluded", value: true);
		if (!string.IsNullOrEmpty(sPWeb.ThemedCssFolderUrl))
		{
			info.AddValue("ThemedCssFolderUrl", sPWeb.ThemedCssFolderUrl);
		}
		info.AddValue("UIVersion", sPWeb.UIVersion);
		info.AddValue("ClientTag", sPWeb.ClientTag);
		Guid externalSecurityProviderId = sPWeb.Request.GetExternalSecurityProviderId(sPWeb.Url);
		info.AddValue("SecurityProvider", externalSecurityProviderId);
		info.AddValue("MasterUrl", sPWeb.MasterUrl);
		info.AddValue("CustomMasterUrl", sPWeb.CustomMasterUrl);
		info.AddValue("Created", sPWeb.Created.ToUniversalTime());
		try
		{
			info.AddValue("Author", sPWeb.Author.ID);
			exportStreamingContext.ObjectManager.AddUserGroupLookup(sPWeb.Author.ID, bIsGroup: false);
		}
		catch (SPException)
		{
			settings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "Can't export web.Author. Most likely the user has been deleted"));
		}
		info.AddValue("SiteLogoUrl", sPWeb.SiteLogoUrl);
		info.AddValue("SiteLogoDescription", sPWeb.SiteLogoDescription);
		info.AddValue("IsMultilingual", sPWeb.IsMultilingual);
		info.AddValue("OverwriteTranslationsOnChange", sPWeb.OverwriteTranslationsOnChange);
		info.AddValue("AlternateUICultures", sPWeb.AlternateUICultures);
		info.AddValue("DesignPackageId", sPWeb.DesignPackageId);
		SecurityObjectSerializer.ExportWebSecurityAttributes(sPWeb, settings, info);
		DealWithGroupsOnExport(exportStreamingContext.ObjectManager, sPWeb.AllProperties, "vti_associategroups");
		DealWithGroupsOnExport(exportStreamingContext.ObjectManager, sPWeb.AllProperties, "vti_createdassociategroups");
		DealWithGroupsOnExport(exportStreamingContext.ObjectManager, sPWeb.AllProperties, "vti_associatevisitorgroup");
		DealWithGroupsOnExport(exportStreamingContext.ObjectManager, sPWeb.AllProperties, "vti_associatemembergroup");
		DealWithGroupsOnExport(exportStreamingContext.ObjectManager, sPWeb.AllProperties, "vti_associateownergroup");
		info.AddValue("Properties", sPWeb.AllProperties, typeof(Hashtable));
		if (sPWeb.IsRootWeb)
		{
			info.AddValue("SiteEventReceivers", exportStreamingContext.Site.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
		}
		info.AddValue("EventReceivers", sPWeb.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
		info.AddValue("UserCustomActions", sPWeb.UserCustomActions, typeof(SPUserCustomActionCollection));
		info.AddValue("Resources", sPWeb.UserResources, typeof(SPUserResourceCollection));
		if (sPWeb.IsAppWeb)
		{
			info.AddValue("UserSolutions", sPWeb.Solutions, typeof(SPUserSolutionCollection));
		}
		List<ExportObject> list = new List<ExportObject>();
		if (sPWeb.IsRootWeb)
		{
			foreach (SPFeature item in (IEnumerable<SPFeature>)exportStreamingContext.Site.Features)
			{
				ExportObject exportObject2 = new ExportObject();
				exportObject2.Id = item.DefinitionId;
				exportObject2.ObjectType = SPObjectType.Feature;
				exportObject2.SPObject = item;
				exportObject2.Type = typeof(SPFeature);
				list.Add(exportObject2);
			}
		}
		if (exportObject.IsProvisioned)
		{
			foreach (SPFeature item2 in (IEnumerable<SPFeature>)sPWeb.Features)
			{
				ExportObject exportObject3 = new ExportObject();
				exportObject3.Id = item2.DefinitionId;
				exportObject3.ObjectType = SPObjectType.Feature;
				exportObject3.SPObject = item2;
				exportObject3.Type = typeof(SPFeature);
				exportObject3.ParentWebId = sPWeb.ID;
				if (!sPWeb.IsAppWeb && item2.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
				{
					string message = string.Format(CultureInfo.CurrentUICulture, "Skipping feature '{0}' because web '{1}' is not part of an App, but the feature is.", new object[2] { item2.DefinitionId, sPWeb.ID });
					settings.Logger.Log(DeploymentLogSeverity.Verbose, message);
				}
				else
				{
					list.Add(exportObject3);
				}
			}
		}
		ExportFeatureComparer comparer = new ExportFeatureComparer();
		list.Sort(comparer);
		foreach (ExportObject item3 in list)
		{
			exportStreamingContext.ProcessLast.Add(item3);
		}
		IAppSerializer appSerializer = AppSerializerProvider.GetAppSerializer();
		appSerializer.LogAppInstances(settings.Logger, sPWeb);
	}

	private static bool DealWithGroupsOnImport(ImportObjectManager objectManager, DictionaryEntry property)
	{
		if (property.Key.Equals("vti_associategroups") || property.Key.Equals("vti_createdassociategroups") || property.Key.Equals("vti_associatevisitorgroup") || property.Key.Equals("vti_associatemembergroup") || property.Key.Equals("vti_associateownergroup"))
		{
			MetaInfoProperty metaInfoProperty = (MetaInfoProperty)property.Value;
			string text = metaInfoProperty.Value as string;
			StringBuilder stringBuilder = new StringBuilder();
			if (text != null)
			{
				string[] array = text.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					if (!int.TryParse(array[i], NumberStyles.None, CultureInfo.InvariantCulture, out var result))
					{
						continue;
					}
					bool bIsGroup = true;
					int num = objectManager.ConvertToDestUserId(result, bAllowFallback: false, logWarning: false, ref bIsGroup);
					if (num != -1 && bIsGroup)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(';');
						}
						stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
					}
				}
				metaInfoProperty.Value = stringBuilder.ToString();
			}
		}
		return true;
	}

	private static void DealWithGroupsOnExport(ExportObjectManager objectManager, Hashtable properties, string key)
	{
		if (!properties.Contains(key) || !(properties[key] is string text))
		{
			return;
		}
		string[] array = text.Split(';');
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				objectManager.AddUserGroupLookup(result, bIsGroup: true);
			}
		}
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPWeb sPWeb = null;
		if (base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(deployObject.Id);
		}
		else
		{
			string webUrl = GetWebUrl(deployObject.Id, isRootWeb: false, deployObject.Url, deployObject.ParentWebId, base.ImportObjectManager);
			sPWeb = base.ImportObjectManager.GetWeb(webUrl);
		}
		if (sPWeb != null)
		{
			sPWeb.Delete();
			return;
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("WebObject"), deployObject.Id.ToString()));
	}

	private object RenameObject(DeploymentObject deployObject)
	{
		SPWeb sPWeb = null;
		if (base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(deployObject.Id);
		}
		if (sPWeb == null)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotRenameSite", SPResource.GetString("WebObject"), deployObject.Url));
			return sPWeb;
		}
		string serverRelativeUrl = sPWeb.ServerRelativeUrl;
		string text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url);
		if (serverRelativeUrl.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			return sPWeb;
		}
		int length = serverRelativeUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
		int startIndex = deployObject.Url.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
		string text2 = serverRelativeUrl.Substring(0, length) + deployObject.Url.Substring(startIndex);
		try
		{
			base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("RenamingSite", serverRelativeUrl, text));
			sPWeb.ServerRelativeUrl = text;
			sPWeb.Update();
			return sPWeb;
		}
		catch
		{
		}
		try
		{
			base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("RenamingSite", serverRelativeUrl, text2));
			sPWeb.ServerRelativeUrl = text2;
			sPWeb.Update();
		}
		catch (Exception exception)
		{
			base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, exception, throwNewException: false);
			sPWeb.ServerRelativeUrl = serverRelativeUrl;
		}
		return sPWeb;
	}

	private SPWeb GetWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
	{
		SPWeb sPWeb = null;
		SerializationInfo info = infoHelper.Info;
		info.GetBoolean("IsRootWeb");
		Guid guid = new Guid(info.GetString("Id"));
		if (!objectManager.IsSystemObject(guid, SPObjectType.Web) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = objectManager.GetWeb(guid);
		}
		else
		{
			string webUrl = GetWebUrl(infoHelper, objectManager);
			sPWeb = objectManager.GetWeb(webUrl);
			if (sPWeb != null)
			{
				objectManager.MapObjectId(guid, sPWeb.ID);
			}
		}
		return sPWeb;
	}

	private string GetWebUrl(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
	{
		SerializationInfo info = infoHelper.Info;
		Guid webId = new Guid(info.GetString("Id"));
		bool boolean = info.GetBoolean("IsRootWeb");
		string sourceServerRelativeUrl = info.GetString("ServerRelativeUrl");
		Guid webParentId = new Guid(info.GetString("ParentId"));
		return GetWebUrl(webId, boolean, sourceServerRelativeUrl, webParentId, objectManager);
	}

	private static string GetWebUrl(Guid webId, bool isRootWeb, string sourceServerRelativeUrl, Guid webParentId, ImportObjectManager objectManager)
	{
		string text = "";
		text = objectManager.GetTargetUrl(webId);
		if (text == null)
		{
			string targetParentUrl = objectManager.GetTargetParentUrl(webId, webParentId);
			string targetName = objectManager.GetTargetName(webId);
			if (targetParentUrl != null)
			{
				if (targetName != null)
				{
					text = objectManager.CombineUrl(targetParentUrl, targetName);
				}
				else
				{
					if (isRootWeb)
					{
						return "";
					}
					text = objectManager.CombineUrl(targetParentUrl, Path.GetFileName(sourceServerRelativeUrl));
				}
			}
			else
			{
				if (isRootWeb)
				{
					return "";
				}
				string strUrl = objectManager.ConvertToDestinationServerRelativeUrl(sourceServerRelativeUrl);
				text = SPUtility.ConvertToServiceRelUrl(strUrl, objectManager.Site.ServerRelativeUrl);
			}
			if (text.Length > 0)
			{
				objectManager.MapObjectUrl(webId, SPResourcePath.FromDecodedUrl(text));
			}
		}
		return text;
	}

	private SPWeb CreateWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
	{
		SPWeb sPWeb = null;
		SerializationInfo info = infoHelper.Info;
		string webUrl = GetWebUrl(infoHelper, objectManager);
		Guid guid = new Guid(info.GetString("Id"));
		uint uInt = info.GetUInt32("Language");
		Guid guid2 = Guid.Empty;
		if (infoHelper.Contains("RootFolderId"))
		{
			guid2 = new Guid(info.GetString("RootFolderId"));
		}
		bool flag = false;
		if (infoHelper.Contains("SystemCatalogsIncluded"))
		{
			flag = info.GetBoolean("SystemCatalogsIncluded");
		}
		bool flag2 = false;
		if (objectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None && infoHelper.Contains("HasUniqueRoleAssignments"))
		{
			flag2 = info.GetBoolean("HasUniqueRoleAssignments");
		}
		Guid appInstanceId = Guid.Empty;
		string appWebDomainId = null;
		if (objectManager.ImportSettings.AllowApps)
		{
			if (infoHelper.Contains("AppInstanceId"))
			{
				appInstanceId = new Guid(info.GetString("AppInstanceId"));
			}
			if (infoHelper.Contains("AppWebDomainId"))
			{
				appWebDomainId = info.GetString("AppWebDomainId");
			}
		}
		sPWeb = objectManager.Site.CreateWeb(webUrl, null, null, uInt, flag2, objectManager.ImportSettings.RetainObjectIdentity ? guid : Guid.Empty, objectManager.ImportSettings.RetainObjectIdentity ? guid2 : Guid.Empty, !objectManager.ImportSettings.RetainObjectIdentity || !flag, appInstanceId, appWebDomainId);
		bool flag3 = false;
		Guid key = new Guid(info.GetString("ParentId"));
		if (objectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None && ((infoHelper.Contains("HasUniqueRoleDefinitions") && info.GetBoolean("HasUniqueRoleDefinitions")) || (!objectManager.ImportSettings.RetainObjectIdentity && flag2 && !objectManager.SourceIdMap.ContainsKey(key))))
		{
			sPWeb.BreakRoleDefinitionsInheritance(CopyRoleDefinitions: false, KeepRoleAssignments: false);
			flag3 = true;
		}
		objectManager.Site.AllWebs.SetWebsDataAsDirty();
		if (!objectManager.ImportSettings.RetainObjectIdentity)
		{
			objectManager.MapObjectId(guid, sPWeb.ID);
			if (guid2 != Guid.Empty)
			{
				objectManager.MapObjectId(guid2, sPWeb.RootFolder.UniqueId);
			}
		}
		if (flag3)
		{
			sPWeb.Close();
			sPWeb = objectManager.Site.OpenWeb(sPWeb.ID);
		}
		objectManager.SetCurrentWeb(sPWeb);
		return sPWeb;
	}

	private static int GetWebTemplateId(SPWeb web, string webTemplateName, ImportObjectManager objectManager)
	{
		SPWebTemplateCollection webTemplates = objectManager.Site.GetWebTemplates(web.Language);
		SPWebTemplate sPWebTemplate = null;
		try
		{
			sPWebTemplate = webTemplates[webTemplateName];
		}
		catch (ArgumentException)
		{
		}
		if (sPWebTemplate == null)
		{
			throw new SPException(SPResource.GetString("NoWebTemplatesDeleted", webTemplateName));
		}
		return sPWebTemplate?.ID ?? (-1);
	}

	private static void UpdatePropertiesInDatabase(SPWeb web, ImportObjectManager objectManager, string alternateCssUrl, string customizedCss, string customCJUrl, string securityProviderId, string themeComposite, DateTime timeCreated, int webTemplateId, int provisionConfig)
	{
		TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "exec proc_DeplUpdateWebProperties @SiteId, @WebId, @AlternateCssUrl, @CustomizedCssFiles, @CustomCJUrl, @SecurityProviderId, @ThemeComposite, @TimeCreated, @WebTemplateId, @ProvisionConfig ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@AlternateCssUrl", SqlDbType.NVarChar, 260));
		sqlCommand.Parameters.Add(new SqlParameter("@CustomizedCssFiles", SqlDbType.NVarChar, 260));
		sqlCommand.Parameters.Add(new SqlParameter("@CustomCJUrl", SqlDbType.NVarChar, 260));
		sqlCommand.Parameters.Add(new SqlParameter("@SecurityProviderId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@ThemeComposite", SqlDbType.NVarChar, 64));
		sqlCommand.Parameters.Add(new SqlParameter("@TimeCreated", SqlDbType.DateTime));
		sqlCommand.Parameters.Add(new SqlParameter("@WebTemplateId", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@ProvisionConfig", SqlDbType.Int));
		sqlCommand.Parameters["@SiteId"].Value = objectManager.Site.ID;
		sqlCommand.Parameters["@WebId"].Value = web.ID;
		sqlCommand.Parameters["@AlternateCssUrl"].Value = ((alternateCssUrl == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)alternateCssUrl));
		sqlCommand.Parameters["@CustomizedCssFiles"].Value = ((customizedCss == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)customizedCss));
		sqlCommand.Parameters["@CustomCJUrl"].Value = ((customCJUrl == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)customCJUrl));
		sqlCommand.Parameters["@SecurityProviderId"].Value = ((securityProviderId == null) ? DBNull.Value : ((object)new Guid(securityProviderId)));
		sqlCommand.Parameters["@ThemeComposite"].Value = ((themeComposite == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)themeComposite));
		sqlCommand.Parameters["@TimeCreated"].Value = ((timeCreated == DateTime.MinValue) ? DBNull.Value : ((object)timeCreated));
		sqlCommand.Parameters["@WebTemplateId"].Value = ((webTemplateId == -1) ? DBNull.Value : ((object)webTemplateId));
		sqlCommand.Parameters["@ProvisionConfig"].Value = ((provisionConfig == -1) ? DBNull.Value : ((object)provisionConfig));
		try
		{
			transactionalSqlSession.ExecuteNonQuery(sqlCommand);
			transactionalSqlSession.Commit();
		}
		catch
		{
			transactionalSqlSession.Rollback();
			throw;
		}
		finally
		{
			transactionalSqlSession.Dispose();
		}
	}

	private void UpdateEventReceivers(string tagReceivers, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (!infoHelper.Contains(tagReceivers))
		{
			return;
		}
		string s = infoHelper.Info.GetString(tagReceivers);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("EventReceiver", value);
			eventReceiverSerializer.SetObjectData(web, serializationInfo, context, selector);
		}
	}

	private static void UpdateUserCustomActions(string tagUserCustomActions, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (string.IsNullOrEmpty(tagUserCustomActions))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603298u, ULSCat.msoulscat_WSS_Topology, "tagUserCustomActions", typeof(ArgumentNullException));
		}
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603299u, ULSCat.msoulscat_WSS_Topology, "web", typeof(ArgumentNullException));
		}
		if (infoHelper == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603300u, ULSCat.msoulscat_WSS_Topology, "infoHelper", typeof(ArgumentNullException));
		}
		if (!infoHelper.Contains(tagUserCustomActions))
		{
			return;
		}
		string s = infoHelper.Info.GetString(tagUserCustomActions);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("UserCustomAction", value);
			userCustomActionSerializer.SetObjectData(web, serializationInfo, context, selector);
		}
	}

	private void UpdateWebUserResources(string tagResources, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (!infoHelper.Contains(tagResources))
		{
			return;
		}
		string s = infoHelper.Info.GetString(tagResources);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ResourceSerializer resourceSerializer = new ResourceSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("Resource", value);
			resourceSerializer.SetObjectData(web, serializationInfo, context, selector);
		}
	}

	private void UpdateWebUserSolutions(string tagResources, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (!infoHelper.Contains(tagResources))
		{
			return;
		}
		string s = infoHelper.Info.GetString(tagResources);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		UserSolutionSerializer userSolutionSerializer = new UserSolutionSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("UserSolution", value);
			userSolutionSerializer.SetObjectData(web, serializationInfo, context, selector);
		}
	}

	private static void IsWebTemplateCompatible(string sourceWebTemplateName, string destinationWebTemplateName)
	{
		if (string.IsNullOrEmpty(sourceWebTemplateName) || string.IsNullOrEmpty(destinationWebTemplateName) || destinationWebTemplateName.Equals(sourceWebTemplateName, StringComparison.OrdinalIgnoreCase) || destinationWebTemplateName.Equals("STS#-1", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		throw new SPException(SPResource.GetString("WebTemplateMisMatch", sourceWebTemplateName, destinationWebTemplateName));
	}
}
