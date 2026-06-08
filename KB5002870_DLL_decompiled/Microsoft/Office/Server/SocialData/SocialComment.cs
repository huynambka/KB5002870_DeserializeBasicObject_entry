using System;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("This class is deprecated")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialComment : SocialData
{
	[Obsolete("this property is deprecated")]
	public string Comment
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long CommentID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("this property is deprecated")]
	public bool IsHighPriority
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	[Obsolete("this property is deprecated")]
	public new SocialCommentManager Manager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SocialComment(SocialCommentManager manager, long commentID, UserProfile owner, Uri url, DateTime lastModifiedTime, string comment, bool isHighPriority, string title)
	{
	}

	protected override void DeleteData()
	{
	}

	[Obsolete("this method is deprecated")]
	public void Update()
	{
	}
}
