using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal;

[Guid("e17fefa2-91ae-4df6-97fa-eab07a5b2475")]
public class SPCleanGroupGhostsJobDefinition : SPFilteredSitesJobDefinition
{
	private const string LastSiteId = "LastSiteId";

	internal const string DefaultName = "job-cleangroupghosts";

	private static readonly Guid GroupFeatureId = Guid.Parse("25C934E9-FAF5-49FD-9BB5-4EEB1571EF64");

	protected override Guid FeatureId => GroupFeatureId;

	public override string DisplayName => "job-cleangroupghosts";

	public SPCleanGroupGhostsJobDefinition()
	{
	}

	public SPCleanGroupGhostsJobDefinition(SPWebApplication webApplication)
		: base("job-cleangroupghosts", webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.GroupGhostCleanup))
		{
			return;
		}
		_ = string.Empty;
		DateTime utcNow = DateTime.UtcNow;
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CleanGroupGhostsJob", TaggingUtilities.ReserveTag(36217432u), TaggingUtilities.ReserveTag(36217433u), TaggingUtilities.ReserveTag(36217434u), (SPLogType)1);
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217435u), "SPUsageManager for CleanGroupGhostsJob was null");
					return;
				}
				if (!local.LoggingEnabled)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36217436u), "SPUsageManager for CleanGroupGhostsJob did not have logging enabled");
					return;
				}
				SPSiteQuery val = new SPSiteQuery(contentDatabase);
				val.DatabaseIdStart = ((SPPersistedObject)contentDatabase).Id;
				if (jobState["LastSiteId"] != null)
				{
					val.SiteIdStart = (Guid)jobState["LastSiteId"];
				}
				SPSiteInfoCollection val2 = val.Execute();
				foreach (SPSiteInfo item in val2)
				{
					SPSite val3 = new SPSite(item.SiteId);
					try
					{
						GroupConstants.GroupSiteRelationship groupSiteRelationship = GroupsUtility.GetGroupSiteRelationship(val3);
						if (groupSiteRelationship == GroupConstants.GroupSiteRelationship.Duplicate || groupSiteRelationship == GroupConstants.GroupSiteRelationship.GroupDoesNotExist)
						{
							GroupsUtility.IsSiteInUse(val3);
						}
						jobState["LastSiteId"] = item.SiteId;
					}
					catch (Exception ex)
					{
						string output = "CleanGroupGhostsJob: Error processing site " + val3.Url + " : " + ex.InnerException;
						ULS.SendTraceTag(36762646u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, output);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
			}
			catch (Exception ex2)
			{
				ex2.ToString();
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36217437u), ex2);
			}
			finally
			{
				jobState["LastSiteId"] = null;
			}
			_ = (int)(DateTime.UtcNow - utcNow).TotalSeconds;
			sPReliabilityMonitor.Success();
		}
	}
}
