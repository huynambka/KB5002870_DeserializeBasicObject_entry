using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities;

internal static class SPWopiActivity
{
	internal static class WopiActivityProps
	{
		internal const string Type = "Type";

		internal const string Id = "Id";

		internal const string Timestamp = "Timestamp";

		internal const string People = "People";

		internal const string Data = "Data";

		internal const string HostTimestamp = "HostTimestamp";
	}

	internal class WopiActivityTypes
	{
		internal const string Comment = "Comment";

		internal const string CommentReply = "CommentReply";

		internal const string Mention = "Mention";

		internal const string RevisionSet = "RevisionSet";
	}

	internal static class WopiPerson
	{
		internal const string Id = "Id";

		internal const string Provider = "Provider";

		internal const string Name = "Name";

		internal const string PictureUrl = "PictureUrl";

		internal const string Email = "Email";

		internal const string Roles = "Roles";
	}

	internal static class WopiActivityDataTypes
	{
		public const string CommentText = "CommentText";

		public const string ContentAction = "ContentAction";

		public const string ContentId = "ContentId";

		public const string NavigationId = "NavigationId";

		public const string IsReply = "IsReply";

		public const string Revisions = "Revisions";

		public const string ContentOrigin = "ContentOrigin";
	}

	internal static class ContentActionValues
	{
		public const string Created = "Create";

		public const string Updated = "Update";

		public const string Deleted = "Delete";
	}

	internal static class RoleValues
	{
		public const string Creator = "Creator";

		public const string InThread = "InThread";

		public const string Mentioned = "Mentioned";

		public const string RepliedTo = "RepliedTo";
	}

	internal static class ContentOriginValues
	{
		public const string EditSession = "EditSession";

		public const string PreExisting = "PreExisting";

		public const string Unspecified = "Unspecified";
	}

	internal static class WopiGetActivitiesRequest
	{
		public const string Top = "Top";

		public const string SkipToken = "SkipToken";

		public const string OlderThan = "OlderThan";

		public const string NewerThan = "NewerThan";
	}

	public static void ParseWopiActivity(SPActivityObject activityObj, JToken wopiActivity, SPFile spFile)
	{
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		Dictionary<string, object> dictionary = wopiActivity.ToObject<Dictionary<string, object>>();
		activityObj.Properties.Add("OriginalJson", ((object)wopiActivity).ToString());
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			switch (item.Key)
			{
			case "Type":
				switch (item.Value.ToString())
				{
				case "Comment":
					activityObj.Properties.Add("AddComment", SPActivityType.AddComment);
					break;
				case "CommentReply":
					activityObj.Properties.Add("AddComment", SPActivityType.AddComment);
					activityObj.Properties.Add("IsReply", true);
					break;
				case "Mention":
					activityObj.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
					break;
				case "RevisionSet":
					activityObj.Properties.Add("AddRevisionSet", SPActivityType.AddRevisionSet);
					break;
				default:
					activityObj.UnkownType = true;
					break;
				}
				break;
			case "Id":
				activityObj.RequestId = item.Value.ToString();
				break;
			case "Timestamp":
				activityObj.Created = item.Value.ToString();
				break;
			case "Data":
				FillActivityProps(activityObj, (JObject)item.Value);
				break;
			case "People":
				if (item.Value != null)
				{
					FillClientIdentities(activityObj, item.Value.ToString());
				}
				break;
			default:
				ULS.SendTraceTag(22688648u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ParseWopiActivity - Unknown JSON element: {0}", item.Key);
				break;
			case "HostTimestamp":
				break;
			}
		}
	}

	private static void FillActivityProps(SPActivityObject activityObj, JObject activityProp)
	{
		Dictionary<string, object> dictionary = ((JToken)activityProp).ToObject<Dictionary<string, object>>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			switch (item.Key)
			{
			case "ContentId":
				activityObj.ContentId = item.Value.ToString();
				break;
			case "NavigationId":
				activityObj.NavigationId = ((item.Value != null) ? item.Value.ToString() : string.Empty);
				break;
			case "ContentAction":
				switch (item.Value.ToString())
				{
				case "Create":
					activityObj.ContentAction = ContentActions.Create.ToString();
					break;
				case "Update":
					activityObj.ContentAction = ContentActions.Update.ToString();
					break;
				case "Delete":
					activityObj.ContentAction = ContentActions.Delete.ToString();
					break;
				}
				break;
			case "CommentText":
				activityObj.Properties.Add("CommentText", null);
				break;
			case "IsReply":
				activityObj.Properties.Add("IsReply", item.Value != null && bool.Parse(item.Value.ToString()));
				break;
			default:
				ULS.SendTraceTag(35726999u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "FillActivityProps - Unknown JSON element: {0}", item.Key);
				break;
			case "ContentOrigin":
			case "Revisions":
				break;
			}
		}
	}

	private static void FillClientIdentities(SPActivityObject activityObj, string strPeople)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		List<ActivityClientIdentity> list = new List<ActivityClientIdentity>();
		List<ActivityClientIdentity> list2 = new List<ActivityClientIdentity>();
		JArray val = JArray.Parse(strPeople);
		foreach (JObject item in val)
		{
			JObject val2 = item;
			ActivityClientIdentity activityClientIdentity = new ActivityClientIdentity();
			Dictionary<string, object> dictionary = ((JToken)val2).ToObject<Dictionary<string, object>>();
			bool isParticipant = false;
			bool isParentAuthor = false;
			bool isCreator = false;
			bool isMentioned = false;
			foreach (KeyValuePair<string, object> item2 in dictionary)
			{
				switch (item2.Key)
				{
				case "Email":
					activityClientIdentity.Email = ((item2.Value != null) ? item2.Value.ToString() : string.Empty);
					break;
				case "Name":
					activityClientIdentity.Name = ((item2.Value != null) ? item2.Value.ToString() : string.Empty);
					break;
				case "Id":
					activityClientIdentity.ObjectId = ((item2.Value != null) ? item2.Value.ToString() : string.Empty);
					break;
				case "Provider":
					activityClientIdentity.Provider = ((item2.Value != null) ? item2.Value.ToString() : string.Empty);
					break;
				case "Roles":
				{
					object value = item2.Value;
					GetClientRoles((JArray)((value is JArray) ? value : null), out isParticipant, out isParentAuthor, out isCreator, out isMentioned);
					break;
				}
				default:
					ULS.SendTraceTag(35727000u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "FillClientIdentities - Unknown JSON element: {0}", item2.Key);
					break;
				case "PictureUrl":
					break;
				}
			}
			if (isParentAuthor)
			{
				activityObj.Properties.Add("ParentAuthor", activityClientIdentity);
			}
			else if (isParticipant)
			{
				list.Add(activityClientIdentity);
			}
			else if (isMentioned)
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

	private static void GetClientRoles(JArray activityProp, out bool isParticipant, out bool isParentAuthor, out bool isCreator, out bool isMentioned)
	{
		isParticipant = false;
		isParentAuthor = false;
		isCreator = false;
		isMentioned = false;
		if (activityProp == null)
		{
			ULS.SendTraceTag(35727001u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetClientRoles - Empty JSON element: Role");
			return;
		}
		List<string> list = ((JToken)activityProp).ToObject<List<string>>();
		foreach (string item in list)
		{
			switch (item.ToString())
			{
			case "InThread":
				isParticipant = true;
				break;
			case "RepliedTo":
				isParentAuthor = true;
				break;
			case "Creator":
				isCreator = true;
				break;
			case "Mentioned":
				isMentioned = true;
				break;
			default:
				ULS.SendTraceTag(35727002u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetClientRoles - Unknown JSON element: {0}", item.ToString());
				break;
			}
		}
	}
}
