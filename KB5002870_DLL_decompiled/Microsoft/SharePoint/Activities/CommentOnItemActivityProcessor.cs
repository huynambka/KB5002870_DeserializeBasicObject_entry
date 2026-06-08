using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class CommentOnItemActivityProcessor : SPActivityProcessorBase
{
	internal override object GetOutputProperty(SPActivityObject activityObj, string key)
	{
		switch (key)
		{
		case "IsReply":
			if (activityObj.Properties.ContainsKey("IsReply"))
			{
				return activityObj.Properties["IsReply"];
			}
			break;
		case "CommentParentId":
			if (activityObj.Properties.ContainsKey("CommentParentId"))
			{
				return activityObj.Properties["CommentParentId"];
			}
			break;
		case "CommentParentAuthor":
			if (activityObj.Properties.ContainsKey("ParentAuthor"))
			{
				return activityObj.Properties["ParentAuthor"];
			}
			break;
		case "CommentId":
			if (activityObj.Properties.ContainsKey("CommentId"))
			{
				return activityObj.Properties["CommentId"];
			}
			break;
		case "CommentText":
			if (activityObj.Properties.ContainsKey("CommentText"))
			{
				return activityObj.Properties["CommentText"];
			}
			break;
		case "CommentItemAuthorLoginName":
			if (activityObj.Properties.ContainsKey("CommentItemAuthorLoginName"))
			{
				return activityObj.Properties["CommentItemAuthorLoginName"];
			}
			break;
		case "CommentUri":
			if (activityObj.Properties.ContainsKey("CommentUri"))
			{
				return activityObj.Properties["CommentUri"];
			}
			break;
		}
		ULS.SendTraceTag(24470722u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentOnItemActivityProcessor.GetOutputProperty {0} was not found value returning null", key);
		return null;
	}

	internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
	}

	internal override bool SkipNotification(SPActivityObject activityObj)
	{
		return false;
	}

	internal override void Validate(SPActivityObject activityObj)
	{
	}
}
