using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AuthorityPageCollection : IEnumerable<AuthorityPage>, IEnumerable
{
	private Dictionary<Uri, AuthorityPage> authorityPages;

	internal RankingManager parent;

	public int Count => authorityPages.Count;

	public AuthorityPage this[int index]
	{
		get
		{
			int num = 0;
			foreach (AuthorityPage value in authorityPages.Values)
			{
				if (num == index)
				{
					return value;
				}
				num++;
			}
			throw new IndexOutOfRangeException(num.ToString());
		}
	}

	public AuthorityPage this[Uri url]
	{
		get
		{
			AuthorityPage authorityPage = Find(url);
			if (authorityPage != null)
			{
				return authorityPage;
			}
			ULS.SendTraceTag(1684878136u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "AuthorityPage not found: {0}", "<PII url>");
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { url.ToString() });
			throw new KeyNotFoundException(message);
		}
	}

	internal AuthorityPageCollection(RankingManager parent)
	{
		authorityPages = new Dictionary<Uri, AuthorityPage>();
		this.parent = parent;
		RefreshAuthorityPagesList();
	}

	private static string NormalizeDisplayUrl(Uri url)
	{
		return url.AbsoluteUri;
	}

	internal void Remove(AuthorityPage authorityPage)
	{
		parent.DeleteAuthorityPage(authorityPage.Url.OriginalString);
		authorityPages.Remove(authorityPage.Url);
	}

	private AuthorityPage Find(Uri url)
	{
		AuthorityPage value = null;
		if (authorityPages.TryGetValue(url, out value))
		{
			return value;
		}
		return null;
	}

	private void RefreshAuthorityPagesList()
	{
		List<AuthorityPage> list = parent.GetAuthorityPages();
		Dictionary<Uri, AuthorityPage> dictionary = new Dictionary<Uri, AuthorityPage>();
		foreach (AuthorityPage item in list)
		{
			item.parent = this;
			AuthorityPage authorityPage = Find(item.Url);
			if (authorityPage != null)
			{
				authorityPage.UpdateInternal(item.Level, item.Status);
				dictionary[authorityPage.Url] = authorityPage;
			}
			else
			{
				dictionary[item.Url] = item;
			}
		}
		authorityPages = dictionary;
	}

	IEnumerator<AuthorityPage> IEnumerable<AuthorityPage>.GetEnumerator()
	{
		return authorityPages.Values.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return authorityPages.Values.GetEnumerator();
	}

	public AuthorityPage Create(Uri url, float level)
	{
		string text = NormalizeDisplayUrl(url);
		int level2 = (int)Math.Floor(level * 100f + 0.5f);
		parent.AddAuthorityPage(text, level2);
		AuthorityPage authorityPage = new AuthorityPage(this, text, level);
		authorityPages.Add(authorityPage.Url, authorityPage);
		return authorityPage;
	}

	public bool UpdateUrl(AuthorityPage oldPage, Uri newUri)
	{
		if (oldPage == null || newUri == null)
		{
			return false;
		}
		string text = NormalizeDisplayUrl(newUri);
		if (Find(newUri) != null)
		{
			parent.DeleteAuthorityPage(text);
		}
		parent.UpdateAuthorityPageUrl(NormalizeDisplayUrl(oldPage.Url), text);
		return true;
	}

	public void Refresh()
	{
		RefreshAuthorityPagesList();
	}
}
