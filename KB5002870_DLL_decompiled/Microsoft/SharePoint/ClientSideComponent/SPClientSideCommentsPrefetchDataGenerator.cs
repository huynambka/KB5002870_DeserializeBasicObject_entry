using System;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideCommentsPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	private ICommentsDataProvider CommentsDataProvider { get; set; }

	internal static string ManifestAlias => "CommentsComponent";

	public SPClientSideCommentsPrefetchDataGenerator(ICommentsDataProvider commentsDataProvider)
	{
		CommentsDataProvider = commentsDataProvider;
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideCommentsPrefetchDataGenerator", TaggingUtilities.ReserveTag(22053460u), TaggingUtilities.ReserveTag(22053461u), TaggingUtilities.ReserveTag(22053462u));
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPClientSidePrefetchDataGenerator.GetInlineTimestamp("CommentsDataTimeStamp"));
			AppendCommentsData(stringBuilder);
			AppendCommentsEventHandler(stringBuilder);
			response.Write(SPClientSidePrefetchDataGenerator.BuildScriptBlock(stringBuilder.ToString()));
			response.Flush();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22053463u), ex);
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(23381395u), ULSCat.msoulscat_WSS_General, ex, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : Exception occurred. Ex = " + ex.Message);
			throw;
		}
	}

	private void AppendCommentsEventHandler(StringBuilder sb)
	{
		sb.AppendLine("if (window._spPageOnCommentsLoaded && typeof window._spPageOnCommentsLoaded === \"function\") window._spPageOnCommentsLoaded();");
	}

	private void AppendCommentsData(StringBuilder sb)
	{
		string value = string.Empty;
		if (CommentsDataProvider != null)
		{
			value = CommentsDataProvider.CommentsJson;
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			sb.Append("var _spCommentsData=");
			sb.Append(value);
			sb.Append(";");
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381396u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : flushing the comments data to client.");
		}
		else
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381397u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideCommentsPrefetchDataGenerator::GetPrefecthedData : flushing empty to client.");
		}
	}
}
