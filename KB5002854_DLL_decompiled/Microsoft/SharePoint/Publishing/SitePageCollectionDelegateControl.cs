using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Publishing;

internal sealed class SitePageCollectionDelegateControl : Control, IFormDelegateControlSource
{
	private const string CountKey = "Count";

	private const string IsPublishedKey = "IsPublished";

	private const string PromotedStateKey = "PromotedState";

	private const string StringBuilderKey = "StringBuilder";

	private static Guid doNotUseCdnBannerImageUrlForNewsKillSwitch = new Guid("{928719B4-0477-47A1-873D-374364204031}");

	private static Dictionary<string, Type> expectedArguments = new Dictionary<string, Type>
	{
		{
			"Count",
			typeof(int)
		},
		{
			"IsPublished",
			typeof(bool)
		},
		{
			"PromotedState",
			typeof(int)
		},
		{
			"StringBuilder",
			typeof(StringBuilder)
		}
	};

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		if (objOfInterest == null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollectionDelegateControl.OnFormSave", TaggingUtilities.ReserveTag(20530970u), TaggingUtilities.ReserveTag(20530971u), TaggingUtilities.ReserveTag(20530972u), (SPLogType)0);
		try
		{
			Dictionary<string, object> dictionary = objOfInterest as Dictionary<string, object>;
			if (!ValidateArguments(dictionary))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20530973u), "SitePageCollectionDelegateControl::OnFormSave : invalid arguments");
				return;
			}
			SitePageCollection sitePageCollection = new SitePageCollection();
			SitePageMetadataCollection sitePageMetadataCollection = sitePageCollection.Feed(int.Parse(dictionary["PromotedState"].ToString(), CultureInfo.InvariantCulture), bool.Parse(dictionary["IsPublished"].ToString()));
			List<SitePageMetadata> list = new List<SitePageMetadata>();
			int num = 0;
			int num2 = int.Parse(dictionary["Count"].ToString(), CultureInfo.InvariantCulture);
			foreach (SitePageMetadata item in sitePageMetadataCollection)
			{
				if (num < num2)
				{
					list.Add(item);
					num = checked(num + 1);
					continue;
				}
				break;
			}
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = dictionary["StringBuilder"] as StringBuilder;
				JsonSerializerSettings val = new JsonSerializerSettings();
				val.StringEscapeHandling = (StringEscapeHandling)2;
				JsonSerializerSettings val2 = val;
				stringBuilder.AppendLine(JsonConvert.SerializeObject((object)list.ToArray(), val2));
				ULS.SendTraceTag(20530974u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SitePageCollectionDelegateControl::OnFormSave : {0} items were found.", new object[1] { list.Count }));
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20530975u, ULSCat.msoulscat_CMS_Publishing, ex, "SitePageCollectionDelegateControl::OnFormSave : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20530976u), ex);
		}
	}

	private bool ValidateArguments(Dictionary<string, object> arguments)
	{
		if (arguments == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, Type> expectedArgument in expectedArguments)
		{
			if (!arguments.ContainsKey(expectedArgument.Key) || arguments[expectedArgument.Key].GetType() != expectedArguments[expectedArgument.Key])
			{
				return false;
			}
		}
		return true;
	}
}
