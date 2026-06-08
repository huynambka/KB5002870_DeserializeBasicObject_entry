using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CommunityEventReceiver : SPItemEventReceiver
{
	public override void ItemAdding(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139286u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemAdding: begin");
		HandlePreEvent(properties);
		ULS.SendTraceTag(139287u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemAdding: end");
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139288u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleting: begin");
		HandlePreEvent(properties);
		ULS.SendTraceTag(139289u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleting: end");
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139290u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleting: begin");
		HandlePreEvent(properties);
		ULS.SendTraceTag(139291u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleting: end");
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139292u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemAdded: begin");
		HandleEvent(properties);
		ULS.SendTraceTag(139293u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemAdded: end");
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139294u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemUpdated: begin");
		HandleEvent(properties);
		ULS.SendTraceTag(139295u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemUpdated: end");
	}

	public override void ItemDeleted(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139296u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleted: begin");
		HandleEvent(properties);
		ULS.SendTraceTag(139297u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityEventReceiver.ItemDeleted: end");
	}

	private void HandlePreEvent(SPItemEventProperties properties)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
		try
		{
			((SPEventReceiverBase)this).EventFiringEnabled = false;
			SPMonitoredScope val2 = new SPMonitoredScope("CommunityEventReceiver::HandlPreEvent");
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0015: Unknown result type (might be due to invalid IL or missing references)
						//IL_001b: Expected O, but got Unknown
						SPSite val3 = new SPSite(properties.Web.Site.ID);
						try
						{
							SPWeb val4 = val3.OpenWeb(properties.Web.ID);
							try
							{
								EventCache.Instance.HandlePreChange(EventCache.Instance.RecordChange(val4, properties), properties);
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}

	private void HandleEvent(SPItemEventProperties properties)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
		try
		{
			((SPEventReceiverBase)this).EventFiringEnabled = false;
			SPMonitoredScope val = new SPMonitoredScope("CommunityEventReceiver::HandleEvent");
			try
			{
				EventChangeRecord ecr = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Expected O, but got Unknown
					SPSite val2 = new SPSite(properties.Web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(properties.Web.ID);
						try
						{
							ecr = EventCache.Instance.HandleChange(val3, properties);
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
				});
				if (ecr != null && ecr.SocialPostCreationData != null)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
					{
						ULS.SendTraceTag(9237836u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "EventReciever.HandleEvent: ECR is not null and SocialPostCreationData is Available. Calling AddSocialPostNotification");
					}
					FeedNotificationUtils.AddSocialPostNotification(properties.Web, ecr.SocialPostCreationData);
				}
				else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
				{
					ULS.SendTraceTag(9237837u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "EventReciever.HandleEvent: ECR is null or there was an error creating SocialPostCreationData ");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}
}
