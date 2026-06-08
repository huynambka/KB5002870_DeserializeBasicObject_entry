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
	// Token: 0x020010AF RID: 4271
	internal class SPClientSideWebPartCachePrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x0600AC44 RID: 44100 RVA: 0x004549BE File Offset: 0x00452BBE
		internal SPClientSideWebPartCachePrefetchDataGenerator(SPListItem item)
		{
			this.item = item;
		}

		// Token: 0x17003419 RID: 13337
		// (get) Token: 0x0600AC45 RID: 44101 RVA: 0x004549CD File Offset: 0x00452BCD
		internal static string ManifestAlias
		{
			get
			{
				return "ModernWebParts";
			}
		}

		// Token: 0x0600AC46 RID: 44102 RVA: 0x004549D4 File Offset: 0x00452BD4
		internal override void GetPrefetchedData(HttpResponse response)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideWebPartCachePrefetchDataGenerator", TaggingUtilities.ReserveTag(20832914U), TaggingUtilities.ReserveTag(20832915U), TaggingUtilities.ReserveTag(20832916U), SPLogType.Engagement, null))
			{
				try
				{
					DelegateControl delegateControl = new DelegateControl();
					delegateControl.ControlId = "MySiteListCacheDelegateControl";
					delegateControl.CreateChildControlsInternal();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("PageUniqueId", this.item.UniqueId);
					StringBuilder stringBuilder = new StringBuilder();
					dictionary.Add("StringBuilder", stringBuilder);
					delegateControl.CallFormSaveForChildren(dictionary);
					string text = stringBuilder.ToString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						stringBuilder.Clear();
						stringBuilder.Append("var _spWebPartData = ");
						stringBuilder.Append(text);
						stringBuilder.Append(";");
						response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
						response.Flush();
						ULS.SendTraceTag(20832917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : flushed response to client.");
					}
					else
					{
						ULS.SendTraceTag(20832918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : response was not flushed to client.");
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832919U), ex, null);
					ULS.SendExceptionTag(20832920U, ULSCat.msoulscat_WSS_General, ex, "SPClientSideWebPartCachePrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message, new object[0]);
				}
			}
		}

		// Token: 0x040062DB RID: 25307
		private SPListItem item;
	}
}
