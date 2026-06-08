using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010AD RID: 4269
	internal class CommentsDataProvider : ICommentsDataProvider
	{
		// Token: 0x17003417 RID: 13335
		// (get) Token: 0x0600AC30 RID: 44080 RVA: 0x00454352 File Offset: 0x00452552
		// (set) Token: 0x0600AC31 RID: 44081 RVA: 0x0045435A File Offset: 0x0045255A
		private SPListItem CommentedItem { get; set; }

		// Token: 0x0600AC32 RID: 44082 RVA: 0x00454363 File Offset: 0x00452563
		public CommentsDataProvider(SPListItem commentedItem)
		{
			this.CommentedItem = commentedItem;
		}

		// Token: 0x17003418 RID: 13336
		// (get) Token: 0x0600AC33 RID: 44083 RVA: 0x00454374 File Offset: 0x00452574
		public string CommentsJson
		{
			get
			{
				string text2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsDataProvider.CommentsJson", TaggingUtilities.ReserveTag(22053454U), TaggingUtilities.ReserveTag(22053455U), TaggingUtilities.ReserveTag(22053456U), SPLogType.Engagement, null))
				{
					string text = string.Empty;
					try
					{
						CommentQuery commentQuery = new CommentQuery
						{
							WithReplies = true
						};
						CommentEntitySet comments = this.CommentedItem.GetComments(commentQuery);
						using (StringWriter stringWriter = new StringWriter())
						{
							Uri uri = new Uri(SPContext.Current.Site.Url);
							ODataSerializationOptions odataSerializationOptions = new ODataSerializationOptions
							{
								Query = "$expand=Replies"
							};
							JsonUtility.SerializeToODataJson(comments, ODataProtocolVersion.V4, uri, stringWriter, odataSerializationOptions);
							text = stringWriter.ToString();
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22053457U), ex, null);
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(23381394U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CommentsDataProvider::CommentsJson : Failed with exception : {0}.", new object[] { ex });
						throw;
					}
					text2 = text;
				}
				return text2;
			}
		}
	}
}
