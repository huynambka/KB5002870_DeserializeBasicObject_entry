using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CrawlMappingCollection : IEnumerable<CrawlMapping>, IEnumerable
{
	private List<CrawlMapping> crawlMappings;

	private Content parent;

	public int Count => crawlMappings.Count;

	public Content Parent => parent;

	public CrawlMapping this[Uri source]
	{
		get
		{
			DataVerification.ThrowIfNull(source, "source");
			foreach (CrawlMapping crawlMapping in crawlMappings)
			{
				if (crawlMapping.Source == source)
				{
					return crawlMapping;
				}
			}
			ULS.SendTraceTag(1684812916u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentSource {0} not found.", source.ToString());
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { source.ToString() }));
		}
	}

	public CrawlMapping this[int index] => crawlMappings[index];

	internal CrawlMappingCollection(Content parent)
	{
		crawlMappings = new List<CrawlMapping>();
		this.parent = parent;
		SearchObjectAccessChecker.CheckParentFarmRights(this.parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		CrawlMappingInternal[] array = Parent.SearchApplication.SearchApi.GetCrawlMappings();
		CrawlMappingInternal[] array2 = array;
		foreach (CrawlMappingInternal crawlMappingInternal in array2)
		{
			crawlMappings.Add(new CrawlMapping(this, crawlMappingInternal.source, crawlMappingInternal.target));
		}
	}

	internal void Remove(CrawlMapping mapping)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		string source = (mapping.Source.IsFile ? mapping.Source.LocalPath : mapping.Source.ToString().TrimEnd('/'));
		Parent.SearchApplication.SearchApi.RemoveCrawlMapping(source);
		crawlMappings.Remove(mapping);
	}

	IEnumerator<CrawlMapping> IEnumerable<CrawlMapping>.GetEnumerator()
	{
		return crawlMappings.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return crawlMappings.GetEnumerator();
	}

	public CrawlMapping Create(Uri source, Uri target)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		DataVerification.ThrowIfNull(source, "source");
		DataVerification.ThrowIfNull(target, "target");
		Uri result = null;
		string text = source.ToString().TrimEnd('/');
		if (!Uri.TryCreate(text, UriKind.Absolute, out result))
		{
			throw new UriFormatException(text);
		}
		string text2 = target.ToString().TrimEnd('/');
		if (!Uri.TryCreate(text2, UriKind.Absolute, out result))
		{
			throw new UriFormatException(text2);
		}
		if (text.Length >= 2048)
		{
			throw new ArgumentException("source", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.UrlTooLongExceptionMessage), new object[1] { text }));
		}
		if (text2.Length >= 2048)
		{
			throw new ArgumentException("target", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.UrlTooLongExceptionMessage), new object[1] { text2 }));
		}
		try
		{
			Parent.SearchApplication.SearchApi.AddCrawlMapping(text, text2);
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode == -2147218174)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { source.ToString() }));
			}
			throw;
		}
		CrawlMapping crawlMapping = new CrawlMapping(this, text, text2);
		crawlMappings.Add(crawlMapping);
		return crawlMapping;
	}

	public bool Exists(Uri source)
	{
		return crawlMappings.Exists((CrawlMapping current) => source == current.Source);
	}
}
