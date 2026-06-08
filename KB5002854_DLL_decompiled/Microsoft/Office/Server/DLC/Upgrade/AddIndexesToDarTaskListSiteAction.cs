using System;
using System.IO;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class AddIndexesToDarTaskListSiteAction : DlcSiteAction
{
	private static Guid[] darTaskListFieldGuidsToAddIndexes = new Guid[7]
	{
		IPFieldIds.Dar_TaskType,
		IPFieldIds.Dar_Category,
		IPFieldIds.Dar_TaskState,
		IPFieldIds.Dar_TaskQueuedTime,
		IPFieldIds.Dar_MinTaskScheduleTime,
		IPFieldIds.Dar_TaskExecutionStartTime,
		IPFieldIds.Dar_TaskCompletionTime
	};

	public override string Description => "Add indexes on fields for Dar task list";

	protected override bool ShouldUpgrade()
	{
		try
		{
			((SPAction)this).Log.InfoTag(9302338u, "ENTER --  AddIndexesToDarTaskListSiteAction::ShouldUpgrade()");
			string value = base.Site.RootWeb.WebTemplate + "#" + base.Site.RootWeb.Configuration;
			if (SPComplianceConstants.CompliancePolicyCenterTemplate.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				((SPAction)this).Log.InfoTag(9302339u, "EXIT --  This site is PolicyCenter site, upgrading");
				return true;
			}
			((SPAction)this).Log.InfoTag(9302340u, "EXIT -- This site is not PolicyCenter site, skipping");
			return false;
		}
		catch (Exception ex)
		{
			((SPAction)this).Log.ErrorTag(9302341u, "ERROR -- Failed to run AddIndexesToDarTaskListSiteAction::ShouldUpgrade() for SPSite (" + base.Site.Url + "), the following error occured: " + ex.Message + " at: " + ex.StackTrace);
		}
		return false;
	}

	protected override void Upgrade(SPSite site)
	{
		//IL_0192: Expected O, but got Unknown
		try
		{
			((SPAction)this).Log.InfoTag(9302342u, "ENTER --  AddIndexesToDarTaskListSiteAction::Upgrade(SPSite)");
			SPList list = EcmCommonUrls.GetList(site.RootWeb, EcmCommonUrls.Id.DarTaskList);
			if (list != null)
			{
				SPFieldCollection fields = list.Fields;
				Guid[] array = darTaskListFieldGuidsToAddIndexes;
				for (int i = 0; i < array.Length; i++)
				{
					Guid guid = array[i];
					SPField val = fields[guid];
					if (val != null)
					{
						val.Indexed = true;
						val.Update(false);
					}
					else
					{
						((SPAction)this).Log.InfoTag(9302343u, "Field (" + guid.ToString() + ") is null, skipping it.");
					}
				}
			}
			else
			{
				((SPAction)this).Log.WarningTag(9302344u, "WARNING -- DarTaskList is null, skipping upgrade.");
			}
			((SPAction)this).Log.InfoTag(9302345u, "EXIT --  AddIndexesToDarTaskListSiteAction::Upgrade(SPSite)");
		}
		catch (FileNotFoundException ex)
		{
			((SPAction)this).Log.WarningTag(17106646u, "WARNING -- Get DarTaskList for SPSite (" + site.Url + ") hit error: " + ex.Message + " at: " + ex.StackTrace);
		}
		catch (ArgumentException ex2)
		{
			((SPAction)this).Log.WarningTag(17106647u, "WARNING -- Get Fields needed to update from DarTaskList for SPSite (" + site.Url + ") hit error: " + ex2.Message + " at: " + ex2.StackTrace);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			((SPAction)this).Log.WarningTag(17106648u, "WARNING -- Upgrade SPSite (" + site.Url + ") hit error: " + ((Exception)(object)ex4).Message + " at: " + ((Exception)(object)ex4).StackTrace);
		}
		catch (Exception ex5)
		{
			((SPAction)this).Log.ErrorTag(9302346u, "ERROR -- Failed to run AddIndexesToDarTaskListSiteAction::Upgrade(SPSite) for SPSite (" + site.Url + "), the following error occured: " + ex5.Message + " at: " + ex5.StackTrace);
		}
	}
}
