using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideWebPartCachePrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	private SPListItem item;

	internal static string ManifestAlias => "ModernWebParts";

	internal SPClientSideWebPartCachePrefetchDataGenerator(SPListItem item)
	{
		this.item = item;
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideWebPartCachePrefetchDataGenerator", TaggingUtilities.ReserveTag(20832914u), TaggingUtilities.ReserveTag(20832915u), TaggingUtilities.ReserveTag(20832916u));
		try
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "MySiteListCacheDelegateControl";
			delegateControl.CreateChildControlsInternal();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageUniqueId", item.UniqueId);
			StringBuilder stringBuilder = new StringBuilder();
			dictionary.Add("StringBuilder", stringBuilder);
			delegateControl.CallFormSaveForChildren(dictionary);
			string value = stringBuilder.ToString();
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Clear();
				stringBuilder.Append("var _spWebPartData = ");
				stringBuilder.Append(value);
				stringBuilder.Append(";");
				response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
				response.Flush();
				ULS.SendTraceTag(20832917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : flushed response to client.");
			}
			else
			{
				ULS.SendTraceTag(20832918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : response was not flushed to client.");
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832919u), ex);
			ULS.SendExceptionTag(20832920u, ULSCat.msoulscat_WSS_General, ex, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message);
		}
	}
}
