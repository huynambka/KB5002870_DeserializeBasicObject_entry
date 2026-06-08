using System;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("This class is deprecated")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialTag : SocialData
{
	internal string InputTermLabel
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("this method is deprecated")]
	public bool IsPrivate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("this method is deprecated")]
	public new SocialTagManager Manager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("this method is deprecated")]
	public Term Term
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid TermID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SocialTag(SocialTagManager manager, UserProfile owner, Uri url, DateTime lastModifiedTime, Term term, string title, bool isPrivate)
	{
	}

	internal SocialTag(SocialTagManager manager, UserProfile owner, Uri url, DateTime lastModifiedTime, Term term, string title)
	{
	}

	internal SocialTag(SocialTagManager manager, UserProfile owner, Uri url, DateTime lastModifiedTime, Guid termID, string inputTermLabel, string title, bool isPrivate)
	{
	}

	protected override void DeleteData()
	{
	}

	internal static int CompareByTermAscending(SocialTag t1, SocialTag t2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int CompareByTermDescending(SocialTag t1, SocialTag t2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public void Update()
	{
	}
}
