using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("this class is deprecated")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialCommentManager : SocialDataManager
{
	internal bool AddCommentWebServiceDisabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("this method is deprecated")]
	public SocialCommentManager()
	{
	}

	[Obsolete("this method is deprecated")]
	public SocialCommentManager(SPServiceContext serviceContext)
	{
	}

	internal SocialCommentManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal SocialComment[] GetComments(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(DateTime startTime, DateTime endTime, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(DateTime startTime, DateTime endTime, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetCommentsForReplication(UserProfile owner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetCommentsForReplication(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DeletedSocialComment[] GetDeletedComments(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ReplicateLiveComment(SocialComment liveComment)
	{
	}

	internal void ReplicateDeletedComment(DeletedSocialComment deletedComment)
	{
	}

	internal void DeleteComment(long commentID, bool fRequireCredential)
	{
	}

	internal void DeleteComment(long commentID)
	{
	}

	internal void DeleteComment(Uri url, DateTime lastModifiedTime)
	{
	}

	internal DateTime UpdateComment(long commentID, string comment, bool isHighPriority)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DateTime UpdateComment(Uri url, DateTime lastModifiedTime, string comment, bool isHighPriority)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ExportComments(Stream stream)
	{
	}

	internal string[] GetUrls()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public int GetCount(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public int GetCount(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public int GetCount(UserProfile user, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetCountInternal(UserProfile user, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(UserProfile user, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(UserProfile user, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(UserProfile user, int maximumItemsToReturn, int startIndex, DateTime? fromDate, DateTime? toDate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(Uri url, UserProfile owner, DateTime? fromDate, DateTime? toDate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(Uri url, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(Uri url, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(Uri url, int maximumItemsToReturn, int startIndex, DateTime excludeItemsTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(Uri url, int maximumItemsToReturn, int startIndex, DateTime excludeItemsTime, bool needSecurityTrim)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment[] GetComments(UserProfile user, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialComment[] GetComments(UserProfile user, Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment AddComment(Uri url, string comment)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment AddComment(Uri url, string comment, bool isHighPriority)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialComment AddComment(Uri url, string comment, bool isHighPriority, string title)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
