using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class GroupAsyncFeatureReceiver : SPFeatureReceiver
{
	private static readonly Guid ratingsFeatureId = Guid.Parse("915c240e-a6cc-49b8-8b2c-0bff8b553ed3");

	private static readonly Guid CorrelationGetKillSwitch = new Guid("EBD2692F-EF48-4BC4-854F-528EEF9B79BE");

	internal static readonly Guid RenameDefaultAssociatedGroupsKillSwitch = new Guid("CE33F7F3-C68E-4EDE-918D-BB5C5E767F54");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupAsyncFeatureActivated", TaggingUtilities.ReserveTag(20288923u), TaggingUtilities.ReserveTag(20288924u), TaggingUtilities.ReserveTag(20288925u), (SPLogType)0);
		try
		{
			object parent = properties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8099));
			}
			if (!SPKillSwitch.IsActivated(CorrelationGetKillSwitch, "9/28/2017", "CorrelationGet"))
			{
				val.AllProperties["AsyncFeatureReceiverCorrelationId"] = ULS.CorrelationGet().ToString();
			}
			SwitchMasterPageIfNeeded(val);
			GroupFeatureReceiver.AddFeature(val, val.Site.Features, ratingsFeatureId);
			if (!SPKillSwitch.IsActivated(RenameDefaultAssociatedGroupsKillSwitch, "012/24/2017", "RenameDefaultAssociatedGroups"))
			{
				val.RenameDefaultAssociatedGroups((string)null);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20288926u), ex);
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupAsyncFeatureReceiverUpgrading", TaggingUtilities.ReserveTag(20993178u), TaggingUtilities.ReserveTag(20993179u), TaggingUtilities.ReserveTag(20993180u), (SPLogType)0);
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (string.IsNullOrEmpty(upgradeActionName))
		{
			throw new ArgumentException("upgradeActionName");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		string text;
		if ((text = upgradeActionName) != null && text == "AddRatingsFeature")
		{
			GroupFeatureReceiver.AddFeature(val, val.Site.Features, ratingsFeatureId);
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20993181u), (Exception)null, (Dictionary<string, object>)null);
		}
		sPReliabilityMonitor.Success();
	}

	private void SwitchMasterPageIfNeeded(SPWeb web)
	{
		if (web.AllProperties["HomepageProvisioned"] as string == "1")
		{
			GroupFeatureReceiver.SwitchMasterPageToTeamsite(web);
		}
	}

	private bool IsTenantAllowToAddGuests(SPSite site)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.GetContext(site));
		try
		{
			DirectorySession val2 = new DirectorySession(ClientType.GroupAsyncFeatureReceiver);
			TenantRequestSchema val3 = new TenantRequestSchema();
			((RequestSchema)val3).Properties.Add(Tenant.BuiltInSchema.Properties.AllowToAddGuests);
			Tenant tenant = val2.GetTenant(val3);
			return tenant.AllowToAddGuests;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
