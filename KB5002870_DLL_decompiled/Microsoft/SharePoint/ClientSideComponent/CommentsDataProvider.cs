using System;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class CommentsDataProvider : ICommentsDataProvider
{
	private SPListItem CommentedItem { get; set; }

	public string CommentsJson
	{
		get
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsDataProvider.CommentsJson", TaggingUtilities.ReserveTag(22053454u), TaggingUtilities.ReserveTag(22053455u), TaggingUtilities.ReserveTag(22053456u));
			string result = string.Empty;
			try
			{
				CommentQuery commentQuery = new CommentQuery();
				commentQuery.WithReplies = true;
				CommentQuery query = commentQuery;
				CommentEntitySet comments = CommentedItem.GetComments(query);
				using StringWriter stringWriter = new StringWriter();
				Uri baseUri = new Uri(SPContext.Current.Site.Url);
				ODataSerializationOptions oDataSerializationOptions = new ODataSerializationOptions();
				oDataSerializationOptions.Query = "$expand=Replies";
				ODataSerializationOptions options = oDataSerializationOptions;
				JsonUtility.SerializeToODataJson(comments, ODataProtocolVersion.V4, baseUri, stringWriter, options);
				result = stringWriter.ToString();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22053457u), ex);
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381394u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CommentsDataProvider::CommentsJson : Failed with exception : {0}.", ex);
				throw;
			}
			return result;
		}
	}

	public CommentsDataProvider(SPListItem commentedItem)
	{
		CommentedItem = commentedItem;
	}
}
