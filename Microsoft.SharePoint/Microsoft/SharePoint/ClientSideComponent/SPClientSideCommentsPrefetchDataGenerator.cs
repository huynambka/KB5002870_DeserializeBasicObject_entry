using System;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010AB RID: 4267
	internal class SPClientSideCommentsPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x17003414 RID: 13332
		// (get) Token: 0x0600AC28 RID: 44072 RVA: 0x004541AC File Offset: 0x004523AC
		// (set) Token: 0x0600AC29 RID: 44073 RVA: 0x004541B4 File Offset: 0x004523B4
		private ICommentsDataProvider CommentsDataProvider { get; set; }

		// Token: 0x0600AC2A RID: 44074 RVA: 0x004541BD File Offset: 0x004523BD
		public SPClientSideCommentsPrefetchDataGenerator(ICommentsDataProvider commentsDataProvider)
		{
			this.CommentsDataProvider = commentsDataProvider;
		}

		// Token: 0x17003415 RID: 13333
		// (get) Token: 0x0600AC2B RID: 44075 RVA: 0x004541CC File Offset: 0x004523CC
		internal static string ManifestAlias
		{
			get
			{
				return "CommentsComponent";
			}
		}

		// Token: 0x0600AC2C RID: 44076 RVA: 0x004541D4 File Offset: 0x004523D4
		internal override void GetPrefetchedData(HttpResponse response)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideCommentsPrefetchDataGenerator", TaggingUtilities.ReserveTag(22053460U), TaggingUtilities.ReserveTag(22053461U), TaggingUtilities.ReserveTag(22053462U), SPLogType.Engagement, null))
			{
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(SPClientSidePrefetchDataGenerator.GetInlineTimestamp("CommentsDataTimeStamp"));
					this.AppendCommentsData(stringBuilder);
					this.AppendCommentsEventHandler(stringBuilder);
					response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
					response.Flush();
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22053463U), ex, null);
					ULS.SendExceptionTag(TaggingUtilities.ReserveTag(23381395U), ULSCat.msoulscat_WSS_General, ex, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message, new object[0]);
					throw;
				}
			}
		}

		// Token: 0x0600AC2D RID: 44077 RVA: 0x004542BC File Offset: 0x004524BC
		private void AppendCommentsEventHandler(StringBuilder sb)
		{
			sb.AppendLine("if (window._spPageOnCommentsLoaded && typeof window._spPageOnCommentsLoaded === \"function\") window._spPageOnCommentsLoaded();");
		}

		// Token: 0x0600AC2E RID: 44078 RVA: 0x004542CC File Offset: 0x004524CC
		private void AppendCommentsData(StringBuilder sb)
		{
			string text = string.Empty;
			if (this.CommentsDataProvider != null)
			{
				text = this.CommentsDataProvider.CommentsJson;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				sb.Append("var _spCommentsData=");
				sb.Append(text);
				sb.Append(";");
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381396U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : flushing the comments data to client.");
				return;
			}
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381397U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : flushing empty to client.");
		}
	}
}
