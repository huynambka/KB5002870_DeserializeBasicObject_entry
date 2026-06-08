using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMicrofeedStore : IDisposable
{
	internal class ElevationContext : IDisposable
	{
		public ElevationContext(Microsoft.Office.Server.Microfeed.SPMicrofeedStore store, bool elevate)
		{
		}

		public void Dispose()
		{
		}
	}

	internal enum SPMicrofeedStoreOperationType
	{
		Create = 0,
		Delete = 2,
		Read = 3,
		Update = 1
	}

	internal const string FieldTitle = "Title";

	internal const string SpsContentTypeId = "ContentTypeId";

	internal const string SpsContentTypeValueForFeedFolders = "0x0120";

	internal const string SpsMicroblogContentId_Post = "0x01FD4FB0210AB50249908EAA47E6BD3CFE8B";

	internal const string SpsMicroblogContentId_Ref = "0x01FDEEA0DA0A1DAF47EBBBB48143A3893553";

	internal const string SpsMicroblogContentId_Reply = "0x01FD59A0DF25F1E14AB882D2C87D4874CF84";

	internal Microsoft.Office.Server.UserProfiles.SPSocialWebCache WebCache
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedStoreContextWrapper GetWrapper()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IDisposable ForceElevationContext(bool elevate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsTargetLocal(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier, bool doNotAutoElevate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsAuxiliaryItem(Microsoft.Office.Server.Microfeed.SPMicrofeedData data)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedStore()
	{
	}

	internal SPMicrofeedStore(bool isTrusted)
	{
	}

	public static SPSocialFeedManager GetSocialFeedManagerForUser(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddData(string name, byte[] data)
	{
	}

	public void AddDataAsStream(string name, Stream data)
	{
	}

	public static byte[] GetData(string name)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedData GetItem(string storeIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedData GetItem(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier, bool forUpdate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedData NewItem(string storeIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedData NewItem(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPList GetPublishedList(string webUrl, SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPList GetPublishedList(string webUrl, bool elevated)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CanUserAccessStore(string webUrl, SPBasePermissions permissions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedDataCollection Query(string storeIdentifier, Microsoft.Office.Server.Microfeed.SPMicrofeedDataQuery query)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedDataCollection Query(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier, Microsoft.Office.Server.Microfeed.SPMicrofeedDataQuery query, bool appOnly = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool HandleUpdate(Microsoft.Office.Server.Microfeed.SPMicrofeedData postData, bool systemUpdate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CreateSystemPostIfItDoesNotExist(Guid webId, Guid siteId, out int itemId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CreateFoldersIfTheyDoNotExist(Microsoft.Office.Server.Microfeed.SPMicrofeedData data)
	{
	}

	public static SPListItemCollection QueryForPrivateFolderItems(SPList microfeedList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool UpdatePrivateFolderPermissions(SPWeb web, SPListItem privateFolder)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool HandleDelete(Microsoft.Office.Server.Microfeed.SPMicrofeedData data)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AttachTo(Microsoft.Office.Server.Microfeed.SPMicrofeedData data, string name, byte[] bytes)
	{
	}

	public void ExecutePendingOperations()
	{
	}

	internal static string ContentTypeIDFromMicroBlogType(MicroBlogType itemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPListItem EnsureListItem(Microsoft.Office.Server.Microfeed.SPMicrofeedData data, bool updateData, bool updateList, SPMicrofeedStoreOperationType opType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void IncrementUnreadAtMentionCount(string accountName)
	{
	}

	internal static void IncrementUnreadAtMentionCountForAccountName(string accountName)
	{
	}

	internal static void IncrementUnreadAtMentionCount(UserProfile profile, SPWeb web = null)
	{
	}

	internal void SetPostLikeStatus(string accountName, string postId, bool like)
	{
	}

	internal static void SetPostLikeStatus(UserProfile profile, string postId, bool like, SPWeb web = null)
	{
	}

	internal string GetSocialProperties(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetSocialProperties(UserProfile profile, SPWeb web = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Dispose()
	{
	}
}
