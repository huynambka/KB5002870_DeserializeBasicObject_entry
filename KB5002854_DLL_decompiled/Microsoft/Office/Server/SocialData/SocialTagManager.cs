using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("This class is deprecated")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialTagManager : SocialDataManager
{
	[Obsolete("This proeprty is obsolete")]
	public TaxonomySession TaxonomySession
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool UseLazyTermBinding
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SocialTagManager()
	{
	}

	public SocialTagManager(SPServiceContext serviceContext)
	{
	}

	internal SocialTagManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal Term GetTermForTermID(Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Term[] GetTermsForTermIDs(Guid[] termIDs)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void MergeTerms(Dictionary<Guid, Guid> mergedTermIDs)
	{
	}

	internal SocialTag[] GetTags(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(DateTime startTime, DateTime endTime, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(DateTime startTime, DateTime endTime, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag AddTag(Uri url, string keyword, string title, bool isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag AddTag(Uri url, Guid termID, string title, bool isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag AddTag(Uri url, Guid termID, string term, string title, bool isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag AddQuickTag(Microsoft.Office.Server.SocialData.QuickTag tag, Uri url, string title, CultureInfo culrure)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void DeleteTag(Uri url, string keyword)
	{
	}

	internal void DeleteTag(Uri url, Guid termID)
	{
	}

	internal Uri[] GetUrls(string keyword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Uri[] GetUrls(Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Uri[] GetUrls(string keyword, UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Uri[] GetUrls(Guid termID, UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialUrl[] GetAllUrls(string keyword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialUrl[] GetAllUrls(Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialUrl[] GetAllUrlsTaggedWith(Guid termID, DateTime? from)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialUrl[] GetAllUrlsTaggedWith(Guid termID, DateTime? from, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetAllUsers(Guid termID, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetAllUsers(Guid termID, Uri url, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetAllUsers(Guid termID, Uri url, int maximumItemsToReturn, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(Uri url, UserProfile owner, DateTime? fromDate, DateTime? toDate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(Uri url, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(Uri url, int maximumItemsToReturn, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTagsForReplication(UserProfile owner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTagsForReplication(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DeletedSocialTag[] GetDeletedTags(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ReplicateLiveTag(SocialTag liveTag)
	{
	}

	internal void ReplicateDeletedTag(DeletedSocialTag deletedTag)
	{
	}

	internal DateTime RefreshTagClouds(DateTime lastRunTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(Term[] terms, int maximumItemsToReturn, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ExportTags(Stream stream)
	{
	}

	[Obsolete("This method is deprecated")]
	public SocialTag AddTag(Uri url, Term term)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	public SocialTag AddTag(Uri url, Term term, string title)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	public SocialTag AddTag(Uri url, Term term, string title, bool isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag AddTag(Uri url, Term term, string title, UserProfile owner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public void DeleteTag(Uri url, Term term)
	{
	}

	internal void DeleteTag(UserProfile owner, Uri url, Term term)
	{
	}

	internal void DeleteTag(UserProfile owner, Uri url, Guid termId)
	{
	}

	[Obsolete("this method is deprecated")]
	public void DeleteTags()
	{
	}

	[Obsolete("this method is deprecated")]
	public void DeleteTags(Uri url)
	{
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(UserProfile user, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public SocialTerm[] GetTerms(UserProfile user, int maximumItemsToReturn, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(Uri url, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetTerms(Uri url, int maximumItemsToReturn, SocialItemPrivacy socialItemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetAllTerms()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetAllTerms(int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTerm[] GetAllTerms(Uri urlFolder, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public int GetCount(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetCountInternal(UserProfile user, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTag[] GetTags(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTag[] GetTags(UserProfile user, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is deprecated")]
	public SocialTag[] GetTags(UserProfile user, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(UserProfile user, int maximumItemsToReturn, int startIndex, bool includePrivate, DateTime? fromDate, DateTime? toDate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialTag[] GetTags(UserProfile user, int maximumItemsToReturn, int startIndex, bool includePrivate, DateTime? fromDate, DateTime? toDate, Guid? termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public SocialTag[] GetTags(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public Uri[] GetUrls(Term term)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public Uri[] GetUrls(Term term, UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("this method is obsolete")]
	public SocialUrl[] GetAllUrls(Term term)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DateTime UpdateTag(Uri url, Guid termID, string title, bool isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DateTime SetUsersForRecrawl(DateTime lastSetRecrawlTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
