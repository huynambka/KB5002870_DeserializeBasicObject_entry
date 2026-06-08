using System;
using System.Collections.Generic;
using Microsoft.Office.Server.SocialData;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SocialRecentItems
{
	private Uri m_url;

	public SocialRecentItems(Uri uri)
	{
		m_url = uri;
	}

	internal object[] GetItems(int top)
	{
		List<object> list = new List<object>();
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTag[] tags = socialTagManager.GetTags(m_url, top);
		SocialCommentManager socialCommentManager = new SocialCommentManager();
		SocialComment[] comments = socialCommentManager.GetComments(m_url, top);
		SocialTag[] array = tags;
		foreach (SocialTag item in array)
		{
			list.Add(item);
		}
		SocialComment[] array2 = comments;
		foreach (SocialComment item2 in array2)
		{
			list.Add(item2);
		}
		list.Sort(CompareByLastModifiedTimeDescending);
		return list.ToArray();
	}

	private static int CompareByLastModifiedTimeDescending(object t1, object t2)
	{
		DateTime value = DateTime.Now;
		DateTime dateTime = DateTime.Now;
		SocialTag socialTag = null;
		SocialComment socialComment = null;
		if (t1 is SocialTag socialTag2)
		{
			value = socialTag2.LastModifiedTime;
		}
		else if (t1 is SocialComment socialComment2)
		{
			value = socialComment2.LastModifiedTime;
		}
		if (t2 is SocialTag socialTag3)
		{
			dateTime = socialTag3.LastModifiedTime;
		}
		else if (t2 is SocialComment socialComment3)
		{
			dateTime = socialComment3.LastModifiedTime;
		}
		return dateTime.CompareTo(value);
	}
}
