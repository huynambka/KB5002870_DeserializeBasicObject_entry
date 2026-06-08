using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MySitePublicWebPartPage : PersonalWebPartPage
{
	protected const string c_keyPrivacySelected = "__PrivacySelected__";

	protected const string PersonalPageUrlName = "person.aspx";

	protected const string PersonImmersivePageUrlName = "personimmersive.aspx";

	protected const string MyPeoplePageUrlName = "mypeople.aspx";

	protected MiniConsole miniConsole;

	internal static string SearchboxLeftNavPlaceHolder = "DeltaPlaceHolderSearchAreaLeftNav";

	public Privacy PrivacySelected
	{
		get
		{
			if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
			{
				return Privacy.Public;
			}
			object obj = ((Control)(object)this).ViewState["__PrivacySelected__"];
			return (Privacy)obj;
		}
		set
		{
			((Control)(object)this).ViewState["__PrivacySelected__"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if ((ServerApplication.IsSPO && HandleRedirectInSPO()) || (!ServerApplication.IsSPO && HandleRedirectInOnPrem()))
		{
			return;
		}
		if (((Control)(object)this).Page.Request.FilePath.IndexOf("person.aspx", StringComparison.OrdinalIgnoreCase) >= 0 && UserProfileGlobal.SupportsPersonImmersiveView() && SPAlternateUrl.ContextUri != null && SPAlternateUrl.ContextUri.AbsolutePath.IndexOf("person.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			string text = SPAlternateUrl.ContextUri.PathAndQuery.ToLowerInvariant().Replace("person.aspx", "PersonImmersive.aspx");
			SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("MySitePublicWebPartPage.OnInit");
		try
		{
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			ULS.PerfmonInstanceIncrement(proxy.PerfmonInstanceHandle, PCID.SspPublicThroughput, 1L);
			base.OnInit(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		base.OnLoad(e);
		if (base.Profile != null)
		{
			SocialItemUrlNormalizer.SetPageUri(((Control)(object)this).Page, base.Profile.PublicUrl, ((Control)(object)this).Context);
		}
		try
		{
			SPUserProfilePage val = null;
			if (((Control)(object)this).Page.Request.FilePath.ToLower().Contains("person.aspx"))
			{
				SPUserEngagement.WriteLog("ViewUserProfile_" + (base.Profile.IsSelf ? "Myself" : "OtherPerson"), new Dictionary<string, object> { 
				{
					"YammerSwitch",
					YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null"
				} });
				val = new SPUserProfilePage("ViewUserProfile", base.Profile.IsSelf ? "Myself" : "OtherPerson", YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null");
			}
			if (((Control)(object)this).Page.Request.FilePath.ToLower().Contains("mypeople.aspx"))
			{
				SPUserEngagement.WriteLog("ViewMyPeople_" + (base.Profile.IsSelf ? "Myself" : "OtherPerson"), new Dictionary<string, object> { 
				{
					"YammerSwitch",
					YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null"
				} });
				val = new SPUserProfilePage("ViewMyPeople", base.Profile.IsSelf ? "Myself" : "OtherPerson", YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null");
			}
			if (val != null)
			{
				((SPSimpleUsageEvent)val).WriteLog();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4064026u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Engagement logging failure: {0}", ex.ToString());
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (base.IsProfileError || base.Profile == null || !base.Profile.IsSelf)
		{
			if (!base.IsProfileError && base.Profile == null)
			{
				ULS.SendTraceTag(5789783u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "MySitePublicWebPartPage.OnPreRender: Profile object is null and IsProfileError is set to false.");
			}
			Control control = ((Page)(object)this).Master;
			if (control != null)
			{
				control = control.FindControl("PlaceHolderTopNavBar");
			}
			if (control != null)
			{
				control = control.FindControl("PlaceHolderHorizontalNav");
			}
			if (control != null)
			{
				control = control.FindControl("TopNavigationMenu");
			}
			if (control != null)
			{
				control.Visible = false;
			}
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav))
		{
			Control master = ((Page)(object)this).Master;
			Control control2 = null;
			Control control3 = null;
			if (master != null)
			{
				control2 = master.FindControl(SearchboxLeftNavPlaceHolder);
				control3 = master.FindControl("PlaceHolderMain");
			}
			if (control2 != null && control3 != null)
			{
				Control control4 = control3.FindControl("searchInputBox");
				if (control4 != null)
				{
					control4.Visible = false;
				}
			}
		}
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current == null)
		{
			return;
		}
		((Ribbon)(object)current).TrimById("Ribbon.Read");
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null || contextWeb.CurrentUser == null || !contextWeb.CurrentUser.IsSiteAdmin)
		{
			if (contextWeb == null)
			{
				ULS.SendTraceTag(5789784u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "MySitePublicWebPartPage.OnPreRender: Web object is null.");
			}
			if (contextWeb.CurrentUser == null)
			{
				ULS.SendTraceTag(5789785u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "MySitePublicWebPartPage.OnPreRender: Web.CurrentUser object is null.");
			}
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage");
		}
	}

	public static Privacy GetEffectivePrivacy(Page page)
	{
		return AsSeenBy.GetEffectivePrivacy(page);
	}

	private bool HandleRedirectInSPO()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		UserProfile userProfile = null;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query);
		SPMonitoredScope val = new SPMonitoredScope("MySitePublicWebPartPage.HandleRedirectInSPO");
		try
		{
			string text = nameValueCollection["SourceVersion"];
			bool flag = !string.IsNullOrEmpty(text) && IsCurrentPageUserProfilePage();
			bool flag2 = false;
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("HybridUserProfileOnPremVersion", text);
				Dictionary<string, object> properties = dictionary;
				if (text == "SP15")
				{
					SPReliabilityMonitorBase.WriteHybridUsageTag(8721937u, "Got Redirection Request From OnPrem 15", text);
				}
				else if (text == "SP16")
				{
					SPReliabilityMonitorBase.WriteHybridUsageTag(8721938u, "Got Redirection Request From OnPrem 16", text);
				}
				SPReliabilityMonitorBase.WriteUsageTag(9201874u, "User Profile Redirection starts!", null, default(Guid), properties);
				ULS.SendTraceTag(9201877u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Got Redirection Request From OnPrem Version: {0}.", text);
				if (!ProfilePropertyLoader.IsHybridUserProfileFlightOn())
				{
					SPReliabilityMonitorBase.WriteUsageTag(9201878u, "The Flighting for HybridUserProfile is turned off, redirecting back to OnPrem.");
					ULS.SendTraceTag(8721939u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "The Flighting for HybridUserProfile is turned off, redirecting back to OnPrem.");
				}
				else if (!IsPersonMagazineOrProfileInDelveFlightOn())
				{
					SPReliabilityMonitorBase.WriteUsageTag(19482272u, "The Flighting for PersonMagazineOrProfileInDelve is turned off, redirecting back to OnPrem.");
					ULS.SendTraceTag(8794133u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "The Flighting for PersonMagazineOrProfileInDelve is turned off, redirecting back to OnPrem.");
				}
				else
				{
					ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader((Page)(object)this);
					if (profilePropertyLoader != null)
					{
						userProfile = profilePropertyLoader.GetUserProfileWithOnPremIdentities(nameValueCollection["Sid"], nameValueCollection["AccountName"], nameValueCollection["UPN"], nameValueCollection["Email"], nameValueCollection["SipAddress"]);
						if (userProfile != null)
						{
							flag2 = true;
						}
						else
						{
							ULS.SendTraceTag(19141027u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Hybrid User Profile look up faileded: profile is null");
							SPReliabilityMonitorBase.WriteUsageTag(19453719u, "Hybrid User Profile look up faileded: profile is null");
							if (SPClaimProviderManager.IsEncodedClaim(nameValueCollection["AccountName"]))
							{
								SPClaim val2 = SPClaimProviderManager.Local.DecodeClaim(nameValueCollection["AccountName"]);
								flag2 = val2 != null && !string.IsNullOrWhiteSpace(val2.Value);
								ULS.SendTraceTag(19141056u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "account name is encoded claim, userRehydrationSuccess is {0}", flag2);
								SPReliabilityMonitorBase.WriteUsageTag(19453720u, "account name is encoded claim");
							}
						}
						if (!flag2)
						{
							ULS.SendTraceTag(19453721u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Hybrid User Profile look up failed: Cannot find the target profile. Query String is: {0}", SPAlternateUrl.ContextUri.Query);
							SPReliabilityMonitorBase.WriteUsageTag(9201876u, "Hybrid User Profile look up failed: Cannot find the target profile");
						}
					}
					else
					{
						ULS.SendTraceTag(18653654u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Hybrid User Profile look up failed: User Profile Manager is NULL.");
						SPReliabilityMonitorBase.WriteUsageTag(19453722u, "Hybrid User Profile look up failed: User Profile Manager is NULL");
					}
				}
				if (flag2 && RedirectToPersonMagazineIfAvailable(userProfile))
				{
					if (text == "SP15")
					{
						SPReliabilityMonitorBase.WriteUsageTag(19482268u, "User Profile Redirection Succeeds in SP15");
					}
					else if (text == "SP16")
					{
						SPReliabilityMonitorBase.WriteUsageTag(19482269u, "User Profile Redirection Succeeds in SP16");
					}
					else
					{
						SPReliabilityMonitorBase.WriteUsageTag(9201875u, "User Profile Redirection Succeeds!");
					}
					((Page)(object)this).Response.End();
					return true;
				}
				string text2 = UrlUtility.SafeAppendQueryStringParameter(nameValueCollection["Source"], "NoRedirect", "Yes");
				if (SPUtility.Redirect(text2, (SPRedirectFlags)33, HttpContext.Current))
				{
					if (text == "SP15")
					{
						SPReliabilityMonitorBase.WriteUsageTag(19482270u, "Redirect back to onPrem SP15");
					}
					else if (text == "SP16")
					{
						SPReliabilityMonitorBase.WriteUsageTag(19482271u, "Redirect back to onPrem SP16");
					}
					else
					{
						ULS.SendTraceTag(8721941u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Redirect back to onPrem for hybrid scenario.");
						SPReliabilityMonitorBase.WriteUsageTag(19453723u, "Redirect back to onPrem for hybrid scenario.");
					}
					return true;
				}
			}
			if (IsPersonMagazineOrProfileInDelveFlightOn() && RedirectToPersonMagazineIfAvailable(userProfile))
			{
				((Page)(object)this).Response.End();
				return true;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	private bool HandleRedirectInOnPrem()
	{
		if (RedirectToHybridUserProfileIfAvailable())
		{
			((Page)(object)this).Response.End();
			return true;
		}
		return false;
	}

	private bool RedirectToHybridUserProfileIfAvailable()
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RedirectToHybridUserProfileIfAvailable", TaggingUtilities.ReserveTag(8721944u), TaggingUtilities.ReserveTag(8721945u), TaggingUtilities.ReserveTag(8721946u), (SPLogType)0))
		{
			if (!IsCurrentPageUserProfilePage())
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8794135u), "Not PersonImmersive or 'Person.aspx', not redirecting. '" + ((object)this).GetType().FullName + "'");
				return false;
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query);
			if (!string.IsNullOrWhiteSpace(nameValueCollection["NoRedirect"]))
			{
				return false;
			}
			string text = nameValueCollection["AccountName"];
			string text2 = nameValueCollection["Email"];
			UserProfile userProfile = null;
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader((Page)(object)this);
			if (profilePropertyLoader != null && (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2)))
			{
				if (!string.IsNullOrEmpty(text) && SPClaimProviderManager.IsEncodedClaim(text))
				{
					SPClaim val = SPClaimProviderManager.Local.DecodeClaim(text);
					text = ((val != null) ? val.Value : text);
				}
				userProfile = profilePropertyLoader.GetUserProfileWithOnPremIdentities(string.Empty, text, text, text2, string.Empty);
			}
			else
			{
				userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			}
			if (userProfile == null)
			{
				ULS.SendTraceTag(8721947u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unable to retrive user profile.");
				return false;
			}
			string text3 = GenerateHybridRedirectUrl(userProfile, SPAlternateUrl.ContextUri.AbsoluteUri);
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			if (SPUtility.Redirect(text3, (SPRedirectFlags)97, HttpContext.Current))
			{
				sPReliabilityMonitor.Success();
				return true;
			}
		}
		return false;
	}

	private static string GetAadObjectId(UserProfile profile)
	{
		string result = string.Empty;
		if (profile != null)
		{
			object value = profile.GetProfileValueCollection("msOnline-ObjectId").Value;
			if (value != null && Guid.TryParse(value.ToString(), out var result2) && result2 != Guid.Empty)
			{
				result = result2.ToString();
			}
		}
		return result;
	}

	internal static string GetPersonalProfileUrl(string source)
	{
		string text;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveProfileExoRedirect))
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "information" },
				{
					"Message",
					$"RedirectToEXOProfile#{{\"SPOCorrelationId\":{ULS.CorrelationGet()}}}"
				}
			});
			text = "https://delve.office.com/delve/delve.aspx";
		}
		else
		{
			text = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, SPUtility.ContextLayoutsFolder);
			text = SPUrlUtility.CombineUrl(text, "me.aspx");
		}
		string text2 = null;
		string text3 = null;
		if (HttpContext.Current != null)
		{
			text2 = HttpContext.Current.Request.QueryString["origin"];
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = GetOriginFromSource(source);
		}
		if (!SPKillSwitch.IsActivated(new Guid("36752806-4718-49F0-B04B-83687C23F2BA"), "5/1/2018", "FASTOP_KeepVParameter") && HttpContext.Current != null)
		{
			text3 = HttpContext.Current.Request.QueryString["v"];
		}
		if (string.IsNullOrEmpty(text3))
		{
			text3 = "profile";
		}
		string text4 = text;
		return text4 + "?" + SPHttpUtility.UrlKeyValueEncode("v", text3) + "&" + SPHttpUtility.UrlKeyValueEncode("origin", text2);
	}

	private static string GetOriginFromSource(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return "ProfileAboutMe";
		}
		return "ProfileSPSite";
	}

	internal static UserProfile TryLoadUserProfileFromHttpUserParameter()
	{
		string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "user");
		UserProfile userProfile = LookupUserProfileFromUserName(text);
		if (userProfile == null)
		{
			ULS.SendTraceTag(18916315u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unable to look up UserProfile by user name. Trying to look up aliases.");
			AzureAdGraphProvider azureAdGraphProvider = GetAzureAdGraphProvider();
			if (azureAdGraphProvider != null)
			{
				AadGraphUser result = azureAdGraphProvider.GetUserProfileByAnyEmailAsync(text).Result;
				if (result != null)
				{
					ULS.SendTraceTag(18916317u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up aliases succeeded.");
					text = result.Mail;
				}
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(18916318u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user profile using alias.");
				userProfile = LookupUserProfileFromUserName(text);
			}
		}
		return userProfile;
	}

	private static UserProfile LookupUserProfileFromUserName(string userName)
	{
		ProfileBase[] array = ProfileSearchManager.GetProfileSearchManager().Search(userName.Split(' '), ProfileSearchFlags.User);
		if (array != null && array.Length == 1)
		{
			return array[0] as UserProfile;
		}
		ULS.SendTraceTag(18916319u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unable to look up user profile using user name.");
		return null;
	}

	internal static AzureAdGraphProvider GetAzureAdGraphProvider()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		try
		{
			return new AzureAdGraphProvider(new DataAccessFactory(HttpContext.Current, (CookieCollection)null).CreateDelveApiContext());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18916316u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Failed to create azureAdGraphProvider object: {0}.", ex.Message);
		}
		return null;
	}

	internal static bool GetRedirectUrl(Guid aadObjectId, out string personProfileURL)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProfileExperienceInDelve))
		{
			string source = null;
			GetSource(out source);
			personProfileURL = GetPersonalProfileUrl(source) + "&" + SPHttpUtility.UrlKeyValueEncode("u", aadObjectId.ToString());
			return true;
		}
		personProfileURL = null;
		ULS.SendTraceTag(19441743u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Unable to look up user profile using aadObjectId.");
		return false;
	}

	private static bool GetSource(out string source)
	{
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query);
		source = nameValueCollection["Source"];
		if (!string.IsNullOrWhiteSpace(source))
		{
			NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(source);
			if (!string.IsNullOrWhiteSpace(nameValueCollection2["NoRedirect"]))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool GetRedirectUrl(UserProfile profileIn, out string personProfileURL)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PersonalMagazineGetRedirectUrl", TaggingUtilities.ReserveTag(18916320u), TaggingUtilities.ReserveTag(18916321u), TaggingUtilities.ReserveTag(18916322u), (SPLogType)0);
		string source = null;
		personProfileURL = string.Empty;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query);
		if (!string.IsNullOrWhiteSpace(nameValueCollection["NoRedirect"]))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18916323u), "NoRedirect specified in query string.");
			return false;
		}
		if (!GetSource(out source))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18916352u), "NoRedirect specified in query string Source.");
			return false;
		}
		string text = nameValueCollection["AccountName"];
		personProfileURL = string.Empty;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProfileExperienceInDelve))
		{
			personProfileURL = GetPersonalProfileUrl(source);
			if (!string.IsNullOrEmpty(text) || profileIn != null)
			{
				string text2 = string.Empty;
				string text3 = string.Empty;
				try
				{
					text2 = ((profileIn != null) ? profileIn.AccountName : text);
					if (SPClaimProviderManager.IsEncodedClaim(text2))
					{
						text2 = SPClaimProviderManager.Local.DecodeClaim(text2).Value;
					}
					UserProfile profile = profileIn ?? ProfileLoader.GetProfileLoader().GetUserProfileManager().GetUserProfile(text);
					text3 = GetAadObjectId(profile);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18916353u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unable to decode user claim from accountname, exception {0}", ex.Message);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18916354u), "Unable to get decode user claim from accountname. (See the accountname in the Url)");
				}
				if (string.IsNullOrEmpty(text2))
				{
					try
					{
						UserProfile userProfile = profileIn ?? ProfileLoader.GetProfileLoader().GetUserProfileManager().GetUserProfile(text);
						text2 = userProfile.SipAddress;
						if (string.IsNullOrEmpty(text3))
						{
							text3 = GetAadObjectId(userProfile);
						}
					}
					catch (UserNotFoundException)
					{
						string text4 = string.Format(CultureInfo.InvariantCulture, "SPUtility.Redirect failed: User not found");
						ULS.SendTraceTag(18916355u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, text4);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18916356u), text4);
						return false;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(18916357u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, ex3.Message + ex3.StackTrace);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18916358u), ex3);
						return false;
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(18916359u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Unable to get user name from account name. (See the accountname in the Url)");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18916360u), "Unable to get user name from account name. (See the accountname in the Url)");
					return false;
				}
				if (string.IsNullOrEmpty(text3))
				{
					ULS.SendTraceTag(18916361u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unable to get aadObjectId for this account");
					personProfileURL = personProfileURL + "&" + SPHttpUtility.UrlKeyValueEncode("p", text2);
				}
				else
				{
					personProfileURL = personProfileURL + "&" + SPHttpUtility.UrlKeyValueEncode("u", text3);
				}
			}
		}
		sPReliabilityMonitor.Success();
		return true;
	}

	private bool RedirectToPersonMagazineIfAvailable(UserProfile profileIn)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PersonalMagazineRedirect", TaggingUtilities.ReserveTag(6907668u), TaggingUtilities.ReserveTag(6907669u), TaggingUtilities.ReserveTag(6907670u), (SPLogType)0);
		if (!IsCurrentPageUserProfilePage())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6907673u), "Not PersonImmersive or 'Person.aspx', not redirecting. '" + ((object)this).GetType().FullName + "'");
			return false;
		}
		if (!GetRedirectUrl(profileIn, out var personProfileURL))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18916362u), "Failed to get profile redirect URL");
			return false;
		}
		if (((Page)(object)this).Request != null)
		{
			string text = ((((Page)(object)this).Request.UrlReferrer != null) ? ((Page)(object)this).Request.UrlReferrer.ToString() : null);
			ULS.SendTraceTag(7214557u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Attempting to redirect user with UrlReferrer '{0}'.", text);
		}
		if (SPUtility.Redirect(personProfileURL, (SPRedirectFlags)33, HttpContext.Current))
		{
			sPReliabilityMonitor.Success();
			return true;
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6907674u), "SPUtility.Redirect failed");
		return false;
	}

	private bool IsCurrentPageUserProfilePage()
	{
		return SPAlternateUrl.ContextUri.LocalPath.ToLower().EndsWith("/" + "person.aspx".ToLower());
	}

	private bool IsPersonMagazineOrProfileInDelveFlightOn()
	{
		if (SPContext.Current != null)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PersonMagazine))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProfileExperienceInDelve);
			}
			return true;
		}
		return false;
	}

	internal static string GenerateHybridRedirectUrl(UserProfile userProfile, string returnBackUrl)
	{
		try
		{
			if (userProfile == null || !userProfile.IsPersonalSiteHybridRemote)
			{
				ULS.SendTraceTag(8721942u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "The target user is set IsPersonalProfileHybridRemote = false, so will not redirect.");
				return null;
			}
			Uri hybridRemotePersonalSiteHostUrl = userProfile.HybridRemotePersonalSiteHostUrl;
			string text = ((hybridRemotePersonalSiteHostUrl == null) ? string.Empty : UrlUtility.EnsureNoTrailingSlash(hybridRemotePersonalSiteHostUrl.ToString()));
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			string text2 = ((userProfile.SID() != null) ? Helpers.ConvertSidToString(userProfile.SID(), userProfile.IsWindowsAccount) : null);
			string sipAddress = userProfile.SipAddress;
			string propertyValue = MySiteUserControlHelpers.GetPropertyValue(userProfile, "SPS-UserPrincipalName");
			string propertyValue2 = MySiteUserControlHelpers.GetPropertyValue(userProfile, "WorkEmail");
			string accountName = userProfile.AccountName;
			if (string.IsNullOrWhiteSpace(accountName) && string.IsNullOrWhiteSpace(sipAddress) && string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(propertyValue2))
			{
				return null;
			}
			string strUrl = text + "/person.aspx";
			if (!string.IsNullOrWhiteSpace(text2))
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Sid", text2);
			}
			if (!string.IsNullOrWhiteSpace(accountName))
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "AccountName", accountName);
			}
			if (!string.IsNullOrWhiteSpace(propertyValue))
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "UPN", propertyValue);
			}
			if (!string.IsNullOrWhiteSpace(sipAddress))
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "SipAddress", sipAddress);
			}
			if (!string.IsNullOrWhiteSpace(propertyValue2))
			{
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Email", propertyValue2);
			}
			strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "SourceVersion", "SP16");
			return UrlUtility.SafeAppendQueryStringParameter(strUrl, "Source", returnBackUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8721943u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "GenerateHybridRedirectUrl Failed with Exception: {0}", ex.Message);
			return null;
		}
	}
}
