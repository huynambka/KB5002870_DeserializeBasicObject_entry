using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MicroFeedWebPart : FeedWebPartBase
{
	private bool m_render14WebPart;

	private bool socialCapabilityActivationFailed;

	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
		ActivateSocialCapabilityIfEligible();
	}

	private void ActivateSocialCapabilityIfEligible()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (personalPage == null || personalPage.PersonalSite == null || personalPage.PersonalSite.CompatibilityLevel < 15 || !personalPage.PersonalSite.WebApplication.IsUserLicensedForEntity("MySites") || base.CurrentUserProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social))
		{
			return;
		}
		if (personalPage.PersonalSite.Features[FeatureIds.MySiteSocialDeployment] == null)
		{
			try
			{
				ULS.SendTraceTag(4837850u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Activating social capabilities because user is licensed for newsfeed but it isn't enabled");
				SPUserEngagement.WriteLog("SocialFeatureOnDemandActivateAttempt", (Dictionary<string, object>)null);
				SPLongOperation val = new SPLongOperation(((Control)(object)this).Page);
				try
				{
					SPMonitoredScope val2 = new SPMonitoredScope("Synchronously activating MySiteSocialDeployment", uint.MaxValue, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(140) });
					try
					{
						Helpers.RunWithAllowUnsafeUpdates(personalPage.PersonalSite.RootWeb, delegate
						{
							personalPage.PersonalSite.Features.Add(FeatureIds.MySiteSocialDeployment);
						});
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
				SPUserEngagement.WriteLog("SocialFeatureOnDemandActivateSuccess", (Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4837851u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Failure activating social capability: {0}", ex.ToString());
				socialCapabilityActivationFailed = true;
			}
			if (!socialCapabilityActivationFailed && base.CurrentUserProfile != null)
			{
				try
				{
					SPUserEngagement.WriteLog("SocialFeatureUpdateFeedIdentifierAttempt", (Dictionary<string, object>)null);
					base.CurrentUserProfile.UpdateFeedIdentifier(personalPage.PersonalSite.RootWeb);
					SPUserEngagement.WriteLog("SocialFeatureUpdateFeedIdentifierSuccess", (Dictionary<string, object>)null);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(5812747u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "Failure updating feed identifier: {0}", ex2.ToString());
				}
			}
		}
		else
		{
			SPUserEngagement.WriteLog("SocialCapabilityOnDemandAddAttempt", (Dictionary<string, object>)null);
			CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(personalPage.PersonalSite);
			capabilitiesUtility.Add(PersonalSiteCapabilities.Social);
			if (!capabilitiesUtility.VerifyCapabilities(PersonalSiteCapabilities.Social))
			{
				ULS.SendTraceTag(5572451u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Failure adding social capability");
			}
			else
			{
				SPUserEngagement.WriteLog("SocialCapabilityOnDemandAddSuccess", (Dictionary<string, object>)null);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			((Control)(object)this).Visible = false;
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			string empty = string.Empty;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
			{
				base.ShowPostBox = true;
				empty = "SP._yam=false;";
			}
			else
			{
				base.ShowPostBox = CanShowPostBox();
				empty = "SP._yam=" + (YammerSwitch.IsEnabled ? "true;" : "false;");
			}
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(MicroFeedWebPart), (string)null, empty);
			if (base.CurrentUserProfile != null)
			{
				if (((Control)(object)this).Page is IPersonalPage { PersonalSite: { } personalSite })
				{
					try
					{
						if (personalSite.CompatibilityLevel < 15)
						{
							m_render14WebPart = true;
						}
					}
					catch
					{
						m_render14WebPart = false;
						ULS.SendTraceTag(2377239u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Unexpected, "Unable to determine compatibility mode, rendering MicrofeedWebPart");
					}
				}
				if (!m_render14WebPart)
				{
					RegisterScripts();
					WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
					if (DeltaPage.IsRenderingDelta(((Control)(object)this).Page))
					{
						RegisterStartupScriptForConsolidatedFeed();
					}
					try
					{
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault) && !SPSocialSwitch.IsEnabled)
						{
							base.StatusCode = 16;
							return;
						}
						string text = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "fallback");
						if (text != null)
						{
							base.StatusCode = 7;
							base.ErrorString = "Forced cache fallback mode initialized";
							return;
						}
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewsfeedForceFallback))
						{
							return;
						}
						base.ErrorString = "";
						base.StatusCode = -1;
						base.InitialFeed = null;
						base.CurrentUser = null;
						base.UnreadMentionCount = 0;
						SPSocialFeedManager sPSocialFeedManager = new SPSocialFeedManager(base.CurrentUserProfile, SPServiceContext.Current);
						base.CurrentUser = sPSocialFeedManager.Owner;
						if (!IsLimitedAccessUser() && sPSocialFeedManager.Owner.Status == SPSocialStatusCode.OK)
						{
							SPSocialFeedOptions sPSocialFeedOptions = new SPSocialFeedOptions();
							sPSocialFeedOptions.MaxThreadCount = 10;
							sPSocialFeedOptions.SortOrder = SPSocialFeedSortOrder.ByModifiedTime;
							SPSocialFeed feed = sPSocialFeedManager.GetFeed(SPSocialFeedType.News, sPSocialFeedOptions);
							SPSocialActor[] followedSitesWithFeeds = sPSocialFeedManager.GetFollowedSitesWithFeeds();
							base.InitialFeed = feed;
							base.SitesFollowed = followedSitesWithFeeds;
							base.UnreadMentionCount = feed.UnreadMentionCount;
						}
						if (FeedWebPartBase.PartOfWarningPersonalSiteNotFoundCanCreateFamily(sPSocialFeedManager.Owner.Status))
						{
							base.StatusCode = (int)sPSocialFeedManager.Owner.Status;
						}
					}
					catch (SPSocialException ex)
					{
						base.StatusCode = ((SPException)ex).ErrorCode;
						base.ErrorString = ((Exception)(object)ex).Message;
					}
					catch (Exception ex2)
					{
						base.ErrorString = ex2.Message;
					}
				}
			}
		}
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			((WebPart)(object)this).Hidden = true;
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			if (m_render14WebPart)
			{
				ConsolidatedNewsFeedWebPart consolidatedNewsFeedWebPart = new ConsolidatedNewsFeedWebPart();
				consolidatedNewsFeedWebPart.CreateO14WebPart(writer);
			}
			else
			{
				if (socialCapabilityActivationFailed)
				{
					base.StatusCode = 16;
				}
				if (base.StatusCode == 7 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewsfeedForceFallback))
				{
					HandleCacheFallbackMode();
				}
				WriteInitialDataToPage(writer, "isPubFeedOnly=\"false\" unreadMentionCount=\"" + base.UnreadMentionCount + "\"");
				if (!DeltaPage.IsRenderingDelta(((Control)(object)this).Page))
				{
					RegisterStartupScriptForConsolidatedFeed();
				}
			}
		}
		base.RenderWebPart(writer);
	}

	private bool CanShowPostBox()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewsfeedDeprecationPhase1))
		{
			return false;
		}
		if (((Control)(object)this).Page is IPersonalPage)
		{
			return !YammerSwitch.IsEnabled;
		}
		return true;
	}

	private void HandleCacheFallbackMode()
	{
		try
		{
			base.FallbackSitesNameUrlPairs = GetFollowedEntitiesNameAndFeedUrls(SPSocialActorTypes.Sites);
			base.FallbackUsersNameUrlPairs = GetFollowedEntitiesNameAndFeedUrls(SPSocialActorTypes.Users);
			base.IsFallbackModeOn = true;
			base.StatusCode = -1;
			base.ErrorString = string.Empty;
			int num = ((base.FallbackSitesNameUrlPairs != null) ? base.FallbackSitesNameUrlPairs.Count : 0);
			int num2 = ((base.FallbackUsersNameUrlPairs != null) ? base.FallbackUsersNameUrlPairs.Count : 0);
			SPUserEngagement.WriteLog("NewsfeedCacheFallback", new Dictionary<string, object>
			{
				{ "Sites", num },
				{ "People", num2 }
			});
		}
		catch (SPSocialException ex)
		{
			base.StatusCode = ((SPException)ex).ErrorCode;
			base.ErrorString = ((Exception)(object)ex).Message;
			ULS.SendTraceTag(6902612u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Newsfeed cache fallback failed with SPSocialException: {0}", new object[1] { ((Exception)(object)ex).Message }));
		}
		catch (Exception ex2)
		{
			base.ErrorString = ex2.Message;
			ULS.SendTraceTag(6902613u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Newsfeed cache fallback failed with Exception: {0}", new object[1] { ex2.Message }));
		}
	}

	private static Dictionary<string, string> GetFollowedEntitiesNameAndFeedUrls(SPSocialActorTypes actorType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPSocialFollowingManager sPSocialFollowingManager = new SPSocialFollowingManager();
		SPSocialActor[] followed = sPSocialFollowingManager.GetFollowed(actorType);
		if (followed.Length == 0)
		{
			return null;
		}
		SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
		SPListItemLastModifiedDateQuery val = new SPListItemLastModifiedDateQuery();
		Dictionary<string, SPSocialActor> dictionary = new Dictionary<string, SPSocialActor>();
		foreach (SPSocialActor sPSocialActor in followed)
		{
			string text = ((sPSocialActor.ActorType == SPSocialActorType.Site) ? sPSocialActor.ContentUri.ToString() : sPSocialActor.PersonalSiteUri.ToString());
			string text2 = SPUrlUtility.CombineUrl(text, "/Lists/PublishedFeed");
			val.Add(new Uri(text2));
			dictionary.Add(text2, sPSocialActor);
		}
		SPListItemLastModifiedDateCollection listItemLastModifiedDates = webApplication.GetListItemLastModifiedDates(val);
		IEnumerable<SPListItemLastModifiedDate> enumerable = (from SPListItemLastModifiedDate result in (IEnumerable)listItemLastModifiedDates
			where result.LastItemModifiedDate.HasValue && result.LastItemModifiedDate.Value.ToUniversalTime() > DateTime.UtcNow.AddHours(-168.0)
			orderby result.LastItemModifiedDate descending
			select result).Take(10);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(10);
		foreach (SPListItemLastModifiedDate item in enumerable)
		{
			SPSocialActor sPSocialActor2 = dictionary[item.ListRootFolderUrl.ToString()];
			string name = sPSocialActor2.Name;
			string text3 = ((sPSocialActor2.ActorType == SPSocialActorType.Site) ? sPSocialActor2.ContentUri.ToString() : sPSocialActor2.PersonalSiteUri.ToString());
			string value = SPUrlUtility.CombineUrl(text3, "newsfeed.aspx");
			dictionary2.Add(name, value);
		}
		return dictionary2;
	}
}
