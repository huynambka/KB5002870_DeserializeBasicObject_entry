using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal;

public class UpdateGroupIDJobDefinition : SPFilteredSitesJobDefinition
{
	private const string DefaultName = "UpdateGroupID";

	private static readonly Guid GroupFeatureId = Guid.Parse("25C934E9-FAF5-49FD-9BB5-4EEB1571EF64");

	private SPContentDatabase contentDatabase;

	private int currentWebIndex;

	protected override Guid FeatureId => GroupFeatureId;

	public override string DisplayName => "UpdateGroupID";

	public UpdateGroupIDJobDefinition()
	{
		currentWebIndex = 0;
	}

	public UpdateGroupIDJobDefinition(SPWebApplication webApplication)
		: base("UpdateGroupID", webApplication)
	{
		currentWebIndex = 0;
		DisableJob();
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		OnBeginContentDatabaseProcessing(contentDatabase);
		((SPFilteredSitesJobDefinition)this).Execute(contentDatabase, jobState);
		OnEndContentDatabaseProcessing();
	}

	public override void ProcessWeb(SPWeb web, SPJobState jobState)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateGroupIDMonitor", TaggingUtilities.ReserveTag(20820161u), TaggingUtilities.ReserveTag(20820162u), TaggingUtilities.ReserveTag(20820163u), (SPLogType)0);
		try
		{
			checked
			{
				currentWebIndex++;
				web.Site.GroupId = web.Site.GroupId;
				sPReliabilityMonitor.Success();
			}
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "UpdateGroupIDJob: exception on site {0}: ", new object[1] { web.ID });
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20820164u), ex, new Dictionary<string, object> { { "JobMessage", text } });
			ULS.SendExceptionTag(20820165u, ULSCat.msoulscat_SPS_Group, ex, text);
		}
		finally
		{
			if (currentWebIndex % 25 == 0)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "UpdateGroupIDJob: processed {0} webs on content database: {1}:{2}.", new object[3]
				{
					currentWebIndex,
					((SPPersistedObject)contentDatabase).Name,
					((SPPersistedObject)contentDatabase).Id
				});
				ULS.SendTraceTag(20820166u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
			}
		}
	}

	private void OnBeginContentDatabaseProcessing(SPContentDatabase currentContentDatabase)
	{
		contentDatabase = currentContentDatabase;
		currentWebIndex = 0;
		string output = string.Format(CultureInfo.InvariantCulture, "UpdateGroupIDJob: started processing content database: {0}:{1}.", new object[2]
		{
			((SPPersistedObject)contentDatabase).Name,
			((SPPersistedObject)contentDatabase).Id
		});
		ULS.SendTraceTag(20820167u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
	}

	private void OnEndContentDatabaseProcessing()
	{
		string output = string.Format(CultureInfo.InvariantCulture, "UpdateGroupIDJob: finished processing {0} webs on content database: {1}:{2}.", new object[3]
		{
			currentWebIndex,
			((SPPersistedObject)contentDatabase).Name,
			((SPPersistedObject)contentDatabase).Id
		});
		ULS.SendTraceTag(20820168u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
	}

	private void DisableJob()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			ULS.SendTraceTag(22401432u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "UpdateGroupIDJobDefinition: successfully disabled the timer job.");
		}
		else
		{
			ULS.SendTraceTag(22401433u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "UpdateGroupIDJobDefinition: timer job is already disabled.");
		}
	}
}
