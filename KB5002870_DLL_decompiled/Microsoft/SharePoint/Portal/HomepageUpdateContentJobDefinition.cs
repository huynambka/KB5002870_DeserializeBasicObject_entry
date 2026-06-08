using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal;

public class HomepageUpdateContentJobDefinition : SPFilteredSitesJobDefinition
{
	private const string DefaultName = "HomepageUpdateContent";

	private const string CanvasContentFieldName = "CanvasContent1";

	private const string QuickLinksListTitle = "SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR";

	private const string SitePageContentTypeId = "0x0101009D1CB255DA76424F860D91F20E6C4118";

	private const string NEWS_WEBPART_CONTENT = "<div data-sp-canvascontrol=\"\" data-sp-controldata=\"%7B%22controlType%22:3,%22displayMode%22:2,%22webPartId%22:%22a5df8fdf-b508-4b66-98a6-d83bc2597f63%22,%22id%22:%22ce175f13-28dc-4c47-9dd3-f5683e16514d%22,%22webPartData%22:%7B%22id%22:%22a5df8fdf-b508-4b66-98a6-d83bc2597f63%22,%22instanceId%22:%22ce175f13-28dc-4c47-9dd3-f5683e16514d%22,%22version%22:%220.0.1%22,%22displayName%22:%22Newsreel%22,%22properties%22:%7B%7D,%22htmlProperties%22:%22%22,%22connectedWebPartIds%22:%5B%5D%7D%7D\"><div data-sp-componentid=\"\">a5df8fdf-b508-4b66-98a6-d83bc2597f63</div><div data-sp-htmlproperties=\"\">";

	private const string PINNED_ITEMS_WEBPART_CONTENT = "<div data-sp-canvascontrol=\"\" data-sp-controldata=\"%7B%22controlType%22:3,%22displayMode%22:2,%22webPartId%22:%22c70391ea-0b10-4ee9-b2b4-006d3fcad0cd%22,%22id%22:%227fd7f20a-aff7-42b3-8cc1-f1024218fb69%22,%22webPartData%22:%7B%22id%22:%22c70391ea-0b10-4ee9-b2b4-006d3fcad0cd%22,%22instanceId%22:%22WebPartHost-1000%22,%22version%22:%220.0.1%22,%22displayName%22:%22PinnedItems%22,%22properties%22:%7B%7D,%22htmlProperties%22:%22%22,%22connectedWebPartIds%22:%5B%5D%7D%7D\"><div data-sp-componentid=\"\">c70391ea-0b10-4ee9-b2b4-006d3fcad0cd</div><div data-sp-htmlproperties=\"\"></div></div>";

	private const string ACTIVITY_WEBPART_CONTENT = "<div data-sp-canvascontrol=\"\" data-sp-config=\"{&quot;key&quot;:0.59702999682595,&quot;displayMode&quot;:2,&quot;rowIndex&quot;:0}\" data-sp-controldata=\"%7B%22webPartData%22:%7B%22id%22:%22eb95c819-ab8f-4689-bd03-0c2d65d47b1f%22,%22instanceId%22:%22WebPartHost-1002%22,%22version%22:%220.0.1%22,%22displayName%22:%22SiteActivity%22,%22properties%22:%7B%7D,%22connectedWebPartIds%22:%5B%5D%7D,%22webPartId%22:%22eb95c819-ab8f-4689-bd03-0c2d65d47b1f%22,%22controlType%22:3,%22displayMode%22:2%7D\"></div>";

	private static readonly Guid GroupHomePageFeatureId = Guid.Parse("E3DC7334-CEC0-4D2C-8B90-E4857698FC4E");

	private SPContentDatabase contentDatabase;

	private int currentWebIndex;

	private int updatedHomepagesCount;

	protected override Guid FeatureId => GroupHomePageFeatureId;

	public override string DisplayName => "HomepageUpdateContent";

	public HomepageUpdateContentJobDefinition()
	{
	}

	public HomepageUpdateContentJobDefinition(SPWebApplication webApplication)
		: base("HomepageUpdateContent", webApplication)
	{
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
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HomepageUpdateContentMonitor", TaggingUtilities.ReserveTag(20248326u), TaggingUtilities.ReserveTag(20248327u), TaggingUtilities.ReserveTag(20248328u), (SPLogType)0);
		try
		{
			checked
			{
				currentWebIndex++;
				string text = web.ServerRelativeUrl.TrimEnd('/');
				text += "/SitePages/Home.aspx";
				SPListItem val = null;
				try
				{
					val = web.GetListItem(text);
				}
				catch (FileNotFoundException)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: Home.aspx does not exist on web {0}", new object[1] { web.ID });
					ULS.SendTraceTag(20248329u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text2);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20248330u), text2);
				}
				if (val != null && val.ContentType != null && ((object)val.ContentType.Id/*cast due to .constrained prefix*/).ToString().StartsWith("0x0101009D1CB255DA76424F860D91F20E6C4118", StringComparison.OrdinalIgnoreCase) && ((SPItem)val).Fields.ContainsField("CanvasContent1") && unchecked((int)val.File.CheckOutType) == 2)
				{
					string value = ((SPItem)val)["CanvasContent1"] as string;
					if (string.IsNullOrWhiteSpace(value))
					{
						SPList val2 = web.Lists.TryGetList("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR");
						if (val2 != null && val2.ItemCount > 0)
						{
							((SPItem)val)["CanvasContent1"] = "<div><div data-sp-canvascontrol=\"\" data-sp-controldata=\"%7B%22controlType%22:3,%22displayMode%22:2,%22webPartId%22:%22a5df8fdf-b508-4b66-98a6-d83bc2597f63%22,%22id%22:%22ce175f13-28dc-4c47-9dd3-f5683e16514d%22,%22webPartData%22:%7B%22id%22:%22a5df8fdf-b508-4b66-98a6-d83bc2597f63%22,%22instanceId%22:%22ce175f13-28dc-4c47-9dd3-f5683e16514d%22,%22version%22:%220.0.1%22,%22displayName%22:%22Newsreel%22,%22properties%22:%7B%7D,%22htmlProperties%22:%22%22,%22connectedWebPartIds%22:%5B%5D%7D%7D\"><div data-sp-componentid=\"\">a5df8fdf-b508-4b66-98a6-d83bc2597f63</div><div data-sp-htmlproperties=\"\"><div data-sp-canvascontrol=\"\" data-sp-controldata=\"%7B%22controlType%22:3,%22displayMode%22:2,%22webPartId%22:%22c70391ea-0b10-4ee9-b2b4-006d3fcad0cd%22,%22id%22:%227fd7f20a-aff7-42b3-8cc1-f1024218fb69%22,%22webPartData%22:%7B%22id%22:%22c70391ea-0b10-4ee9-b2b4-006d3fcad0cd%22,%22instanceId%22:%22WebPartHost-1000%22,%22version%22:%220.0.1%22,%22displayName%22:%22PinnedItems%22,%22properties%22:%7B%7D,%22htmlProperties%22:%22%22,%22connectedWebPartIds%22:%5B%5D%7D%7D\"><div data-sp-componentid=\"\">c70391ea-0b10-4ee9-b2b4-006d3fcad0cd</div><div data-sp-htmlproperties=\"\"></div></div><div data-sp-canvascontrol=\"\" data-sp-config=\"{&quot;key&quot;:0.59702999682595,&quot;displayMode&quot;:2,&quot;rowIndex&quot;:0}\" data-sp-controldata=\"%7B%22webPartData%22:%7B%22id%22:%22eb95c819-ab8f-4689-bd03-0c2d65d47b1f%22,%22instanceId%22:%22WebPartHost-1002%22,%22version%22:%220.0.1%22,%22displayName%22:%22SiteActivity%22,%22properties%22:%7B%7D,%22connectedWebPartIds%22:%5B%5D%7D,%22webPartId%22:%22eb95c819-ab8f-4689-bd03-0c2d65d47b1f%22,%22controlType%22:3,%22displayMode%22:2%7D\"></div></div>";
							val.SystemUpdate();
							updatedHomepagesCount++;
							ULS.SendTraceTag(20248331u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "HomepageUpdateContent: Home.aspx was successuly updated on web {0}.", web.ID);
							sPReliabilityMonitor.Success();
						}
						else
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: quick links list is empty. No changes were made on web {0}.", new object[1] { web.ID });
							ULS.SendTraceTag(20248332u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, text3);
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20248333u), text3);
						}
					}
					else
					{
						string text4 = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: canvas content is not empty. No changes were made on web {0}.", new object[1] { web.ID });
						ULS.SendTraceTag(20248334u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, text4);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20248335u), text4);
					}
				}
				else
				{
					string text5 = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: Home.aspx does not have a canvas content field. No changes were made on web {0}.", new object[1] { web.ID });
					ULS.SendTraceTag(20248336u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, text5);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20248337u), text5);
				}
			}
		}
		catch (Exception ex2)
		{
			string text6 = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: exception on web {0}: {1}", new object[2]
			{
				web.ID,
				ex2.ToString()
			});
			ULS.SendTraceTag(20248338u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text6);
			sPReliabilityMonitor.UnexpectedFailure(text6);
		}
		finally
		{
			if (currentWebIndex % 25 == 0)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: processed {0} webs on content database: {1}: {2}.", new object[3]
				{
					currentWebIndex,
					((SPPersistedObject)contentDatabase).Name,
					((SPPersistedObject)contentDatabase).Id
				});
				ULS.SendTraceTag(20248339u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
			}
		}
	}

	private void OnBeginContentDatabaseProcessing(SPContentDatabase currentContentDatabase)
	{
		contentDatabase = currentContentDatabase;
		currentWebIndex = 0;
		updatedHomepagesCount = 0;
		string output = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: started processing content database: {0}: {1}.", new object[2]
		{
			((SPPersistedObject)contentDatabase).Name,
			((SPPersistedObject)contentDatabase).Id
		});
		ULS.SendTraceTag(20248340u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
	}

	private void OnEndContentDatabaseProcessing()
	{
		string output = string.Format(CultureInfo.InvariantCulture, "HomepageUpdateContent: finished processing {0} webs on content database: {1}: {2}. Total updated homepages: {3}.", currentWebIndex, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Id, updatedHomepagesCount);
		ULS.SendTraceTag(20248341u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, output);
	}

	private void DisableJob()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			ULS.SendTraceTag(20740309u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "HomepageUpdateContent: successfully disabled the timer job.");
		}
		else
		{
			ULS.SendTraceTag(20740310u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "HomepageUpdateContent: timer job is already disabled.");
		}
	}
}
