using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000273 RID: 627
	internal static class SPWopiActivity
	{
		// Token: 0x06002003 RID: 8195 RVA: 0x001D5354 File Offset: 0x001D3554
		public static void ParseWopiActivity(SPActivityObject activityObj, JToken wopiActivity, SPFile spFile)
		{
			Dictionary<string, object> dictionary = wopiActivity.ToObject<Dictionary<string, object>>();
			activityObj.Properties.Add("OriginalJson", wopiActivity.ToString());
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				string key;
				switch (key = keyValuePair.Key)
				{
				case "Type":
				{
					string text;
					if ((text = keyValuePair.Value.ToString()) != null)
					{
						if (text == "Comment")
						{
							activityObj.Properties.Add("AddComment", SPActivityType.AddComment);
							continue;
						}
						if (text == "CommentReply")
						{
							activityObj.Properties.Add("AddComment", SPActivityType.AddComment);
							activityObj.Properties.Add("IsReply", true);
							continue;
						}
						if (text == "Mention")
						{
							activityObj.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
							continue;
						}
						if (text == "RevisionSet")
						{
							activityObj.Properties.Add("AddRevisionSet", SPActivityType.AddRevisionSet);
							continue;
						}
					}
					activityObj.UnkownType = true;
					continue;
				}
				case "Id":
					activityObj.RequestId = keyValuePair.Value.ToString();
					continue;
				case "Timestamp":
					activityObj.Created = keyValuePair.Value.ToString();
					continue;
				case "Data":
					SPWopiActivity.FillActivityProps(activityObj, (JObject)keyValuePair.Value);
					continue;
				case "People":
					if (keyValuePair.Value != null)
					{
						SPWopiActivity.FillClientIdentities(activityObj, keyValuePair.Value.ToString());
						continue;
					}
					continue;
				case "HostTimestamp":
					continue;
				}
				ULS.SendTraceTag(22688648U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ParseWopiActivity - Unknown JSON element: {0}", new object[] { keyValuePair.Key });
			}
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x001D55D8 File Offset: 0x001D37D8
		private static void FillActivityProps(SPActivityObject activityObj, JObject activityProp)
		{
			Dictionary<string, object> dictionary = activityProp.ToObject<Dictionary<string, object>>();
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				string key;
				switch (key = keyValuePair.Key)
				{
				case "ContentId":
					activityObj.ContentId = keyValuePair.Value.ToString();
					continue;
				case "NavigationId":
					activityObj.NavigationId = ((keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
					continue;
				case "ContentAction":
				{
					string text;
					if ((text = keyValuePair.Value.ToString()) == null)
					{
						continue;
					}
					if (text == "Create")
					{
						activityObj.ContentAction = ContentActions.Create.ToString();
						continue;
					}
					if (text == "Update")
					{
						activityObj.ContentAction = ContentActions.Update.ToString();
						continue;
					}
					if (!(text == "Delete"))
					{
						continue;
					}
					activityObj.ContentAction = ContentActions.Delete.ToString();
					continue;
				}
				case "CommentText":
					activityObj.Properties.Add("CommentText", null);
					continue;
				case "IsReply":
					activityObj.Properties.Add("IsReply", keyValuePair.Value != null && bool.Parse(keyValuePair.Value.ToString()));
					continue;
				case "ContentOrigin":
				case "Revisions":
					continue;
				}
				ULS.SendTraceTag(35726999U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "FillActivityProps - Unknown JSON element: {0}", new object[] { keyValuePair.Key });
			}
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x001D5820 File Offset: 0x001D3A20
		private static void FillClientIdentities(SPActivityObject activityObj, string strPeople)
		{
			List<ActivityClientIdentity> list = new List<ActivityClientIdentity>();
			List<ActivityClientIdentity> list2 = new List<ActivityClientIdentity>();
			JArray jarray = JArray.Parse(strPeople);
			foreach (JToken jtoken in jarray)
			{
				JObject jobject = (JObject)jtoken;
				ActivityClientIdentity activityClientIdentity = new ActivityClientIdentity();
				Dictionary<string, object> dictionary = jobject.ToObject<Dictionary<string, object>>();
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				foreach (KeyValuePair<string, object> keyValuePair in dictionary)
				{
					string key;
					switch (key = keyValuePair.Key)
					{
					case "Email":
						activityClientIdentity.Email = ((keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
						continue;
					case "Name":
						activityClientIdentity.Name = ((keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
						continue;
					case "Id":
						activityClientIdentity.ObjectId = ((keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
						continue;
					case "Provider":
						activityClientIdentity.Provider = ((keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
						continue;
					case "Roles":
						SPWopiActivity.GetClientRoles(keyValuePair.Value as JArray, out flag, out flag2, out flag3, out flag4);
						continue;
					case "PictureUrl":
						continue;
					}
					ULS.SendTraceTag(35727000U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "FillClientIdentities - Unknown JSON element: {0}", new object[] { keyValuePair.Key });
				}
				if (flag2)
				{
					activityObj.Properties.Add("ParentAuthor", activityClientIdentity);
				}
				else if (flag)
				{
					list.Add(activityClientIdentity);
				}
				else if (flag4)
				{
					list2.Add(activityClientIdentity);
				}
			}
			if (list.Count > 0)
			{
				activityObj.Properties.Add("Participants", list.ToArray());
			}
			if (list2.Count > 0)
			{
				activityObj.Properties.Add("Mentionees", list2.ToArray());
			}
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x001D5AEC File Offset: 0x001D3CEC
		private static void GetClientRoles(JArray activityProp, out bool isParticipant, out bool isParentAuthor, out bool isCreator, out bool isMentioned)
		{
			isParticipant = false;
			isParentAuthor = false;
			isCreator = false;
			isMentioned = false;
			if (activityProp == null)
			{
				ULS.SendTraceTag(35727001U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetClientRoles - Empty JSON element: Role");
				return;
			}
			List<string> list = activityProp.ToObject<List<string>>();
			foreach (string text in list)
			{
				string text2;
				if ((text2 = text.ToString()) != null)
				{
					if (text2 == "InThread")
					{
						isParticipant = true;
						continue;
					}
					if (text2 == "RepliedTo")
					{
						isParentAuthor = true;
						continue;
					}
					if (text2 == "Creator")
					{
						isCreator = true;
						continue;
					}
					if (text2 == "Mentioned")
					{
						isMentioned = true;
						continue;
					}
				}
				ULS.SendTraceTag(35727002U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetClientRoles - Unknown JSON element: {0}", new object[] { text.ToString() });
			}
		}

		// Token: 0x02000274 RID: 628
		internal static class WopiActivityProps
		{
			// Token: 0x040015B4 RID: 5556
			internal const string Type = "Type";

			// Token: 0x040015B5 RID: 5557
			internal const string Id = "Id";

			// Token: 0x040015B6 RID: 5558
			internal const string Timestamp = "Timestamp";

			// Token: 0x040015B7 RID: 5559
			internal const string People = "People";

			// Token: 0x040015B8 RID: 5560
			internal const string Data = "Data";

			// Token: 0x040015B9 RID: 5561
			internal const string HostTimestamp = "HostTimestamp";
		}

		// Token: 0x02000275 RID: 629
		internal class WopiActivityTypes
		{
			// Token: 0x040015BA RID: 5562
			internal const string Comment = "Comment";

			// Token: 0x040015BB RID: 5563
			internal const string CommentReply = "CommentReply";

			// Token: 0x040015BC RID: 5564
			internal const string Mention = "Mention";

			// Token: 0x040015BD RID: 5565
			internal const string RevisionSet = "RevisionSet";
		}

		// Token: 0x02000276 RID: 630
		internal static class WopiPerson
		{
			// Token: 0x040015BE RID: 5566
			internal const string Id = "Id";

			// Token: 0x040015BF RID: 5567
			internal const string Provider = "Provider";

			// Token: 0x040015C0 RID: 5568
			internal const string Name = "Name";

			// Token: 0x040015C1 RID: 5569
			internal const string PictureUrl = "PictureUrl";

			// Token: 0x040015C2 RID: 5570
			internal const string Email = "Email";

			// Token: 0x040015C3 RID: 5571
			internal const string Roles = "Roles";
		}

		// Token: 0x02000277 RID: 631
		internal static class WopiActivityDataTypes
		{
			// Token: 0x040015C4 RID: 5572
			public const string CommentText = "CommentText";

			// Token: 0x040015C5 RID: 5573
			public const string ContentAction = "ContentAction";

			// Token: 0x040015C6 RID: 5574
			public const string ContentId = "ContentId";

			// Token: 0x040015C7 RID: 5575
			public const string NavigationId = "NavigationId";

			// Token: 0x040015C8 RID: 5576
			public const string IsReply = "IsReply";

			// Token: 0x040015C9 RID: 5577
			public const string Revisions = "Revisions";

			// Token: 0x040015CA RID: 5578
			public const string ContentOrigin = "ContentOrigin";
		}

		// Token: 0x02000278 RID: 632
		internal static class ContentActionValues
		{
			// Token: 0x040015CB RID: 5579
			public const string Created = "Create";

			// Token: 0x040015CC RID: 5580
			public const string Updated = "Update";

			// Token: 0x040015CD RID: 5581
			public const string Deleted = "Delete";
		}

		// Token: 0x02000279 RID: 633
		internal static class RoleValues
		{
			// Token: 0x040015CE RID: 5582
			public const string Creator = "Creator";

			// Token: 0x040015CF RID: 5583
			public const string InThread = "InThread";

			// Token: 0x040015D0 RID: 5584
			public const string Mentioned = "Mentioned";

			// Token: 0x040015D1 RID: 5585
			public const string RepliedTo = "RepliedTo";
		}

		// Token: 0x0200027A RID: 634
		internal static class ContentOriginValues
		{
			// Token: 0x040015D2 RID: 5586
			public const string EditSession = "EditSession";

			// Token: 0x040015D3 RID: 5587
			public const string PreExisting = "PreExisting";

			// Token: 0x040015D4 RID: 5588
			public const string Unspecified = "Unspecified";
		}

		// Token: 0x0200027B RID: 635
		internal static class WopiGetActivitiesRequest
		{
			// Token: 0x040015D5 RID: 5589
			public const string Top = "Top";

			// Token: 0x040015D6 RID: 5590
			public const string SkipToken = "SkipToken";

			// Token: 0x040015D7 RID: 5591
			public const string OlderThan = "OlderThan";

			// Token: 0x040015D8 RID: 5592
			public const string NewerThan = "NewerThan";
		}
	}
}
