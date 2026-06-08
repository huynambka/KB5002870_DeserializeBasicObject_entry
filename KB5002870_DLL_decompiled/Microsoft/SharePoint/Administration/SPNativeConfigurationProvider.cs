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

namespace Microsoft.SharePoint.Administration;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF25-C265-11d0-BCED-00A0C90AB50F")]
internal class SPNativeConfigurationProvider : MarshalByRefObject, ISPNativeConfigurationProvider
{
	public static readonly string AttributeListDelimiter = ",";

	public static readonly string AttributeListDelimiterEncoded = "%2c";

	public static readonly string AttributeListSecondaryEncodedDelimiter = "%";

	public static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";

	private SPAntivirusSettings EffectiveAntivirusSettings
	{
		get
		{
			SPAntivirusSettings sPAntivirusSettings = null;
			if (SPFarm.Joined)
			{
				SPFarm local = SPFarm.Local;
				SPServiceCollection services = local.Services;
				SPWebService value = services.GetValue<SPWebService>();
				return value.AntivirusSettings;
			}
			return new SPAntivirusSettings();
		}
	}

	public void GetProperty(Guid id, int key, object arguments, out object value)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected I4, but got Unknown
		value = null;
		try
		{
			VnativeProperty val = (VnativeProperty)key;
			switch ((int)val)
			{
			case 16:
				value = FindApplication(id).ApplicationPrincipalMaxRights;
				break;
			case 17:
			{
				List<string> list = new List<string>();
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication16 = FindApplication(id);
					if (sPWebApplication16 != null)
					{
						foreach (SPUrlZone value8 in Enum.GetValues(typeof(SPUrlZone)))
						{
							list.Add(sPWebApplication16.GetResponseUri(value8).ToString());
						}
					}
				}
				value = list.ToArray();
				break;
			}
			case 0:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				SPWebApplication sPWebApplication12 = FindApplication(id);
				value = (sPWebApplication12.Parent as SPWebService).CreateActiveDirectoryAccounts;
				break;
			}
			case 1:
				value = SPWebService.ContentService.ActiveDirectoryDomain;
				break;
			case 2:
				value = SPWebService.ContentService.ActiveDirectoryOrganizationalUnit;
				break;
			case 3:
				value = FindApplication(id).SendLoginCredentialsByEmail;
				break;
			case 4:
				value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName).WebApplications.GetValue<SPAdministrationWebApplication>().ApplicationPool.Username;
				break;
			case 5:
			{
				SPWebApplication sPWebApplication24 = null;
				if (SPFarm.Joined && id != Guid.Empty)
				{
					sPWebApplication24 = FindApplication(id);
				}
				if (sPWebApplication24 != null)
				{
					value = sPWebApplication24.CellStorageWebServiceEnabled;
				}
				else
				{
					value = true;
				}
				break;
			}
			case 6:
			{
				SPWebApplication sPWebApplication3 = null;
				SPIisSettings sPIisSettings = null;
				SPUrlZone zone = (SPUrlZone)arguments;
				if (SPFarm.Joined && id != Guid.Empty)
				{
					sPWebApplication3 = FindApplication(id);
				}
				if (sPWebApplication3 != null)
				{
					sPIisSettings = sPWebApplication3.GetIisSettingsWithFallback(zone);
				}
				if (sPIisSettings != null)
				{
					value = sPIisSettings.EnableClientIntegration;
				}
				else
				{
					value = true;
				}
				break;
			}
			case 7:
				value = FindApplication(id).AlertsEnabled;
				break;
			case 11:
			{
				SPWebApplication sPWebApplication15 = FindApplication(id);
				SPAlertTemplateCollection sPAlertTemplateCollection2 = new SPAlertTemplateCollection((SPWebService)sPWebApplication15.Parent);
				SPAlertTemplate sPAlertTemplate2 = sPAlertTemplateCollection2[(string)arguments];
				if (sPAlertTemplate2 == null)
				{
					sPAlertTemplate2 = sPAlertTemplateCollection2.DefaultTemplate;
				}
				value = ((sPAlertTemplate2 == null) ? null : sPAlertTemplate2.Xml);
				break;
			}
			case 12:
			{
				SPWebApplication sPWebApplication2 = FindApplication(id);
				SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection((SPWebService)sPWebApplication2.Parent);
				SPAlertTemplate sPAlertTemplate = sPAlertTemplateCollection[(string)arguments];
				if (sPAlertTemplate == null)
				{
					sPAlertTemplate = sPAlertTemplateCollection.DefaultTemplate;
				}
				value = ((sPAlertTemplate == null) ? Guid.Empty : sPAlertTemplate.Id);
				break;
			}
			case 13:
				value = false;
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication23 = FindApplication(id);
					if (sPWebApplication23 != null)
					{
						value = sPWebApplication23.AllowHighCharacterListFolderNames;
					}
				}
				break;
			case 14:
				value = FindApplication(id).AlwaysProcessDocuments;
				break;
			case 115:
				value = FindApplication(id).UseClaimsAuthentication;
				break;
			case 8:
				value = FindApplication(id).AlertsLimited;
				break;
			case 9:
				value = FindApplication(id).AlertsMaximum;
				break;
			case 10:
				value = FindApplication(id).AlertsMaximumQuerySet;
				break;
			case 18:
				value = EffectiveAntivirusSettings.AllowDownload;
				break;
			case 117:
				value = EffectiveAntivirusSettings.AllowQuarantinedFileDownload;
				break;
			case 19:
				value = EffectiveAntivirusSettings.CleaningEnabled;
				break;
			case 20:
				value = EffectiveAntivirusSettings.DownloadScanEnabled;
				break;
			case 21:
				value = EffectiveAntivirusSettings.NumberOfThreads;
				break;
			case 22:
				value = (int)EffectiveAntivirusSettings.Timeout.TotalSeconds;
				break;
			case 23:
				value = EffectiveAntivirusSettings.UploadScanEnabled;
				break;
			case 24:
				value = EffectiveAntivirusSettings.GetVendorId();
				break;
			case 25:
				value = EffectiveAntivirusSettings.VendorUpdateCount;
				break;
			case 26:
				value = EffectiveAntivirusSettings.SkipSearchCrawl;
				break;
			case 120:
				value = EffectiveAntivirusSettings.GuestUserDownloadScanEnabled;
				break;
			case 121:
				value = EffectiveAntivirusSettings.MaxScanFileSize;
				break;
			case 122:
				value = EffectiveAntivirusSettings.MaxGuestUserDownloadScanFileSize;
				break;
			case 27:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				string extension3 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
				SPWebApplication sPWebApplication17 = FindApplication(id);
				value = sPWebApplication17.InternalBlockedFileExtensions.ContainExtension(extension3);
				break;
			}
			case 90:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				string extension2 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
				SPWebApplication sPWebApplication14 = FindApplication(id);
				value = sPWebApplication14.InternalBlockedViewAuditFileExtensions.ContainExtension(extension2);
				break;
			}
			case 91:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				SPWebApplication sPWebApplication9 = FindApplication(id);
				value = sPWebApplication9.ListViewAuditEnabled;
				break;
			}
			case 38:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				SPWebApplication sPWebApplication4 = FindApplication(id);
				string item = (string)arguments;
				ICollection<string> allowedInlineDownloadedMimeTypes = sPWebApplication4.AllowedInlineDownloadedMimeTypes;
				value = !allowedInlineDownloadedMimeTypes.Contains(item);
				break;
			}
			case 28:
				if (!SPFarm.Joined)
				{
					value = false;
				}
				else
				{
					value = FindApplication(id).FormDigestSettings.Enabled;
				}
				break;
			case 29:
				value = FindApplication(id).FormDigestSettings.Expires;
				break;
			case 30:
				value = Convert.ToInt32(FindApplication(id).FormDigestSettings.Timeout.TotalMinutes);
				break;
			case 106:
			{
				SPUrlZone zone4 = (SPUrlZone)arguments;
				value = FindApplication(id).RequireDynamicCanary(zone4);
				break;
			}
			case 33:
				value = FindApplication(id).ChangeLogExpirationEnabled;
				break;
			case 34:
				value = FindApplication(id).ChangeLogRetentionPeriod.Days;
				break;
			case 36:
			{
				string[] array3;
				if (id.Equals(Guid.Empty))
				{
					array3 = new string[5];
					SPConfigurationDatabase local2 = SPConfigurationDatabase.Local;
					array3[0] = SPSqlConnectionString.GetNormalizedDataSource(local2.Server.Name, local2.ServiceInstance.Name);
					array3[1] = local2.Name;
					array3[2] = local2.Username;
					array3[3] = local2.Password;
					array3[4] = local2.Id.ToString("B");
				}
				else
				{
					array3 = new string[4];
					SPContentDatabase sPContentDatabase2 = (SPContentDatabase)SPFarm.Local.GetObject(id);
					if (sPContentDatabase2 == null)
					{
						throw new ArgumentException();
					}
					array3[0] = SPSqlConnectionString.GetNormalizedDataSource(sPContentDatabase2.Server, sPContentDatabase2.ServiceInstance.Name);
					array3[1] = sPContentDatabase2.Name;
					array3[2] = sPContentDatabase2.Username;
					array3[3] = sPContentDatabase2.Password;
				}
				value = array3;
				break;
			}
			case 39:
			{
				SPWebApplication sPWebApplication20 = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName).WebApplications[id];
				if (sPWebApplication20 == null && SPAdministrationWebApplication.Local.Id.Equals(id))
				{
					sPWebApplication20 = SPAdministrationWebApplication.Local;
				}
				if (sPWebApplication20 == null)
				{
					throw new ArgumentException();
				}
				SPContentDatabaseCollection contentDatabases = sPWebApplication20.ContentDatabases;
				string[] array;
				if (contentDatabases.Count == 0)
				{
					array = new string[1] { Guid.Empty.ToString() };
				}
				else
				{
					array = new string[contentDatabases.Count];
					int num = 0;
					foreach (SPContentDatabase item2 in contentDatabases)
					{
						array[num++] = item2.Id.ToString();
					}
				}
				value = array;
				break;
			}
			case 40:
				value = FindApplication(id).AutomaticallyDeleteUnusedSiteCollections;
				break;
			case 41:
				value = FindApplication(id).UnusedSiteNotificationPeriod.Days;
				break;
			case 42:
				value = FindApplication(id).UnusedSiteNotificationsBeforeDeletion;
				break;
			case 43:
				value = FindApplication(id).SendUnusedSiteCollectionNotifications;
				break;
			case 44:
				if (!SPFarm.Joined)
				{
					value = -1;
				}
				else
				{
					value = FindApplication(id).DefaultTimeZone;
				}
				break;
			case 47:
				value = FindApplication(id).EventHandlersEnabled;
				break;
			case 46:
				value = FindApplication(id).EventLogRetentionPeriod.Days;
				break;
			case 48:
				if (SPFarm.Joined)
				{
					value = SPFarm.Local.FeatureDefinitionsRevisionCount;
				}
				else
				{
					value = -1;
				}
				break;
			case 49:
				if (SPFarm.Joined)
				{
					value = FindApplication(id).ForceseekEnabled;
				}
				else
				{
					value = false;
				}
				break;
			case 50:
				value = FindApplication(id).FileNotFoundPage;
				break;
			case 51:
				value = false;
				break;
			case 52:
				if (SPFarm.Joined)
				{
					value = SPWebService.ContentService.HtmlTransformSettings.Enabled;
				}
				else
				{
					value = false;
				}
				break;
			case 53:
				value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.ServerLocation;
				break;
			case 54:
				value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.MaximumCacheSize;
				break;
			case 55:
				value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.MaximumFileSize;
				break;
			case 56:
				value = SPFarm.Local.Services.GetValue<SPWebService>().HtmlTransformSettings.Timeout.TotalSeconds;
				break;
			case 57:
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication13 = FindApplication(id);
					string text = (string)arguments;
					value = sPWebApplication13.GetMaxFileSizeForExtensionInBytes((text == null) ? null : Microsoft.SharePoint.Utilities.SPUtility.GetUrlLeafExtension(text));
				}
				else
				{
					value = 10737418240L;
				}
				break;
			case 58:
				value = 1;
				break;
			case 59:
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication11 = FindApplication(id);
					value = sPWebApplication11.MaxItemsPerThrottledOperationOverride;
				}
				else
				{
					value = 20000;
				}
				break;
			case 60:
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication10 = FindApplication(id);
					value = sPWebApplication10.AllowOMCodeOverrideThrottleSettings;
				}
				else
				{
					value = false;
				}
				break;
			case 61:
				value = SPFarm.Local.Services.GetValue<SPWebService>().MaxTemplateDocumentSize;
				break;
			case 62:
			{
				SPWebApplication sPWebApplication8 = FindApplication(id);
				value = sPWebApplication8.DaysToShowNewIndicator;
				break;
			}
			case 63:
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication5 = FindApplication(id);
					value = sPWebApplication5.OfficialFileName;
				}
				else
				{
					value = null;
				}
				break;
			case 64:
			{
				SPWebApplication sPWebApplication = FindApplication(id);
				if (sPWebApplication != null)
				{
					SPOutboundMailServiceInstance outboundMailServiceInstance = sPWebApplication.OutboundMailServiceInstance;
					if (outboundMailServiceInstance != null)
					{
						bool flag = SPMailMessageHelper.IsManagedSmtpClientRequired(sPWebApplication.Farm);
						value = new string[5]
						{
							outboundMailServiceInstance.Server.Address,
							sPWebApplication.OutboundMailSenderAddress,
							sPWebApplication.OutboundMailReplyToAddress,
							sPWebApplication.OutboundMailCodePage.ToString(NumberFormatInfo.InvariantInfo),
							flag.ToString()
						};
					}
					else
					{
						value = new string[5]
						{
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty
						};
					}
				}
				break;
			}
			case 65:
			{
				SPWebService value2 = SPFarm.Local.Services.GetValue<SPWebService>();
				SPDocumentParser value3 = null;
				value2.PluggableParsers.TryGetValue((string)arguments, out value3);
				if (value3 != null)
				{
					value = value3.ClassId;
				}
				else
				{
					value = Guid.Empty;
				}
				break;
			}
			case 82:
			{
				SPWebService value6 = SPFarm.Local.Services.GetValue<SPWebService>();
				SPDocumentParser value7 = null;
				value6.PluggableParsers.TryGetValue((string)arguments, out value7);
				if (value7 != null)
				{
					value = value7.ProgId;
				}
				else
				{
					value = string.Empty;
				}
				break;
			}
			case 66:
			{
				SPWebApplication sPWebApplication25 = FindApplication(id);
				value = sPWebApplication25.PresenceEnabled;
				break;
			}
			case 92:
			{
				SPWriterServiceInstance local6 = SPWriterServiceInstance.Local;
				value = false;
				if (local6 != null)
				{
					value = local6.IsEnabled();
				}
				break;
			}
			case 93:
			{
				SPWriterServiceInstance local5 = SPWriterServiceInstance.Local;
				value = null;
				if (local5 != null)
				{
					value = SPWriterServiceInstance.OnIdentify();
				}
				break;
			}
			case 94:
			{
				SPWriterServiceInstance local4 = SPWriterServiceInstance.Local;
				value = null;
				if (local4 != null)
				{
					value = SPWriterServiceInstance.OnPreBackup((object[,])arguments);
				}
				break;
			}
			case 95:
			{
				SPWriterServiceInstance local3 = SPWriterServiceInstance.Local;
				value = null;
				if (local3 != null)
				{
					value = SPWriterServiceInstance.OnPostRestore((object[,])arguments, bForceReattachDb: false);
				}
				break;
			}
			case 74:
				if (SPFarm.Joined)
				{
					SPWebApplication sPWebApplication22 = FindApplication(id);
					SPUrlZone zone3 = (SPUrlZone)arguments;
					value = sPWebApplication22.ZonePolicies(zone3).PolicyCache;
				}
				else
				{
					value = SPPolicyCollection.NullPolicyCache;
				}
				break;
			case 67:
				value = FindApplication(id).RecycleBinCleanupEnabled;
				break;
			case 68:
				value = FindApplication(id).RecycleBinEnabled;
				break;
			case 69:
				value = FindApplication(id).RecycleBinRetentionPeriod;
				break;
			case 70:
				value = FindApplication(id).SecondStageRecycleBinQuota;
				break;
			case 75:
			{
				SPSite sPSite = new SPSite(id, new SPUserToken(null));
				value = sPSite.Url;
				break;
			}
			case 76:
			{
				SPOutboundMailServiceInstance outboundMailServiceInstance2 = FindApplication(id).OutboundMailServiceInstance;
				if (outboundMailServiceInstance2 != null)
				{
					value = outboundMailServiceInstance2.Server.Address;
				}
				else
				{
					value = string.Empty;
				}
				break;
			}
			case 77:
			{
				SPWebApplication sPWebApplication21 = FindApplication(id);
				value = sPWebApplication21.BrowserFileHandling == SPBrowserFileHandling.Strict;
				break;
			}
			case 78:
				value = FindApplication(id).SyndicationEnabled;
				break;
			case 71:
			{
				byte[] array2 = id.ToByteArray();
				int num2 = Convert.ToInt32(array2[0]) + Convert.ToInt32(array2[1]) * 256;
				SPWebService contentService = SPWebService.ContentService;
				if (contentService == null)
				{
					throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
				}
				{
					foreach (SPPersistedCustomWebTemplate galleryCustomTemplate in contentService.GalleryCustomTemplates)
					{
						if (galleryCustomTemplate.GlobalId == num2)
						{
							value = galleryCustomTemplate.TemplateImage.Id;
							break;
						}
					}
					break;
				}
			}
			case 72:
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				value = new string[2]
				{
					timerService.SweepSchedule.ToString(),
					timerService.LockRefreshSchedule.ToString()
				};
				break;
			}
			case 73:
				value = SPFarm.Local.TimerService.LockTimeout;
				break;
			case 79:
				if (SPFarm.Joined)
				{
					SPIncomingEmailService value5 = SPFarm.Local.Services.GetValue<SPIncomingEmailService>();
					value = value5.Enabled && value5.UseDirectoryManagementService;
				}
				else
				{
					value = false;
				}
				break;
			case 96:
				if (SPFarm.Joined)
				{
					SPIncomingEmailService value4 = SPFarm.Local.Services.GetValue<SPIncomingEmailService>();
					if (value4.Enabled && value4.UseDirectoryManagementService)
					{
						value = value4.ServerDisplayAddress;
					}
					else
					{
						value = "";
					}
				}
				else
				{
					value = "";
				}
				break;
			case 107:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				string extension4 = SPFileExtensionUtil.NormalizeFileType((string)arguments);
				SPWebApplication sPWebApplication19 = FindApplication(id);
				value = sPWebApplication19.InternalWebFileExtensions.ContainExtension(extension4);
				break;
			}
			case 80:
			{
				SPWebApplication sPWebApplication18 = FindApplication(id);
				List<string> list3 = new List<string>();
				foreach (SPPrefix prefix in sPWebApplication18.Prefixes)
				{
					if (prefix.PrefixType == SPPrefixType.WildcardInclusion)
					{
						list3.Add(prefix.Name);
					}
				}
				value = list3.ToArray();
				break;
			}
			case 81:
			{
				List<string> list2 = new List<string>();
				foreach (SPPrefix hostHeaderPrefix in SPWebService.ContentService.HostHeaderPrefixes)
				{
					if (hostHeaderPrefix.PrefixType == SPPrefixType.WildcardInclusion)
					{
						list2.Add(hostHeaderPrefix.Name);
					}
				}
				value = list2.ToArray();
				break;
			}
			case 83:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSEnabled;
				break;
			case 84:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmAddinsEnabled;
				break;
			case 85:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSUseAD;
				break;
			case 86:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmRMSCertServer;
				break;
			case 87:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmChanges;
				break;
			case 112:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmSubscriptionScopeSettingsEnabled;
				break;
			case 114:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmServiceAuthenticationCertificateName;
				break;
			case 88:
				value = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings.IrmUseOauth;
				break;
			case 89:
				if (SPFarm.Joined)
				{
					value = SPWebService.ContentService.LargeFileChunkSize;
				}
				else
				{
					value = 5209920;
				}
				break;
			case 105:
				if (SPFarm.Joined)
				{
					value = SPWebService.ContentService.FileReadChunkSize;
				}
				else
				{
					value = 64320;
				}
				break;
			case 97:
				if (SPFarm.Joined)
				{
					value = Convert.ToInt32(SPWebService.ContentService.TokenTimeout.TotalMinutes);
				}
				else
				{
					value = 1440;
				}
				break;
			case 45:
				if (SPFarm.Joined)
				{
					value = Convert.ToInt32(SPWebService.ContentService.DynamicClaimCacheTimeout.TotalMinutes);
				}
				else
				{
					value = 5;
				}
				break;
			case 35:
				if (SPFarm.Joined)
				{
					value = SPFarm.Local.Services.GetValue<SPDatabaseService>().CommandTimeout;
				}
				else
				{
					value = 0;
				}
				break;
			case 104:
				value = FindApplication(id).MaxItemsPerThrottledOperation;
				break;
			case 31:
				value = FindApplication(id).CascadeDeleteTimeoutMultiplier;
				break;
			case 32:
				value = FindApplication(id).CascadeDeleteMaximumItemLimit;
				break;
			case 99:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = SPWebService.ContentService.VhresultEnabled;
				}
				else
				{
					value = false;
				}
				break;
			case 100:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = SPWebService.ContentService.RefCountTrackingEnabled;
				}
				else
				{
					value = false;
				}
				break;
			case 101:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = SPWebService.ContentService.RefCountCallStackTrackingEnabled;
				}
				else
				{
					value = false;
				}
				break;
			case 102:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = SPWebService.ContentService.RefCountTrackingAutoReleaseEnabled;
				}
				else
				{
					value = false;
				}
				break;
			case 116:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = SPWebService.ContentService.RefCountTrackingMaxCallStacks;
				}
				else
				{
					value = 32;
				}
				break;
			case 103:
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (current != null)
				{
					value = current.Id;
				}
				else
				{
					value = Guid.Empty;
				}
				break;
			}
			case 109:
				if (SPFarm.Joined && SPWebService.ContentService != null)
				{
					value = Convert.ToInt32(SPWebService.ContentService.SMTPTimeout.TotalSeconds);
				}
				else
				{
					value = 90;
				}
				break;
			case 110:
			{
				SPWebApplication sPWebApplication7 = FindApplication(id);
				if (sPWebApplication7.ExternalUrlZone.HasValue)
				{
					value = sPWebApplication7.ExternalUrlZone;
				}
				else
				{
					value = SPUrlZone.Default;
				}
				break;
			}
			case 111:
			{
				SPWebApplication sPWebApplication6 = FindApplication(id);
				value = sPWebApplication6.UseExternalUrlZoneForAlerts;
				break;
			}
			case 113:
			{
				if (id.Equals(Guid.Empty))
				{
					SPConfigurationDatabase local = SPConfigurationDatabase.Local;
					value = local.IsReadOnly;
					break;
				}
				SPDatabase sPDatabase = (SPDatabase)SPFarm.Local.GetObject(id);
				if (sPDatabase == null)
				{
					throw new ArgumentException();
				}
				value = sPDatabase.IsReadOnly;
				break;
			}
			case 118:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				string extension = SPFileExtensionUtil.NormalizeFileType((string)arguments);
				SPWebApplication webapp = FindApplication(id);
				value = SPFilePostProcessorJob.CanExtensionBePostProcessed(webapp, extension);
				break;
			}
			case 119:
			{
				if (!SPFarm.Joined)
				{
					value = false;
					break;
				}
				SPContentDatabase sPContentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(id);
				if (sPContentDatabase == null)
				{
					throw new ArgumentException();
				}
				string version = (string)arguments;
				value = sPContentDatabase.StoredProceduresSchemaVersion >= new Version(version);
				break;
			}
			default:
				throw new ArgumentException();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946108788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the {0} property.  {1}", ((object)(VnativeProperty)key).ToString(), ex.Message);
			throw;
		}
	}

	public void LookupSiteV2(string requestUrl, bool swapSchemesForPathBasedSites, int iisInstanceId, ref int zone, ref Guid siteId, ref StorePath siteServerRelativeUrl, ref StorePath siteFullUrl, out Guid appId, out Guid databaseId, out Guid siteSubscriptionId, out string databaseServer, out string databaseName, out string databaseUsername, out string databasePassword, out int databaseVersionMajor, out int databaseVersionMinor, out int databaseVersionBuild, out int databaseVersionRevision, out int sprocsVersionMajor, out int sprocsVersionMinor, out int sprocsVersionBuild, out int sprocsVersionRevision, out bool useHostHeaderForSiteName, out bool hostHeaderSiteSchemeIsHttps, out bool incompatibleDatabaseVersion, out bool lookupRequiredContext, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appDomain, out string requestAppWebDomainId, out string appSiteDomainPrefix)
	{
		LookupSite(requestUrl, swapSchemesForPathBasedSites, iisInstanceId, ref zone, ref siteId, out var siteServerRelativeUrl2, out var siteFullUrl2, out appId, out databaseId, out siteSubscriptionId, out databaseServer, out databaseName, out databaseUsername, out databasePassword, out databaseVersionMajor, out databaseVersionMinor, out databaseVersionBuild, out databaseVersionRevision, out sprocsVersionMajor, out sprocsVersionMinor, out sprocsVersionBuild, out sprocsVersionRevision, out useHostHeaderForSiteName, out hostHeaderSiteSchemeIsHttps, out incompatibleDatabaseVersion, out lookupRequiredContext, out appWebRequest, out appHostHeaderRedirectDomain, out appDomain, out requestAppWebDomainId, out appSiteDomainPrefix);
		StorePathFactory.ConvertUnsafe(siteServerRelativeUrl2, out siteServerRelativeUrl);
		StorePathFactory.ConvertUnsafe(siteFullUrl2, out siteFullUrl);
	}

	public void LookupSite(string requestUrl, bool swapSchemesForPathBasedSites, int iisInstanceId, ref int zone, ref Guid siteId, out string siteServerRelativeUrl, out string siteFullUrl, out Guid appId, out Guid databaseId, out Guid siteSubscriptionId, out string databaseServer, out string databaseName, out string databaseUsername, out string databasePassword, out int databaseVersionMajor, out int databaseVersionMinor, out int databaseVersionBuild, out int databaseVersionRevision, out int sprocsVersionMajor, out int sprocsVersionMinor, out int sprocsVersionBuild, out int sprocsVersionRevision, out bool useHostHeaderForSiteName, out bool hostHeaderSiteSchemeIsHttps, out bool incompatibleDatabaseVersion, out bool lookupRequiredContext, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appDomain, out string requestAppWebDomainId, out string appSiteDomainPrefix)
	{
		requestAppWebDomainId = null;
		if (iisInstanceId != -1)
		{
			SPThreadContext.Items["INSTANCE_ID"] = iisInstanceId;
		}
		SPSite sPSite = ((!string.IsNullOrEmpty(requestUrl)) ? new SPSite(SPFarm.Local, new Uri(requestUrl), contextSite: true, swapSchemesForPathBasedSites, new SPUserToken(null), readOnlyIntent: false) : new SPSite(siteId, (SPUrlZone)zone));
		using (sPSite)
		{
			if (iisInstanceId != -1)
			{
				SPThreadContext.Items.Remove("INSTANCE_ID");
			}
			GetSiteProperties(sPSite, out siteServerRelativeUrl, out siteFullUrl, out zone, out appId, out siteId, out databaseId, out siteSubscriptionId, out databaseServer, out databaseName, out databaseUsername, out databasePassword, out databaseVersionMajor, out databaseVersionMinor, out databaseVersionBuild, out databaseVersionRevision, out sprocsVersionMajor, out sprocsVersionMinor, out sprocsVersionBuild, out sprocsVersionRevision, out useHostHeaderForSiteName, out hostHeaderSiteSchemeIsHttps, out incompatibleDatabaseVersion, out lookupRequiredContext, out appWebRequest, out appHostHeaderRedirectDomain, out appDomain, out appSiteDomainPrefix);
		}
		if (!string.IsNullOrEmpty(requestUrl))
		{
			Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(new Uri(requestUrl), ref requestAppWebDomainId);
		}
		else
		{
			Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(new Uri(siteFullUrl), ref requestAppWebDomainId);
		}
	}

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
			SPHostHeaderSiteUriScheme sPHostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(new Uri(site.Url));
			hostHeaderSiteSchemeIsHttps = SPHostHeaderSiteUriScheme.Https == sPHostHeaderSiteUriScheme;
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
		databaseVersionMajor = ((!(schemaVersion == null)) ? schemaVersion.Major : 0);
		databaseVersionMinor = ((!(schemaVersion == null)) ? schemaVersion.Minor : 0);
		databaseVersionBuild = ((!(schemaVersion == null)) ? schemaVersion.Build : 0);
		databaseVersionRevision = ((!(schemaVersion == null)) ? schemaVersion.Revision : 0);
		Version storedProceduresSchemaVersion = contentDatabase.StoredProceduresSchemaVersion;
		sprocsVersionMajor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Major : 0);
		sprocsVersionMinor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Minor : 0);
		sprocsVersionBuild = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Build : 0);
		sprocsVersionRevision = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Revision : 0);
		appDomain = string.Empty;
		if (SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains)
		{
			AppManagementService local = AppManagementService.Local;
			if (null != local && !string.IsNullOrEmpty(local.AppDomain))
			{
				appDomain = local.AppDomain;
			}
		}
		else
		{
			appDomain = site.WebApplication.AppDomains.GetAppDomain(site.Zone);
		}
	}

	internal bool CheckScanRules(SPWebApplication webApp, long bodySize, string fullUrl)
	{
		if (webApp.AMSIBodyScanMode <= 0)
		{
			ULS.SendTraceTag(506339922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Body scan mode. webApp.AMSIBodyScanMode == Disabled. fullUrl:{0}", fullUrl);
			return false;
		}
		if (bodySize > webApp.AMSIContentSizeLimit)
		{
			ULS.SendTraceTag(507090910u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Size rule. bodySize > AMSIContentSizeLimit. bodySize:{0}, AMSIContentSizeLimit:{1}", bodySize, webApp.AMSIContentSizeLimit);
			return false;
		}
		Uri uri = new Uri(fullUrl);
		string absolutePath = uri.AbsolutePath;
		bool flag = webApp.CheckAMSIEndpointRule(absolutePath);
		ULS.SendTraceTag(506869702u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.CheckScanRules - Endpoint rule. output. fullUrl:{0}, ShouldEndpointScan:{1}, reviewing incomingReqPath:{2}", fullUrl, flag, absolutePath);
		return flag;
	}

	public void GetSPAMSIShouldScanBodyFlag(string url, long bodySize, out bool shouldScanFlag)
	{
		ULS.SendTraceTag(507070353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.begin url:{0}, bodySize:{1}", url, bodySize);
		shouldScanFlag = false;
		try
		{
			if (SPFarm.Joined)
			{
				SPWebApplication sPWebApplication = SPWebApplication.Lookup(new Uri(url));
				if (sPWebApplication == null)
				{
					ULS.SendTraceTag(506869701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag. webApp is null. url:{0}", url);
					return;
				}
				bool flag = CheckScanRules(sPWebApplication, bodySize, url);
				ULS.SendTraceTag(506869699u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag. CheckScanRules result.  url:{0}, checkRuleResult:{1}", url, flag);
				shouldScanFlag = flag;
				if (!flag)
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(507070352u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag: Encountered an exception: {0}", ex.ToString());
			shouldScanFlag = false;
		}
		ULS.SendTraceTag(506869698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPNativeConfigurationProvider.GetSPAMSIShouldScanBodyFlag.end url:{0}, shouldScanFlag:{1}", url, shouldScanFlag);
	}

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
				SPWebApplication sPWebApplication = FindApplication(applicationId);
				recycleBinEnabled = sPWebApplication.RecycleBinEnabled;
				newIndicatorCutOff = sPWebApplication.DaysToShowNewIndicator;
				presenceEnabled = sPWebApplication.PresenceEnabled;
				syndicationEnabled = sPWebApplication.SyndicationEnabled;
				allowPoundPercentInPath = sPWebApplication.AllowSpecialCharactersInFileFolderNames;
				securityPolicyCache = sPWebApplication.ZonePolicies((SPUrlZone)currentZone).PolicyCache;
				foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
				{
					list.Add(sPWebApplication.GetResponseUri(value).OriginalString);
				}
				if (multipleAppDomainsEnabled)
				{
					foreach (SPUrlZone value2 in Enum.GetValues(typeof(SPUrlZone)))
					{
						list2.Add(sPWebApplication.AppDomains.GetAppDomain(value2));
					}
				}
				if (HttpContext.Current != null)
				{
					int num = 0;
					SPOfficialFileHost sPOfficialFileHost = null;
					for (num = 0; num < sPWebApplication.OfficialFileHosts.Count; num++)
					{
						sPOfficialFileHost = sPWebApplication.OfficialFileHosts[num];
						if (sPOfficialFileHost.ShowOnSendToMenu)
						{
							string text = sPOfficialFileHost.UniqueId.ToString();
							string text2 = OfficialFile.OfficialFileActionAsString[(int)sPOfficialFileHost.Action];
							string text3 = sPOfficialFileHost.OfficialFileName.Replace(AttributeListSecondaryEncodedDelimiter, AttributeListSecondaryEncodedDelimiterEncoded);
							string text4 = text3.Replace(AttributeListDelimiter, AttributeListDelimiterEncoded);
							list3.Add(string.Concat(text4, AttributeListDelimiter + text, AttributeListDelimiter + text2));
						}
					}
				}
				queryResultMax = (int)sPWebApplication.MaxItemsPerThrottledOperation;
				listscopesMax = (int)sPWebApplication.MaxUniquePermScopesPerList;
				queryLookupFieldsMax = (int)sPWebApplication.MaxQueryLookupFields;
				SPIisSettings iisSettingsWithFallback = sPWebApplication.GetIisSettingsWithFallback((SPUrlZone)currentZone);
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
			ULS.SendTraceTag(946824802u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the common properties of the application with id: {0}:  {1}", applicationId.ToString(), ex.ToString());
			throw;
		}
	}

	public void GetCommonServiceProperties(out int largeFileChunkSize, out int fileReadChunkSize, out int AVVendorId, out bool htmlTransOn, out int TokenTimeoutMinutes, out int dynamicClaimCacheTimeoutInMinutes, out int connectionTimeout, out int commandTimeout, out int membershipUserKeyType, out bool vhresultEnabled, out bool refCountTrackingEnabled, out bool refCountCallStackTrackingEnabled, out bool refCountTrackingAutoReleaseEnabled, out int refCountTrackingMaxCallStacks, out bool fScopeEveryoneToSiteCollectionOnly, out object serverDebugFlags)
	{
		try
		{
			SPWebService sPWebService = (SPFarm.Joined ? SPWebService.ContentService : null);
			if (sPWebService != null)
			{
				largeFileChunkSize = sPWebService.LargeFileChunkSize;
				fileReadChunkSize = sPWebService.FileReadChunkSize;
				AVVendorId = sPWebService.AntivirusSettings.GetVendorId();
				htmlTransOn = sPWebService.HtmlTransformSettings.Enabled;
				TokenTimeoutMinutes = Convert.ToInt32(sPWebService.TokenTimeout.TotalMinutes);
				dynamicClaimCacheTimeoutInMinutes = Convert.ToInt32(sPWebService.DynamicClaimCacheTimeout.TotalMinutes);
				connectionTimeout = SPFarm.Local.Services.GetValue<SPDatabaseService>().ConnectionTimeout;
				commandTimeout = SPFarm.Local.Services.GetValue<SPDatabaseService>().CommandTimeout;
				membershipUserKeyType = 1;
				vhresultEnabled = sPWebService.VhresultEnabled;
				refCountTrackingEnabled = sPWebService.RefCountTrackingEnabled;
				refCountCallStackTrackingEnabled = sPWebService.RefCountCallStackTrackingEnabled;
				refCountTrackingAutoReleaseEnabled = sPWebService.RefCountTrackingAutoReleaseEnabled;
				refCountTrackingMaxCallStacks = sPWebService.RefCountTrackingMaxCallStacks;
				fScopeEveryoneToSiteCollectionOnly = sPWebService.ScopeEveryoneToSiteCollectionOnly;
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
			ULS.SendTraceTag(946824803u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error occured while trying to read the common farm configuration properties: {0}", ex.ToString());
			throw;
		}
	}

	public void InitializeTimer(out long cacheVersion, out object jobDefinitions, out int timerMode, out Guid serverId, out bool isServerBusy)
	{
		try
		{
			SPTimerStore.InitializeTimer(out cacheVersion, out jobDefinitions, out timerMode, out serverId, out isServerBusy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082672u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to initialize the timer: {0}", ex.ToString());
			throw;
		}
	}

	public void CheckUpgradeMode(out bool isUpgradeMode)
	{
		try
		{
			SPTimerStore.CheckUpgradeMode(out isUpgradeMode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082673u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while the timer service retrieved the current upgrade mode: {0}", ex.ToString());
			throw;
		}
	}

	public void CleanupNonRecurringJob(Guid jobDefinitionId)
	{
		try
		{
			SPTimerStore.CleanupNonRecurringJob(jobDefinitionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082864u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while the timer cleaned up following a one-time job. JobId: {0}, Error: {1}", jobDefinitionId.ToString(), ex.ToString());
			throw;
		}
	}

	public void CompleteRunningJob(Guid serviceId, Guid webApplicationId, Guid jobDefinitionId, int jobResult)
	{
		try
		{
			SPTimerStore.CompleteRunningJob(serviceId, webApplicationId, jobDefinitionId, jobResult);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082865u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while trying to complete a running timer job. JobId {0}, Error: {1}", jobDefinitionId.ToString(), ex.ToString());
			throw;
		}
	}

	public void PauseJobs()
	{
		try
		{
			SPJobStateManager.PauseAllJobs();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082866u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following error occured while trying to pause all the pausable timer jobs: {0}", ex.ToString());
			throw;
		}
	}

	public void ResumeJobs()
	{
		try
		{
			SPJobStateManager.AllowResumeAllJobs();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082867u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following error occured while trying to resume all the pausable timer jobs: {0}", ex.ToString());
			throw;
		}
	}

	public void OnTimerShutdown()
	{
		try
		{
			SPTimerStore.OnShutdown();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846082868u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to shutdown the timer service: {0}", ex.ToString());
			throw;
		}
	}

	public void GetLockedDatabaseIds(Guid webApplicationId, out object databaseIds)
	{
		try
		{
			databaseIds = SPContentDatabaseLockManager.GetLockedDatabaseIds(webApplicationId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963016502u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "The following error occured while trying to retrieve the locks owned by the local server: {0}", ex.ToString());
			throw;
		}
	}

	public void DeleteSite(Guid id, Guid databaseId, bool bRestorable)
	{
		if (SPFarm.Joined)
		{
			if (bRestorable)
			{
				SPConfigurationDatabase.Local.RecycleSite(id, databaseId);
			}
			else
			{
				SPConfigurationDatabase.Local.RemoveSite(id, databaseId);
			}
		}
	}

	public void InvalidateSiteCache(string requestUri, Guid siteId, out bool cacheWasInvalidated)
	{
		cacheWasInvalidated = SPSite.InvalidateCacheEntry(new Uri(requestUri), siteId);
	}

	private SPWebApplication FindApplication(Guid id)
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		if (local == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", id.ToString(string.Empty, CultureInfo.InvariantCulture)));
		}
		SPPersistedObject sPPersistedObject = local.GetObject(id);
		if (sPPersistedObject == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", id.ToString(string.Empty, CultureInfo.InvariantCulture)));
		}
		return (SPWebApplication)sPPersistedObject;
	}

	public void InvalidateNativeConfigurationProviderAppDomain()
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		AppDomain currentDomain = AppDomain.CurrentDomain;
		if (local != null && local.HasObjectCacheWatcherForAppDomain(currentDomain.Id))
		{
			ULS.SendTraceTag(7685253u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Skipping invalidation of all content SPWebService and SPWebApplication objects from native code since there is an object cache watcher for the current app domain.  Current AppDomain: {0} {1}:", currentDomain.FriendlyName, currentDomain.Id);
			return;
		}
		ULS.SendTraceTag(6678087u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Invalidating SPFarm and all content SPWebService and SPWebApplication objects from native code.  Current AppDomain: {0} {1}:", currentDomain.FriendlyName, currentDomain.Id);
		SPFarm sPFarm = null;
		if (local != null)
		{
			sPFarm = local.Farm;
			if (sPFarm != null)
			{
				sPFarm.Uncache();
				local.Farm = (SPFarm)sPFarm.GetObject(sPFarm.Id);
			}
		}
		if (local != null && SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
		{
			ULS.SendTraceTag(17945985u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Dirtying and refreshing all persisted object collections from native code.  Current AppDomain: {0} {1}:", currentDomain.FriendlyName, currentDomain.Id);
			SPPersistedObjectCollectionCache.DirtyAllCollections(local);
			SPPersistedObjectCollectionCache.RefreshDirtyCollections(local);
		}
		SPWebService sPWebService = SPWebService.ContentService;
		if (sPWebService != null)
		{
			sPFarm = sPWebService.Farm;
			Guid id = sPWebService.Id;
			sPWebService.Uncache();
			if (sPFarm != null)
			{
				ULS.SendTraceTag(7685254u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing SPWebService.ContentService object for native code.");
				sPWebService = ((SPWebService)sPFarm.GetObject(id)) ?? sPWebService;
				ULS.SendTraceTag(7685255u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed SPWebService.ContentService object for native code.");
			}
			else
			{
				ULS.SendTraceTag(7685256u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebService.ContentService for native code because the SPFarm was null.");
			}
			ULS.SendTraceTag(7685257u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing all SPWebApplication objects for native code.");
			foreach (SPWebApplication webApplication in sPWebService.WebApplications)
			{
				if (webApplication != null)
				{
					ULS.SendTraceTag(7685258u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshing SPWebApplication [{0}] for native code.", webApplication);
					sPFarm = webApplication.Farm;
					_ = webApplication.Id;
					webApplication.Uncache();
					if (sPFarm != null)
					{
						sPFarm.GetObject(webApplication.Id);
					}
					else
					{
						ULS.SendTraceTag(7685259u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebApplication for native code because the SPFarm was null.");
					}
					ULS.SendTraceTag(7685260u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed SPWebApplication [{0}] for native code.", webApplication);
				}
				else
				{
					ULS.SendTraceTag(7685261u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh SPWebApplication for native code because the SPWebApplication was null.");
				}
			}
			ULS.SendTraceTag(7685262u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Refreshed all SPWebApplication objects for native code.");
		}
		else
		{
			ULS.SendTraceTag(7685263u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Could not refresh objects for native code because the SPWebService was null.");
		}
	}
}
