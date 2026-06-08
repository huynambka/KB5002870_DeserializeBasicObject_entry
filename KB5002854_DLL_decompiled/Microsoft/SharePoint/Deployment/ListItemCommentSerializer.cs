using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Comments.Migration;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemCommentSerializer : DeploymentSerializationSurrogate
{
	private int CommentImportBatchSize = 500;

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
		GetDataFromDataSet(obj, info, context);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (!(obj is SPListItem sPListItem))
		{
			throw new ArgumentNullException("obj");
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (!(base.InfoHelper.Info.GetValue("Comments", typeof(ArrayList)) is ArrayList arrayList))
		{
			return null;
		}
		ULS.SendTraceTag(34669855u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Adding {0} comments of list item {1}. Current comment count = {2}", arrayList.Count, sPListItem.UniqueId, sPListItem.CommentCount);
		try
		{
			List<CommentImportData> list = new List<CommentImportData>();
			foreach (object item in arrayList)
			{
				list.Add(DeserializeComment(sPListItem, (SerializationInfo)item));
			}
			EnsureCommentDataConsistency(list);
			for (int i = 0; i < list.Count; i += CommentImportBatchSize)
			{
				int count = Math.Min(CommentImportBatchSize, list.Count - i);
				List<CommentImportData> range = list.GetRange(i, count);
				SPCommentStorage.ImportComments(sPListItem, range);
			}
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
		return null;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		CommentExportData commentExportData = (CommentExportData)obj;
		info.AddValue("Id", commentExportData.Id);
		info.AddValue("Text", commentExportData.Text);
		info.AddValue("ParentId", commentExportData.ParentId);
		info.AddValue("UserId", commentExportData.UserId);
		info.AddValue("Created", commentExportData.Created);
		info.AddValue("UIVersion", commentExportData.UIVersion);
		if (commentExportData.ModifiedBy.HasValue)
		{
			info.AddValue("ModifiedBy", commentExportData.ModifiedBy);
		}
		if (commentExportData.ModifiedDate.HasValue)
		{
			info.AddValue("ModifiedDate", commentExportData.ModifiedDate);
		}
		info.AddValue("Location", commentExportData.Location);
	}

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
		SPUser user = base.ImportObjectManager.GetUser(serializationInfoHelper, listItem.Web, "UserId");
		if (user == null)
		{
			ULS.SendTraceTag(34669859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get user for comment.");
			commentImportData.UserId = -1;
		}
		else
		{
			commentImportData.UserId = user.ID;
		}
		if (serializationInfoHelper.Contains("ModifiedDate"))
		{
			DateTime dateTime2 = info.GetDateTime("ModifiedDate");
			commentImportData.ModifiedDate = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc);
		}
		if (serializationInfoHelper.Contains("Location"))
		{
			commentImportData.Location = info.GetString("Location");
		}
		if (serializationInfoHelper.Contains("ModifiedBy"))
		{
			user = base.ImportObjectManager.GetUser(serializationInfoHelper, listItem.Web, "ModifiedBy");
			if (user == null)
			{
				ULS.SendTraceTag(34669888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get modified by user for comment.");
				commentImportData.ModifiedBy = null;
			}
			else
			{
				commentImportData.ModifiedBy = user.ID;
			}
		}
		return commentImportData;
	}

	private static void EnsureCommentDataConsistency(IList<CommentImportData> comments)
	{
		Dictionary<int, CommentImportData> dictionary = new Dictionary<int, CommentImportData>();
		foreach (CommentImportData comment in comments)
		{
			if (comment.Id <= 0)
			{
				ULS.SendTraceTag(34669889u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Invalid comment id. Id = {0}", comment.Id);
				throw new InvalidOperationException("Comment Id is invalid.");
			}
			if (comment.ParentId < 0)
			{
				ULS.SendTraceTag(34669890u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Invalid comment parentId. ParentId = {0}", comment.ParentId);
				throw new InvalidOperationException("Comment ParentId is invalid.");
			}
			if (dictionary.ContainsKey(comment.Id))
			{
				ULS.SendTraceTag(34669891u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Comment is duplicated. Id = {0}", comment.Id);
				throw new InvalidOperationException("Comment Id is duplicated.");
			}
			if (comment.ParentId > 0)
			{
				if (!dictionary.ContainsKey(comment.ParentId))
				{
					ULS.SendTraceTag(34669892u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Parent comment doesn't exist. Comment.Id = {0}. ParentId = {1}", comment.Id, comment.ParentId);
					throw new InvalidOperationException("Parent comment doesn't exist.");
				}
				CommentImportData commentImportData = dictionary[comment.ParentId];
				if (commentImportData.ParentId != 0)
				{
					ULS.SendTraceTag(34669893u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Reply to a comment reply is not valid. Comment.Id = {0}. ParentId = {1}", comment.Id, comment.ParentId);
					throw new InvalidOperationException("Reply to a comment reply is not valid.");
				}
				commentImportData.ReplyCount++;
				if (comment.CreatedDate > commentImportData.LatestReplyDate)
				{
					commentImportData.LatestReplyDate = comment.CreatedDate;
				}
			}
			dictionary.Add(comment.Id, comment);
		}
	}
}
