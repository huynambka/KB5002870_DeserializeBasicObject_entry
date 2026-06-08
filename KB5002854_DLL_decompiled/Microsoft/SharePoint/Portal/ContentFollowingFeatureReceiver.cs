using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal sealed class ContentFollowingFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private static readonly Guid KillSwitchEnableStage3AutoFollow = new Guid("F47B37AB-2828-407A-986D-6783EEB0C7A8");

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null)
		{
			AutoFollowWeb(val);
			try
			{
				SPUtility.SetEmailFollowLinkEnabled(val, true);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2422665u, ULSCat.msoulscat_SPS_UserProfiles, ex, "ContentFollowingFeatureReceiver.FeatureActivated: Exception thrown while trying to enable follow link in email notification of the web.");
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		try
		{
			if (val != null)
			{
				SPUtility.SetEmailFollowLinkEnabled(val, false);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2422667u, ULSCat.msoulscat_SPS_UserProfiles, ex, "ContentFollowingFeatureReceiver.FeatureDeactivating: Exception thrown while trying to disable follow link in email notification of the web. You may still have follow link in your email notification.");
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			object parent = properties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope", new object[0]));
			}
			if (upgradeActionName.Equals("SetEmailFollowLinkEnabled", StringComparison.OrdinalIgnoreCase))
			{
				Log.InfoTag(2467843u, "Begin Do" + upgradeActionName + "() [SPWeb Url=" + val.Url + "]");
				SPUtility.SetEmailFollowLinkEnabled(val, true);
				Log.InfoTag(2467844u, "End Do" + upgradeActionName + "() [SPWeb Url=" + val.Url + "]");
			}
		}
		catch (Exception ex)
		{
			Log.InfoTag(2467845u, "ContentFollowingFeatureReceiver.FeatureUpgrading:Exception:" + ex.ToString());
		}
	}

	private static void AutoFollowWeb(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AutoFollowWeb", TaggingUtilities.ReserveTag(19493987u), TaggingUtilities.ReserveTag(19494016u), TaggingUtilities.ReserveTag(19494017u), (SPLogType)0);
		try
		{
			if (((SPMember)web.Author).ID == ((SPMember)web.Site.SystemAccount).ID)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19494018u), "web.Author is the system account.");
				return;
			}
			if (SPKillSwitch.IsActivated(KillSwitchEnableStage3AutoFollow, "07/14/2016", "EnableStage3AutoFollow") && ((SPMember)web.Author).ID != ((SPMember)web.CurrentUser).ID)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19494019u), "Current user does not match the author.");
				return;
			}
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			if (!UserProfileApplicationProxy.IsAvailable(context))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19494020u), "UserProfileApplicationProxy is unavailable.");
				return;
			}
			if (!UserProfileManager.IsAvailable(context))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19494021u), "UserProfileManager is unavailable.");
				return;
			}
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(context);
			if (profileLoader == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(2142856u), "Couldn't get ProfileLoader for service context.");
				return;
			}
			UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
			if (userProfileManager == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(2196314u), "Couldn't get UserProfileManager for service context.");
				return;
			}
			UserProfile userProfile = userProfileManager.GetUserProfile(((SPPrincipal)web.Author).LoginName);
			SPUserToken userToken = web.Author.UserToken;
			FollowedContent followedContent = new FollowedContent(userProfile, context, userToken);
			followedContent.Follow(new Uri(web.Url), null);
			ULS.SendTraceTag(2196315u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Automatically added the SPWeb '{0}' to the Followed Sites list of user '{1}'", web.Url, ((SPPrincipal)web.Author).LoginName);
			sPReliabilityMonitor.Success();
		}
		catch (FollowedContentException ex)
		{
			if (((SPException)ex).ErrorCode == 10)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(2433041u), "ContentFollowingFeatureReceiver.FeatureActivated: Not allowed to follow MySiteHost or personal sites: " + ((object)ex).ToString());
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(2472132u), "ContentFollowingFeatureReceiver.FeatureActivated: Exception thrown while trying to auto-follow the web: " + ((object)ex).ToString());
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(2472133u), "ContentFollowingFeatureReceiver.FeatureActivated: Exception thrown while trying to auto-follow the web: " + ex2.ToString());
		}
	}
}
