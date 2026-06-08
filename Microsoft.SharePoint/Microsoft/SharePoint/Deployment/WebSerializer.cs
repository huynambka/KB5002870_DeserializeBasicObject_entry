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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B1 RID: 6321
	internal sealed class WebSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFFB RID: 65531 RVA: 0x0064D750 File Offset: 0x0064B950
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			DeploymentObject deploymentObject = obj as DeploymentObject;
			if (base.HandleDelete(deploymentObject))
			{
				return null;
			}
			if (deploymentObject != null && deploymentObject.IsSiteRename)
			{
				base.InitializeLoggerObject(SPDeploymentObjectType.Web, deploymentObject.Id, deploymentObject.Url);
				return this.RenameObject(deploymentObject);
			}
			ImportObjectManager importObjectManager = base.ImportObjectManager;
			SPWeb spweb = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			DateTime dateTime = DateTime.MinValue;
			SerializationInfoHelper infoHelper = base.InfoHelper;
			CommonInfo.GetFlags(info, ref flag3, ref flag4);
			if (flag3)
			{
				base.InitializeLoggerObject(SPDeploymentObjectType.Web, "ServerRelativeUrl");
				spweb = this.GetWeb(infoHelper, base.ImportObjectManager);
				if (!SecurityCheck.OnWebImport(base.ImportContext, null, spweb))
				{
					return null;
				}
				if (spweb == null)
				{
					spweb = this.CreateWeb(infoHelper, importObjectManager);
					flag = true;
				}
				else
				{
					if (infoHelper.Contains("WebTemplate"))
					{
						string @string = infoHelper.Info.GetString("WebTemplate");
						int num = (int)spweb.Configuration;
						if (infoHelper.Contains("Configuration"))
						{
							num = infoHelper.Info.GetInt32("Configuration");
						}
						WebSerializer.IsWebTemplateCompatible(@string + "#" + num, spweb.WebTemplateConfiguration);
					}
					if (infoHelper.Contains("Language"))
					{
						uint @uint = infoHelper.Info.GetUInt32("Language");
						if (spweb.Language != @uint)
						{
							throw new SPException(SPResource.GetString("LanguageMisMatch", new object[] { @uint, spweb.Language }));
						}
					}
				}
			}
			else
			{
				spweb = (SPWeb)obj;
			}
			if (spweb == null)
			{
				return null;
			}
			string string2 = info.GetString("ServerRelativeUrl");
			if (flag3)
			{
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("WebImportExport", new object[]
				{
					SPResource.GetString("Importing", new object[0]),
					spweb.Url
				}));
				if (!flag && importObjectManager.ImportSettings.RetainObjectIdentity)
				{
					string text7 = importObjectManager.ConvertToDestinationServerRelativeUrl(string2);
					if (!spweb.ServerRelativeUrl.Equals(text7, StringComparison.OrdinalIgnoreCase))
					{
						spweb.ServerRelativeUrl = text7;
					}
				}
				CultureInfo cultureInfo = Thread.CurrentThread.CurrentUICulture;
				if (infoHelper.Contains("Locale"))
				{
					try
					{
						cultureInfo = (CultureInfo)TypeDescriptor.GetConverter(typeof(CultureInfo)).ConvertFrom(info.GetString("Locale"));
					}
					catch (ArgumentException)
					{
						cultureInfo = spweb.Locale;
					}
				}
				foreach (SerializationEntry serializationEntry in info)
				{
					if (serializationEntry.Name == "Name" && !spweb.IsRootWeb && importObjectManager.ImportSettings.RetainObjectIdentity)
					{
						spweb.Name = info.GetString("Name");
					}
					else
					{
						if (serializationEntry.Name == "Description")
						{
							using (new ThreadCultureScope(spweb))
							{
								spweb.Description = (string)serializationEntry.Value;
								continue;
							}
						}
						if (serializationEntry.Name == "Locale")
						{
							try
							{
								spweb.Locale = cultureInfo;
								continue;
							}
							catch (ArgumentException)
							{
								continue;
							}
						}
						if (serializationEntry.Name == "CurrencyLocaleId")
						{
							spweb.CurrencyLocaleID = info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "TimeZoneId")
						{
							spweb.RegionalSettings.TimeZone.ID = (ushort)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "Time24")
						{
							spweb.RegionalSettings.Time24 = info.GetBoolean(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "CalendarType")
						{
							spweb.RegionalSettings.CalendarType = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "AdjustHijriDays")
						{
							spweb.RegionalSettings.AdjustHijriDays = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "Collation")
						{
							spweb.RegionalSettings.Collation = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "RegionalSettingsLocaleId")
						{
							spweb.RegionalSettings.LocaleId = (uint)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "AlternateCalendarType")
						{
							spweb.RegionalSettings.AlternateCalendarType = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "ShowWeeks")
						{
							spweb.RegionalSettings.ShowWeeks = info.GetBoolean(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "FirstWeekOfYear")
						{
							spweb.RegionalSettings.FirstWeekOfYear = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "WorkDays")
						{
							spweb.RegionalSettings.WorkDays = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "WorkDayStartHour")
						{
							spweb.RegionalSettings.WorkDayStartHour = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "WorkDayEndHour")
						{
							spweb.RegionalSettings.WorkDayEndHour = (short)info.GetInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "FirstDayOfWeek")
						{
							spweb.RegionalSettings.FirstDayOfWeek = info.GetUInt32(serializationEntry.Name);
						}
						else if (serializationEntry.Name == "AlternateHeader")
						{
							spweb.AlternateHeader = (string)serializationEntry.Value;
						}
						else
						{
							if (serializationEntry.Name == "Title")
							{
								using (new ThreadCultureScope(spweb))
								{
									spweb.Title = (string)serializationEntry.Value;
									continue;
								}
							}
							if (serializationEntry.Name == "NoCrawl")
							{
								spweb.NoCrawl = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "AllowAutomaticASPXPageIndexing")
							{
								spweb.AllowAutomaticASPXPageIndexing = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "PresenceEnabled")
							{
								spweb.PresenceEnabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "SyndicationEnabled")
							{
								spweb.SyndicationEnabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "QuickLaunchEnabled")
							{
								spweb.QuickLaunchEnabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2") && serializationEntry.Name == "HorizontalQuickLaunch")
							{
								spweb.HorizontalQuickLaunch = info.GetBoolean(serializationEntry.Name);
							}
							else if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension") && serializationEntry.Name == "HasPendingWebTemplateExtension")
							{
								spweb.HasPendingWebTemplateExtension = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "TreeViewEnabled")
							{
								spweb.TreeViewEnabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "ParserEnabled")
							{
								spweb.ParserEnabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "Provisioned")
							{
								spweb.Provisioned = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "CacheAllSchema")
							{
								spweb.CacheAllSchema = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "HideSiteContentsLink")
							{
								spweb.HideSiteContentsLink = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "ASPXPageIndexMode")
							{
								spweb.ASPXPageIndexMode = (WebASPXPageIndexMode)Enum.Parse(typeof(WebASPXPageIndexMode), (string)serializationEntry.Value);
							}
							else if (serializationEntry.Name == "ExcludeFromOfflineClient")
							{
								spweb.ExcludeFromOfflineClient = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "EnableMinimalDownload")
							{
								spweb.EnableMinimalDownload = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "DisableAppViews")
							{
								spweb.DisableAppViews = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "DisableFlows")
							{
								spweb.DisableFlows = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "CommentsOnSitePagesDisabled")
							{
								spweb.CommentsOnSitePagesDisabled = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "ThemedCssFolderUrl")
							{
								string text8 = (string)serializationEntry.Value;
								string text9 = SPUrlUtility.CombineUrl(string2, "_themes");
								if (text8.StartsWith(text9, StringComparison.CurrentCultureIgnoreCase))
								{
									text6 = importObjectManager.ConvertToDestinationServerRelativeUrl(text8, spweb, string2);
								}
								else
								{
									string text10 = importObjectManager.ConvertToDestinationServerRelativeUrl(text8);
									SPFolder spfolder = new SPFolder(spweb.Site.RootWeb, text10);
									if (spfolder.Exists || info.GetBoolean("IsRootWeb"))
									{
										text6 = text10;
									}
								}
							}
							else if (serializationEntry.Name == "IncludeSupportingFolders")
							{
								spweb.IncludeSupportingFolders = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "Author" && importObjectManager.ShouldImportUser() && flag)
							{
								int num2 = importObjectManager.ConvertToDestUserId(info.GetInt32(serializationEntry.Name));
								if (num2 > 0)
								{
									SPUser user = importObjectManager.GetUser(infoHelper, spweb, "SetupPathUser");
									spweb.SetAuthor(user);
								}
							}
							else if (serializationEntry.Name == "Created" && importObjectManager.ShouldImportUser() && flag)
							{
								dateTime = info.GetDateTime(serializationEntry.Name);
								flag2 = true;
							}
							else if (serializationEntry.Name == "AlternateCssUrl")
							{
								string text11 = (string)serializationEntry.Value;
								if (text11.Length > 0 && '/' == text11[0])
								{
									text11 = importObjectManager.ConvertToDestinationServerRelativeUrl(text11);
								}
								text3 = text11;
								flag2 = true;
							}
							else if (serializationEntry.Name == "CustomizedCssFiles")
							{
								text2 = (string)serializationEntry.Value;
								flag2 = true;
							}
							else if (serializationEntry.Name == "CustomJSUrl")
							{
								text = (string)serializationEntry.Value;
								flag2 = true;
							}
							else if (serializationEntry.Name == "SecurityProvider")
							{
								text4 = (string)serializationEntry.Value;
								flag2 = true;
							}
							else if (serializationEntry.Name == "MasterUrl")
							{
								if (serializationEntry.Value != null)
								{
									spweb.MasterUrl = importObjectManager.ConvertToDestinationServerRelativeUrl((string)serializationEntry.Value, spweb, string2);
								}
							}
							else if (serializationEntry.Name == "CustomMasterUrl")
							{
								string text12 = serializationEntry.Value as string;
								if (!string.IsNullOrEmpty(text12))
								{
									spweb.CustomMasterUrl = importObjectManager.ConvertToDestinationServerRelativeUrl(text12, spweb, string2);
								}
							}
							else if (serializationEntry.Name == "RequestAccessEmail")
							{
								if (string.Compare(spweb.RequestAccessEmail, (string)serializationEntry.Value, StringComparison.OrdinalIgnoreCase) != 0)
								{
									spweb.SetRequestAccessEmailOnImport((string)serializationEntry.Value);
								}
							}
							else if (serializationEntry.Name == "SiteLogoUrl")
							{
								spweb.SiteLogoUrl = (string)serializationEntry.Value;
							}
							else if (serializationEntry.Name == "SiteLogoDescription")
							{
								spweb.SiteLogoDescription = (string)serializationEntry.Value;
							}
							else if (serializationEntry.Name == "UIVersion")
							{
								spweb.SetUIVersion((int)serializationEntry.Value, false);
							}
							else if (serializationEntry.Name == "ClientTag")
							{
								if (spweb.ClientTag == 0)
								{
									spweb.ClientTag = (short)serializationEntry.Value;
								}
								else
								{
									SPWeb spweb2 = spweb;
									spweb2.ClientTag += 1;
								}
							}
							else if (serializationEntry.Name == "IsMultilingual")
							{
								if (info.GetBoolean(serializationEntry.Name))
								{
									spweb.IsMultilingual = true;
								}
							}
							else if (serializationEntry.Name == "OverwriteTranslationsOnChange")
							{
								spweb.OverwriteTranslationsOnChange = info.GetBoolean(serializationEntry.Name);
							}
							else if (serializationEntry.Name == "AlternateUICultures")
							{
								spweb.AlternateUICultures = (string)serializationEntry.Value;
							}
							else if (serializationEntry.Name == "DesignPackageId")
							{
								spweb.DesignPackageId = new Guid((string)serializationEntry.Value);
							}
						}
					}
				}
				spweb.Update();
				if (importObjectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None && !spweb.IsRootWeb && !flag)
				{
					bool flag5 = false;
					bool flag6 = false;
					if (infoHelper.Contains("HasUniqueRoleDefinitions"))
					{
						flag5 = infoHelper.Info.GetBoolean("HasUniqueRoleDefinitions");
					}
					if (infoHelper.Contains("HasUniqueRoleAssignments"))
					{
						flag6 = infoHelper.Info.GetBoolean("HasUniqueRoleAssignments");
					}
					if (flag5 || flag6)
					{
						if (flag5 && !spweb.HasUniqueRoleDefinitions)
						{
							spweb.BreakRoleDefinitionsInheritance(false, false);
						}
						else if (flag6 && !spweb.HasUniqueRoleAssignments)
						{
							spweb.BreakRoleInheritance(false);
						}
					}
					else if (spweb.HasUniqueRoleDefinitions || spweb.HasUniqueRoleAssignments)
					{
						spweb.ResetRoleInheritance();
					}
				}
			}
			if (flag4 && infoHelper.Contains("Properties"))
			{
				ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
				if (arrayList != null)
				{
					Hashtable allProperties = spweb.AllProperties;
					foreach (object obj2 in arrayList)
					{
						DictionarySerializer dictionarySerializer = new DictionarySerializer();
						DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionarySerializer.SetObjectData(null, (SerializationInfo)obj2, context, selector);
						if (WebSerializer.DealWithGroupsOnImport(importObjectManager, dictionaryEntry))
						{
							string text13 = (string)dictionaryEntry.Key;
							if (allProperties.ContainsKey(text13))
							{
								allProperties[text13] = ((MetaInfoProperty)dictionaryEntry.Value).ValueForWebProperties;
							}
							else
							{
								allProperties.Add(text13, ((MetaInfoProperty)dictionaryEntry.Value).ValueForWebProperties);
							}
						}
					}
				}
				spweb.UpdatePropertiesOnImport();
			}
			int num3 = -1;
			int num4 = -1;
			if (flag3 && infoHelper.Contains("WebTemplate"))
			{
				string string3 = infoHelper.Info.GetString("WebTemplate");
				num3 = WebSerializer.GetWebTemplateId(spweb, string3, importObjectManager);
				if (num3 == 3 && spweb.WebTemplateId != num3)
				{
					SPException ex = new SPException(SPResource.GetString("CentralAdminTemplateMisMatch", new object[0]));
					importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
					throw ex;
				}
				if (spweb.WebTemplateId == 3 && num3 != 3)
				{
					SPException ex2 = new SPException(SPResource.GetString("CentralAdminTemplateMisMatch", new object[0]));
					importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
					throw ex2;
				}
				if (infoHelper.Contains("Configuration"))
				{
					num4 = infoHelper.Info.GetInt32("Configuration");
				}
				else
				{
					num4 = 0;
				}
				flag2 = true;
			}
			this.UpdateEventReceivers("SiteEventReceivers", spweb, infoHelper, context, selector);
			this.UpdateEventReceivers("EventReceivers", spweb, infoHelper, context, selector);
			WebSerializer.UpdateUserCustomActions("UserCustomActions", spweb, infoHelper, context, selector);
			this.UpdateWebUserResources("Resources", spweb, infoHelper, context, selector);
			this.UpdateWebUserSolutions("UserSolutions", spweb, infoHelper, context, selector);
			if (flag3 && flag2)
			{
				WebSerializer.UpdatePropertiesInDatabase(spweb, importObjectManager, text3, text2, text, text4, text5, dateTime, num3, num4);
				string serverRelativeUrl = spweb.ServerRelativeUrl;
				spweb.Close();
				spweb = importObjectManager.Site.OpenWeb(serverRelativeUrl);
				importObjectManager.SetCurrentWeb(spweb);
			}
			if (!string.IsNullOrEmpty(text6))
			{
				spweb.ThemedCssFolderUrl = text6;
				spweb.Update();
			}
			return spweb;
		}

		// Token: 0x0600FFFC RID: 65532 RVA: 0x0064E8CC File Offset: 0x0064CACC
		internal void SetRequirements(ExportStreamingContext exportContext, SPWeb web)
		{
			ExportRequirementsManager requirementsManager = exportContext.RequirementsManager;
			requirementsManager.AddLanguage(web.Language);
			if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
			{
				string[] array = web.AlternateUICultures.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					uint num = Convert.ToUInt32(array[i], CultureInfo.InvariantCulture);
					requirementsManager.AddLanguage(num);
				}
			}
			requirementsManager.AddWebTemplate(web.WebTemplateId, web.WebTemplate, web.Language);
		}

		// Token: 0x0600FFFD RID: 65533 RVA: 0x0064E95C File Offset: 0x0064CB5C
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			SPExportSettings settings = ((ExportStreamingContext)context.Context).Settings;
			ExportStreamingContext exportStreamingContext = context.Context as ExportStreamingContext;
			SPWeb spweb = exportObject.SPObject as SPWeb;
			if (!SecurityCheck.OnWebExport((ExportStreamingContext)context.Context, spweb))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("WebImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				spweb.Url
			}));
			this.SetRequirements(exportStreamingContext, spweb);
			info.AddValue("Id", spweb.ID.ToString());
			info.AddValue("Name", spweb.Name);
			if (settings.AllowApps)
			{
				info.AddValue("AppInstanceId", spweb.AppInstanceId);
				info.AddValue("AppWebDomainId", spweb.AppWebDomainId);
			}
			info.AddValue("Locale", TypeDescriptor.GetConverter(spweb.Locale).ConvertTo(spweb.Locale, typeof(string)));
			info.AddValue("CurrencyLocaleId", spweb.CurrencyLocaleID);
			info.AddValue("Language", spweb.Language);
			info.AddValue("TimeZoneId", spweb.RegionalSettings.TimeZone.ID);
			info.AddValue("Time24", spweb.RegionalSettings.Time24);
			info.AddValue("CalendarType", spweb.RegionalSettings.CalendarType);
			info.AddValue("AdjustHijriDays", spweb.RegionalSettings.AdjustHijriDays);
			info.AddValue("Collation", spweb.RegionalSettings.Collation);
			info.AddValue("RegionalSettingsLocaleId", spweb.RegionalSettings.LocaleId);
			info.AddValue("AlternateCalendarType", spweb.RegionalSettings.AlternateCalendarType);
			info.AddValue("ShowWeeks", spweb.RegionalSettings.ShowWeeks);
			info.AddValue("FirstWeekOfYear", spweb.RegionalSettings.FirstWeekOfYear);
			info.AddValue("WorkDays", spweb.RegionalSettings.WorkDays);
			info.AddValue("WorkDayStartHour", spweb.RegionalSettings.WorkDayStartHour);
			info.AddValue("WorkDayEndHour", spweb.RegionalSettings.WorkDayEndHour);
			info.AddValue("FirstDayOfWeek", spweb.RegionalSettings.FirstDayOfWeek);
			info.AddValue("AlternateHeader", spweb.AlternateHeader);
			info.AddValue("Configuration", spweb.Configuration);
			if (settings.IncludeSecurity != SPIncludeSecurity.None)
			{
				info.AddValue("AllowAutomaticASPXPageIndexing", spweb.AllowAutomaticASPXPageIndexing);
			}
			info.AddValue("ASPXPageIndexMode", spweb.ASPXPageIndexMode);
			info.AddValue("NoCrawl", spweb.NoCrawl);
			info.AddValue("PresenceEnabled", spweb.PresenceEnabled);
			info.AddValue("SyndicationEnabled", spweb.SyndicationEnabled);
			info.AddValue("QuickLaunchEnabled", spweb.QuickLaunchEnabled);
			if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
			{
				info.AddValue("HorizontalQuickLaunch", spweb.HorizontalQuickLaunch);
			}
			if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
			{
				info.AddValue("HasPendingWebTemplateExtension", spweb.HasPendingWebTemplateExtension);
			}
			info.AddValue("TreeViewEnabled", spweb.TreeViewEnabled);
			info.AddValue("ParserEnabled", spweb.ParserEnabled);
			info.AddValue("Provisioned", spweb.Provisioned);
			info.AddValue("CacheAllSchema", spweb.CacheAllSchema);
			info.AddValue("ExcludeFromOfflineClient", spweb.ExcludeFromOfflineClient);
			info.AddValue("EnableMinimalDownload", spweb.EnableMinimalDownload);
			info.AddValue("DisableAppViews", spweb.InternalDisableAppViews);
			info.AddValue("DisableFlows", spweb.InternalDisableFlows);
			info.AddValue("CommentsOnSitePagesDisabled", spweb.CommentsOnSitePagesDisabled);
			info.AddValue("ParentId", exportObject.ParentId.ToString());
			info.AddValue("IsRootWeb", spweb.IsRootWeb);
			using (new ThreadCultureScope(spweb))
			{
				info.AddValue("Title", spweb.Title);
				info.AddValue("Description", spweb.Description);
			}
			info.AddValue("ServerRelativeUrl", spweb.ServerRelativeUrl);
			info.AddValue("WebTemplate", spweb.WebTemplate);
			info.AddValue("AlternateCssUrl", spweb.AlternateCssUrl);
			info.AddValue("CustomizedCssFiles", spweb.CustomizedCssFiles);
			info.AddValue("CustomJSUrl", spweb.CustomJSUrl);
			info.AddValue("IncludeSupportingFolders", spweb.IncludeSupportingFolders);
			info.AddValue("RootFolderId", spweb.RootFolder.UniqueId);
			info.AddValue("SystemCatalogsIncluded", true);
			if (!string.IsNullOrEmpty(spweb.ThemedCssFolderUrl))
			{
				info.AddValue("ThemedCssFolderUrl", spweb.ThemedCssFolderUrl);
			}
			info.AddValue("UIVersion", spweb.UIVersion);
			info.AddValue("ClientTag", spweb.ClientTag);
			Guid externalSecurityProviderId = spweb.Request.GetExternalSecurityProviderId(spweb.Url);
			info.AddValue("SecurityProvider", externalSecurityProviderId);
			info.AddValue("MasterUrl", spweb.MasterUrl);
			info.AddValue("CustomMasterUrl", spweb.CustomMasterUrl);
			info.AddValue("Created", spweb.Created.ToUniversalTime());
			try
			{
				info.AddValue("Author", spweb.Author.ID);
				exportStreamingContext.ObjectManager.AddUserGroupLookup(spweb.Author.ID, false);
			}
			catch (SPException)
			{
				settings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "Can't export web.Author. Most likely the user has been deleted", new object[0]));
			}
			info.AddValue("SiteLogoUrl", spweb.SiteLogoUrl);
			info.AddValue("SiteLogoDescription", spweb.SiteLogoDescription);
			info.AddValue("IsMultilingual", spweb.IsMultilingual);
			info.AddValue("OverwriteTranslationsOnChange", spweb.OverwriteTranslationsOnChange);
			info.AddValue("AlternateUICultures", spweb.AlternateUICultures);
			info.AddValue("DesignPackageId", spweb.DesignPackageId);
			SecurityObjectSerializer.ExportWebSecurityAttributes(spweb, settings, info);
			WebSerializer.DealWithGroupsOnExport(exportStreamingContext.ObjectManager, spweb.AllProperties, "vti_associategroups");
			WebSerializer.DealWithGroupsOnExport(exportStreamingContext.ObjectManager, spweb.AllProperties, "vti_createdassociategroups");
			WebSerializer.DealWithGroupsOnExport(exportStreamingContext.ObjectManager, spweb.AllProperties, "vti_associatevisitorgroup");
			WebSerializer.DealWithGroupsOnExport(exportStreamingContext.ObjectManager, spweb.AllProperties, "vti_associatemembergroup");
			WebSerializer.DealWithGroupsOnExport(exportStreamingContext.ObjectManager, spweb.AllProperties, "vti_associateownergroup");
			info.AddValue("Properties", spweb.AllProperties, typeof(Hashtable));
			if (spweb.IsRootWeb)
			{
				info.AddValue("SiteEventReceivers", exportStreamingContext.Site.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
			}
			info.AddValue("EventReceivers", spweb.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
			info.AddValue("UserCustomActions", spweb.UserCustomActions, typeof(SPUserCustomActionCollection));
			info.AddValue("Resources", spweb.UserResources, typeof(SPUserResourceCollection));
			if (spweb.IsAppWeb)
			{
				info.AddValue("UserSolutions", spweb.Solutions, typeof(SPUserSolutionCollection));
			}
			List<ExportObject> list = new List<ExportObject>();
			if (spweb.IsRootWeb)
			{
				foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)exportStreamingContext.Site.Features))
				{
					list.Add(new ExportObject
					{
						Id = spfeature.DefinitionId,
						ObjectType = SPObjectType.Feature,
						SPObject = spfeature,
						Type = typeof(SPFeature)
					});
				}
			}
			if (exportObject.IsProvisioned)
			{
				foreach (SPFeature spfeature2 in ((IEnumerable<SPFeature>)spweb.Features))
				{
					ExportObject exportObject2 = new ExportObject();
					exportObject2.Id = spfeature2.DefinitionId;
					exportObject2.ObjectType = SPObjectType.Feature;
					exportObject2.SPObject = spfeature2;
					exportObject2.Type = typeof(SPFeature);
					exportObject2.ParentWebId = spweb.ID;
					if (!spweb.IsAppWeb && spfeature2.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
					{
						string text = string.Format(CultureInfo.CurrentUICulture, "Skipping feature '{0}' because web '{1}' is not part of an App, but the feature is.", new object[] { spfeature2.DefinitionId, spweb.ID });
						settings.Logger.Log(DeploymentLogSeverity.Verbose, text);
					}
					else
					{
						list.Add(exportObject2);
					}
				}
			}
			WebSerializer.ExportFeatureComparer exportFeatureComparer = new WebSerializer.ExportFeatureComparer();
			list.Sort(exportFeatureComparer);
			foreach (ExportObject exportObject3 in list)
			{
				exportStreamingContext.ProcessLast.Add(exportObject3);
			}
			IAppSerializer appSerializer = AppSerializerProvider.GetAppSerializer();
			appSerializer.LogAppInstances(settings.Logger, spweb);
		}

		// Token: 0x0600FFFE RID: 65534 RVA: 0x0064F2E0 File Offset: 0x0064D4E0
		private static bool DealWithGroupsOnImport(ImportObjectManager objectManager, DictionaryEntry property)
		{
			if (property.Key.Equals("vti_associategroups") || property.Key.Equals("vti_createdassociategroups") || property.Key.Equals("vti_associatevisitorgroup") || property.Key.Equals("vti_associatemembergroup") || property.Key.Equals("vti_associateownergroup"))
			{
				MetaInfoProperty metaInfoProperty = (MetaInfoProperty)property.Value;
				string text = metaInfoProperty.Value as string;
				StringBuilder stringBuilder = new StringBuilder();
				if (text != null)
				{
					string[] array = text.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						int num;
						if (int.TryParse(array[i], NumberStyles.None, CultureInfo.InvariantCulture, out num))
						{
							bool flag = true;
							int num2 = objectManager.ConvertToDestUserId(num, false, false, ref flag);
							if (num2 != -1 && flag)
							{
								if (stringBuilder.Length != 0)
								{
									stringBuilder.Append(';');
								}
								stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
							}
						}
					}
					metaInfoProperty.Value = stringBuilder.ToString();
				}
			}
			return true;
		}

		// Token: 0x0600FFFF RID: 65535 RVA: 0x0064F3FC File Offset: 0x0064D5FC
		private static void DealWithGroupsOnExport(ExportObjectManager objectManager, Hashtable properties, string key)
		{
			if (properties.Contains(key))
			{
				string text = properties[key] as string;
				if (text != null)
				{
					string[] array = text.Split(new char[] { ';' });
					foreach (string text2 in array)
					{
						int num;
						if (int.TryParse(text2, NumberStyles.None, CultureInfo.InvariantCulture, out num))
						{
							objectManager.AddUserGroupLookup(num, true);
						}
					}
				}
			}
		}

		// Token: 0x06010000 RID: 65536 RVA: 0x0064F470 File Offset: 0x0064D670
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPWeb spweb;
			if (base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(deployObject.Id);
			}
			else
			{
				string webUrl = WebSerializer.GetWebUrl(deployObject.Id, false, deployObject.Url, deployObject.ParentWebId, base.ImportObjectManager);
				spweb = base.ImportObjectManager.GetWeb(webUrl);
			}
			if (spweb != null)
			{
				spweb.Delete();
				return;
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("WebObject", new object[0]),
				deployObject.Id.ToString()
			}));
		}

		// Token: 0x06010001 RID: 65537 RVA: 0x0064F52C File Offset: 0x0064D72C
		private object RenameObject(DeploymentObject deployObject)
		{
			SPWeb spweb = null;
			if (base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(deployObject.Id);
			}
			if (spweb == null)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotRenameSite", new object[]
				{
					SPResource.GetString("WebObject", new object[0]),
					deployObject.Url
				}));
				return spweb;
			}
			string serverRelativeUrl = spweb.ServerRelativeUrl;
			string text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url);
			if (serverRelativeUrl.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return spweb;
			}
			int num = serverRelativeUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
			int num2 = deployObject.Url.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
			string text2 = serverRelativeUrl.Substring(0, num) + deployObject.Url.Substring(num2);
			try
			{
				base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("RenamingSite", new object[] { serverRelativeUrl, text }));
				spweb.ServerRelativeUrl = text;
				spweb.Update();
				return spweb;
			}
			catch
			{
			}
			try
			{
				base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("RenamingSite", new object[] { serverRelativeUrl, text2 }));
				spweb.ServerRelativeUrl = text2;
				spweb.Update();
			}
			catch (Exception ex)
			{
				base.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				spweb.ServerRelativeUrl = serverRelativeUrl;
			}
			return spweb;
		}

		// Token: 0x06010002 RID: 65538 RVA: 0x0064F6F4 File Offset: 0x0064D8F4
		private SPWeb GetWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
		{
			SerializationInfo info = infoHelper.Info;
			info.GetBoolean("IsRootWeb");
			Guid guid = new Guid(info.GetString("Id"));
			SPWeb spweb;
			if (!objectManager.IsSystemObject(guid, SPObjectType.Web) && objectManager.ImportSettings.RetainObjectIdentity)
			{
				spweb = objectManager.GetWeb(guid);
			}
			else
			{
				string webUrl = this.GetWebUrl(infoHelper, objectManager);
				spweb = objectManager.GetWeb(webUrl);
				if (spweb != null)
				{
					objectManager.MapObjectId(guid, spweb.ID);
				}
			}
			return spweb;
		}

		// Token: 0x06010003 RID: 65539 RVA: 0x0064F76C File Offset: 0x0064D96C
		private string GetWebUrl(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
		{
			SerializationInfo info = infoHelper.Info;
			Guid guid = new Guid(info.GetString("Id"));
			bool boolean = info.GetBoolean("IsRootWeb");
			string @string = info.GetString("ServerRelativeUrl");
			Guid guid2 = new Guid(info.GetString("ParentId"));
			return WebSerializer.GetWebUrl(guid, boolean, @string, guid2, objectManager);
		}

		// Token: 0x06010004 RID: 65540 RVA: 0x0064F7C8 File Offset: 0x0064D9C8
		private static string GetWebUrl(Guid webId, bool isRootWeb, string sourceServerRelativeUrl, Guid webParentId, ImportObjectManager objectManager)
		{
			string text = objectManager.GetTargetUrl(webId);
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
					string text2 = objectManager.ConvertToDestinationServerRelativeUrl(sourceServerRelativeUrl);
					text = SPUtility.ConvertToServiceRelUrl(text2, objectManager.Site.ServerRelativeUrl);
				}
				if (text.Length > 0)
				{
					objectManager.MapObjectUrl(webId, SPResourcePath.FromDecodedUrl(text));
				}
			}
			return text;
		}

		// Token: 0x06010005 RID: 65541 RVA: 0x0064F864 File Offset: 0x0064DA64
		private SPWeb CreateWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
		{
			SerializationInfo info = infoHelper.Info;
			string webUrl = this.GetWebUrl(infoHelper, objectManager);
			Guid guid = new Guid(info.GetString("Id"));
			uint @uint = info.GetUInt32("Language");
			Guid empty = Guid.Empty;
			if (infoHelper.Contains("RootFolderId"))
			{
				empty = new Guid(info.GetString("RootFolderId"));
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
			Guid empty2 = Guid.Empty;
			string text = null;
			if (objectManager.ImportSettings.AllowApps)
			{
				if (infoHelper.Contains("AppInstanceId"))
				{
					empty2 = new Guid(info.GetString("AppInstanceId"));
				}
				if (infoHelper.Contains("AppWebDomainId"))
				{
					text = info.GetString("AppWebDomainId");
				}
			}
			SPWeb spweb = objectManager.Site.CreateWeb(webUrl, null, null, @uint, flag2, objectManager.ImportSettings.RetainObjectIdentity ? guid : Guid.Empty, objectManager.ImportSettings.RetainObjectIdentity ? empty : Guid.Empty, !objectManager.ImportSettings.RetainObjectIdentity || !flag, empty2, text);
			bool flag3 = false;
			Guid guid2 = new Guid(info.GetString("ParentId"));
			if (objectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None && ((infoHelper.Contains("HasUniqueRoleDefinitions") && info.GetBoolean("HasUniqueRoleDefinitions")) || (!objectManager.ImportSettings.RetainObjectIdentity && flag2 && !objectManager.SourceIdMap.ContainsKey(guid2))))
			{
				spweb.BreakRoleDefinitionsInheritance(false, false);
				flag3 = true;
			}
			objectManager.Site.AllWebs.SetWebsDataAsDirty();
			if (!objectManager.ImportSettings.RetainObjectIdentity)
			{
				objectManager.MapObjectId(guid, spweb.ID);
				if (empty != Guid.Empty)
				{
					objectManager.MapObjectId(empty, spweb.RootFolder.UniqueId);
				}
			}
			if (flag3)
			{
				spweb.Close();
				spweb = objectManager.Site.OpenWeb(spweb.ID);
			}
			objectManager.SetCurrentWeb(spweb);
			return spweb;
		}

		// Token: 0x06010006 RID: 65542 RVA: 0x0064FA8C File Offset: 0x0064DC8C
		private static int GetWebTemplateId(SPWeb web, string webTemplateName, ImportObjectManager objectManager)
		{
			SPWebTemplateCollection webTemplates = objectManager.Site.GetWebTemplates(web.Language);
			SPWebTemplate spwebTemplate = null;
			try
			{
				spwebTemplate = webTemplates[webTemplateName];
			}
			catch (ArgumentException)
			{
			}
			if (spwebTemplate == null)
			{
				throw new SPException(SPResource.GetString("NoWebTemplatesDeleted", new object[] { webTemplateName }));
			}
			if (spwebTemplate != null)
			{
				return spwebTemplate.ID;
			}
			return -1;
		}

		// Token: 0x06010007 RID: 65543 RVA: 0x0064FAF4 File Offset: 0x0064DCF4
		private static void UpdatePropertiesInDatabase(SPWeb web, ImportObjectManager objectManager, string alternateCssUrl, string customizedCss, string customCJUrl, string securityProviderId, string themeComposite, DateTime timeCreated, int webTemplateId, int provisionConfig)
		{
			TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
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
				sqlCommand.Parameters["@AlternateCssUrl"].Value = ((alternateCssUrl == null) ? DBNull.Value : alternateCssUrl);
				sqlCommand.Parameters["@CustomizedCssFiles"].Value = ((customizedCss == null) ? DBNull.Value : customizedCss);
				sqlCommand.Parameters["@CustomCJUrl"].Value = ((customCJUrl == null) ? DBNull.Value : customCJUrl);
				sqlCommand.Parameters["@SecurityProviderId"].Value = ((securityProviderId == null) ? DBNull.Value : new Guid(securityProviderId));
				sqlCommand.Parameters["@ThemeComposite"].Value = ((themeComposite == null) ? DBNull.Value : themeComposite);
				sqlCommand.Parameters["@TimeCreated"].Value = ((timeCreated == DateTime.MinValue) ? DBNull.Value : timeCreated);
				sqlCommand.Parameters["@WebTemplateId"].Value = ((webTemplateId == -1) ? DBNull.Value : webTemplateId);
				sqlCommand.Parameters["@ProvisionConfig"].Value = ((provisionConfig == -1) ? DBNull.Value : provisionConfig);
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
		}

		// Token: 0x06010008 RID: 65544 RVA: 0x0064FE0C File Offset: 0x0064E00C
		private void UpdateEventReceivers(string tagReceivers, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (infoHelper.Contains(tagReceivers))
			{
				string @string = infoHelper.Info.GetString(tagReceivers);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("EventReceiver", xmlElement);
					eventReceiverSerializer.SetObjectData(web, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x06010009 RID: 65545 RVA: 0x0064FF00 File Offset: 0x0064E100
		private static void UpdateUserCustomActions(string tagUserCustomActions, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (string.IsNullOrEmpty(tagUserCustomActions))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603298U, ULSCat.msoulscat_WSS_Topology, "tagUserCustomActions", typeof(ArgumentNullException));
			}
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603299U, ULSCat.msoulscat_WSS_Topology, "web", typeof(ArgumentNullException));
			}
			if (infoHelper == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603300U, ULSCat.msoulscat_WSS_Topology, "infoHelper", typeof(ArgumentNullException));
			}
			if (infoHelper.Contains(tagUserCustomActions))
			{
				string @string = infoHelper.Info.GetString(tagUserCustomActions);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("UserCustomAction", xmlElement);
					userCustomActionSerializer.SetObjectData(web, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0601000A RID: 65546 RVA: 0x00650058 File Offset: 0x0064E258
		private void UpdateWebUserResources(string tagResources, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (infoHelper.Contains(tagResources))
			{
				string @string = infoHelper.Info.GetString(tagResources);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				ResourceSerializer resourceSerializer = new ResourceSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("Resource", xmlElement);
					resourceSerializer.SetObjectData(web, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0601000B RID: 65547 RVA: 0x0065014C File Offset: 0x0064E34C
		private void UpdateWebUserSolutions(string tagResources, SPWeb web, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (infoHelper.Contains(tagResources))
			{
				string @string = infoHelper.Info.GetString(tagResources);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				UserSolutionSerializer userSolutionSerializer = new UserSolutionSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("UserSolution", xmlElement);
					userSolutionSerializer.SetObjectData(web, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0601000C RID: 65548 RVA: 0x00650240 File Offset: 0x0064E440
		private static void IsWebTemplateCompatible(string sourceWebTemplateName, string destinationWebTemplateName)
		{
			if (string.IsNullOrEmpty(sourceWebTemplateName) || string.IsNullOrEmpty(destinationWebTemplateName))
			{
				return;
			}
			if (!destinationWebTemplateName.Equals(sourceWebTemplateName, StringComparison.OrdinalIgnoreCase) && !destinationWebTemplateName.Equals("STS#-1", StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("WebTemplateMisMatch", new object[] { sourceWebTemplateName, destinationWebTemplateName }));
			}
		}

		// Token: 0x020018B2 RID: 6322
		internal class ExportFeatureComparer : IComparer<ExportObject>
		{
			// Token: 0x17004E73 RID: 20083
			// (get) Token: 0x0601000D RID: 65549 RVA: 0x00650296 File Offset: 0x0064E496
			private static SPFeatureDefinitionCollection FeatureDefinitions
			{
				get
				{
					if (WebSerializer.ExportFeatureComparer.s_FeatureDefinitions == null)
					{
						WebSerializer.ExportFeatureComparer.s_FeatureDefinitions = SPFarm.Local.FeatureDefinitions;
					}
					return WebSerializer.ExportFeatureComparer.s_FeatureDefinitions;
				}
			}

			// Token: 0x17004E74 RID: 20084
			// (get) Token: 0x0601000E RID: 65550 RVA: 0x006502B3 File Offset: 0x0064E4B3
			private static SPFeatureDefinition.ActivationDependencyComparer FeatureComparer
			{
				get
				{
					if (WebSerializer.ExportFeatureComparer.s_FeatureComparer == null)
					{
						WebSerializer.ExportFeatureComparer.s_FeatureComparer = new SPFeatureDefinition.ActivationDependencyComparer(null, null);
					}
					return WebSerializer.ExportFeatureComparer.s_FeatureComparer;
				}
			}

			// Token: 0x0601000F RID: 65551 RVA: 0x006502D0 File Offset: 0x0064E4D0
			int IComparer<ExportObject>.Compare(ExportObject exportObject1, ExportObject exportObject2)
			{
				int num = ((IComparer<SPFeatureDefinition>)WebSerializer.ExportFeatureComparer.FeatureComparer).Compare(WebSerializer.ExportFeatureComparer.FeatureDefinitions[exportObject1.Id], WebSerializer.ExportFeatureComparer.FeatureDefinitions[exportObject2.Id]);
				if (num == 0)
				{
					SPFeature spfeature = exportObject1.SPObject as SPFeature;
					SPFeature spfeature2 = exportObject2.SPObject as SPFeature;
					if (spfeature.TimeActivated < spfeature2.TimeActivated)
					{
						num = -1;
					}
					else if (spfeature.TimeActivated > spfeature2.TimeActivated)
					{
						num = 1;
					}
				}
				return num;
			}

			// Token: 0x0400A0DF RID: 41183
			private static SPFeatureDefinitionCollection s_FeatureDefinitions;

			// Token: 0x0400A0E0 RID: 41184
			private static SPFeatureDefinition.ActivationDependencyComparer s_FeatureComparer;
		}
	}
}
