using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A5 RID: 4261
	internal class SPClientSideNewsPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x1700340F RID: 13327
		// (get) Token: 0x0600AC0E RID: 44046 RVA: 0x00453D60 File Offset: 0x00451F60
		internal static string ManifestAlias
		{
			get
			{
				return "NewsWebPart";
			}
		}

		// Token: 0x0600AC0F RID: 44047 RVA: 0x00453D68 File Offset: 0x00451F68
		internal override Guid[] GetPreloadedComponentIds()
		{
			return new Guid[] { SPClientSideNewsPrefetchDataGenerator.newsWebPartId };
		}

		// Token: 0x0600AC10 RID: 44048 RVA: 0x00453D90 File Offset: 0x00451F90
		internal override void GetPrefetchedData(HttpResponse response)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideNewsPrefetchDataGenerator", TaggingUtilities.ReserveTag(20531012U), TaggingUtilities.ReserveTag(20531013U), TaggingUtilities.ReserveTag(20531014U), SPLogType.Engagement, null))
			{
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
					string text = stringBuilder.ToString();
					stringBuilder.Clear();
					string inlineTimestamp = SPClientSidePrefetchDataGenerator.GetInlineTimestamp("NewsDataTimeStamp");
					stringBuilder.AppendLine(inlineTimestamp);
					stringBuilder.Append("var _spNewsData=");
					if (!string.IsNullOrWhiteSpace(text))
					{
						stringBuilder.Append(text);
						stringBuilder.Append(";");
						ULS.SendTraceTag(20531015U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : flushed response to client.");
					}
					else
					{
						stringBuilder.Append("[];");
						ULS.SendTraceTag(20997137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : flushed empty news data response to client.");
					}
					response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20531017U), ex, null);
					ULS.SendExceptionTag(20531018U, ULSCat.msoulscat_WSS_General, ex, "SPClientSideNewsPrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message, new object[0]);
				}
			}
		}

		// Token: 0x040062C7 RID: 25287
		internal static readonly Guid newsWebPartId = new Guid("8c88f208-6c77-4bdb-86a0-0c47b4316588");
	}
}
