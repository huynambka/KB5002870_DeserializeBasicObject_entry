using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.SearchAnalytics.Analytics.GraphIndexFeeder;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal static class EmailDigestTidbitProcessor
{
	private const string ULSPrefix = "EmailDigestTidbitProcessor::";

	private static Regex regExp;

	public static TidbitData GetTidbitData(EmailDigestDocument document)
	{
		if (document == null)
		{
			ULS.SendTraceTag(7644183u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestTidbitProcessor::Document object is null");
			return new TidbitData();
		}
		if (document.EmailDigestEdge != null)
		{
			return ProcessEdge(document);
		}
		ULS.SendTraceTag(7644184u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestTidbitProcessor::Couldn't get tidbit data, falling back to the Author property");
		return PopulateAuthorProperties(null, document);
	}

	internal static TidbitData ProcessEdge(EmailDigestDocument document)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		if (document.EmailDigestEdge == null || document.EmailDigestEdge.Properties == null)
		{
			ULS.SendTraceTag(7644185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestTidbitProcessor::Couldn't find edge data");
			return new TidbitData();
		}
		ULS.SendTraceTag(7644186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::Selected document's strongest edge with weight {0} and action {1}", document.EmailDigestEdge.Properties.Weight, document.EmailDigestEdge.Properties.Action);
		TidbitData tidbitData = new TidbitData();
		EdgeType val = (EdgeType)document.EmailDigestEdge.Properties.Action;
		if ((int)val != 1021)
		{
			switch (val - 1036)
			{
			case 0:
				tidbitData.GraphEdgeType = 1036;
				tidbitData.NumberOfActors = GetIdFromBlob(document.EmailDigestEdge);
				tidbitData.UserAction = GetUserActionString((EdgeType)1036, tidbitData.NumberOfActors);
				ULS.SendTraceTag(7644187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::ViewedTidbit: NumberOfActors {0}, UserAction {1}", tidbitData.NumberOfActors, tidbitData.UserAction);
				break;
			case 1:
				tidbitData.GraphEdgeType = 1037;
				tidbitData.NumberOfActors = GetIdFromBlob(document.EmailDigestEdge);
				tidbitData.UserAction = GetUserActionString((EdgeType)1037, tidbitData.NumberOfActors);
				ULS.SendTraceTag(7644188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::LikedTidbit: NumberOfActors {0}, UserAction {1}", tidbitData.NumberOfActors, tidbitData.UserAction);
				break;
			case 3:
				tidbitData.GraphEdgeType = 1039;
				tidbitData.IndexUserId = GetIdFromBlob(document.EmailDigestEdge);
				tidbitData.UserAction = GetUserActionString((EdgeType)1039, DateTime.Parse(document.EmailDigestEdge.Properties.Time).ToString("MMMM dd yyyy"));
				ULS.SendTraceTag(7644189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::ModifiedTidbit: IndexUserId {0}, UserAction {1}", tidbitData.IndexUserId, tidbitData.UserAction);
				break;
			default:
				ULS.SendTraceTag(7644191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::Not defined edge type");
				tidbitData = PopulateAuthorProperties(null, document);
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(7644190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::InFeed");
			tidbitData.GraphEdgeType = 1021;
			tidbitData = PopulateAuthorProperties(tidbitData, document);
		}
		ULS.SendTraceTag(7644192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::Finished parsing edge");
		return tidbitData;
	}

	internal static TidbitData PopulateAuthorProperties(TidbitData tidbit, EmailDigestDocument document)
	{
		if (tidbit != null)
		{
			tidbit.Person = document.Author;
			tidbit.UserAction = GetUserActionString((EdgeType)1039, DateTime.Parse(document.EmailDigestEdge.Properties.Time).ToString("MMMM dd yyyy"));
			ULS.SendTraceTag(7644193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::PopulateAuthorProperties: UserAction {0}", tidbit.UserAction);
			return tidbit;
		}
		ULS.SendTraceTag(7644194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::PopulateAuthorProperties for null tidbit");
		TidbitData tidbitData = new TidbitData();
		tidbitData.Person = document.Author;
		return tidbitData;
	}

	internal static string GetUserActionString(EdgeType graphEdgeType, string userActionString)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if ((int)graphEdgeType == 1036)
		{
			string localizedCountValue = SPLocUtility.GetLocalizedCountValue(EmailDigestUtils.TidbitStrings()[graphEdgeType], EmailDigestUtils.IntervalStrings()["ViewedTidbitIntervals"], int.Parse(userActionString));
			return string.Format(localizedCountValue, userActionString);
		}
		if ((int)graphEdgeType == 1037)
		{
			string localizedCountValue2 = SPLocUtility.GetLocalizedCountValue(EmailDigestUtils.TidbitStrings()[graphEdgeType], EmailDigestUtils.IntervalStrings()["LikedTidbitIntervals"], int.Parse(userActionString));
			return string.Format(localizedCountValue2, userActionString);
		}
		return string.Format(EmailDigestUtils.TidbitStrings()[graphEdgeType], userActionString);
	}

	private static string GetIdFromBlob(EmailDigestEdge strongestEdge)
	{
		if (strongestEdge == null || strongestEdge.Properties.Blob == null)
		{
			ULS.SendTraceTag(7644195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestTidbitProcessor::Blob is null");
			return string.Empty;
		}
		if (strongestEdge.Properties.Blob.Length == 0)
		{
			ULS.SendTraceTag(7644224u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestTidbitProcessor::Found empty Edge blob");
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in strongestEdge.Properties.Blob.AsEnumerable())
		{
			stringBuilder.Append((char)item);
		}
		string input = stringBuilder.ToString();
		regExp = new Regex("(\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
		Match match = regExp.Match(input);
		if (match.Success)
		{
			ULS.SendTraceTag(7644225u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestTidbitProcessor::Blob extracted: {0}", match.Groups[1].ToString());
		}
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Groups[1].ToString();
	}
}
