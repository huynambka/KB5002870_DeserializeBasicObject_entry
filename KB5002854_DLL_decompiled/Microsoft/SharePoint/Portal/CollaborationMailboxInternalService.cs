using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(Name = "CollaborationMailbox", ServerTypeId = "{C5F8E1B0-748E-4FA3-B799-C6FE07013774}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class CollaborationMailboxInternalService
{
	private class AutodiscoverConfiguration
	{
		public bool AutodiscoverEnabled { get; set; }

		public string OWAUrlTemplate { get; set; }

		public string ECPUrlTemplate { get; set; }
	}

	private const string CollabMailboxEmailProperty = "ExchangeTeamMailboxEmailAddress";

	private const string CollabMailboxSiteCollectionUrlProperty = "ExchangeTeamMailboxSiteCollectionUrl";

	private const string CollabMailboxWebIdProperty = "ExchangeTeamMailboxSiteID";

	private const string CollabMailboxOWACacheProperty = "ExchangeTeamMailboxOWAUrl";

	private const string CollabMailboxEnableAutodProperty = "ExchangeSiteMailboxEnableAutodiscover";

	private const string CollabMailboxOWATemplateProperty = "ExchangeSiteMailboxOWATemplate";

	private const string CollabMailboxECPTemplateProperty = "ExchangeSiteMailboxECPTemplate";

	private const string TeamMailboxDomainProperty = "ExchangeTeamMailboxDomain";

	private const string TeamMailboxDomainDefaultMailboxName = "FederatedEmail.4c1f4d8b-8179-4148-93bf-00a95fa1e042";

	private const string DefaultOWAParamsTemplate = "SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1";

	private const string DefaultOnlineAdditionalParams = "&realm=office365.com";

	private const string DefaultOWAUrlTemplate = "https://{0}/owa/{1}/?SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1&realm=office365.com";

	private const string DefaultECPUrl = "https://{0}/ecp/?ftr=TeamMailboxCreating&SPUrl=<SPUrl>&Title=<Title>&SPTMAppUrl=<SPTMAppUrl>&exsvurl=1&realm=office365.com";

	private const string AutodiscoverSPUrlParameterName = "SPUrl";

	private const string AutodiscoverSPUrlFragment = "<SPUrl>";

	private const string AutodiscoverTitleFragment = "<Title>";

	private const string AutodiscoverSPTMAppUrlFragment = "<SPTMAppUrl>";

	private const string AutodiscoverIdFragment = "<Id>";

	private static readonly TimeSpan CacheInterval = TimeSpan.FromDays(7.0);

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public static CollaborationMailboxResponse GetCollabMailboxViewInfo()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPWeb web = SPContext.Current.Web;
		if (web.Features[CollaborationMailboxFeatureReceiver.CollaborationMailboxFeatureId] == null)
		{
			throw new InvalidOperationException("Site mailbox feature not active");
		}
		string text = null;
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxEmailAddress"))
		{
			text = web.AllProperties["ExchangeTeamMailboxEmailAddress"] as string;
		}
		if (text != null && HasWebIdChanged(web))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(web.ID);
						try
						{
							ClearTeamMailboxStampedAddress(val3);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			text = null;
		}
		if (text == null)
		{
			return AddCorrelationId(GetECPProvisionResponse(web));
		}
		return AddCorrelationId(GetOWAResponse(web, text));
	}

	private static CollaborationMailboxResponse AddCorrelationId(CollaborationMailboxResponse collaborationMailboxResponse)
	{
		if (IsError(collaborationMailboxResponse.Status))
		{
			collaborationMailboxResponse.CorrelationId = ULS.CorrelationGet().ToString();
		}
		return collaborationMailboxResponse;
	}

	private static bool IsError(CollaborationMailboxStatus collaborationMailboxStatus)
	{
		if (collaborationMailboxStatus > CollaborationMailboxStatus.ErrorStart)
		{
			return collaborationMailboxStatus < CollaborationMailboxStatus.ErrorEnd;
		}
		return false;
	}

	private static CollaborationMailboxResponse GetOWAResponse(SPWeb web, string collabMailboxEmail)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CollaborationMailboxResponse response = new CollaborationMailboxResponse();
		response.Url = null;
		if (HasSiteCollectionUrlChanged(web))
		{
			response.Status = CollaborationMailboxStatus.WebUrlChanged;
			return response;
		}
		if (web.CurrentUser.IsShareByEmailGuestUser)
		{
			response.Status = CollaborationMailboxStatus.NotSiteOwner;
			return response;
		}
		response.Status = CollaborationMailboxStatus.ShowOwaFrame;
		response.Url = GetOWACacheAddressTemplate(web, collabMailboxEmail);
		if (response.Url == null)
		{
			ULS.SendTraceTag(3690950u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Verbose, "GetOWAResponse: Value from cache is null, calculating new value");
			AutoDiscoverOWAAddressTemplate(response, collabMailboxEmail);
			if (response.Url != null)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Expected O, but got Unknown
						SPSite val2 = new SPSite(web.Site.ID);
						try
						{
							SPWeb val3 = val2.OpenWeb(web.ID);
							try
							{
								SaveOWACacheAddressTemplate(val3, response.Url, collabMailboxEmail);
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			else
			{
				ULS.SendTraceTag(3690951u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Unexpected, "GetOWAResponse: Autodiscovery could not get new OWA template value for web '{0}', so will be returning null", web.ServerRelativeUrl);
			}
		}
		response.Url = ReplaceOWAUrlTemplateParameters(response.Url, web);
		ULS.SendTraceTag(3690952u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Verbose, "GetOWAResponse: Response Status is '{0}' and Url is '{1}' for web '{2}'", response.Status, response.Url, web.ServerRelativeUrl);
		return response;
	}

	public static string GetOWACacheAddress(SPWeb web)
	{
		if (HasSiteCollectionUrlChanged(web) || HasWebIdChanged(web))
		{
			return null;
		}
		if (web.CurrentUser.IsShareByEmailGuestUser)
		{
			return null;
		}
		string text = null;
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxEmailAddress"))
		{
			text = web.AllProperties["ExchangeTeamMailboxEmailAddress"] as string;
		}
		if (text == null)
		{
			return null;
		}
		string oWACacheAddressTemplate = GetOWACacheAddressTemplate(web, text);
		string text2 = ReplaceOWAUrlTemplateParameters(oWACacheAddressTemplate, web);
		ULS.SendTraceTag(3690953u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Verbose, "GetOWACacheAddress: Returning value of '{0}' for web '{1}'", text2, web.ServerRelativeUrl);
		return text2;
	}

	private static string GetOWACacheAddressTemplate(SPWeb web, string collabMailboxEmail)
	{
		AutodiscoverConfiguration autodiscoverConfiguration = GetAutodiscoverConfiguration(web.Site);
		if (!autodiscoverConfiguration.AutodiscoverEnabled)
		{
			string autodiscoverDomain = ExchangeUtility.GetAutodiscoverDomain(SPServiceContext.Current, web.Site.WebApplication);
			if (string.IsNullOrEmpty(autodiscoverDomain))
			{
				ULS.SendTraceTag(2389204u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "Autodiscover Domain must be configured when Autodiscover is disabled.");
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, autodiscoverConfiguration.OWAUrlTemplate, new object[2] { autodiscoverDomain, collabMailboxEmail });
		}
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxOWAUrl"))
		{
			string text = web.AllProperties["ExchangeTeamMailboxOWAUrl"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('*');
				if (array.Length != 3)
				{
					return null;
				}
				if (!array[0].Equals(collabMailboxEmail))
				{
					return null;
				}
				long result = 0L;
				if (!long.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					return null;
				}
				bool flag = false;
				DateTime dateTime = DateTime.FromBinary(result);
				if (dateTime > DateTime.UtcNow || dateTime + CacheInterval < DateTime.UtcNow)
				{
					flag = true;
				}
				string text2 = array[2];
				string uriString = ReplaceOWAUrlTemplateParameters(text2, web);
				if (Uri.IsWellFormedUriString(uriString, UriKind.Absolute) && text2.EndsWith("SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1", StringComparison.Ordinal))
				{
					if (flag)
					{
						Guid webId = web.ID;
						Guid siteId = web.Site.ID;
						Guid traceId = ULS.CorrelationGet();
						Task task = new Task(delegate
						{
							ULS.CorrelationStart(traceId);
							try
							{
								UpdateOwaCache(webId, siteId);
							}
							finally
							{
								ULS.CorrelationEnd();
							}
						});
						task.Start();
					}
					return text2;
				}
			}
		}
		return null;
	}

	private static void UpdateOwaCache(Guid webId, Guid siteId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPSite val = new SPSite(siteId);
				try
				{
					SPWeb val2 = val.OpenWeb(webId);
					try
					{
						SPServiceContextScope val3 = new SPServiceContextScope(SPServiceContext.GetContext(val));
						try
						{
							if (IsWebLinked(val2))
							{
								ULS.SendTraceTag(2372801u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "UpdateOwaCache: Updating OWA Cache for Web {0}", val2.ServerRelativeUrl);
								string text = null;
								if (val2.AllProperties.ContainsKey("ExchangeTeamMailboxEmailAddress"))
								{
									text = val2.AllProperties["ExchangeTeamMailboxEmailAddress"] as string;
								}
								if (text != null)
								{
									AutodiscoverResponse val4 = AutoDiscoverOWAAddressTemplateFromExchange(text, val);
									if ((int)val4.Error == 0)
									{
										SaveOWACacheAddressTemplate(val2, SPUrlUtility.CombineUrl(val4.Urls[(AutodiscoverSetting)0].ToString(), text + "/?SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1"), text);
									}
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2372802u, ULSCat.msoulscat_SPS_CollaborationMailbox, ex);
				throw;
			}
		});
	}

	private static void SaveOWACacheAddressTemplate(SPWeb web, string owaAddress, string collabMailboxEmail)
	{
		if (web.ValidateFormDigest())
		{
			string value = string.Format(CultureInfo.InvariantCulture, "{0}*{1}*{2}", new object[3]
			{
				collabMailboxEmail,
				DateTime.UtcNow.ToBinary().ToString(CultureInfo.InvariantCulture),
				owaAddress
			});
			web.AllProperties["ExchangeTeamMailboxOWAUrl"] = value;
			web.Update();
		}
	}

	public static void ClearOWACacheAddress(SPWeb web)
	{
		if (web.ValidateFormDigest())
		{
			web.AllProperties["ExchangeTeamMailboxOWAUrl"] = null;
			web.Update();
		}
	}

	private static void ClearTeamMailboxStampedAddress(SPWeb web)
	{
		if (web.ValidateFormDigest())
		{
			web.AllProperties["ExchangeTeamMailboxEmailAddress"] = null;
			web.AllProperties["ExchangeTeamMailboxSiteID"] = null;
			web.AllProperties["ExchangeTeamMailboxSiteCollectionUrl"] = null;
			web.Update();
		}
	}

	private static void AutoDiscoverOWAAddressTemplate(CollaborationMailboxResponse response, string collabMailboxEmail)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected I4, but got Unknown
		AutodiscoverConfiguration autodiscoverConfiguration = GetAutodiscoverConfiguration(SPContext.Current.Site);
		if (!autodiscoverConfiguration.AutodiscoverEnabled)
		{
			string autodiscoverDomain = ExchangeUtility.GetAutodiscoverDomain(SPServiceContext.Current, SPContext.Current.Site.WebApplication);
			if (string.IsNullOrEmpty(autodiscoverDomain))
			{
				ULS.SendTraceTag(2389205u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "Autodiscover Domain must be configured when Autodiscover is disabled.");
				response.Status = CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
				response.ErrorCode = 103;
			}
			else
			{
				response.Url = string.Format(CultureInfo.InvariantCulture, autodiscoverConfiguration.OWAUrlTemplate, new object[2] { autodiscoverDomain, collabMailboxEmail });
			}
			return;
		}
		AutodiscoverResponse val = AutoDiscoverOWAAddressTemplateFromExchange(collabMailboxEmail, SPContext.Current.Site);
		if ((int)val.Error == 0)
		{
			response.Url = SPUrlUtility.CombineUrl(val.Urls[(AutodiscoverSetting)0].ToString(), collabMailboxEmail + "/?SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1");
			return;
		}
		response.Status = GetStatusForError(val.Error);
		if ((int)val.Error == 3)
		{
			response.Status = CollaborationMailboxStatus.MailboxNotReady;
		}
		response.ErrorCode = (int)val.Error;
	}

	private static AutodiscoverResponse AutoDiscoverOWAAddressTemplateFromExchange(string collabMailboxEmail, SPSite site)
	{
		ExchangeSettings exchangeSettings = ExchangeUtility.GetExchangeSettings(SPServiceContext.Current, site.WebApplication, "SiteMailboxApp");
		if (string.IsNullOrEmpty(exchangeSettings.AutodiscoverDomain))
		{
			string teamMailboxDomain = GetTeamMailboxDomain(site);
			if (!string.IsNullOrEmpty(teamMailboxDomain))
			{
				exchangeSettings.AutodiscoverDomain = teamMailboxDomain;
			}
		}
		AutodiscoverSetting[] request = (AutodiscoverSetting[])(object)new AutodiscoverSetting[1];
		return ExchangeUtility.Autodiscover(request, collabMailboxEmail, exchangeSettings);
	}

	private static CollaborationMailboxResponse GetECPProvisionResponse(SPWeb web)
	{
		CollaborationMailboxResponse collaborationMailboxResponse = new CollaborationMailboxResponse();
		collaborationMailboxResponse.Status = CollaborationMailboxStatus.ShowProvisionFrame;
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		CollaborationMailboxErrorCodes errorCode;
		if (web.CurrentUser.IsShareByEmailGuestUser)
		{
			collaborationMailboxResponse.Status = CollaborationMailboxStatus.NotSiteOwner;
		}
		else if (web.AssociatedOwnerGroup == null || web.AssociatedMemberGroup == null)
		{
			collaborationMailboxResponse.Status = CollaborationMailboxStatus.MemberGroupsNotAvailable;
			collaborationMailboxResponse.ErrorCode = 102;
			if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)33554432))
			{
				SPWeb val = web;
				try
				{
					if (!((SPSecurableObject)val).HasUniqueRoleAssignments)
					{
						val = web.FirstUniqueAncestorWeb;
					}
					collaborationMailboxResponse.AlternateUrl = SPUrlUtility.CombineUrl(val.Url, SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "permsetup.aspx"));
				}
				finally
				{
					if (val != web && val != null)
					{
						val.Dispose();
					}
				}
			}
		}
		else if (!local.AllowOAuthOverHttp && web.Site.PrimaryUri.Scheme == "http")
		{
			collaborationMailboxResponse.Status = CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
			collaborationMailboxResponse.ErrorCode = 101;
		}
		else if (!ExchangeHasPermissionsToSiteSubscription(web, out errorCode))
		{
			collaborationMailboxResponse.Status = CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
			collaborationMailboxResponse.ErrorCode = (int)errorCode;
		}
		else
		{
			string teamMailboxSmtpAddress = GetTeamMailboxSmtpAddress(web.Site);
			AutoDiscoverECPProvisionAddresses(collaborationMailboxResponse, teamMailboxSmtpAddress);
			if (collaborationMailboxResponse.Url != null)
			{
				collaborationMailboxResponse.Url = collaborationMailboxResponse.Url.Replace("<SPUrl>", SPHttpUtility.UrlKeyValueEncode(GetSPUrlValue(web)));
				collaborationMailboxResponse.Url = collaborationMailboxResponse.Url.Replace("<Title>", SPHttpUtility.UrlKeyValueEncode(web.Title));
				collaborationMailboxResponse.Url = collaborationMailboxResponse.Url.Replace("<SPTMAppUrl>", SPHttpUtility.UrlKeyValueEncode(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "TeamMailbox/mailbox.aspx")));
			}
		}
		return collaborationMailboxResponse;
	}

	private static bool ExchangeHasPermissionsToSiteSubscription(SPWeb webUser, out CollaborationMailboxErrorCodes errorCode)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		Guid webId = webUser.ID;
		Guid siteId = webUser.Site.ID;
		bool result = false;
		CollaborationMailboxErrorCodes errorCodeInternal = CollaborationMailboxErrorCodes.ExchangeAppPrincipalNotFound;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0061: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(siteId);
				try
				{
					SPWeb val2 = val.OpenWeb(webId);
					try
					{
						SPServiceContextScope val3 = new SPServiceContextScope(SPServiceContext.GetContext(val));
						try
						{
							result = ExchangeHasPermissionsToSiteSubscriptionInternal(val2, out errorCodeInternal);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (SPPrincipalManagementException ex)
			{
				SPPrincipalManagementException ex2 = ex;
				ULS.SendExceptionTag(2447512u, ULSCat.msoulscat_SPS_CollaborationMailbox, (Exception)(object)ex2);
				ULS.SendTraceTag(2447513u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "ExchangeHasPermissionsToSiteSubscription: Unable check App Principal Permissions due to SPPrincipalManagementException {0}", ex2);
				result = true;
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendTraceTag(2447514u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "ExchangeHasPermissionsToSiteSubscription: Unable check App Principal Permissions due to UnauthorizedAccessException {0}", ex3);
				result = true;
			}
			catch (Exception ex4)
			{
				ULS.SendExceptionTag(2447515u, ULSCat.msoulscat_SPS_CollaborationMailbox, ex4);
				throw;
			}
		});
		errorCode = errorCodeInternal;
		return result;
	}

	private static bool ExchangeHasPermissionsToSiteSubscriptionInternal(SPWeb web, out CollaborationMailboxErrorCodes errorCode)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		errorCode = CollaborationMailboxErrorCodes.ExchangeAppPrincipalNotFound;
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2447516u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "ExchangeHasPermissionsToSiteSubscription: Unable to get Local SecurityTokenServiceManager");
			return false;
		}
		List<SPAppPrincipal> list = new List<SPAppPrincipal>();
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(web);
		SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(web);
		SPAppPrincipal val2;
		foreach (SPTrustedSecurityTokenService item in (SPPersistedObjectCollection<SPTrustedSecurityTokenService>)(object)local.TrustedSecurityTokenServices)
		{
			if (((SPTrustedProviderBase)item).RegisteredIssuerName.StartsWith("00000002-0000-0ff1-ce00-000000000000@", StringComparison.Ordinal) && item.IsSelfIssuer)
			{
				ULS.SendTraceTag(2447517u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Verbose, "ExchangeHasPermissionsToSiteSubscription: Found TrustedSecurityTokenService: {0}", ((SPTrustedProviderBase)item).RegisteredIssuerName);
				val2 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromNameIdentifier(((SPTrustedProviderBase)item).RegisteredIssuerName));
				if (val2 != null)
				{
					list.Add(val2);
					continue;
				}
				ULS.SendTraceTag(2447518u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "ExchangeHasPermissionsToSiteSubscription: Unable to get App Principal for TrustedSecurityTokenService: {0}", ((SPTrustedProviderBase)item).RegisteredIssuerName);
			}
		}
		val2 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier("00000002-0000-0ff1-ce00-000000000000"));
		if (val2 != null)
		{
			list.Add(val2);
		}
		if (list.Count == 0)
		{
			errorCode = CollaborationMailboxErrorCodes.ExchangeAppPrincipalNotFound;
			ULS.SendTraceTag(2447519u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "ExchangeHasPermissionsToSiteSubscription: No Exchange App Principals Found");
			return false;
		}
		foreach (SPAppPrincipal item2 in list)
		{
			if ((int)val.GetAppPrincipalSiteSubscriptionContentPermission(item2) == 5)
			{
				if (val.IsAppOnlyPolicyAllowed(item2))
				{
					return true;
				}
				ULS.SendTraceTag(2447520u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "ExchangeHasPermissionsToSiteSubscription: AppPrincipal {0} does not have App Only Permissions in Site Subscription", item2.NameIdentifier);
			}
			else
			{
				ULS.SendTraceTag(2447521u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "ExchangeHasPermissionsToSiteSubscription: AppPrincipal {0} does not have Full Control Permissions in Site Subscription", item2.NameIdentifier);
			}
		}
		errorCode = CollaborationMailboxErrorCodes.ExchangeAppPrincipalMissingPermissions;
		return false;
	}

	private static string GetTeamMailboxSmtpAddress(SPSite site)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		string text = default(string);
		if (settings != null)
		{
			settings.TryGetProperty("ExchangeTeamMailboxDomain", ref text);
			if (!string.IsNullOrEmpty(text))
			{
				text = NormalizeECPAutodiscoverSmtpAddress(text);
				ULS.SendTraceTag(1949899u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "GetTeamMailboxSmtpAddress: Returning Site Subscription Domain: {0}", text);
				return text;
			}
		}
		text = ((SPPersistedObject)site.WebApplication).Properties["ExchangeTeamMailboxDomain"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = NormalizeECPAutodiscoverSmtpAddress(text);
			ULS.SendTraceTag(1949900u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "GetTeamMailboxSmtpAddress: Returning Web Application Domain: {0}", text);
			return text;
		}
		ULS.SendTraceTag(2220878u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.High, "Unable to get Site Mailbox SMTP address. The Site Mailbox SMTP address or domain must be configured in order to use site mailboxes.");
		return null;
	}

	private static string NormalizeECPAutodiscoverSmtpAddress(string ecpAutodiscoverSmtpAddress)
	{
		if (ecpAutodiscoverSmtpAddress.IndexOf('@') < 0)
		{
			ecpAutodiscoverSmtpAddress = "FederatedEmail.4c1f4d8b-8179-4148-93bf-00a95fa1e042@" + ecpAutodiscoverSmtpAddress;
		}
		return ecpAutodiscoverSmtpAddress;
	}

	private static string GetTeamMailboxDomain(SPSite site)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		string text = default(string);
		if (settings != null)
		{
			settings.TryGetProperty("ExchangeTeamMailboxDomain", ref text);
			if (!string.IsNullOrEmpty(text))
			{
				text = NormalizeTeamMailboxDomain(text);
				ULS.SendTraceTag(1949902u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "GetTeamMailboxDomain: Returning Site Subscription Domain: {0}", text);
				return text;
			}
		}
		text = ((SPPersistedObject)site.WebApplication).Properties["ExchangeTeamMailboxDomain"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = NormalizeTeamMailboxDomain(text);
			ULS.SendTraceTag(1949903u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "GetTeamMailboxDomain: Returning Web Application Domain: {0}", text);
			return text;
		}
		return null;
	}

	private static string NormalizeTeamMailboxDomain(string teamMailboxDomain)
	{
		int num = teamMailboxDomain.IndexOf('@');
		if (num >= 0)
		{
			teamMailboxDomain = teamMailboxDomain.Substring(checked(num + 1));
		}
		return teamMailboxDomain;
	}

	private static void AutoDiscoverECPProvisionAddresses(CollaborationMailboxResponse response, string userEmail)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected I4, but got Unknown
		AutodiscoverConfiguration autodiscoverConfiguration = GetAutodiscoverConfiguration(SPContext.Current.Site);
		if (!autodiscoverConfiguration.AutodiscoverEnabled)
		{
			string autodiscoverDomain = ExchangeUtility.GetAutodiscoverDomain(SPServiceContext.Current, SPContext.Current.Site.WebApplication);
			if (string.IsNullOrEmpty(autodiscoverDomain))
			{
				ULS.SendTraceTag(2389206u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "Autodiscover Domain must be configured when Autodiscover is disabled.");
				response.Status = CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
				response.ErrorCode = 103;
			}
			else
			{
				response.Url = string.Format(CultureInfo.InvariantCulture, autodiscoverConfiguration.ECPUrlTemplate, new object[1] { autodiscoverDomain });
			}
		}
		else if (userEmail == null)
		{
			response.Status = CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
			response.ErrorCode = 103;
		}
		else
		{
			AutodiscoverResponse val = ExchangeUtility.Autodiscover((IEnumerable<AutodiscoverSetting>)(object)new AutodiscoverSetting[2]
			{
				(AutodiscoverSetting)4,
				(AutodiscoverSetting)1
			}, userEmail, ExchangeUtility.GetExchangeSettings(SPServiceContext.Current, SPContext.Current.Site.WebApplication, "SiteMailboxApp"));
			if ((int)val.Error == 0)
			{
				response.Url = val.Urls[(AutodiscoverSetting)4].ToString() + val.Urls[(AutodiscoverSetting)1].ToString();
				return;
			}
			response.Status = GetStatusForError(val.Error);
			response.ErrorCode = (int)val.Error;
		}
	}

	private static CollaborationMailboxStatus GetStatusForError(AutodiscoverError autodiscoverErrors)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		switch (autodiscoverErrors - 1)
		{
		case 1:
			return CollaborationMailboxStatus.UnsupportedExchangeVersion;
		case 0:
			return CollaborationMailboxStatus.EwsClientMissing;
		case 6:
		case 7:
		case 8:
			return CollaborationMailboxStatus.UnsupportedSharePointConfiguration;
		case 2:
		case 3:
			return CollaborationMailboxStatus.UnsupportedExchangeTopology;
		default:
			return CollaborationMailboxStatus.AutoDiscoverFailed;
		}
	}

	internal static bool HasSiteCollectionUrlChanged(SPWeb web)
	{
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxSiteCollectionUrl"))
		{
			return !NormalizeWebUrl(web.Site.PrimaryUri.ToString()).Equals(NormalizeWebUrl(web.AllProperties["ExchangeTeamMailboxSiteCollectionUrl"] as string), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool HasWebIdChanged(SPWeb web)
	{
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxSiteID"))
		{
			if (Guid.TryParse(web.AllProperties["ExchangeTeamMailboxSiteID"] as string, out var result))
			{
				return result != web.ID;
			}
			return true;
		}
		return false;
	}

	private static string NormalizeWebUrl(string url)
	{
		if (!url.EndsWith("/", StringComparison.Ordinal))
		{
			url += "/";
		}
		return new Uri(url).ToString();
	}

	private static string GetSPUrlValue(SPWeb web)
	{
		Uri primaryUri = web.Site.PrimaryUri;
		Uri uri = new Uri(primaryUri, web.ServerRelativeUrl);
		return uri.ToString();
	}

	private static string ReplaceOWAUrlTemplateParameters(string urlTemplate, SPWeb web)
	{
		string text = urlTemplate;
		if (text != null)
		{
			text = text.Replace("<SPUrl>", SPHttpUtility.UrlKeyValueEncode(GetSPUrlValue(web)));
		}
		return text;
	}

	internal static bool IsWebLinked(SPWeb web)
	{
		string text = null;
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxEmailAddress"))
		{
			text = web.AllProperties["ExchangeTeamMailboxEmailAddress"] as string;
		}
		return text != null;
	}

	private static AutodiscoverConfiguration GetAutodiscoverConfiguration(SPSite site)
	{
		AutodiscoverConfiguration autodiscoverConfiguration = new AutodiscoverConfiguration();
		autodiscoverConfiguration.AutodiscoverEnabled = true;
		autodiscoverConfiguration.OWAUrlTemplate = "https://{0}/owa/{1}/?SPUrl=<SPUrl>&cmd=contents&folderlist=1&sharepointapp=true&exsvurl=1&realm=office365.com";
		autodiscoverConfiguration.ECPUrlTemplate = "https://{0}/ecp/?ftr=TeamMailboxCreating&SPUrl=<SPUrl>&Title=<Title>&SPTMAppUrl=<SPTMAppUrl>&exsvurl=1&realm=office365.com";
		string value = ((SPPersistedObject)site.WebApplication).Properties["ExchangeSiteMailboxEnableAutodiscover"] as string;
		if (!string.IsNullOrEmpty(value))
		{
			bool result = false;
			if (bool.TryParse(value, out result))
			{
				ULS.SendTraceTag(2389208u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "IsAutodiscoverDisabled: Returning WebApplication AutodiscoverEnabled: {0}", result);
				autodiscoverConfiguration.AutodiscoverEnabled = result;
			}
		}
		value = ((SPPersistedObject)site.WebApplication).Properties["ExchangeSiteMailboxOWATemplate"] as string;
		if (!string.IsNullOrEmpty(value))
		{
			autodiscoverConfiguration.OWAUrlTemplate = value;
		}
		value = ((SPPersistedObject)site.WebApplication).Properties["ExchangeSiteMailboxECPTemplate"] as string;
		if (!string.IsNullOrEmpty(value))
		{
			autodiscoverConfiguration.ECPUrlTemplate = value;
		}
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		if (settings != null)
		{
			settings.TryGetProperty("ExchangeSiteMailboxEnableAutodiscover", ref value);
			if (!string.IsNullOrEmpty(value))
			{
				bool result2 = false;
				if (bool.TryParse(value, out result2))
				{
					ULS.SendTraceTag(2389207u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.VerboseEx, "IsAutodiscoverDisabled: Returning Site Subscription AutodiscoverEnabled: {0}", result2);
					autodiscoverConfiguration.AutodiscoverEnabled = result2;
				}
			}
			settings.TryGetProperty("ExchangeSiteMailboxOWATemplate", ref value);
			if (!string.IsNullOrEmpty(value))
			{
				autodiscoverConfiguration.OWAUrlTemplate = value;
			}
			settings.TryGetProperty("ExchangeSiteMailboxECPTemplate", ref value);
			if (!string.IsNullOrEmpty(value))
			{
				autodiscoverConfiguration.ECPUrlTemplate = value;
			}
		}
		return autodiscoverConfiguration;
	}
}
