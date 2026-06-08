using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Likes.Storage;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

internal class SPCommentList : ISPCommentStorage, IDisposable, ISPLikeableItemLikesStorage
{
	internal static class FieldNames
	{
		internal const string Text = "Text";

		internal const string Owner = "Owner";

		internal const string OwnerType = "OwnerType";

		internal const string ListId = "ListId";

		internal const string ItemId = "ItemId";

		internal const string ItemGuid = "ItemGuid";

		internal const string ParentId = "ParentId";

		internal const string IsReply = "IsReply";

		internal const string RecentReplyIds = "RecentReplyIds";

		internal const string LatestReplyDate = "LatestReplyDate";

		internal const string CommentsDisabled = "CommentsDisabled";

		internal const string ReplyCount = "ReplyCount";

		internal const string LikeCount = "LikeCount";

		internal const string LikedBy = "LikedBy";
	}

	private static class Schema
	{
		internal const string TextFieldDefinition = "\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />";

		internal const string OwnerFieldDefinition = "\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>";

		internal const string OwnerTypeFieldDefinition = "\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />";

		internal const string ListIdFieldDefinition = "\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>";

		internal const string ItemIdFieldDefinition = "\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>";

		internal const string ItemGuidFieldDefinition = "\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>";

		internal const string ParentIdFieldDefinition = "\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>";

		internal const string IsReplyFieldDefinition = "\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>";

		internal const string RecentReplyIdsFieldDefinition = "\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>";

		internal const string LatestReplyDateFieldDefinition = "\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>";

		internal const string CommentsDisabledFieldDefinition = "\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>";

		internal const string ReplyCountFieldDefinition = "\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>";

		internal const string LikeCountFieldDefinition = "\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>";

		internal const string LikedByFieldDefinition = "\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/>";

		internal static string ListDefinition = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<List xmlns:ows=\"Microsoft SharePoint\"\r\n    BaseType=\"0\"\r\n    Direction=\"$Resources:Direction;\"\r\n    Title=\"Comments.30017244-8B12-4607-9D41-89A859BD352D\"\r\n    Description=\"Comment List\"\r\n    ServerTemplate=\"100\"\r\n    Hidden=\"TRUE\"\r\n    HiddenList=\"TRUE\"\r\n    SecurityBits=\"24\"\r\n    NoCrawl=\"TRUE\"\r\n    DisableGridEditing=\"TRUE\">\r\n  <MetaData>\r\n    <Fields>\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/></Fields>\r\n    <Forms>\r\n      <Form Type=\"DisplayForm\" Url=\"DispForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n      <Form Type=\"EditForm\" Url=\"EditForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n      <Form Type=\"NewForm\" Url=\"NewForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n    </Forms>\r\n  </MetaData>\r\n</List>";

		internal static string CreatedFieldDefinition = string.Concat("\r\n                <Field ID=\"", SPBuiltInFieldId.Created, "\"\r\n                    Name=\"Created\"\r\n                    SourceID=\"http://schemas.microsoft.com/sharepoint/v3\"\r\n                    StaticName=\"Created\"\r\n                    DisplayName=\"$Resources:core,Created;\"\r\n                    Indexed=\"TRUE\"/>");
	}

	internal static class Queries
	{
		internal const string OrderByLatestReply = "<OrderBy><FieldRef Name=\"LatestReplyDate\" Ascending=\"FALSE\" /></OrderBy>";

		internal const string OrderByID = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";

		internal const string GetCommentedItemRootFolder = "<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">{1}</Value></Eq></And></Where>";
	}

	[Serializable]
	public struct LikeData
	{
		public int UserId { get; set; }

		public DateTime DateTime { get; set; }

		public LikeData(int userId, DateTime dateTime)
		{
			this = default(LikeData);
			UserId = userId;
			DateTime = dateTime;
		}
	}

	private enum UserType
	{
		Internal,
		External,
		Anonymous
	}

	private class IdComparer : IComparer<string>
	{
		public int Compare(string a, string b)
		{
			int result = 0;
			int result2 = 0;
			int.TryParse(a, out result);
			int.TryParse(b, out result2);
			return result.CompareTo(result2);
		}
	}

	private const string ListName = "Comments.30017244-8B12-4607-9D41-89A859BD352D";

	private const string ListDesc = "Comment List";

	private const int defaultLikeCount = 0;

	private const int DefaultLimit = 30;

	private const int MaxLimit = 200;

	private const int LikesDefaultQueryLimit = 3;

	private const int LikesMaxQueryLimit = 200;

	private const int NumRecentReplyIds = 5;

	private const int MaxLikeCount = 500;

	private const string ParentIdL1Comment = "0";

	private static string[] IndexFields = new string[3] { "ParentId", "Owner", "LatestReplyDate" };

	private static List<KeyValuePair<string, string>> ListFields = new List<KeyValuePair<string, string>>
	{
		new KeyValuePair<string, string>("Text", "\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />"),
		new KeyValuePair<string, string>("Owner", "\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>"),
		new KeyValuePair<string, string>("OwnerType", "\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />"),
		new KeyValuePair<string, string>("ListId", "\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>"),
		new KeyValuePair<string, string>("ItemId", "\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>"),
		new KeyValuePair<string, string>("ItemGuid", "\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>"),
		new KeyValuePair<string, string>("ParentId", "\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>"),
		new KeyValuePair<string, string>("IsReply", "\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>"),
		new KeyValuePair<string, string>("RecentReplyIds", "\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>"),
		new KeyValuePair<string, string>("LatestReplyDate", "\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>"),
		new KeyValuePair<string, string>("CommentsDisabled", "\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>"),
		new KeyValuePair<string, string>("ReplyCount", "\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>"),
		new KeyValuePair<string, string>("LikeCount", "\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>"),
		new KeyValuePair<string, string>("LikedBy", "\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/>")
	};

	private static readonly Guid DisableRecordActivityKillSwitchId = new Guid("24554CCD-2CE1-405F-85BD-6457F8209833");

	private static readonly Guid ListPropertiesInTemplateKillSwitchId = new Guid("CE685FB8-72F6-4461-B479-FA4D1FC2BAD3");

	private static readonly Guid CreatedFieldIndexedInSchemaKillSwitchId = new Guid("A2C289BC-16FF-42BB-ABEC-A4BEC5FBE6B5");

	private readonly bool isCommentLikesFeatureEnabled;

	private readonly bool isPageLikesFeatureEnabled;

	private SPList m_commentList;

	private SPWeb Web { get; set; }

	private SPWeb WebAsSystem { get; set; }

	private SPSite SiteAsSystem { get; set; }

	private SPList CommentList
	{
		get
		{
			if (m_commentList == null)
			{
				m_commentList = GetList();
			}
			return m_commentList;
		}
	}

	private bool FallbackToDBStorage { get; set; }

	private ILikeableItem LikeableItem { get; set; }

	public SPCommentList(SPWeb web, bool fallbackToDBStorage = false)
	{
		Web = web;
		isCommentLikesFeatureEnabled = CommentsUtils.IsCommentLikesFeatureEnabled(Web.Site.SiteSubscription);
		isPageLikesFeatureEnabled = LikesUtils.IsPageLikesFeatureEnabled(Web.Site.SiteSubscription);
		FallbackToDBStorage = fallbackToDBStorage;
	}

	internal SPCommentList(ILikeableItem item, bool fallbackToDBStorage = false)
		: this(item.ListItem.Web, fallbackToDBStorage)
	{
		LikeableItem = item;
	}

	public AddCommentResult AddComment(SPListItem commentedItem, CommentData commentData)
	{
		using (new SPMonitoredScope("SPCommentList.AddComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(5)))
		{
			if (commentData == null)
			{
				throw new ArgumentNullException("commentData");
			}
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			if (string.IsNullOrEmpty(commentData.Text))
			{
				throw new ArgumentNullException("commentData.Text");
			}
			if (commentData.User == null)
			{
				throw new ArgumentNullException("commentData.User");
			}
			AddCommentResult addCommentResult = new AddCommentResult();
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPListItem sPListItem;
				string text;
				bool flag;
				SPListItemCollection items;
				SPListItem commentedItemRootFolder;
				SPListItem sPListItem2;
				if (!FallbackToDBStorage || CommentList != null)
				{
					EnsureCommentsList();
					sPListItem = null;
					text = "0";
					flag = false;
					items = CommentList.GetItems(SPQuery.TrivialQueryUtc);
					if (commentData.ParentComment != null)
					{
						try
						{
							flag = true;
							text = commentData.ParentComment.Id;
							sPListItem = GetItemByIdDatesInUTC(int.Parse(text, CultureInfo.InvariantCulture));
							commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: false);
						}
						catch (ArgumentException ex)
						{
							ULS.SendTraceTag(21804257u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the parent comment. Exception = {0}", ex);
							throw new InvalidOperationException("Invalid parent comment.");
						}
						SPFolder folder = sPListItem.Folder;
						ValidateCommentsSettings(commentedItemRootFolder);
						sPListItem2 = items.Add(folder.ServerRelativePath, SPFileSystemObjectType.File, SPResourcePath.FromDecodedUrl(Guid.NewGuid().ToString()));
						goto IL_01c0;
					}
					if (!FallbackToDBStorage)
					{
						commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: true);
						goto IL_018b;
					}
					commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: false);
					if (commentedItemRootFolder != null)
					{
						goto IL_018b;
					}
				}
				goto end_IL_0088;
				IL_01c0:
				sPListItem2["Text"] = commentData.Text;
				sPListItem2["Owner"] = commentData.User;
				sPListItem2["OwnerType"] = (int)GetUserType(commentData.User);
				sPListItem2["ListId"] = commentedItem.ParentList.ID;
				sPListItem2["ItemId"] = commentedItem.ID;
				sPListItem2["ItemGuid"] = commentedItem.UniqueId;
				sPListItem2["ParentId"] = text;
				sPListItem2["IsReply"] = flag;
				sPListItem2["RecentReplyIds"] = string.Empty;
				sPListItem2["LatestReplyDate"] = DateTime.UtcNow;
				sPListItem2["LikeCount"] = 0;
				sPListItem2["LikedBy"] = null;
				sPListItem2.Update();
				IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUserUtility.GetPrincipalInfoByIds(commentedItem.Web, new List<int> { commentData.User.ID }, includeDeleted: false);
				SPPrincipalInfo ownerInfo = principalInfoByIds[commentData.User.ID];
				SPComment sPComment = ListItemToSPComment(commentedItem, sPListItem2, ownerInfo, sPListItem);
				if (sPComment.IsReply)
				{
					UpdateParentAddReply(sPListItem, sPComment);
					UpdateCommentedItemRootAddReply(commentedItemRootFolder);
				}
				ULS.SendTraceTag(21804258u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully added a new comment.");
				addCommentResult.Comment = sPComment;
				addCommentResult.ActivityAttributes = RecordActivity(sPComment);
				SPReliabilityMonitorBase.WriteUsageTag(36739029u, "Added comment in SPList");
				return addCommentResult;
				IL_018b:
				ValidateCommentsSettings(commentedItemRootFolder);
				sPListItem2 = items.Add(commentedItemRootFolder.Folder.ServerRelativePath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(Guid.NewGuid().ToString()));
				goto IL_01c0;
				end_IL_0088:;
			}
			SPCommentStorage sPCommentStorage = new SPCommentStorage();
			return sPCommentStorage.AddComment(commentedItem, commentData);
		}
	}

	public void SaveComment(SPComment comment)
	{
		using (new SPMonitoredScope("SPCommentList.SaveComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(2)))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (CommentList == null)
				{
					throw new InvalidOperationException();
				}
				if (comment == null)
				{
					throw new ArgumentNullException("comment");
				}
				SPListItem sPListItem = null;
				try
				{
					sPListItem = GetItemByIdDatesInUTC(int.Parse(comment.Id));
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(21804259u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", ex);
					throw;
				}
				SPCommentToListItem(comment, ref sPListItem);
				sPListItem.Update();
			}
			ULS.SendTraceTag(21804288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully saved the comment.");
		}
	}

	public void DeleteComment(SPComment comment)
	{
		using (new SPMonitoredScope("SPCommentList.DeleteComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(5)))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (CommentList == null)
				{
					throw new InvalidOperationException();
				}
				try
				{
					SPListItem itemById = CommentList.GetItemById(int.Parse(comment.Id));
					itemById.Recycle();
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(21804289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not delete the comment. Exception = {0}", ex);
					throw;
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(21804290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not find the comment. Exception = {0}", ex2);
					throw;
				}
				if (comment.IsReply)
				{
					SPListItem itemByIdDatesInUTC = GetItemByIdDatesInUTC(int.Parse(comment.ParentId));
					UpdateParentDeleteReply(itemByIdDatesInUTC, comment);
					UpdateCommentedItemRootDeleteReply(comment.CommentedItem);
				}
				else
				{
					UpdateCommentedItemRootDeleteComment(comment);
				}
			}
			ULS.SendTraceTag(21804291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted the comment.");
		}
	}

	public void DeleteComments(SPListItem item)
	{
		using (new SPMonitoredScope("SPCommentList.DeleteComments()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(3)))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (CommentList == null)
				{
					throw new InvalidOperationException();
				}
				SPFolder folder = GetFolder(item, createIfMissing: false);
				if (folder == null)
				{
					ULS.SendTraceTag(21804292u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment folder.");
					return;
				}
				try
				{
					folder.Recycle();
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(21804293u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not delete comments. Exception = {0}", ex);
					throw;
				}
			}
			ULS.SendTraceTag(21804294u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted comments.");
		}
	}

	public SPComment GetComment(SPListItem commentedItem, int id)
	{
		using (new SPMonitoredScope("SPCommentList.GetComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(1)))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (CommentList == null)
				{
					return null;
				}
				SPListItem sPListItem = null;
				try
				{
					sPListItem = GetItemByIdDatesInUTC(id);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(21804295u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", ex);
					return null;
				}
				SPComment sPComment = ListItemToSPComment(commentedItem, sPListItem);
				if (sPComment.CommentBelongsToItem(commentedItem))
				{
					ULS.SendTraceTag(21804296u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully retrieved a comment.");
					return sPComment;
				}
				ULS.SendTraceTag(21804297u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comment does not belong to the item. Comment Id = {0}", id);
				return null;
			}
		}
	}

	public CommentQueryResult GetComments(SPListItem commentedItem, CommentQuery query)
	{
		using (new SPMonitoredScope("SPCommentList.GetComments()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(10)))
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			CommentQueryResult commentQueryResult = new CommentQueryResult();
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (CommentList == null)
				{
					return commentQueryResult;
				}
				SPQuery sPQuery = new SPQuery();
				SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: false);
				if (commentedItemRootFolder == null)
				{
					return commentQueryResult;
				}
				if (AreCommentsDisabled(commentedItemRootFolder))
				{
					ULS.SendTraceTag(22904922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comments are disabled on item.");
					return commentQueryResult;
				}
				SPFolder commentFolder = (sPQuery.Folder = commentedItemRootFolder.Folder);
				int num = GetCommentCount(commentedItemRootFolder, query.IncludeNumberOfRepliesInCount);
				if (CommentsUtils.IsCommentsOrderByCreatedDateEnabled(commentedItem.Web.Site.SiteSubscription))
				{
					sPQuery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
				}
				else
				{
					sPQuery.Query = "<OrderBy><FieldRef Name=\"LatestReplyDate\" Ascending=\"FALSE\" /></OrderBy>";
				}
				sPQuery.ExpandUserField = true;
				sPQuery.DatesInUtc = true;
				if (query.GetReplies)
				{
					SPListItem itemById = CommentList.GetItemById(int.Parse(query.CommentId));
					sPQuery.Folder = itemById.Folder;
					num = itemById.Folder.ItemCount;
					sPQuery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
				}
				uint num2 = 30u;
				if (query.Limit > 200)
				{
					query.Limit = 200;
				}
				if (query.Limit != 0)
				{
					num2 = (uint)query.Limit;
				}
				sPQuery.RowLimit = num2;
				commentQueryResult.Limit = (int)num2;
				commentQueryResult.TotalCount = num;
				if (!string.IsNullOrEmpty(query.SkipToken))
				{
					sPQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(query.SkipToken);
				}
				ULS.SendTraceTag(21804298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPQuery for GetComments. `{0}`", sPQuery);
				SPListItemCollection items = CommentList.GetItems(sPQuery);
				Dictionary<SPComment, SPListItem> dictionary = new Dictionary<SPComment, SPListItem>();
				foreach (SPListItem item in items)
				{
					SPComment sPComment = ListItemToSPComment(commentedItem, item);
					commentQueryResult.Comments.Add(sPComment);
					dictionary.Add(sPComment, item);
				}
				if (items.ListItemCollectionPosition != null)
				{
					commentQueryResult.PageInfo = items.ListItemCollectionPosition.PagingInfo;
					commentQueryResult.HasNextLink = true;
				}
				if (query.WithReplies)
				{
					foreach (SPComment comment in commentQueryResult.Comments)
					{
						comment.ReplyResult = new CommentQueryResult();
					}
					FetchReplies(commentedItem, commentQueryResult, query.NumPreviewReplies, dictionary, commentFolder);
				}
				if (isCommentLikesFeatureEnabled && query.NumberOfLikes > 0)
				{
					List<SPComment> list = (query.WithReplies ? commentQueryResult.Comments.SelectMany((SPComment x) => x.ReplyResult.Comments.Concat(new SPComment[1] { x })).ToList() : commentQueryResult.Comments);
					list.ForEach(delegate(SPComment x)
					{
						x.LikedByResult = new LikedByQueryResult();
					});
					FetchLikedBy(list, query.NumberOfLikes);
				}
				ULS.SendTraceTag(21804299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully retrieved comments.");
				SPReliabilityMonitorBase.WriteUsageTag(36739030u, "Read comments from SPList");
				return commentQueryResult;
			}
		}
	}

	public bool GetCommentsDisabled(SPListItem commentedItem)
	{
		if (commentedItem == null)
		{
			throw new ArgumentNullException("commentedItem");
		}
		bool flag = false;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			if (CommentList == null)
			{
				return false;
			}
			SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: false);
			if (commentedItemRootFolder == null)
			{
				return false;
			}
			return AreCommentsDisabled(commentedItemRootFolder);
		}
	}

	public void SetCommentsDisabled(SPListItem commentedItem, bool value)
	{
		if (commentedItem == null)
		{
			throw new ArgumentNullException("commentedItem");
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			if (!FallbackToDBStorage || CommentList != null)
			{
				EnsureCommentsList();
				SPListItem sPListItem = ((!FallbackToDBStorage) ? GetCommentedItemRootFolder(commentedItem, createIfMissing: true) : GetCommentedItemRootFolder(commentedItem, createIfMissing: false));
				if (sPListItem != null)
				{
					sPListItem["CommentsDisabled"] = value;
					sPListItem.Update();
					return;
				}
			}
		}
		SPCommentStorage sPCommentStorage = new SPCommentStorage();
		sPCommentStorage.SetCommentsDisabled(commentedItem, value);
	}

	LikedByQueryResult ISPLikeableItemLikesStorage.GetLikedBy(LikedByQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (LikeableItem.ItemType == LikeableItemType.Comment)
		{
			return GetLikedBy(LikeableItem as SPComment, query);
		}
		if (!isPageLikesFeatureEnabled)
		{
			ULS.SendTraceTag(24438674u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.GetLikedBy(SPLikeableItem, ...) returning since PageLikes feature is disabled");
			return new LikedByQueryResult();
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(LikeableItem.ListItem, createIfMissing: false);
			if (commentedItemRootFolder == null || !commentedItemRootFolder.Fields.ContainsFieldWithStaticName("LikedBy"))
			{
				return new LikedByQueryResult();
			}
			List<LikeData> likedByData;
			try
			{
				likedByData = DeserializeLikeDataList(commentedItemRootFolder["LikedBy"] as string);
			}
			catch
			{
				ULS.SendTraceTag(24438675u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, returning empty LikedByQueryResult");
				return new LikedByQueryResult();
			}
			return GetLikedByFromLikeDataList(likedByData, query);
		}
	}

	bool ISPLikeableItemLikesStorage.LikeItem(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (LikeableItem.ItemType == LikeableItemType.Comment)
		{
			return LikeComment(LikeableItem as SPComment, user);
		}
		if (!isPageLikesFeatureEnabled)
		{
			ULS.SendTraceTag(24438676u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.LikeItem() returning since PageLikes feature is disabled");
			return false;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPListItem sPListItem;
			if (!FallbackToDBStorage || CommentList != null)
			{
				EnsureCommentsList();
				sPListItem = null;
				if (!FallbackToDBStorage)
				{
					sPListItem = GetCommentedItemRootFolder(LikeableItem.ListItem, createIfMissing: true);
					goto IL_00ae;
				}
				sPListItem = GetCommentedItemRootFolder(LikeableItem.ListItem, createIfMissing: false);
				if (sPListItem != null)
				{
					goto IL_00ae;
				}
			}
			goto end_IL_005e;
			IL_00ae:
			if (!sPListItem.Fields.ContainsFieldWithStaticName("LikeCount"))
			{
				goto IL_00fd;
			}
			int num = (int)(sPListItem["LikeCount"] ?? ((object)(-1)));
			if (!FallbackToDBStorage || num > 0)
			{
				if (num >= 500)
				{
					throw new SPLikeException("Item has reached the maximum number of likes.", SPLikeErrorCode.LikeLimitExceeded);
				}
				goto IL_00fd;
			}
			goto end_IL_005e;
			IL_00fd:
			return ToggleItemLike(sPListItem, user, isLike: true);
			end_IL_005e:;
		}
		ISPLikeableItemLikesStorage iSPLikeableItemLikesStorage = new SPLikesStorage(LikeableItem);
		return iSPLikeableItemLikesStorage.LikeItem(user);
	}

	bool ISPLikeableItemLikesStorage.UnlikeItem(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (LikeableItem.ItemType == LikeableItemType.Comment)
		{
			return UnlikeComment(LikeableItem as SPComment, user);
		}
		if (!isPageLikesFeatureEnabled)
		{
			ULS.SendTraceTag(24438677u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.UnlikeItem() returning since PageLikes feature is disabled");
			return false;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(LikeableItem.ListItem, createIfMissing: false);
			return commentedItemRootFolder != null && ToggleItemLike(commentedItemRootFolder, user, isLike: false);
		}
	}

	private LikedByQueryResult GetLikedBy(SPComment comment, LikedByQuery query)
	{
		if (!isCommentLikesFeatureEnabled)
		{
			ULS.SendTraceTag(24438678u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.GetLikedBy(SPComment, ...) returning empty result since CommentLikes feature is disabled");
			return new LikedByQueryResult();
		}
		if (comment == null || query == null)
		{
			throw new ArgumentNullException((comment == null) ? "comment" : "query");
		}
		return GetLikedByFromLikeDataList(comment.LikedByData, query);
	}

	private bool LikeComment(SPComment comment, SPUser user)
	{
		using (new SPMonitoredScope("SPCommentList.LikeComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(5)))
		{
			if (comment == null || user == null)
			{
				throw new ArgumentNullException((comment == null) ? "comment" : "user");
			}
			if (comment.LikeCount == 500)
			{
				throw new SPCommentException("LikeCount limit exceeded", SPCommentErrorCode.CommentLikeLimitExceeded);
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				return ToggleItemLike(GetCommentItem(comment), user, isLike: true);
			}
		}
	}

	private bool UnlikeComment(SPComment comment, SPUser user)
	{
		using (new SPMonitoredScope("SPCommentList.UnlikeComment()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(5)))
		{
			if (comment == null || user == null)
			{
				throw new ArgumentNullException((comment == null) ? "comment" : "user");
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				return ToggleItemLike(GetCommentItem(comment), user, isLike: false);
			}
		}
	}

	private static void ValidateCommentsSettings(SPListItem commentFolderItem)
	{
		if (AreCommentsDisabled(commentFolderItem))
		{
			throw new SPCommentException("Comments are disabled for this item.", SPCommentErrorCode.CommentsDisabledOnItem);
		}
	}

	private static bool AreCommentsDisabled(SPListItem commentItemRootFolder)
	{
		bool result = false;
		if (commentItemRootFolder.Fields.GetFieldByInternalName("CommentsDisabled", bThrowException: false) != null)
		{
			result = (commentItemRootFolder["CommentsDisabled"] as bool?) ?? false;
		}
		return result;
	}

	private void FetchReplies(SPListItem commentedItem, CommentQueryResult comments, int numPreviewReplies, Dictionary<SPComment, SPListItem> commentListItemMap, SPFolder commentFolder)
	{
		int num = numPreviewReplies;
		if (num > 5)
		{
			num = 5;
		}
		if (num < 0)
		{
			num = 0;
		}
		Dictionary<string, SPComment> dictionary = new Dictionary<string, SPComment>();
		List<string> list = new List<string>();
		foreach (SPComment comment in comments.Comments)
		{
			if (comment.ReplyCount <= 0)
			{
				continue;
			}
			foreach (string item2 in comment.RecentReplyIds.Take(num))
			{
				dictionary.Add(item2, comment);
				list.Add(item2);
			}
		}
		list.Sort(new IdComparer());
		if (commentFolder == null || comments.Comments.Count == 0)
		{
			return;
		}
		int num2 = 0;
		for (int i = 0; i < 5; i++)
		{
			if (num2 == list.Count)
			{
				break;
			}
			SPQuery sPQuery = new SPQuery();
			sPQuery.Folder = commentFolder;
			sPQuery.ExpandUserField = true;
			sPQuery.DatesInUtc = true;
			string text = "<Where><In><FieldRef Name='ID'/><Values>";
			for (int j = 0; j < 50; j++)
			{
				if (num2 >= list.Count)
				{
					break;
				}
				text += $"<Value Type='Integer'>{list[num2++]}</Value>";
			}
			text += "</Values></In></Where>";
			text += "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
			sPQuery.Query = text;
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
			SPListItemCollection items = CommentList.GetItems(sPQuery);
			foreach (SPListItem item3 in items)
			{
				SPComment sPComment = ListItemToSPComment(commentedItem, item3);
				dictionary[sPComment.Id].ReplyResult.Comments.Add(sPComment);
			}
		}
		foreach (SPComment comment2 in comments.Comments)
		{
			if (comment2.ReplyCount > 0)
			{
				comment2.ReplyResult.TotalCount = comment2.ReplyCount;
				if (comment2.ReplyResult.Comments.Count == 0)
				{
					comment2.ReplyResult.HasNextLink = true;
				}
				else if (comment2.ReplyCount > comment2.ReplyResult.Comments.Count)
				{
					SPComment sPComment2 = comment2.ReplyResult.Comments[comment2.ReplyResult.Comments.Count - 1];
					comment2.ReplyResult.PageInfo = $"Paged=TRUE&p_Created={sPComment2.CreatedDate.ToUniversalTime():yyyyMMdd HH:mm:ss}&p_ID={sPComment2.Id}&RootFolder={commentListItemMap[comment2].Folder.Url}";
					comment2.ReplyResult.HasNextLink = true;
				}
			}
		}
	}

	private void FetchLikedBy(IEnumerable<SPComment> comments, int likedByPreviewCount)
	{
		List<SPComment> list = comments.Where((SPComment comment) => comment.LikedByData != null && comment.LikedByData.Any()).ToList();
		if (!list.Any())
		{
			return;
		}
		List<int> ids = (from likeData in list.SelectMany((SPComment comment) => comment.LikedByData.Take(likedByPreviewCount))
			select likeData.UserId).Distinct().ToList();
		IDictionary<int, SPPrincipalInfo> principalInfoById = SPUserUtility.GetPrincipalInfoByIds(Web, ids, includeDeleted: true);
		foreach (SPComment item in list)
		{
			List<LikeData> list2 = item.LikedByData.Take(likedByPreviewCount).ToList();
			int count = list2.Count;
			item.LikedByResult.LikesInfo = (from likeData in list2
				where principalInfoById.ContainsKey(likeData.UserId)
				select new SPLikeInformation(principalInfoById[likeData.UserId], likeData.DateTime)).ToList();
			item.LikedByResult.TotalCount = item.LikedByData.Count;
			item.LikedByResult.SkipToken = ((item.LikedByData.Count > count) ? count.ToString() : null);
		}
	}

	private SPFolder GetFolder(SPListItem commentedItem, bool createIfMissing)
	{
		if (CommentList == null)
		{
			return null;
		}
		string text = commentedItem.UniqueId.ToString();
		SPFolder sPFolder = null;
		try
		{
			sPFolder = CommentList.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(string.Concat(CommentList.RootFolderPath, "/", text)));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21377685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment folder. Exception = {0}", ex);
			throw;
		}
		if (!sPFolder.Exists && createIfMissing)
		{
			sPFolder = CreateFolder(text);
		}
		if (sPFolder == null || !sPFolder.Exists)
		{
			return null;
		}
		return sPFolder;
	}

	private SPListItem GetCommentItem(SPComment comment)
	{
		if (CommentList == null)
		{
			throw new InvalidOperationException();
		}
		try
		{
			return CommentList.GetItemById(comment.Id, int.Parse(comment.Id), (string)null, cacheRowsetAndId: false, (string)null, bDatesInUtc: true, (bool?)false);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(23875846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", ex);
			throw;
		}
	}

	private SPListItem GetCommentedItemRootFolder(SPListItem commentedItem, bool createIfMissing)
	{
		if (CommentList == null)
		{
			return null;
		}
		SPListItem result = null;
		string text = commentedItem.UniqueId.ToString();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = $"<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{text}</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">{CommentList.RootFolderPath.DecodedUrl}</Value></Eq></And></Where>";
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef;
		sPQuery.RowLimit = 1u;
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = CommentList.GetItems(sPQuery);
		if (items.Count == 0 && createIfMissing)
		{
			SPFolder sPFolder = CreateFolder(text);
			result = sPFolder.Item;
		}
		else if (items.Count > 0)
		{
			result = items[0];
		}
		return result;
	}

	private SPFolder CreateFolder(string folderName)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsList: SPCommentList.CreateFolder()", TaggingUtilities.ReserveTag(21804300u), TaggingUtilities.ReserveTag(21804301u), TaggingUtilities.ReserveTag(21804302u));
		SPFolder sPFolder = null;
		try
		{
			SPListItem sPListItem = CommentList.Items.Add(CommentList.RootFolderPath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(folderName));
			sPListItem.Update();
			sPFolder = sPListItem.Folder;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21804303u), ex);
			ULS.SendTraceTag(21804304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not create a new folder for comments. Exception = {0}", ex);
			throw;
		}
		ULS.SendTraceTag(21804305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully created a new folder for comments. Folder name: {0}", folderName);
		sPReliabilityMonitor.Success();
		return sPFolder;
	}

	private void EnsureCommentsList()
	{
		if (CommentList == null)
		{
			ULS.SendTraceTag(21377683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comment list doesn't exist. Creating a new list.");
			CreateList();
			Web.Lists.IncludeRootFolder = true;
			Web.Lists.SetListsStateAsDirty();
			m_commentList = Web.Lists.GetListByName("Comments.30017244-8B12-4607-9D41-89A859BD352D", bThrowException: true);
			return;
		}
		try
		{
			EnsureFields(CommentList);
			EnsureListIndices(CommentList);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22904923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to ensure list schema is up to date. Exception = {0}", ex);
		}
	}

	private SPList GetList()
	{
		Web.Lists.IncludeRootFolder = true;
		SPList sPList = Web.Lists.TryGetList("Comments.30017244-8B12-4607-9D41-89A859BD352D");
		if (sPList == null)
		{
			ULS.SendTraceTag(21377684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Comment list doesn't exist, returning null");
		}
		return sPList;
	}

	private static void EnsureFields(SPList list)
	{
		foreach (KeyValuePair<string, string> listField in ListFields)
		{
			if (SPListUtility.EnsureFieldAsXml(list.Fields, listField.Key, listField.Value))
			{
				ULS.SendTraceTag(22904924u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Added field with. Name {0}", listField.Key);
			}
		}
	}

	private static void EnsureListIndices(SPList list)
	{
		if (list.FieldIndexes.Count >= SPFieldIndexCollection.Capacity)
		{
			ULS.SendTraceTag(22904925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "List already has maximum number of indices.");
			return;
		}
		string[] indexFields = IndexFields;
		foreach (string text in indexFields)
		{
			if (!EnsureFieldIndexed(text, list))
			{
				ULS.SendTraceTag(22904926u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to index field {0}.", text);
			}
		}
		if (!EnsureFieldIndexed(SPBuiltInFieldId.Created, list))
		{
			ULS.SendTraceTag(22904927u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to index built in created field.");
		}
	}

	private void CreateList()
	{
		SPList list = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("CommentsList: SPCommentList.CreateList()", TaggingUtilities.ReserveTag(21804306u), TaggingUtilities.ReserveTag(21804307u), TaggingUtilities.ReserveTag(21804308u));
		try
		{
			using (new SPMonitoredScope("SPCommentList.CreateList()", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(35)))
			{
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Web.Site.ID);
						using SPWeb sPWeb = sPSite.OpenWeb(Web.ID);
						bool flag = SPKillSwitch.IsActivated(ListPropertiesInTemplateKillSwitchId, "8/27/2017", "ListTemplateWithSecurity");
						SPListTemplateType templateType = SPListTemplateType.GenericList;
						Guid uniqueID = sPWeb.Lists.Add("Comments.30017244-8B12-4607-9D41-89A859BD352D", "Comment List", null, LegacyListTemplate.LookupAssociatedFeatureId(ref templateType), (int)templateType, null, Schema.ListDefinition, null, SPListTemplate.QuickLaunchOptions.Off);
						list = sPWeb.Lists[uniqueID];
						list.BreakRoleInheritance(copyRoleAssignments: false);
						if (flag)
						{
							list.Hidden = true;
							list.ReadSecurity = 2;
							list.WriteSecurity = 4;
							list.NoCrawl = true;
							list.DisableGridEditing = true;
						}
						list.RequestAccessEnabled = false;
						if (flag)
						{
							list.Update();
						}
						if (SPKillSwitch.IsActivated(CreatedFieldIndexedInSchemaKillSwitchId, "08/27/2017", "CreatedFieldIndexedInSchema") && !EnsureFieldIndexed(SPBuiltInFieldId.Created, list))
						{
							ULS.SendTraceTag(22904928u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not set index in the created field.");
						}
						ULS.SendTraceTag(21804310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully created a comment list for the web.");
						monitor.Success();
					});
				}
				catch (Exception ex)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21804311u), ex);
					ULS.SendTraceTag(21804312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not create a new list for comments. Exception = {0}", ex);
					throw;
				}
			}
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static bool EnsureFieldIndexed(string fieldName, SPList list)
	{
		SPField field = list.Fields[fieldName];
		return EnsureFieldIndexed(field, list);
	}

	private static bool EnsureFieldIndexed(Guid fieldId, SPList list)
	{
		SPField field = list.Fields[fieldId];
		return EnsureFieldIndexed(field, list);
	}

	private static bool EnsureFieldIndexed(SPField field, SPList list)
	{
		if (field == null)
		{
			return false;
		}
		if (field.Indexed)
		{
			return true;
		}
		list.FieldIndexes.Add(field);
		return true;
	}

	private SPComment ListItemToSPComment(SPListItem commentedItem, SPListItem item, SPPrincipalInfo ownerInfo = null, SPListItem parentCommentItem = null)
	{
		bool isShareByEmailGuestUser = false;
		if ((UserType)item["OwnerType"] == UserType.External)
		{
			isShareByEmailGuestUser = true;
		}
		SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(commentedItem.Web, item["Owner"].ToString());
		SPPrincipalInfo sPPrincipalInfo = ((ownerInfo != null) ? ownerInfo : new SPPrincipalInfo(MatchType.AccountName, SPPrincipalType.User, sPFieldUserValue.LoginName, sPFieldUserValue.LookupId, sPFieldUserValue.Email, sPFieldUserValue.SipAddress, null, sPFieldUserValue.Title, sPFieldUserValue.Department, sPFieldUserValue.JobTitle, isShareByEmailGuestUser));
		if (!int.TryParse(item[SPBuiltInFieldId.ItemChildCount].ToString(), out var result))
		{
			ULS.SendTraceTag(21804313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid ReplyCount");
		}
		DateTime value = (DateTime)item[SPBuiltInFieldId.Created];
		DateTime value2 = (DateTime)item["LatestReplyDate"];
		int likeCount = ((isCommentLikesFeatureEnabled && item.Fields.ContainsFieldWithStaticName("LikeCount")) ? ((int)(item["LikeCount"] ?? ((object)0))) : 0);
		bool isLikedByUser = false;
		List<LikeData> list;
		try
		{
			list = ((isCommentLikesFeatureEnabled && item.Fields.ContainsFieldWithStaticName("LikedBy")) ? DeserializeLikeDataList(item["LikedBy"] as string) : null);
			if (list != null)
			{
				isLikedByUser = list.Select((LikeData x) => x.UserId).Contains(commentedItem.Web.CurrentUser.ID);
			}
		}
		catch
		{
			list = null;
		}
		SPComment parentComment = null;
		if (parentCommentItem != null)
		{
			parentComment = ListItemToSPComment(commentedItem, parentCommentItem);
		}
		SPCommentInformation sPCommentInformation = new SPCommentInformation();
		sPCommentInformation.Id = item.ID;
		sPCommentInformation.Text = (string)item["Text"];
		sPCommentInformation.OwnerInfo = sPPrincipalInfo;
		sPCommentInformation.ParentId = (int)item["ParentId"];
		sPCommentInformation.IsReply = (bool)item["IsReply"];
		sPCommentInformation.ReplyCount = result;
		sPCommentInformation.CreatedDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
		sPCommentInformation.LatestReplyDate = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
		sPCommentInformation.LikeCount = likeCount;
		sPCommentInformation.OwnerId = sPPrincipalInfo.PrincipalId;
		sPCommentInformation.LikedByData = list;
		sPCommentInformation.IsLikedByUser = isLikedByUser;
		sPCommentInformation.RecentReplyIds = DeserializeReplyIds((string)item["RecentReplyIds"]);
		sPCommentInformation.ParentComment = parentComment;
		SPCommentInformation commentInfo = sPCommentInformation;
		SPComment sPComment = new SPComment(commentedItem, commentInfo);
		sPComment.LikedByData = list;
		return sPComment;
	}

	private void SPCommentToListItem(SPComment comment, ref SPListItem item)
	{
		item["Text"] = comment.Text;
		SPUser byIDNoThrow = comment.CommentedItem.Web.SiteUsers.GetByIDNoThrow(comment.OwnerInfo.PrincipalId);
		item["Owner"] = byIDNoThrow;
		item["OwnerType"] = (int)GetUserType(byIDNoThrow);
		item["ListId"] = comment.CommentedItem.ParentList.ID;
		item["ItemId"] = comment.CommentedItem.ID;
		item["ItemGuid"] = comment.CommentedItem.UniqueId;
		item["ParentId"] = comment.ParentId;
		item["IsReply"] = comment.IsReply;
		item["RecentReplyIds"] = SerializeReplyIds(comment.RecentReplyIds);
		item["LatestReplyDate"] = comment.LatestReplyDate;
	}

	private UserType GetUserType(SPUser user)
	{
		UserType result = UserType.Internal;
		if (user.IsShareByEmailGuestUser)
		{
			result = UserType.External;
		}
		if (user.IsShareByLinkGuestUser)
		{
			result = UserType.Anonymous;
		}
		return result;
	}

	private static string SerializeReplyIds(IList<string> list)
	{
		if (list.Count > 5)
		{
			throw new InvalidOperationException("Invalid array length for recent replies.");
		}
		return string.Join(",", list);
	}

	private static List<string> DeserializeReplyIds(string str)
	{
		List<string> result = new List<string>();
		if (string.IsNullOrEmpty(str))
		{
			return result;
		}
		result = str.Split(',').ToList();
		if (result.Count > 5)
		{
			throw new InvalidOperationException("Invalid array length for recent replies.");
		}
		return result;
	}

	private static string SerializeLikeDataList(List<LikeData> listToSerialize)
	{
		if (listToSerialize == null)
		{
			return null;
		}
		return new JavaScriptSerializer().Serialize(listToSerialize);
	}

	private static List<LikeData> DeserializeLikeDataList(string stringToDeserialize)
	{
		if (!string.IsNullOrEmpty(stringToDeserialize))
		{
			return new JavaScriptSerializer().Deserialize<List<LikeData>>(stringToDeserialize);
		}
		return new List<LikeData>();
	}

	private LikedByQueryResult GetLikedByFromLikeDataList(List<LikeData> likedByData, LikedByQuery query)
	{
		LikedByQueryResult likedByQueryResult = new LikedByQueryResult();
		if (likedByData == null || !likedByData.Any())
		{
			return likedByQueryResult;
		}
		if (query.User != null)
		{
			int num = likedByData.FindIndex((LikeData likeData) => likeData.UserId == query.User.ID);
			likedByQueryResult.IsLikedByUser = num != -1;
		}
		int result = 0;
		if (!string.IsNullOrEmpty(query.SkipToken) && !int.TryParse(query.SkipToken, out result))
		{
			throw new InvalidOperationException("Invalid Skiptoken");
		}
		int val = query.RowLimit ?? 3;
		val = Math.Min(val, 200);
		List<LikeData> list = likedByData.Skip(result).Take(val).ToList();
		IDictionary<int, SPPrincipalInfo> usersDictionary = SPUserUtility.GetPrincipalInfoByIds(Web, list.Select((LikeData x) => x.UserId).ToList(), includeDeleted: true);
		List<SPLikeInformation> likesInfo = (from likeData in list
			where usersDictionary.ContainsKey(likeData.UserId)
			select new SPLikeInformation(usersDictionary[likeData.UserId], likeData.DateTime)).ToList();
		likedByQueryResult.LikesInfo = likesInfo;
		likedByQueryResult.TotalCount = likedByData.Count;
		int num2 = result + list.Count;
		likedByQueryResult.SkipToken = ((num2 >= likedByData.Count) ? null : num2.ToString());
		return likedByQueryResult;
	}

	private bool ToggleItemLike(SPListItem listItem, SPUser user, bool isLike)
	{
		if (!listItem.Fields.ContainsFieldWithStaticName("LikedBy"))
		{
			if (!isLike)
			{
				ULS.SendTraceTag(23875847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User unliked item with non-existant likedBy list");
				return false;
			}
			EnsureCommentsList();
		}
		bool result = (isLike ? AddUserToLikedBy(listItem, user) : RemoveUserFromLikedBy(listItem, user));
		ULS.SendTraceTag(23875848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, isLike ? "Successfully liked the item." : "Successfully unliked the item.");
		return result;
	}

	private bool AddUserToLikedBy(SPListItem item, SPUser userToAdd)
	{
		List<LikeData> list;
		try
		{
			list = DeserializeLikeDataList(item["LikedBy"] as string);
		}
		catch
		{
			ULS.SendTraceTag(24438679u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, starting fresh list");
			list = new List<LikeData>();
		}
		if (list.Select((LikeData likeInfo) => likeInfo.UserId).Contains(userToAdd.ID))
		{
			ULS.SendTraceTag(23875849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddUserToLikedBy(...) was called with a user who had already liked the item");
			return false;
		}
		LikeData item2 = new LikeData(userToAdd.ID, DateTime.UtcNow);
		list.Add(item2);
		string value = SerializeLikeDataList(list);
		item["LikedBy"] = value;
		item["LikeCount"] = list.Count;
		item.Update();
		return true;
	}

	private bool RemoveUserFromLikedBy(SPListItem item, SPUser userToRemove)
	{
		if (!item.Fields.ContainsFieldWithStaticName("LikedBy"))
		{
			ULS.SendTraceTag(23875850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveUserFromLikedBy(...) was called with a item with a non-existant LikedBy field");
			return false;
		}
		List<LikeData> list;
		try
		{
			list = DeserializeLikeDataList(item["LikedBy"] as string);
		}
		catch
		{
			ULS.SendTraceTag(24438680u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, returning false");
			return false;
		}
		int num = list.FindIndex((LikeData likeData) => likeData.UserId == userToRemove.ID);
		if (num == -1)
		{
			ULS.SendTraceTag(23875851u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveUserFromLikedBy(...) was called with a user who already did not like the item");
			return false;
		}
		list.RemoveAt(num);
		string value = SerializeLikeDataList(list);
		item["LikedBy"] = value;
		item["LikeCount"] = list.Count;
		item.Update();
		return true;
	}

	private List<string> GetRecentReplyIds(SPFolder parentFolder)
	{
		DateTime? latestReplyDate;
		return GetRecentReplyIds(parentFolder, out latestReplyDate);
	}

	private List<string> GetRecentReplyIds(SPFolder parentFolder, out DateTime? latestReplyDate)
	{
		if (parentFolder == null)
		{
			throw new ArgumentNullException("parentFolder");
		}
		latestReplyDate = null;
		List<string> list = new List<string>();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
		sPQuery.RowLimit = 5u;
		sPQuery.Folder = parentFolder;
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = CommentList.GetItems(sPQuery);
		foreach (SPListItem item in items)
		{
			if (!latestReplyDate.HasValue)
			{
				latestReplyDate = (DateTime)item[SPBuiltInFieldId.Created];
			}
			list.Add(item.ID.ToString());
		}
		return list;
	}

	private void UpdateParentDeleteReply(SPListItem parent, SPComment reply)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (reply == null)
		{
			throw new ArgumentNullException("reply");
		}
		if (parent.ID.ToString() != reply.ParentId)
		{
			throw new InvalidOperationException("Reply does not belong to the parent.");
		}
		bool flag = false;
		List<string> list = new List<string>();
		List<string> list2 = DeserializeReplyIds((string)parent["RecentReplyIds"]);
		DateTime? latestReplyDate = null;
		foreach (string item in list2)
		{
			if (item == reply.Id)
			{
				flag = true;
				list = GetRecentReplyIds(parent.Folder, out latestReplyDate);
			}
		}
		if (flag)
		{
			parent["RecentReplyIds"] = SerializeReplyIds(list);
			if (latestReplyDate.HasValue)
			{
				parent["LatestReplyDate"] = latestReplyDate.Value;
			}
			else
			{
				parent["LatestReplyDate"] = parent[SPBuiltInFieldId.Created];
			}
			parent.Update();
		}
	}

	private void UpdateParentAddReply(SPListItem parent, SPComment reply)
	{
		if (parent.ID.ToString() != reply.ParentId)
		{
			throw new InvalidOperationException("Reply does not belong to the parent.");
		}
		parent["RecentReplyIds"] = SerializeReplyIds(GetRecentReplyIds(parent.Folder));
		parent["LatestReplyDate"] = reply.CreatedDate;
		parent.Update();
	}

	private void UpdateCommentedItemRootAddReply(SPListItem commentedItemRoot)
	{
		try
		{
			commentedItemRoot["ReplyCount"] = ((commentedItemRoot["ReplyCount"] as int?) ?? 0) + 1;
			commentedItemRoot.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22904929u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootAddReply: Exception when updating root folder. {0}", ex);
		}
	}

	private void UpdateCommentedItemRootDeleteReply(SPListItem commentedItem)
	{
		try
		{
			SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(commentedItem, createIfMissing: false);
			if (commentedItemRootFolder == null)
			{
				ULS.SendTraceTag(22904930u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteReply: Commented item root folder was not found. Commented item unique Id = {0}", commentedItem.UniqueId);
				return;
			}
			int? num = commentedItemRootFolder["ReplyCount"] as int?;
			if (num.HasValue && num.Value > 0)
			{
				commentedItemRootFolder["ReplyCount"] = num.Value - 1;
				commentedItemRootFolder.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22904931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteReply: Exception when updating root folder. {0}", ex);
		}
	}

	private void UpdateCommentedItemRootDeleteComment(SPComment comment)
	{
		try
		{
			SPListItem commentedItemRootFolder = GetCommentedItemRootFolder(comment.CommentedItem, createIfMissing: false);
			if (commentedItemRootFolder == null)
			{
				ULS.SendTraceTag(22904960u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteComment: Commented item root folder was not found. Commented item unique Id = {0}", comment.CommentedItem.UniqueId);
				return;
			}
			int? num = commentedItemRootFolder["ReplyCount"] as int?;
			if (num.HasValue && num.Value > 0 && comment.ReplyCount > 0)
			{
				int num2 = num.Value - comment.ReplyCount;
				if (num2 < 0)
				{
					num2 = 0;
				}
				commentedItemRootFolder["ReplyCount"] = num2;
				commentedItemRootFolder.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22904961u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteComment: Exception when updating root folder. {0}", ex);
		}
	}

	private void EnsureElevatedWebAndSite()
	{
		if (WebAsSystem == null)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SiteAsSystem = new SPSite(Web.Site.ID);
				WebAsSystem = SiteAsSystem.OpenWeb(Web.ID);
				WebAsSystem.Lists.IncludeRootFolder = true;
			});
		}
	}

	private int GetCommentCount(SPListItem commentedItemRoot, bool includeReplies)
	{
		string s = (string)commentedItemRoot[SPBuiltInFieldId.FolderChildCount];
		int.TryParse(s, out var result);
		if (includeReplies && commentedItemRoot.Fields.GetFieldByInternalName("ReplyCount", bThrowException: false) != null)
		{
			int? num = commentedItemRoot["ReplyCount"] as int?;
			if (num.HasValue && num.Value > 0)
			{
				return result + num.Value;
			}
		}
		return result;
	}

	private SPListItem GetItemByIdDatesInUTC(int id)
	{
		return CommentList.GetItemById(id.ToString(CultureInfo.InvariantCulture), id, (string)null, cacheRowsetAndId: false, (string)null, bDatesInUtc: true, (bool?)true);
	}

	private static ActivityCreationAttributes RecordActivity(SPComment comment)
	{
		ActivityCreationAttributes result = null;
		if (SPKillSwitch.IsActivated(DisableRecordActivityKillSwitchId, "08/24/2017", "Disable record activity"))
		{
			ULS.SendTraceTag(24470727u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RecordActivity: Kill switch for skipping adding activity is activated");
			return result;
		}
		try
		{
			SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(comment.CommentedItem);
			SPActivityClient sPActivityClient = new SPActivityClient(null, SPActivityType.AddCommentOnItem);
			if (comment.IsReply)
			{
				sPActivityClient.Int0 = int.Parse(comment.ParentId, CultureInfo.InvariantCulture);
			}
			result = sPActivityAccessor.AddActivityReturnAttributes(sPActivityClient);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24470728u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RecordActivity: Unable to record activity. Exception = {0}", ex);
		}
		return result;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (WebAsSystem != null)
			{
				WebAsSystem.Dispose();
				WebAsSystem = null;
			}
			if (SiteAsSystem != null)
			{
				SiteAsSystem.Dispose();
				SiteAsSystem = null;
			}
		}
	}
}
