using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CollaborationMailboxFeatureReceiver : SPFeatureReceiver
{
	private const string QuickLaunchResourceIdentifier = "$Resources:spscore,CollaborationMailbox_Feature_QuickLaunch";

	internal const string TeamMailboxLayoutsPage = "TeamMailbox/mailbox.aspx";

	private const string ProjectRetentionWebEventReceiverName = "ProjectRetentionWebEventReceiver";

	private const string ProjectRetentionWebEventReceiverClassName = "Microsoft.Office.RecordsManagement.InformationPolicy.ProjectRetentionWebEventReceiver";

	private const int ProjectRetentionWebEventReceiverSequenceNumber = 2500;

	private const int MySitePersonalSiteWebTemplateID = 21;

	internal static readonly Guid CollaborationMailboxFeatureId = new Guid("502A2D54-6102-4757-AAA0-A90586106368");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null || feature == null)
		{
			throw new InvalidOperationException();
		}
		if (val.WebTemplateId == 21)
		{
			throw new SPException(StringResourceManager.GetStringWithCultureInfo((LocStringId)8363, val.UICulture));
		}
		if (val.Features[Guid.Parse("25C934E9-FAF5-49FD-9BB5-4EEB1571EF64")] != null)
		{
			throw new SPException(StringResourceManager.GetStringWithCultureInfo((LocStringId)8364, val.UICulture));
		}
		CollaborationMailboxInternalService.ClearOWACacheAddress(val);
		string teamMailboxUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "TeamMailbox/mailbox.aspx");
		AddMailboxQuickLaunch(val, teamMailboxUrl);
		EnsureProjectRetentionWebEventReceiver(val);
		((SPFeatureReceiver)this).FeatureActivated(properties);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null || feature == null)
		{
			throw new InvalidOperationException();
		}
		string teamMailboxUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "TeamMailbox/mailbox.aspx");
		RemoveMailboxQuickLaunch(val, teamMailboxUrl);
		((SPFeatureReceiver)this).FeatureDeactivating(properties);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		if (upgradeActionName.Equals("RemoveMailboxContentDbPage", StringComparison.Ordinal))
		{
			string[] filesToDelete = new string[1] { "Mailbox.aspx" };
			(from file in ((IEnumerable)val.Files).OfType<SPFile>()
				where filesToDelete.Contains(file.Url, StringComparer.OrdinalIgnoreCase)
				select file).ToList().ForEach(delegate(SPFile file)
			{
				file.Delete();
			});
		}
		else if (upgradeActionName.Equals("AddMailboxQuickLaunch", StringComparison.Ordinal))
		{
			string teamMailboxUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "TeamMailbox/mailbox.aspx");
			AddMailboxQuickLaunch(val, teamMailboxUrl);
		}
	}

	private static void AddMailboxQuickLaunch(SPWeb web, string teamMailboxUrl)
	{
		//IL_006d: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (!web.QuickLaunchEnabled)
		{
			return;
		}
		CheckForValidQuickLaunch(web);
		string comparisonUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, teamMailboxUrl);
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (CheckForExistingLink(comparisonUrl, quickLaunch))
		{
			return;
		}
		SPNavigationNode recentNode = GetRecentNode(web);
		if (recentNode != null && CheckForExistingLink(comparisonUrl, recentNode.Children))
		{
			return;
		}
		try
		{
			SPNavigationNode val = new SPNavigationNode("$Resources:spscore,CollaborationMailbox_Feature_QuickLaunch", teamMailboxUrl);
			web.Navigation.AddToQuickLaunch(val, (SPQuickLaunchHeading)1033);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2127114u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox failed to add Quick Launch Node: {0}", ((Exception)(object)ex2).Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(2433313u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox failed to add Quick Launch Node: {0}", ex3.Message);
		}
	}

	private static bool CheckForExistingLink(string comparisonUrl, SPNavigationNodeCollection quickLaunch)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPNavigationNode item in (SPBaseCollection)quickLaunch)
		{
			SPNavigationNode val = item;
			if (val.Url != null && val.Url.Equals(comparisonUrl, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(2127113u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Verbose, "Site Mailbox found an existing quick launch link. Skipping adding another link.");
				return true;
			}
		}
		return false;
	}

	private static void RemoveMailboxQuickLaunch(SPWeb web, string teamMailboxUrl)
	{
		if (web.QuickLaunchEnabled)
		{
			CheckForValidQuickLaunch(web);
			string comparisonUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, teamMailboxUrl);
			SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
			RemoveMatchingNodes(comparisonUrl, quickLaunch);
			SPNavigationNode recentNode = GetRecentNode(web);
			if (recentNode != null)
			{
				RemoveMatchingNodes(comparisonUrl, recentNode.Children);
			}
		}
	}

	private static void RemoveMatchingNodes(string comparisonUrl, SPNavigationNodeCollection nodeCollection)
	{
		//IL_0077: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		List<SPNavigationNode> list = new List<SPNavigationNode>();
		foreach (SPNavigationNode item in (SPBaseCollection)nodeCollection)
		{
			SPNavigationNode val = item;
			if (val.Url != null && val.Url.Equals(comparisonUrl, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(val);
			}
		}
		foreach (SPNavigationNode item2 in list)
		{
			try
			{
				nodeCollection.Delete(item2);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2127115u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox failed to remove Quick Launch Node: {0}", ((Exception)(object)ex2).Message);
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendTraceTag(2433314u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox failed to add Quick Launch Node: {0}", ex3.Message);
			}
		}
	}

	private static void CheckForValidQuickLaunch(SPWeb web)
	{
		if (web.Navigation == null || web.Navigation.QuickLaunch == null)
		{
			throw new InvalidOperationException("Unable to get web quick launch");
		}
	}

	private static SPNavigationNode GetRecentNode(SPWeb web)
	{
		if (web.Navigation == null)
		{
			throw new InvalidOperationException("Unable to get web recent node");
		}
		return web.Navigation.GetNodeById(1033);
	}

	private static void EnsureProjectRetentionWebEventReceiver(SPWeb web)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				CommonUtilities.AddEventHandler(val.EventReceivers, "ProjectRetentionWebEventReceiver", typeof(ProjectPolicy).Assembly.FullName, "Microsoft.Office.RecordsManagement.InformationPolicy.ProjectRetentionWebEventReceiver", (SPEventReceiverType)202, 2500, (SPEventReceiverSynchronization)1);
				ULS.SendTraceTag(2889684u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox FeatureActivating: successfully ensure ProjectRetention WebDeleting Event Receiver.");
				CommonUtilities.AddEventHandler(val.EventReceivers, "ProjectRetentionWebEventReceiver", typeof(ProjectPolicy).Assembly.FullName, "Microsoft.Office.RecordsManagement.InformationPolicy.ProjectRetentionWebEventReceiver", (SPEventReceiverType)201, 2500, (SPEventReceiverSynchronization)1);
				ULS.SendTraceTag(2889685u, ULSCat.msoulscat_SPS_CollaborationMailbox, ULSTraceLevel.Medium, "Site Mailbox FeatureActivating: successfully ensure ProjectRetention SiteDeleting Event Receiver.");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}
}
