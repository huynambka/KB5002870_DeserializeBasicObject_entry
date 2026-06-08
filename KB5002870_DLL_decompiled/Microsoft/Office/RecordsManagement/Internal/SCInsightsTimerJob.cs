using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.RecordsManagement.Internal;

public class SCInsightsTimerJob : ScheduledQueryJobBase
{
	private const string JobName = "SCInsightsTimerJob";

	private readonly string DateFormat = "yyyy-MM-dd";

	private readonly TimeSpan Timeout = new TimeSpan(20, 0, 0);

	private readonly string Delimiter = "/";

	private readonly string LastModifiedTimeRefiner = "LastModifiedTime";

	private readonly string[] Licences = new string[1] { "SPO_Enterprise" };

	public override string DisplayName => "Insights of Tenant Data Type and Age";

	public override string Description => "Determines metrics for last modified date of documents in SharePoint and OneDrive.";

	protected override int StaggeringWindowSizeInDays => 7;

	public SCInsightsTimerJob()
		: base("SCInsightsTimerJob")
	{
	}

	public SCInsightsTimerJob(SPService service)
		: base("SCInsightsTimerJob", service)
	{
	}

	protected override bool ShouldProcessSPSiteSubscription(Guid farmId, SPSiteSubscription subscription)
	{
		if (base.ShouldProcessSPSiteSubscription(farmId, subscription) && SPComplianceUtility.IsFlightEnabledForTenant(subscription, farmId, ExpFeatureId.IPSharePointInsights))
		{
			return IsTenantE3OrGreater(subscription);
		}
		return false;
	}

	protected override void WorkOnResult(Query query, ResultTableCollection resultTable, SPSiteSubscription subscriber, string sitegroup)
	{
		long[] dateCounts = getDateCounts(resultTable);
		ulong size = getSize(resultTable);
		if (dateCounts != null)
		{
			long num = (long)(size / 1048576);
			long[] sizes = FormatResults(dateCounts, num);
			LogResults(sizes, num, subscriber.Id.Id, sitegroup);
		}
		else
		{
			ULS.SendTraceTag(24508442u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:null document count, sitegroup = {1}, size = {2}, tenant = {3}", "SCInsightsTimerJob", sitegroup, size, subscriber.Id.Id.ToString());
		}
	}

	private void LogResults(long[] sizes, long totalSize, Guid id, string siteGroup)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		ULS.SendTraceTag(24508443u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:Logging query results. sizes = {1}, id = {2}, sitegroup = {3}", "SCInsightsTimerJob", string.Join(",", sizes), id.ToString(), siteGroup);
		if (siteGroup.Contains("SharePoint"))
		{
			siteGroup = "SharePoint";
		}
		if (siteGroup.Contains("OneDrive"))
		{
			siteGroup = "OneDrive";
		}
		for (int i = 0; i < sizes.Length; i++)
		{
			string text = $"{siteGroup}item{i.ToString()}";
			SCInsightsSharePointLog val = new SCInsightsSharePointLog(id, text, sizes[i], totalSize);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private long[] FormatResults(long[] numDocs, long mbSize)
	{
		long num = 0L;
		for (int i = 0; i < numDocs.Length; i++)
		{
			num = (numDocs[i] = num + numDocs[i]);
		}
		double num2 = (double)mbSize / (double)num;
		long[] array = new long[numDocs.Length];
		for (int j = 0; j < numDocs.Length; j++)
		{
			array[j] = (long)Math.Round((double)numDocs[j] * num2);
		}
		return array.Reverse().ToArray();
	}

	private long[] getDateCounts(ResultTableCollection resultTable)
	{
		KeyValuePair<string, long>[] array = RetrieveRefinerCounts(resultTable, LastModifiedTimeRefiner);
		long[] array2 = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Value;
		}
		return array2;
	}

	private ulong getSize(ResultTableCollection resultTableCollection)
	{
		int count = 0;
		ulong size = 0uL;
		GetCountAndSize(resultTableCollection, out count, out size);
		return size;
	}

	protected override ICollection<Query> GetQueries(SPSiteSubscription sub, SPWeb rootWeb, SPWebApplication webApplication)
	{
		_ = sub.Id.Id;
		List<Query> list = new List<Query>();
		string[] array = CurrentDateTexts();
		string refiner = string.Format(CultureInfo.InvariantCulture, "{0},{1}(discretize=manual/{2})", new object[3]
		{
			"Size",
			LastModifiedTimeRefiner,
			string.Join(Delimiter, array.Take(array.Length - 1))
		});
		string[] siteGroups = ScheduledQueryJobBase.SiteGroups;
		foreach (string text in siteGroups)
		{
			try
			{
				Query item = CreateQuery(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { text }), refiner, sub, rootWeb);
				list.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24508447u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:could not create a keyword query for {1}, {2}", "SCInsightsTimerJob", text, ex.Message);
			}
		}
		return list;
	}

	private string[] CurrentDateTexts()
	{
		DateTime utcNow = DateTime.UtcNow;
		return new string[7]
		{
			utcNow.AddYears(-12).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.AddYears(-9).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.AddYears(-7).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.AddYears(-5).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.AddYears(-3).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.AddYears(-1).ToString(DateFormat, CultureInfo.InvariantCulture),
			utcNow.ToString(DateFormat, CultureInfo.InvariantCulture)
		};
	}
}
