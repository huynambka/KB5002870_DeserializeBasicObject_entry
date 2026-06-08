using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026E RID: 622
	internal class CommentOnItemActivityProcessor : SPActivityProcessorBase
	{
		// Token: 0x06001F93 RID: 8083 RVA: 0x001D4634 File Offset: 0x001D2834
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
			ULS.SendTraceTag(24470722U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentOnItemActivityProcessor.GetOutputProperty {0} was not found value returning null", new object[] { key });
			return null;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x001D480F File Offset: 0x001D2A0F
		internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
		{
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x001D4811 File Offset: 0x001D2A11
		internal override bool SkipNotification(SPActivityObject activityObj)
		{
			return false;
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x001D4814 File Offset: 0x001D2A14
		internal override void Validate(SPActivityObject activityObj)
		{
		}
	}
}
