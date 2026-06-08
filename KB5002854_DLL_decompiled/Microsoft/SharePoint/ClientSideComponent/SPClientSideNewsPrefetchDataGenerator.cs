using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideNewsPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	internal static readonly Guid newsWebPartId = new Guid("8c88f208-6c77-4bdb-86a0-0c47b4316588");

	internal static string ManifestAlias => "NewsWebPart";

	internal override Guid[] GetPreloadedComponentIds()
	{
		return new Guid[1] { newsWebPartId };
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideNewsPrefetchDataGenerator", TaggingUtilities.ReserveTag(20531012u), TaggingUtilities.ReserveTag(20531013u), TaggingUtilities.ReserveTag(20531014u));
		try
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "SitePageCollectionDelegateControl";
			delegateControl.CreateChildControlsInternal();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PromotedState", 2);
			dictionary.Add("IsPublished", true);
			dictionary.Add("Count", 5);
			StringBuilder stringBuilder = new StringBuilder();
			dictionary.Add("StringBuilder", stringBuilder);
			delegateControl.CallFormSaveForChildren(dictionary);
			string value = stringBuilder.ToString();
			stringBuilder.Clear();
			string inlineTimestamp = SPClientSidePrefetchDataGenerator.GetInlineTimestamp("NewsDataTimeStamp");
			stringBuilder.AppendLine(inlineTimestamp);
			stringBuilder.Append("var _spNewsData=");
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(";");
				ULS.SendTraceTag(20531015u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : flushed response to client.");
			}
			else
			{
				stringBuilder.Append("[];");
				ULS.SendTraceTag(20997137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : flushed empty news data response to client.");
			}
			response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20531017u), ex);
			ULS.SendExceptionTag(20531018u, ULSCat.msoulscat_WSS_General, ex, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message);
		}
	}
}
