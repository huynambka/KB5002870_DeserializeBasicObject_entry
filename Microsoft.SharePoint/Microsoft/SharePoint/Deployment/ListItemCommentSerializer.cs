using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Comments.Migration;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179E RID: 6046
	internal class ListItemCommentSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB15 RID: 64277 RVA: 0x0062AA04 File Offset: 0x00628C04
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.GetDataFromDataSet(obj, info, context);
		}

		// Token: 0x0600FB16 RID: 64278 RVA: 0x0062AA34 File Offset: 0x00628C34
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPListItem splistItem = obj as SPListItem;
			if (splistItem == null)
			{
				throw new ArgumentNullException("obj");
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			ArrayList arrayList = base.InfoHelper.Info.GetValue("Comments", typeof(ArrayList)) as ArrayList;
			if (arrayList == null)
			{
				return null;
			}
			ULS.SendTraceTag(34669855U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Adding {0} comments of list item {1}. Current comment count = {2}", new object[] { arrayList.Count, splistItem.UniqueId, splistItem.CommentCount });
			try
			{
				List<CommentImportData> list = new List<CommentImportData>();
				foreach (object obj2 in arrayList)
				{
					list.Add(this.DeserializeComment(splistItem, (SerializationInfo)obj2));
				}
				ListItemCommentSerializer.EnsureCommentDataConsistency(list);
				for (int i = 0; i < list.Count; i += this.CommentImportBatchSize)
				{
					int num = Math.Min(this.CommentImportBatchSize, list.Count - i);
					List<CommentImportData> range = list.GetRange(i, num);
					SPCommentStorage.ImportComments(splistItem, range);
				}
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600FB17 RID: 64279 RVA: 0x0062ABC4 File Offset: 0x00628DC4
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			CommentExportData commentExportData = (CommentExportData)obj;
			info.AddValue("Id", commentExportData.Id);
			info.AddValue("Text", commentExportData.Text);
			info.AddValue("ParentId", commentExportData.ParentId);
			info.AddValue("UserId", commentExportData.UserId);
			info.AddValue("Created", commentExportData.Created);
			info.AddValue("UIVersion", commentExportData.UIVersion);
			if (commentExportData.ModifiedBy != null)
			{
				info.AddValue("ModifiedBy", commentExportData.ModifiedBy);
			}
			if (commentExportData.ModifiedDate != null)
			{
				info.AddValue("ModifiedDate", commentExportData.ModifiedDate);
			}
			info.AddValue("Location", commentExportData.Location);
		}

		// Token: 0x0600FB18 RID: 64280 RVA: 0x0062AC9C File Offset: 0x00628E9C
		private CommentImportData DeserializeComment(SPListItem listItem, SerializationInfo info)
		{
			CommentImportData commentImportData = new CommentImportData();
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(info);
			commentImportData.Id = info.GetInt32("Id");
			commentImportData.Data = Convert.FromBase64String(info.GetString("Text"));
			commentImportData.ParentId = info.GetInt32("ParentId");
			commentImportData.UIVersion = info.GetInt32("UIVersion");
			DateTime dateTime = info.GetDateTime("Created");
			commentImportData.CreatedDate = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			commentImportData.LatestReplyDate = commentImportData.CreatedDate;
			SPUser spuser = base.ImportObjectManager.GetUser(serializationInfoHelper, listItem.Web, "UserId");
			if (spuser == null)
			{
				ULS.SendTraceTag(34669859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for comment.");
				commentImportData.UserId = -1;
			}
			else
			{
				commentImportData.UserId = spuser.ID;
			}
			if (serializationInfoHelper.Contains("ModifiedDate"))
			{
				DateTime dateTime2 = info.GetDateTime("ModifiedDate");
				commentImportData.ModifiedDate = new DateTime?(DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc));
			}
			if (serializationInfoHelper.Contains("Location"))
			{
				commentImportData.Location = info.GetString("Location");
			}
			if (serializationInfoHelper.Contains("ModifiedBy"))
			{
				spuser = base.ImportObjectManager.GetUser(serializationInfoHelper, listItem.Web, "ModifiedBy");
				if (spuser == null)
				{
					ULS.SendTraceTag(34669888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get modified by user for comment.");
					commentImportData.ModifiedBy = null;
				}
				else
				{
					commentImportData.ModifiedBy = new int?(spuser.ID);
				}
			}
			return commentImportData;
		}

		// Token: 0x0600FB19 RID: 64281 RVA: 0x0062AE18 File Offset: 0x00629018
		private static void EnsureCommentDataConsistency(IList<CommentImportData> comments)
		{
			Dictionary<int, CommentImportData> dictionary = new Dictionary<int, CommentImportData>();
			foreach (CommentImportData commentImportData in comments)
			{
				if (commentImportData.Id <= 0)
				{
					ULS.SendTraceTag(34669889U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Invalid comment id. Id = {0}", new object[] { commentImportData.Id });
					throw new InvalidOperationException("Comment Id is invalid.");
				}
				if (commentImportData.ParentId < 0)
				{
					ULS.SendTraceTag(34669890U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Invalid comment parentId. ParentId = {0}", new object[] { commentImportData.ParentId });
					throw new InvalidOperationException("Comment ParentId is invalid.");
				}
				if (dictionary.ContainsKey(commentImportData.Id))
				{
					ULS.SendTraceTag(34669891U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Comment is duplicated. Id = {0}", new object[] { commentImportData.Id });
					throw new InvalidOperationException("Comment Id is duplicated.");
				}
				if (commentImportData.ParentId > 0)
				{
					if (!dictionary.ContainsKey(commentImportData.ParentId))
					{
						ULS.SendTraceTag(34669892U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Parent comment doesn't exist. Comment.Id = {0}. ParentId = {1}", new object[] { commentImportData.Id, commentImportData.ParentId });
						throw new InvalidOperationException("Parent comment doesn't exist.");
					}
					CommentImportData commentImportData2 = dictionary[commentImportData.ParentId];
					if (commentImportData2.ParentId != 0)
					{
						ULS.SendTraceTag(34669893U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Reply to a comment reply is not valid. Comment.Id = {0}. ParentId = {1}", new object[] { commentImportData.Id, commentImportData.ParentId });
						throw new InvalidOperationException("Reply to a comment reply is not valid.");
					}
					commentImportData2.ReplyCount++;
					if (commentImportData.CreatedDate > commentImportData2.LatestReplyDate)
					{
						commentImportData2.LatestReplyDate = commentImportData.CreatedDate;
					}
				}
				dictionary.Add(commentImportData.Id, commentImportData);
			}
		}

		// Token: 0x04009B23 RID: 39715
		private int CommentImportBatchSize = 500;
	}
}
