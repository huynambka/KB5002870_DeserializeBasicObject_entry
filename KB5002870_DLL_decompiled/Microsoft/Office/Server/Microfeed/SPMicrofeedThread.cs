using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialThread instead", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMicrofeedThread
{
	public bool CanFollowUp
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool CanHaveAttachments
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool CanLike
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool CanReply
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal MicroBlogEntity CurrentUser
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public List<SPMicrofeedDataLink> DataLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public long DefinitionId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string DefinitionName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string Identifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool Locked
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public List<MicroBlogEntity> MicrofeedEntities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public int OwnerIndex
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPMicrofeedPost RefReply
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPMicrofeedPost RefRoot
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool RenderPostAuthorImage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPMicrofeedPostCollection Replies
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public int ReplyCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal SPMicrofeedRetrievalOptions RetrievalOptions
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedPost RootPost
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool SmallImageSizePreferred
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPMicrofeedStatusCode Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal MicroBlogEntity ThreadOwner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int AddMicroBlogEntity(MicroBlogEntity mfEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int AddDataLink(SPMicrofeedDataLink mfDataLink)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread(SPMicrofeedRetrievalOptions retrievalOptions)
	{
	}

	internal SPMicrofeedThread(MicroBlogEntity mbThreadOwner)
	{
	}

	internal SPMicrofeedThread(MicroBlogEntity mbThreadOwner, MicroBlogEntity mbCurrentUser)
	{
	}

	public SPMicrofeedThread()
	{
	}

	public static SPMicrofeedThread ToServer(MicrofeedThread clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetAsDigest()
	{
	}

	internal void NewRootPost(SPMicrofeedPostOptions mfPostOptions)
	{
	}

	internal bool NewReferenceRootPost(SPMicrofeedPostOptions postOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool FetchRootPost(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier, bool forUpdate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetRootPost(SPMicrofeedPost rootPostItem)
	{
	}

	internal void SetThreadID(SPMicrofeedPost mbPost)
	{
	}

	internal void AddReply(SPMicrofeedPost mbReply)
	{
	}

	internal void NewReply(SPMicrofeedPostOptions mfPostOptions)
	{
	}

	internal void DeleteRefLikePostOnUnlike(string targetPostID)
	{
	}

	internal void DeletePost(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier)
	{
	}

	internal void LockThread(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier, Microsoft.Office.Server.Microfeed.SPMicrofeedLockOperation lockOp)
	{
	}

	internal MicroBlogEntityCollection GetLikers(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier, int nMax = 0)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedPost GetAndLikePostByID(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier, string userAccountName, Microsoft.Office.Server.Microfeed.SPMicrofeedLikeOperation likeOp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddUserToPeopleList(string userAccountName, bool bRetainModifiedTime, SPMicrofeedPost mbPost)
	{
	}

	internal void RemoveUserFromPeopleList(string userAccountName, bool bRetainModifiedTime, SPMicrofeedPost mbPost)
	{
	}

	internal SPMicrofeedPost GetPostByID(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void FetchReplies(int mbRepliesCount)
	{
	}

	internal static List<SPMicrofeedPost> FetchRootPostReplies(int mbRepliesCount, int rootPostId, SPMicrofeedRetrievalOptions retOptions, MicroBlogEntity threadOwner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ResolveUserEntities(SPServiceContext callerContext)
	{
	}

	internal void UpdateThreadsForReturnToClient(SPMicrofeedContentFormattingOption formattingOptions = SPMicrofeedContentFormattingOption.ReplaceTemplateVariablesWithPlaceHolders, bool useContentTemplateForRefs = true)
	{
	}

	public override bool Equals(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool Equals(SPMicrofeedThread p)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override int GetHashCode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator ==(SPMicrofeedThread a, SPMicrofeedThread b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator !=(SPMicrofeedThread a, SPMicrofeedThread b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
