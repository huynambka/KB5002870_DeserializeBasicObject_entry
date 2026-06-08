using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Web;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000951 RID: 2385
	[Guid("BDEADF25-C265-11d0-BCED-00A0C90AB50F")]
	[ClassInterface(ClassInterfaceType.None)]
	internal class SPNativeConfigurationProvider : MarshalByRefObject, ISPNativeConfigurationProvider
	{
		// Token: 0x060062F4 RID: 25332 RVA: 0x002E7580 File Offset: 0x002E5780
		public void GetProperty(Guid id, int key, object arguments, out object value)
		{
			value = null;
			try
			{
				switch (key)
				{
				case 0:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					SPWebApplication spwebApplication = this.FindApplication(id);
					value = (spwebApplication.Parent as SPWebService).CreateActiveDirectoryAccounts;
					goto IL_195D;
				}
				case 1:
					value = SPWebService.ContentService.ActiveDirectoryDomain;
					goto IL_195D;
				case 2:
					value = SPWebService.ContentService.ActiveDirectoryOrganizationalUnit;
					goto IL_195D;
				case 3:
					value = this.FindApplication(id).SendLoginCredentialsByEmail;
					goto IL_195D;
				case 4:
					value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName).WebApplications.GetValue<SPAdministrationWebApplication>().ApplicationPool.Username;
					goto IL_195D;
				case 5:
				{
					SPWebApplication spwebApplication2 = null;
					if (SPFarm.Joined && id != Guid.Empty)
					{
						spwebApplication2 = this.FindApplication(id);
					}
					if (spwebApplication2 != null)
					{
						value = spwebApplication2.CellStorageWebServiceEnabled;
						goto IL_195D;
					}
					value = true;
					goto IL_195D;
				}
				case 6:
				{
					SPWebApplication spwebApplication3 = null;
					SPIisSettings spiisSettings = null;
					SPUrlZone spurlZone = (SPUrlZone)arguments;
					if (SPFarm.Joined && id != Guid.Empty)
					{
						spwebApplication3 = this.FindApplication(id);
					}
					if (spwebApplication3 != null)
					{
						spiisSettings = spwebApplication3.GetIisSettingsWithFallback(spurlZone);
					}
					if (spiisSettings != null)
					{
						value = spiisSettings.EnableClientIntegration;
						goto IL_195D;
					}
					value = true;
					goto IL_195D;
				}
				case 7:
					value = this.FindApplication(id).AlertsEnabled;
					goto IL_195D;
				case 8:
					value = this.FindApplication(id).AlertsLimited;
					goto IL_195D;
				case 9:
					value = this.FindApplication(id).AlertsMaximum;
					goto IL_195D;
				case 10:
					value = this.FindApplication(id).AlertsMaximumQuerySet;
					goto IL_195D;
				case 11:
				{
					SPWebApplication spwebApplication4 = this.FindApplication(id);
					SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection((SPWebService)spwebApplication4.Parent);
					SPAlertTemplate spalertTemplate = spalertTemplateCollection[(string)arguments];
					if (spalertTemplate == null)
					{
						spalertTemplate = spalertTemplateCollection.DefaultTemplate;
					}
					value = ((spalertTemplate == null) ? null : spalertTemplate.Xml);
					goto IL_195D;
				}
				case 12:
				{
					SPWebApplication spwebApplication5 = this.FindApplication(id);
					SPAlertTemplateCollection spalertTemplateCollection2 = new SPAlertTemplateCollection((SPWebService)spwebApplication5.Parent);
					SPAlertTemplate spalertTemplate2 = spalertTemplateCollection2[(string)arguments];
					if (spalertTemplate2 == null)
					{
						spalertTemplate2 = spalertTemplateCollection2.DefaultTemplate;
					}
					value = ((spalertTemplate2 == null) ? Guid.Empty : spalertTemplate2.Id);
					goto IL_195D;
				}
				case 13:
				{
					value = false;
					if (!SPFarm.Joined)
					{
						goto IL_195D;
					}
					SPWebApplication spwebApplication6 = this.FindApplication(id);
					if (spwebApplication6 != null)
					{
						value = spwebApplication6.AllowHighCharacterListFolderNames;
						goto IL_195D;
					}
					goto IL_195D;
				}
				case 14:
					value = this.FindApplication(id).AlwaysProcessDocuments;
					goto IL_195D;
				case 15:
				case 37:
				case 98:
				case 108:
					goto IL_1957;
				case 16:
					value = this.FindApplication(id).ApplicationPrincipalMaxRights;
					goto IL_195D;
				case 17:
				{
					List<string> list = new List<string>();
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication7 = this.FindApplication(id);
						if (spwebApplication7 != null)
						{
							foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
							{
								SPUrlZone spurlZone2 = (SPUrlZone)obj;
								list.Add(spwebApplication7.GetResponseUri(spurlZone2).ToString());
							}
						}
					}
					value = list.ToArray();
					goto IL_195D;
				}
				case 18:
					value = this.EffectiveAntivirusSettings.AllowDownload;
					goto IL_195D;
				case 19:
					value = this.EffectiveAntivirusSettings.CleaningEnabled;
					goto IL_195D;
				case 20:
					value = this.EffectiveAntivirusSettings.DownloadScanEnabled;
					goto IL_195D;
				case 21:
					value = this.EffectiveAntivirusSettings.NumberOfThreads;
					goto IL_195D;
				case 22:
					value = (int)this.EffectiveAntivirusSettings.Timeout.TotalSeconds;
					goto IL_195D;
				case 23:
					value = this.EffectiveAntivirusSettings.UploadScanEnabled;
					goto IL_195D;
				case 24:
					value = this.EffectiveAntivirusSettings.GetVendorId();
					goto IL_195D;
				case 25:
					value = this.EffectiveAntivirusSettings.VendorUpdateCount;
					goto IL_195D;
				case 26:
					value = this.EffectiveAntivirusSettings.SkipSearchCrawl;
					goto IL_195D;
				case 27:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					string text = SPFileExtensionUtil.NormalizeFileType((string)arguments);
					SPWebApplication spwebApplication8 = this.FindApplication(id);
					value = spwebApplication8.InternalBlockedFileExtensions.ContainExtension(text);
					goto IL_195D;
				}
				case 28:
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					value = this.FindApplication(id).FormDigestSettings.Enabled;
					goto IL_195D;
				case 29:
					value = this.FindApplication(id).FormDigestSettings.Expires;
					goto IL_195D;
				case 30:
					value = Convert.ToInt32(this.FindApplication(id).FormDigestSettings.Timeout.TotalMinutes);
					goto IL_195D;
				case 31:
					value = this.FindApplication(id).CascadeDeleteTimeoutMultiplier;
					goto IL_195D;
				case 32:
					value = this.FindApplication(id).CascadeDeleteMaximumItemLimit;
					goto IL_195D;
				case 33:
					value = this.FindApplication(id).ChangeLogExpirationEnabled;
					goto IL_195D;
				case 34:
					value = this.FindApplication(id).ChangeLogRetentionPeriod.Days;
					goto IL_195D;
				case 35:
					if (SPFarm.Joined)
					{
						value = SPFarm.Local.Services.GetValue<SPDatabaseService>().CommandTimeout;
						goto IL_195D;
					}
					value = 0;
					goto IL_195D;
				case 36:
				{
					string[] array;
					if (id.Equals(Guid.Empty))
					{
						array = new string[5];
						SPConfigurationDatabase local = SPConfigurationDatabase.Local;
						array[0] = SPSqlConnectionString.GetNormalizedDataSource(local.Server.Name, local.ServiceInstance.Name);
						array[1] = local.Name;
						array[2] = local.Username;
						array[3] = local.Password;
						array[4] = local.Id.ToString("B");
					}
					else
					{
						array = new string[4];
						SPContentDatabase spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(id);
						if (spcontentDatabase == null)
						{
							throw new ArgumentException();
						}
						array[0] = SPSqlConnectionString.GetNormalizedDataSource(spcontentDatabase.Server, spcontentDatabase.ServiceInstance.Name);
						array[1] = spcontentDatabase.Name;
						array[2] = spcontentDatabase.Username;
						array[3] = spcontentDatabase.Password;
					}
					value = array;
					goto IL_195D;
				}
				case 38:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					SPWebApplication spwebApplication9 = this.FindApplication(id);
					string text2 = (string)arguments;
					ICollection<string> allowedInlineDownloadedMimeTypes = spwebApplication9.AllowedInlineDownloadedMimeTypes;
					value = !allowedInlineDownloadedMimeTypes.Contains(text2);
					goto IL_195D;
				}
				case 39:
				{
					SPWebApplication spwebApplication10 = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName).WebApplications[id];
					if (spwebApplication10 == null && SPAdministrationWebApplication.Local.Id.Equals(id))
					{
						spwebApplication10 = SPAdministrationWebApplication.Local;
					}
					if (spwebApplication10 == null)
					{
						throw new ArgumentException();
					}
					SPContentDatabaseCollection contentDatabases = spwebApplication10.ContentDatabases;
					string[] array2;
					if (contentDatabases.Count == 0)
					{
						array2 = new string[] { Guid.Empty.ToString() };
					}
					else
					{
						array2 = new string[contentDatabases.Count];
						int num = 0;
						foreach (SPContentDatabase spcontentDatabase2 in contentDatabases)
						{
							array2[num++] = spcontentDatabase2.Id.ToString();
						}
					}
					value = array2;
					goto IL_195D;
				}
				case 40:
					value = this.FindApplication(id).AutomaticallyDeleteUnusedSiteCollections;
					goto IL_195D;
				case 41:
					value = this.FindApplication(id).UnusedSiteNotificationPeriod.Days;
					goto IL_195D;
				case 42:
					value = this.FindApplication(id).UnusedSiteNotificationsBeforeDeletion;
					goto IL_195D;
				case 43:
					value = this.FindApplication(id).SendUnusedSiteCollectionNotifications;
					goto IL_195D;
				case 44:
					if (!SPFarm.Joined)
					{
						value = -1;
						goto IL_195D;
					}
					value = this.FindApplication(id).DefaultTimeZone;
					goto IL_195D;
				case 45:
					if (SPFarm.Joined)
					{
						value = Convert.ToInt32(SPWebService.ContentService.DynamicClaimCacheTimeout.TotalMinutes);
						goto IL_195D;
					}
					value = 5;
					goto IL_195D;
				case 46:
					value = this.FindApplication(id).EventLogRetentionPeriod.Days;
					goto IL_195D;
				case 47:
					value = this.FindApplication(id).EventHandlersEnabled;
					goto IL_195D;
				case 48:
					if (SPFarm.Joined)
					{
						value = SPFarm.Local.FeatureDefinitionsRevisionCount;
						goto IL_195D;
					}
					value = -1;
					goto IL_195D;
				case 49:
					if (SPFarm.Joined)
					{
						value = this.FindApplication(id).ForceseekEnabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 50:
					value = this.FindApplication(id).FileNotFoundPage;
					goto IL_195D;
				case 51:
					value = false;
					goto IL_195D;
				case 52:
					if (SPFarm.Joined)
					{
						value = SPWebService.ContentService.HtmlTransformSettings.Enabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 53:
					value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.ServerLocation;
					goto IL_195D;
				case 54:
					value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.MaximumCacheSize;
					goto IL_195D;
				case 55:
					value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.MaximumFileSize;
					goto IL_195D;
				case 56:
					value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.Timeout.TotalSeconds;
					goto IL_195D;
				case 57:
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication11 = this.FindApplication(id);
						string text3 = (string)arguments;
						value = spwebApplication11.GetMaxFileSizeForExtensionInBytes((text3 == null) ? null : Microsoft.SharePoint.Utilities.SPUtility.GetUrlLeafExtension(text3));
						goto IL_195D;
					}
					value = 10737418240L;
					goto IL_195D;
				case 58:
					value = 1;
					goto IL_195D;
				case 59:
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication12 = this.FindApplication(id);
						value = spwebApplication12.MaxItemsPerThrottledOperationOverride;
						goto IL_195D;
					}
					value = 20000;
					goto IL_195D;
				case 60:
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication13 = this.FindApplication(id);
						value = spwebApplication13.AllowOMCodeOverrideThrottleSettings;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 61:
					value = SPFarm.Local.Services.GetValue<SPWebService>().MaxTemplateDocumentSize;
					goto IL_195D;
				case 62:
				{
					SPWebApplication spwebApplication14 = this.FindApplication(id);
					value = spwebApplication14.DaysToShowNewIndicator;
					goto IL_195D;
				}
				case 63:
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication15 = this.FindApplication(id);
						value = spwebApplication15.OfficialFileName;
						goto IL_195D;
					}
					value = null;
					goto IL_195D;
				case 64:
				{
					SPWebApplication spwebApplication16 = this.FindApplication(id);
					if (!(spwebApplication16 != null))
					{
						goto IL_195D;
					}
					SPOutboundMailServiceInstance outboundMailServiceInstance = spwebApplication16.OutboundMailServiceInstance;
					if (outboundMailServiceInstance != null)
					{
						bool flag = SPMailMessageHelper.IsManagedSmtpClientRequired(spwebApplication16.Farm);
						value = new string[]
						{
							outboundMailServiceInstance.Server.Address,
							spwebApplication16.OutboundMailSenderAddress,
							spwebApplication16.OutboundMailReplyToAddress,
							spwebApplication16.OutboundMailCodePage.ToString(NumberFormatInfo.InvariantInfo),
							flag.ToString()
						};
						goto IL_195D;
					}
					value = new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty
					};
					goto IL_195D;
				}
				case 65:
				{
					SPWebService value2 = SPFarm.Local.Services.GetValue<SPWebService>();
					SPDocumentParser spdocumentParser = null;
					value2.PluggableParsers.TryGetValue((string)arguments, out spdocumentParser);
					if (spdocumentParser != null)
					{
						value = spdocumentParser.ClassId;
						goto IL_195D;
					}
					value = Guid.Empty;
					goto IL_195D;
				}
				case 66:
				{
					SPWebApplication spwebApplication17 = this.FindApplication(id);
					value = spwebApplication17.PresenceEnabled;
					goto IL_195D;
				}
				case 67:
					value = this.FindApplication(id).RecycleBinCleanupEnabled;
					goto IL_195D;
				case 68:
					value = this.FindApplication(id).RecycleBinEnabled;
					goto IL_195D;
				case 69:
					value = this.FindApplication(id).RecycleBinRetentionPeriod;
					goto IL_195D;
				case 70:
					value = this.FindApplication(id).SecondStageRecycleBinQuota;
					goto IL_195D;
				case 71:
				{
					byte[] array3 = id.ToByteArray();
					int num2 = Convert.ToInt32(array3[0]) + Convert.ToInt32(array3[1]) * 256;
					SPWebService contentService = SPWebService.ContentService;
					if (contentService == null)
					{
						throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
					}
					using (IEnumerator<SPPersistedCustomWebTemplate> enumerator3 = contentService.GalleryCustomTemplates.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							SPPersistedCustomWebTemplate sppersistedCustomWebTemplate = enumerator3.Current;
							if (sppersistedCustomWebTemplate.GlobalId == num2)
							{
								value = sppersistedCustomWebTemplate.TemplateImage.Id;
								break;
							}
						}
						goto IL_195D;
					}
					break;
				}
				case 72:
					break;
				case 73:
					value = SPFarm.Local.TimerService.LockTimeout;
					goto IL_195D;
				case 74:
					if (SPFarm.Joined)
					{
						SPWebApplication spwebApplication18 = this.FindApplication(id);
						SPUrlZone spurlZone3 = (SPUrlZone)arguments;
						value = spwebApplication18.ZonePolicies(spurlZone3).PolicyCache;
						goto IL_195D;
					}
					value = SPPolicyCollection.NullPolicyCache;
					goto IL_195D;
				case 75:
				{
					SPSite spsite = new SPSite(id, new SPUserToken(null));
					value = spsite.Url;
					goto IL_195D;
				}
				case 76:
				{
					SPOutboundMailServiceInstance outboundMailServiceInstance2 = this.FindApplication(id).OutboundMailServiceInstance;
					if (outboundMailServiceInstance2 != null)
					{
						value = outboundMailServiceInstance2.Server.Address;
						goto IL_195D;
					}
					value = string.Empty;
					goto IL_195D;
				}
				case 77:
				{
					SPWebApplication spwebApplication19 = this.FindApplication(id);
					value = spwebApplication19.BrowserFileHandling == SPBrowserFileHandling.Strict;
					goto IL_195D;
				}
				case 78:
					value = this.FindApplication(id).SyndicationEnabled;
					goto IL_195D;
				case 79:
					if (SPFarm.Joined)
					{
						SPIncomingEmailService value3 = SPFarm.Local.Services.GetValue<SPIncomingEmailService>();
						value = value3.Enabled && value3.UseDirectoryManagementService;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 80:
				{
					SPWebApplication spwebApplication20 = this.FindApplication(id);
					List<string> list2 = new List<string>();
					foreach (object obj2 in spwebApplication20.Prefixes)
					{
						SPPrefix spprefix = (SPPrefix)obj2;
						if (spprefix.PrefixType == SPPrefixType.WildcardInclusion)
						{
							list2.Add(spprefix.Name);
						}
					}
					value = list2.ToArray();
					goto IL_195D;
				}
				case 81:
				{
					List<string> list3 = new List<string>();
					foreach (object obj3 in SPWebService.ContentService.HostHeaderPrefixes)
					{
						SPPrefix spprefix2 = (SPPrefix)obj3;
						if (spprefix2.PrefixType == SPPrefixType.WildcardInclusion)
						{
							list3.Add(spprefix2.Name);
						}
					}
					value = list3.ToArray();
					goto IL_195D;
				}
				case 82:
				{
					SPWebService value4 = SPFarm.Local.Services.GetValue<SPWebService>();
					SPDocumentParser spdocumentParser2 = null;
					value4.PluggableParsers.TryGetValue((string)arguments, out spdocumentParser2);
					if (spdocumentParser2 != null)
					{
						value = spdocumentParser2.ProgId;
						goto IL_195D;
					}
					value = string.Empty;
					goto IL_195D;
				}
				case 83:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSEnabled;
					goto IL_195D;
				case 84:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmAddinsEnabled;
					goto IL_195D;
				case 85:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSUseAD;
					goto IL_195D;
				case 86:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSCertServer;
					goto IL_195D;
				case 87:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmChanges;
					goto IL_195D;
				case 88:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmUseOauth;
					goto IL_195D;
				case 89:
					if (SPFarm.Joined)
					{
						value = SPWebService.ContentService.LargeFileChunkSize;
						goto IL_195D;
					}
					value = 5209920;
					goto IL_195D;
				case 90:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					string text4 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
					SPWebApplication spwebApplication21 = this.FindApplication(id);
					value = spwebApplication21.InternalBlockedViewAuditFileExtensions.ContainExtension(text4);
					goto IL_195D;
				}
				case 91:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					SPWebApplication spwebApplication22 = this.FindApplication(id);
					value = spwebApplication22.ListViewAuditEnabled;
					goto IL_195D;
				}
				case 92:
				{
					SPWriterServiceInstance local2 = SPWriterServiceInstance.Local;
					value = false;
					if (local2 != null)
					{
						value = local2.IsEnabled();
						goto IL_195D;
					}
					goto IL_195D;
				}
				case 93:
				{
					SPWriterServiceInstance local3 = SPWriterServiceInstance.Local;
					value = null;
					if (local3 != null)
					{
						value = SPWriterServiceInstance.OnIdentify();
						goto IL_195D;
					}
					goto IL_195D;
				}
				case 94:
				{
					SPWriterServiceInstance local4 = SPWriterServiceInstance.Local;
					value = null;
					if (local4 != null)
					{
						value = SPWriterServiceInstance.OnPreBackup((object[,])arguments);
						goto IL_195D;
					}
					goto IL_195D;
				}
				case 95:
				{
					SPWriterServiceInstance local5 = SPWriterServiceInstance.Local;
					value = null;
					if (local5 != null)
					{
						value = SPWriterServiceInstance.OnPostRestore((object[,])arguments, false);
						goto IL_195D;
					}
					goto IL_195D;
				}
				case 96:
				{
					if (!SPFarm.Joined)
					{
						value = "";
						goto IL_195D;
					}
					SPIncomingEmailService value5 = SPFarm.Local.Services.GetValue<SPIncomingEmailService>();
					if (value5.Enabled && value5.UseDirectoryManagementService)
					{
						value = value5.ServerDisplayAddress;
						goto IL_195D;
					}
					value = "";
					goto IL_195D;
				}
				case 97:
					if (SPFarm.Joined)
					{
						value = Convert.ToInt32(SPWebService.ContentService.TokenTimeout.TotalMinutes);
						goto IL_195D;
					}
					value = 1440;
					goto IL_195D;
				case 99:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = SPWebService.ContentService.VhresultEnabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 100:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = SPWebService.ContentService.RefCountTrackingEnabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 101:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = SPWebService.ContentService.RefCountCallStackTrackingEnabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 102:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = SPWebService.ContentService.RefCountTrackingAutoReleaseEnabled;
						goto IL_195D;
					}
					value = false;
					goto IL_195D;
				case 103:
				{
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					if (spmonitoredScope != null)
					{
						value = spmonitoredScope.Id;
						goto IL_195D;
					}
					value = Guid.Empty;
					goto IL_195D;
				}
				case 104:
					value = this.FindApplication(id).MaxItemsPerThrottledOperation;
					goto IL_195D;
				case 105:
					if (SPFarm.Joined)
					{
						value = SPWebService.ContentService.FileReadChunkSize;
						goto IL_195D;
					}
					value = 64320;
					goto IL_195D;
				case 106:
				{
					SPUrlZone spurlZone4 = (SPUrlZone)arguments;
					value = this.FindApplication(id).RequireDynamicCanary(spurlZone4);
					goto IL_195D;
				}
				case 107:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					string text5 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
					SPWebApplication spwebApplication23 = this.FindApplication(id);
					value = spwebApplication23.InternalWebFileExtensions.ContainExtension(text5);
					goto IL_195D;
				}
				case 109:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = Convert.ToInt32(SPWebService.ContentService.SMTPTimeout.TotalSeconds);
						goto IL_195D;
					}
					value = 90;
					goto IL_195D;
				case 110:
				{
					SPWebApplication spwebApplication24 = this.FindApplication(id);
					if (spwebApplication24.ExternalUrlZone != null)
					{
						value = spwebApplication24.ExternalUrlZone;
						goto IL_195D;
					}
					value = SPUrlZone.Default;
					goto IL_195D;
				}
				case 111:
				{
					SPWebApplication spwebApplication25 = this.FindApplication(id);
					value = spwebApplication25.UseExternalUrlZoneForAlerts;
					goto IL_195D;
				}
				case 112:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmSubscriptionScopeSettingsEnabled;
					goto IL_195D;
				case 113:
				{
					if (id.Equals(Guid.Empty))
					{
						SPConfigurationDatabase local6 = SPConfigurationDatabase.Local;
						value = local6.IsReadOnly;
						goto IL_195D;
					}
					SPDatabase spdatabase = (SPDatabase)SPFarm.Local.GetObject(id);
					if (spdatabase == null)
					{
						throw new ArgumentException();
					}
					value = spdatabase.IsReadOnly;
					goto IL_195D;
				}
				case 114:
					value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmServiceAuthenticationCertificateName;
					goto IL_195D;
				case 115:
					value = this.FindApplication(id).UseClaimsAuthentication;
					goto IL_195D;
				case 116:
					if (SPFarm.Joined && SPWebService.ContentService != null)
					{
						value = SPWebService.ContentService.RefCountTrackingMaxCallStacks;
						goto IL_195D;
					}
					value = 32;
					goto IL_195D;
				case 117:
					value = this.EffectiveAntivirusSettings.AllowQuarantinedFileDownload;
					goto IL_195D;
				case 118:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					string text6 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
					SPWebApplication spwebApplication26 = this.FindApplication(id);
					value = SPFilePostProcessorJob.CanExtensionBePostProcessed(spwebApplication26, text6);
					goto IL_195D;
				}
				case 119:
				{
					if (!SPFarm.Joined)
					{
						value = false;
						goto IL_195D;
					}
					SPContentDatabase spcontentDatabase3 = (SPContentDatabase)SPFarm.Local.GetObject(id);
					if (spcontentDatabase3 == null)
					{
						throw new ArgumentException();
					}
					string text7 = (string)arguments;
					value = spcontentDatabase3.StoredProceduresSchemaVersion >= new Version(text7);
					goto IL_195D;
				}
				case 120:
					value = this.EffectiveAntivirusSettings.GuestUserDownloadScanEnabled;
					goto IL_195D;
				case 121:
					value = this.EffectiveAntivirusSettings.MaxScanFileSize;
					goto IL_195D;
				case 122:
					value = this.EffectiveAntivirusSettings.MaxGuestUserDownloadScanFileSize;
					goto IL_195D;
				default:
					goto IL_1957;
				}
				SPTimerService timerService = SPFarm.Local.TimerService;
				value = new string[]
				{
					timerService.SweepSchedule.ToString(),
					timerService.LockRefreshSchedule.ToString()
				};
				goto IL_195D;
				IL_1957:
				throw new ArgumentException();
				IL_195D:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946108788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the {0} property.  {1}", new object[]
				{
					((VnativeProperty)key).ToString(),
					ex.Message
				});
				throw;
			}
		}

		// Token: 0x17001BFA RID: 7162
		// (get) Token: 0x060062F5 RID: 25333 RVA: 0x002E8FC0 File Offset: 0x002E71C0
		private SPAntivirusSettings EffectiveAntivirusSettings
		{
			get
			{
				SPAntivirusSettings spantivirusSettings;
				if (SPFarm.Joined)
				{
					SPFarm local = SPFarm.Local;
					SPServiceCollection services = local.Services;
					SPWebService value = services.GetValue<SPWebService>();
					spantivirusSettings = value.AntivirusSettings;
				}
				else
				{
					spantivirusSettings = new SPAntivirusSettings();
				}
				return spantivirusSettings;
			}
		}

		// Token: 0x060062F6 RID: 25334 RVA: 0x002E8FFC File Offset: 0x002E71FC
		public void LookupSiteV2(string requestUrl, bool swapSchemesForPathBasedSites, int iisInstanceId, ref int zone, ref Guid siteId, ref StorePath siteServerRelativeUrl, ref StorePath siteFullUrl, out Guid appId, out Guid databaseId, out Guid siteSubscriptionId, out string databaseServer, out string databaseName, out string databaseUsername, out string databasePassword, out int databaseVersionMajor, out int databaseVersionMinor, out int databaseVersionBuild, out int databaseVersionRevision, out int sprocsVersionMajor, out int sprocsVersionMinor, out int sprocsVersionBuild, out int sprocsVersionRevision, out bool useHostHeaderForSiteName, out bool hostHeaderSiteSchemeIsHttps, out bool incompatibleDatabaseVersion, out bool lookupRequiredContext, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appDomain, out string requestAppWebDomainId, out string appSiteDomainPrefix)
		{
			string text;
			string text2;
			this.LookupSite(requestUrl, swapSchemesForPathBasedSites, iisInstanceId, ref zone, ref siteId, out text, out text2, out appId, out databaseId, out siteSubscriptionId, out databaseServer, out databaseName, out databaseUsername, out databasePassword, out databaseVersionMajor, out databaseVersionMinor, out databaseVersionBuild, out databaseVersionRevision, out sprocsVersionMajor, out sprocsVersionMinor, out sprocsVersionBuild, out sprocsVersionRevision, out useHostHeaderForSiteName, out hostHeaderSiteSchemeIsHttps, out incompatibleDatabaseVersion, out lookupRequiredContext, out appWebRequest, out appHostHeaderRedirectDomain, out appDomain, out requestAppWebDomainId, out appSiteDomainPrefix);
			StorePathFactory.ConvertUnsafe(text, out siteServerRelativeUrl);
			StorePathFactory.ConvertUnsafe(text2, out siteFullUrl);
		}

		// Token: 0x060062F7 RID: 25335 RVA: 0x002E905C File Offset: 0x002E725C
		public void LookupSite(string requestUrl, bool swapSchemesForPathBasedSites, int iisInstanceId, ref int zone, ref Guid siteId, out string siteServerRelativeUrl, out string siteFullUrl, out Guid appId, out Guid databaseId, out Guid siteSubscriptionId, out string databaseServer, out string databaseName, out string databaseUsername, out string databasePassword, out int databaseVersionMajor, out int databaseVersionMinor, out int databaseVersionBuild, out int databaseVersionRevision, out int sprocsVersionMajor, out int sprocsVersionMinor, out int sprocsVersionBuild, out int sprocsVersionRevision, out bool useHostHeaderForSiteName, out bool hostHeaderSiteSchemeIsHttps, out bool incompatibleDatabaseVersion, out bool lookupRequiredContext, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appDomain, out string requestAppWebDomainId, out string appSiteDomainPrefix)
		{
			requestAppWebDomainId = null;
			if (iisInstanceId != -1)
			{
				SPThreadContext.Items["INSTANCE_ID"] = iisInstanceId;
			}
			SPSite spsite;
			if (string.IsNullOrEmpty(requestUrl))
			{
				spsite = new SPSite(siteId, (SPUrlZone)zone);
			}
			else
			{
				spsite = new SPSite(SPFarm.Local, new Uri(requestUrl), true, swapSchemesForPathBasedSites, new SPUserToken(null), false);
			}
			using (spsite)
			{
				if (iisInstanceId != -1)
				{
					SPThreadContext.Items.Remove("INSTANCE_ID");
				}
				this.GetSiteProperties(spsite, out siteServerRelativeUrl, out siteFullUrl, out zone, out appId, out siteId, out databaseId, out siteSubscriptionId, out databaseServer, out databaseName, out databaseUsername, out databasePassword, out databaseVersionMajor, out databaseVersionMinor, out databaseVersionBuild, out databaseVersionRevision, out sprocsVersionMajor, out sprocsVersionMinor, out sprocsVersionBuild, out sprocsVersionRevision, out useHostHeaderForSiteName, out hostHeaderSiteSchemeIsHttps, out incompatibleDatabaseVersion, out lookupRequiredContext, out appWebRequest, out appHostHeaderRedirectDomain, out appDomain, out appSiteDomainPrefix);
			}
			if (!string.IsNullOrEmpty(requestUrl))
			{
				Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(new Uri(requestUrl), ref requestAppWebDomainId);
				return;
			}
			Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(new Uri(siteFullUrl), ref requestAppWebDomainId);
		}

		// Token: 0x060062F8 RID: 25336 RVA: 0x002E9150 File Offset: 0x002E7350
		private void GetSiteProperties(SPSite site, out string siteServerRelativeUrl, out string siteFullUrl, out int zone, out Guid appId, out Guid siteId, out Guid databaseId, out Guid siteSubscriptionId, out string databaseServer, out string databaseName, out string databaseUsername, out string databasePassword, out int databaseVersionMajor, out int databaseVersionMinor, out int databaseVersionBuild, out int databaseVersionRevision, out int sprocsVersionMajor, out int sprocsVersionMinor, out int sprocsVersionBuild, out int sprocsVersionRevision, out bool useHostHeaderForSiteName, out bool hostHeaderSiteSchemeIsHttps, out bool incompatibleDatabaseVersion, out bool lookupRequiredContext, out bool appWebRequest, out string strAppHostHeaderRedirectDomain, out string appDomain, out string appSiteDomainPrefix)
		{
			incompatibleDatabaseVersion = false;
			useHostHeaderForSiteName = site.HostHeaderIsSiteName;
			siteServerRelativeUrl = site.ServerRelativeUrl;
			zone = (int)site.Zone;
			appId = site.WebApplication.Id;
			siteId = site.ID;
			SPContentDatabase contentDatabase = site.ContentDatabase;
			lookupRequiredContext = site.m_LookupRequiredContext;
			appWebRequest = site.AppWebRequest;
			appSiteDomainPrefix = site.AppSiteDomainPrefix;
			strAppHostHeaderRedirectDomain = site.AppHostHeaderRedirectDomain;
			siteSubscriptionId = ((site.SiteSubscription != null) ? site.SiteSubscription.Id.Id : Guid.Empty);
			if (useHostHeaderForSiteName)
			{
				SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(new Uri(site.Url));
				hostHeaderSiteSchemeIsHttps = SPHostHeaderSiteUriScheme.Https == sphostHeaderSiteUriScheme;
			}
			else
			{
				hostHeaderSiteSchemeIsHttps = false;
			}
			siteFullUrl = site.Url;
			databaseId = contentDatabase.Id;
			try
			{
				contentDatabase.ValidateBackwardsCompatibility();
			}
			catch (SPUpgradeException)
			{
				incompatibleDatabaseVersion = true;
			}
			databaseServer = SPSqlConnectionString.GetNormalizedDataSource(contentDatabase.Server, contentDatabase.ServiceInstance.Name);
			databaseName = contentDatabase.Name;
			databaseUsername = contentDatabase.Username;
			databasePassword = contentDatabase.Password;
			Version schemaVersion = contentDatabase.SchemaVersion;
			databaseVersionMajor = ((schemaVersion == null) ? 0 : schemaVersion.Major);
			databaseVersionMinor = ((schemaVersion == null) ? 0 : schemaVersion.Minor);
			databaseVersionBuild = ((schemaVersion == null) ? 0 : schemaVersion.Build);
			databaseVersionRevision = ((schemaVersion == null) ? 0 : schemaVersion.Revision);
			Version storedProceduresSchemaVersion = contentDatabase.StoredProceduresSchemaVersion;
			sprocsVersionMajor = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Major);
			sprocsVersionMinor = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Minor);
			sprocsVersionBuild = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Build);
			sprocsVersionRevision = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Revision);
			appDomain = string.Empty;
			if (SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains)
			{
				AppManagementService local = AppManagementService.Local;
				if (null != local && !string.IsNullOrEmpty(local.AppDomain))
				{
					appDomain = local.AppDomain;
					return;
				}
			}
			else
			{
				appDomain = site.WebApplication.AppDomains.GetAppDomain(site.Zone);
			}
		}

		// Token: 0x060062F9 RID: 25337 RVA: 0x002E9390 File Offset: 0x002E7590
		internal bool CheckScanRules(SPWebApplication webApp, long bodySize, string fullUrl)
		{
			if (webApp.AMSIBodyScanMode <= 0)
			{
				ULS.SendTraceTag(506339922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Body scan mode. webApp.AMSIBodyScanMode == Disabled. fullUrl:{0}", new object[] { fullUrl });
				return false;
			}
			if (bodySize > webApp.AMSIContentSizeLimit)
			{
				ULS.SendTraceTag(507090910U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Size rule. bodySize > AMSIContentSizeLimit. bodySize:{0}, AMSIContentSizeLimit:{1}", new object[] { bodySize, webApp.AMSIContentSizeLimit });
				return false;
			}
			Uri uri = new Uri(fullUrl);
			string absolutePath = uri.AbsolutePath;
			bool flag = webApp.CheckAMSIEndpointRule(absolutePath);
			ULS.SendTraceTag(506869702U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Endpoint rule. output. fullUrl:{0}, ShouldEndpointScan:{1}, reviewing incomingReqPath:{2}", new object[] { fullUrl, flag, absolutePath });
			return flag;
		}

		// Token: 0x060062FA RID: 25338 RVA: 0x002E945C File Offset: 0x002E765C
		public void GetSPAMSIShouldScanBodyFlag(string url, long bodySize, out bool shouldScanFlag)
		{
			ULS.SendTraceTag(507070353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.begin url:{0}, bodySize:{1}", new object[] { url, bodySize });
			shouldScanFlag = false;
			try
			{
				if (SPFarm.Joined)
				{
					SPWebApplication spwebApplication = SPWebApplication.Lookup(new Uri(url));
					if (spwebApplication == null)
					{
						ULS.SendTraceTag(506869701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag. webApp is null. url:{0}", new object[] { url });
						return;
					}
					bool flag = this.CheckScanRules(spwebApplication, bodySize, url);
					ULS.SendTraceTag(506869699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag. CheckScanRules result.  url:{0}, checkRuleResult:{1}", new object[] { url, flag });
					shouldScanFlag = flag;
					if (!flag)
					{
						return;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(507070352U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag: Encountered an exception: {0}", new object[] { ex.ToString() });
				shouldScanFlag = false;
			}
			ULS.SendTraceTag(506869698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.end url:{0}, shouldScanFlag:{1}", new object[] { url, shouldScanFlag });
		}

		// Token: 0x060062FB RID: 25339 RVA: 0x002E9594 File Offset: 0x002E7794
		public void GetCommonApplicationProperties(Guid applicationId, int currentZone, out bool recycleBinEnabled, out int newIndicatorCutOff, out bool presenceEnabled, out bool syndicationEnabled, out bool multipleAppDomainsEnabled, out object securityPolicyCache, out object zoneUrls, out object appDomains, out object officialFileNames, out int queryResultMax, out int listscopesMax, out int queryLookupFieldsMax, out bool clientObjectModelRequiresUseRemoteAPIsPermission, out bool allowPoundPercentInPath)
		{
			try
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				multipleAppDomainsEnabled = SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains;
				if (SPFarm.Joined)
				{
					SPWebApplication spwebApplication = this.FindApplication(applicationId);
					recycleBinEnabled = spwebApplication.RecycleBinEnabled;
					newIndicatorCutOff = spwebApplication.DaysToShowNewIndicator;
					presenceEnabled = spwebApplication.PresenceEnabled;
					syndicationEnabled = spwebApplication.SyndicationEnabled;
					allowPoundPercentInPath = spwebApplication.AllowSpecialCharactersInFileFolderNames;
					securityPolicyCache = spwebApplication.ZonePolicies((SPUrlZone)currentZone).PolicyCache;
					foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
					{
						SPUrlZone spurlZone = (SPUrlZone)obj;
						list.Add(spwebApplication.GetResponseUri(spurlZone).OriginalString);
					}
					if (multipleAppDomainsEnabled)
					{
						foreach (object obj2 in Enum.GetValues(typeof(SPUrlZone)))
						{
							SPUrlZone spurlZone2 = (SPUrlZone)obj2;
							list2.Add(spwebApplication.AppDomains.GetAppDomain(spurlZone2));
						}
					}
					if (HttpContext.Current != null)
					{
						for (int i = 0; i < spwebApplication.OfficialFileHosts.Count; i++)
						{
							SPOfficialFileHost spofficialFileHost = spwebApplication.OfficialFileHosts[i];
							if (spofficialFileHost.ShowOnSendToMenu)
							{
								string text = spofficialFileHost.UniqueId.ToString();
								string text2 = OfficialFile.OfficialFileActionAsString[(int)spofficialFileHost.Action];
								string text3 = spofficialFileHost.OfficialFileName.Replace(SPNativeConfigurationProvider.AttributeListSecondaryEncodedDelimiter, SPNativeConfigurationProvider.AttributeListSecondaryEncodedDelimiterEncoded);
								string text4 = text3.Replace(SPNativeConfigurationProvider.AttributeListDelimiter, SPNativeConfigurationProvider.AttributeListDelimiterEncoded);
								list3.Add(text4 + (SPNativeConfigurationProvider.AttributeListDelimiter + text) + (SPNativeConfigurationProvider.AttributeListDelimiter + text2));
							}
						}
					}
					queryResultMax = (int)spwebApplication.MaxItemsPerThrottledOperation;
					listscopesMax = (int)spwebApplication.MaxUniquePermScopesPerList;
					queryLookupFieldsMax = (int)spwebApplication.MaxQueryLookupFields;
					SPIisSettings iisSettingsWithFallback = spwebApplication.GetIisSettingsWithFallback((SPUrlZone)currentZone);
					if (iisSettingsWithFallback == null)
					{
						clientObjectModelRequiresUseRemoteAPIsPermission = true;
					}
					else
					{
						clientObjectModelRequiresUseRemoteAPIsPermission = iisSettingsWithFallback.ClientObjectModelRequiresUseRemoteAPIsPermission;
					}
				}
				else
				{
					recycleBinEnabled = true;
					newIndicatorCutOff = 2;
					presenceEnabled = true;
					syndicationEnabled = false;
					securityPolicyCache = SPPolicyCollection.NullPolicyCache;
					queryResultMax = 5000;
					listscopesMax = 50000;
					queryLookupFieldsMax = 12;
					clientObjectModelRequiresUseRemoteAPIsPermission = true;
					allowPoundPercentInPath = false;
				}
				zoneUrls = list.ToArray();
				appDomains = list2.ToArray();
				officialFileNames = list3.ToArray();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946824802U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the common properties of the application with id: {0}:  {1}", new object[]
				{
					applicationId.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x060062FC RID: 25340 RVA: 0x002E98AC File Offset: 0x002E7AAC
		public void GetCommonServiceProperties(out int largeFileChunkSize, out int fileReadChunkSize, out int AVVendorId, out bool htmlTransOn, out int TokenTimeoutMinutes, out int dynamicClaimCacheTimeoutInMinutes, out int connectionTimeout, out int commandTimeout, out int membershipUserKeyType, out bool vhresultEnabled, out bool refCountTrackingEnabled, out bool refCountCallStackTrackingEnabled, out bool refCountTrackingAutoReleaseEnabled, out int refCountTrackingMaxCallStacks, out bool fScopeEveryoneToSiteCollectionOnly, out object serverDebugFlags)
		{
			try
			{
				SPWebService spwebService = (SPFarm.Joined ? SPWebService.ContentService : null);
				if (spwebService != null)
				{
					largeFileChunkSize = spwebService.LargeFileChunkSize;
					fileReadChunkSize = spwebService.FileReadChunkSize;
					AVVendorId = spwebService.AntivirusSettings.GetVendorId();
					htmlTransOn = spwebService.HtmlTransformSettings.Enabled;
					TokenTimeoutMinutes = Convert.ToInt32(spwebService.TokenTimeout.TotalMinutes);
					dynamicClaimCacheTimeoutInMinutes = Convert.ToInt32(spwebService.DynamicClaimCacheTimeout.TotalMinutes);
					connectionTimeout = SPFarm.Local.Services.GetValue<SPDatabaseService>().ConnectionTimeout;
					commandTimeout = SPFarm.Local.Services.GetValue<SPDatabaseService>().CommandTimeout;
					membershipUserKeyType = 1;
					vhresultEnabled = spwebService.VhresultEnabled;
					refCountTrackingEnabled = spwebService.RefCountTrackingEnabled;
					refCountCallStackTrackingEnabled = spwebService.RefCountCallStackTrackingEnabled;
					refCountTrackingAutoReleaseEnabled = spwebService.RefCountTrackingAutoReleaseEnabled;
					refCountTrackingMaxCallStacks = spwebService.RefCountTrackingMaxCallStacks;
					fScopeEveryoneToSiteCollectionOnly = spwebService.ScopeEveryoneToSiteCollectionOnly;
					List<int> list = new List<int>(SPFarm.Local.ServerDebugFlags);
					serverDebugFlags = list.ToArray();
				}
				else
				{
					largeFileChunkSize = 5209920;
					fileReadChunkSize = 64320;
					AVVendorId = 0;
					htmlTransOn = false;
					TokenTimeoutMinutes = 1440;
					dynamicClaimCacheTimeoutInMinutes = 5;
					connectionTimeout = 15;
					commandTimeout = 0;
					membershipUserKeyType = 0;
					vhresultEnabled = false;
					refCountTrackingEnabled = false;
					refCountCallStackTrackingEnabled = false;
					refCountTrackingAutoReleaseEnabled = false;
					refCountTrackingMaxCallStacks = 32;
					fScopeEveryoneToSiteCollectionOnly = false;
					serverDebugFlags = new int[0];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946824803U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the common farm configuration properties: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x060062FD RID: 25341 RVA: 0x002E9A4C File Offset: 0x002E7C4C
		public void InitializeTimer(out long cacheVersion, out object jobDefinitions, out int timerMode, out Guid serverId, out bool isServerBusy)
		{
			try
			{
				SPTimerStore.InitializeTimer(out cacheVersion, out jobDefinitions, out timerMode, out serverId, out isServerBusy);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082672U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to initialize the timer: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x060062FE RID: 25342 RVA: 0x002E9AA4 File Offset: 0x002E7CA4
		public void CheckUpgradeMode(out bool isUpgradeMode)
		{
			try
			{
				SPTimerStore.CheckUpgradeMode(out isUpgradeMode);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082673U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while the timer service retrieved the current upgrade mode: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x060062FF RID: 25343 RVA: 0x002E9AF4 File Offset: 0x002E7CF4
		public void CleanupNonRecurringJob(Guid jobDefinitionId)
		{
			try
			{
				SPTimerStore.CleanupNonRecurringJob(jobDefinitionId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082864U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while the timer cleaned up following a one-time job. JobId: {0}, Error: {1}", new object[]
				{
					jobDefinitionId.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06006300 RID: 25344 RVA: 0x002E9B54 File Offset: 0x002E7D54
		public void CompleteRunningJob(Guid serviceId, Guid webApplicationId, Guid jobDefinitionId, int jobResult)
		{
			try
			{
				SPTimerStore.CompleteRunningJob(serviceId, webApplicationId, jobDefinitionId, jobResult);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082865U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while trying to complete a running timer job. JobId {0}, Error: {1}", new object[]
				{
					jobDefinitionId.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06006301 RID: 25345 RVA: 0x002E9BB8 File Offset: 0x002E7DB8
		public void PauseJobs()
		{
			try
			{
				SPJobStateManager.PauseAllJobs();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082866U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following error occured while trying to pause all the pausable timer jobs: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06006302 RID: 25346 RVA: 0x002E9C08 File Offset: 0x002E7E08
		public void ResumeJobs()
		{
			try
			{
				SPJobStateManager.AllowResumeAllJobs();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082867U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following error occured while trying to resume all the pausable timer jobs: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06006303 RID: 25347 RVA: 0x002E9C58 File Offset: 0x002E7E58
		public void OnTimerShutdown()
		{
			try
			{
				SPTimerStore.OnShutdown();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082868U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to shutdown the timer service: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06006304 RID: 25348 RVA: 0x002E9CA8 File Offset: 0x002E7EA8
		public void GetLockedDatabaseIds(Guid webApplicationId, out object databaseIds)
		{
			try
			{
				databaseIds = SPContentDatabaseLockManager.GetLockedDatabaseIds(webApplicationId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963016502U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to retrieve the locks owned by the local server: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06006305 RID: 25349 RVA: 0x002E9CFC File Offset: 0x002E7EFC
		public void DeleteSite(Guid id, Guid databaseId, bool bRestorable)
		{
			if (SPFarm.Joined)
			{
				if (bRestorable)
				{
					SPConfigurationDatabase.Local.RecycleSite(id, databaseId);
					return;
				}
				SPConfigurationDatabase.Local.RemoveSite(id, databaseId);
			}
		}

		// Token: 0x06006306 RID: 25350 RVA: 0x002E9D23 File Offset: 0x002E7F23
		public void InvalidateSiteCache(string requestUri, Guid siteId, out bool cacheWasInvalidated)
		{
			cacheWasInvalidated = SPSite.InvalidateCacheEntry(new Uri(requestUri), siteId);
		}

		// Token: 0x06006307 RID: 25351 RVA: 0x002E9D34 File Offset: 0x002E7F34
		private SPWebApplication FindApplication(Guid id)
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { id.ToString(string.Empty, CultureInfo.InvariantCulture) }));
			}
			SPPersistedObject @object = local.GetObject(id);
			if (@object == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { id.ToString(string.Empty, CultureInfo.InvariantCulture) }));
			}
			return (SPWebApplication)@object;
		}

		// Token: 0x06006308 RID: 25352 RVA: 0x002E9DC0 File Offset: 0x002E7FC0
		public void InvalidateNativeConfigurationProviderAppDomain()
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (local != null && local.HasObjectCacheWatcherForAppDomain(currentDomain.Id))
			{
				ULS.SendTraceTag(7685253U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Skipping invalidation of all content SPWebService and SPWebApplication objects from native code since there is an object cache watcher for the current app domain.  Current AppDomain: {0} {1}:", new object[] { currentDomain.FriendlyName, currentDomain.Id });
				return;
			}
			ULS.SendTraceTag(6678087U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Invalidating SPFarm and all content SPWebService and SPWebApplication objects from native code.  Current AppDomain: {0} {1}:", new object[] { currentDomain.FriendlyName, currentDomain.Id });
			if (local != null)
			{
				SPFarm spfarm = local.Farm;
				if (spfarm != null)
				{
					spfarm.Uncache();
					local.Farm = (SPFarm)spfarm.GetObject(spfarm.Id);
				}
			}
			if (local != null && SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				ULS.SendTraceTag(17945985U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Dirtying and refreshing all persisted object collections from native code.  Current AppDomain: {0} {1}:", new object[] { currentDomain.FriendlyName, currentDomain.Id });
				SPPersistedObjectCollectionCache.DirtyAllCollections(local);
				SPPersistedObjectCollectionCache.RefreshDirtyCollections(local);
			}
			SPWebService spwebService = SPWebService.ContentService;
			if (spwebService != null)
			{
				SPFarm spfarm = spwebService.Farm;
				Guid id = spwebService.Id;
				spwebService.Uncache();
				if (spfarm != null)
				{
					ULS.SendTraceTag(7685254U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing SPWebService.ContentService object for native code.");
					spwebService = ((SPWebService)spfarm.GetObject(id)) ?? spwebService;
					ULS.SendTraceTag(7685255U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed SPWebService.ContentService object for native code.");
				}
				else
				{
					ULS.SendTraceTag(7685256U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebService.ContentService for native code because the SPFarm was null.");
				}
				ULS.SendTraceTag(7685257U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing all SPWebApplication objects for native code.");
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					if (spwebApplication != null)
					{
						ULS.SendTraceTag(7685258U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing SPWebApplication [{0}] for native code.", new object[] { spwebApplication });
						spfarm = spwebApplication.Farm;
						Guid id2 = spwebApplication.Id;
						spwebApplication.Uncache();
						if (spfarm != null)
						{
							spfarm.GetObject(spwebApplication.Id);
						}
						else
						{
							ULS.SendTraceTag(7685259U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebApplication for native code because the SPFarm was null.");
						}
						ULS.SendTraceTag(7685260U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed SPWebApplication [{0}] for native code.", new object[] { spwebApplication });
					}
					else
					{
						ULS.SendTraceTag(7685261U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebApplication for native code because the SPWebApplication was null.");
					}
				}
				ULS.SendTraceTag(7685262U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed all SPWebApplication objects for native code.");
				return;
			}
			ULS.SendTraceTag(7685263U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh objects for native code because the SPWebService was null.");
		}

		// Token: 0x04003B34 RID: 15156
		public static readonly string AttributeListDelimiter = ",";

		// Token: 0x04003B35 RID: 15157
		public static readonly string AttributeListDelimiterEncoded = "%2c";

		// Token: 0x04003B36 RID: 15158
		public static readonly string AttributeListSecondaryEncodedDelimiter = "%";

		// Token: 0x04003B37 RID: 15159
		public static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";
	}
}
