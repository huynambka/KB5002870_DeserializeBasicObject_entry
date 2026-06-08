using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPTeamCollaborationFeatureReceiver : SPFeatureReceiver
{
	private static readonly Guid SpoOneNoteItemEventRegistrationKillSwitchId = new Guid("3FAEF11F-D205-489A-BFD4-5AE406640BD5");

	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPTeamCollaborationFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(19142689u), TaggingUtilities.ReserveTag(19142690u), TaggingUtilities.ReserveTag(19142691u));
		try
		{
			if (properties == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19142720u), "Upgrading and SPFeatureReceiverProperties is null");
				throw new ArgumentNullException("properties");
			}
			SPWeb sPWeb = properties.Feature.Parent as SPWeb;
			if (sPWeb == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19142721u), "Upgrading and no SPWeb in properties");
				throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
			}
			Log.InfoTag(19142722u, "Begin Do " + upgradeActionName + "() [SPWeb Url=" + sPWeb.Url + "]");
			switch (upgradeActionName)
			{
			case "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver":
				TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver(sPWeb);
				break;
			case "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2":
				TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2(sPWeb);
				break;
			case "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3":
				TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3(sPWeb);
				break;
			}
			Log.InfoTag(19142723u, "End Do " + upgradeActionName + "() [SPWeb Url=" + sPWeb.Url + "]");
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPTeamCollaborationFeatureReceiver.FeatureUpgrading:Exception:", new object[1] { ex });
			Log.InfoTag(19142724u, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19142725u), text);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver(SPWeb web)
	{
	}

	private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2(SPWeb web)
	{
	}

	private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3(SPWeb web)
	{
	}
}
