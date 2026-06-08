using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class PublicExternalContentSummary : SPSimpleUsageEvent
{
	internal int TotalLinkCount;

	internal int AddedLinkCount;

	internal int IgnoredLinkCount;

	internal double MaxLinkWeight;

	internal double AverageLinkWeight;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TotalLinkCount", TotalLinkCount);
			dictionary.Add("AddedLinkCount", AddedLinkCount);
			dictionary.Add("IgnoredLinkCount", IgnoredLinkCount);
			dictionary.Add("MaxLinkWeight", MaxLinkWeight);
			dictionary.Add("AverageLinkWeight", AverageLinkWeight);
			return dictionary;
		}
	}

	public PublicExternalContentSummary(int pTotalLinkCount, int pAddedLinkCount, int pIgnoredLinkCount, double pMaxLinkWeight, double pAverageLinkWeight)
	{
		TotalLinkCount = pTotalLinkCount;
		AddedLinkCount = pAddedLinkCount;
		IgnoredLinkCount = pIgnoredLinkCount;
		MaxLinkWeight = pMaxLinkWeight;
		AverageLinkWeight = pAverageLinkWeight;
	}

	internal PublicExternalContentSummary()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PublicExternalContentSummary", PropertyDictionary);
	}

	public static void WriteLog(int pTotalLinkCount, int pAddedLinkCount, int pIgnoredLinkCount, double pMaxLinkWeight, double pAverageLinkWeight)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TotalLinkCount", pTotalLinkCount);
		dictionary.Add("AddedLinkCount", pAddedLinkCount);
		dictionary.Add("IgnoredLinkCount", pIgnoredLinkCount);
		dictionary.Add("MaxLinkWeight", pMaxLinkWeight);
		dictionary.Add("AverageLinkWeight", pAverageLinkWeight);
		SPSimpleUsageEventLog.WriteLog("PublicExternalContentSummary", dictionary);
	}
}
