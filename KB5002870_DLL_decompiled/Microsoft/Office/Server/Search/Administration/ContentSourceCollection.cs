using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ContentSourceCollection : IEnumerable<ContentSource>, IEnumerable
{
	private const int webCS = 0;

	private const int wssCS = 1;

	private const int lotusCS = 2;

	private const int fileCS = 3;

	private const int exchangeCS = 4;

	private const int customCS = 5;

	private const int o12BdcCs = 6;

	private const int customConnectorCS = 8;

	private const int bdcCS = 9;

	private const int topicPagesCS = 10;

	private List<ContentSource> contentSources;

	private Content parent;

	private string tag;

	public static int Capacity => 500;

	public int Count => contentSources.Count;

	public Content Parent => parent;

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			DataVerification.ThrowIfInvalidString(value, "Tag", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 1024);
			tag = value;
		}
	}

	public ContentSource this[string name]
	{
		get
		{
			foreach (ContentSource contentSource in contentSources)
			{
				if (string.Compare(contentSource.Name, name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return contentSource;
				}
			}
			ULS.SendTraceTag(1684812914u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentSource {0} not found.", name);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { name }));
		}
	}

	public ContentSource this[int id]
	{
		get
		{
			foreach (ContentSource contentSource in contentSources)
			{
				if (contentSource.Id == id)
				{
					return contentSource;
				}
			}
			ULS.SendTraceTag(1684812915u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentSource {0} not found.", id);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { id }));
		}
	}

	internal ContentSourceCollection(Content parent)
	{
		contentSources = new List<ContentSource>();
		this.parent = parent;
		tag = string.Empty;
		SearchObjectAccessChecker.CheckParentFarmRights(this.parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		ContentSourcesInternal contentSourcesInternal = Parent.SearchApplication.SearchApi.GetContentSources();
		ContentSourceInternal[] contentSourcesInternal2 = contentSourcesInternal.contentSourcesInternal;
		tag = contentSourcesInternal.metadata;
		StartAddressCollection.ClearExistingStartAddresses();
		if (contentSourcesInternal2.Length > Capacity)
		{
			ULS.SendTraceTag(1684812911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source collection capacity reached.");
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CollectionTooBig), new object[1] { Capacity }));
		}
		ContentSourceInternal[] array = contentSourcesInternal2;
		foreach (ContentSourceInternal contentSourceInternal in array)
		{
			ContentSource item;
			switch (contentSourceInternal.type)
			{
			case 0:
				item = new WebContentSource(this, contentSourceInternal);
				break;
			case 1:
				item = new SharePointContentSource(this, contentSourceInternal);
				break;
			case 2:
				item = new LotusNotesContentSource(this, contentSourceInternal);
				break;
			case 3:
				item = new FileShareContentSource(this, contentSourceInternal);
				break;
			case 4:
				item = new ExchangePublicFolderContentSource(this, contentSourceInternal);
				break;
			case 5:
				item = new CustomContentSource(this, contentSourceInternal);
				break;
			case 6:
				item = new O12BusinessDataContentSource(this, contentSourceInternal);
				break;
			case 9:
				item = new BusinessDataContentSource(this, contentSourceInternal);
				break;
			case 8:
				item = new CustomConnectorContentSource(this, contentSourceInternal);
				break;
			default:
				continue;
			}
			contentSources.Add(item);
		}
	}

	internal void Remove(ContentSource contentSource)
	{
		Parent.SearchApplication.SearchApi.RemoveContentSource(contentSource.Id);
		contentSources.Remove(contentSource);
	}

	IEnumerator<ContentSource> IEnumerable<ContentSource>.GetEnumerator()
	{
		return contentSources.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return contentSources.GetEnumerator();
	}

	public ContentSource Create(Type type, SharePointCrawlBehavior wssCrawlStyle, string name)
	{
		if (contentSources.Count >= Capacity)
		{
			ULS.SendTraceTag(1684812912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content source collection capacity reached.");
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CollectionTooBig), new object[1] { Capacity }));
		}
		DataVerification.ThrowIfNull(type, "type");
		DataVerification.ThrowIfInvalidString(name, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 255);
		if (Exists(name))
		{
			ULS.SendTraceTag(1684812913u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content source name '{0}' already exists.", name);
			throw new ArgumentException("name", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { name }));
		}
		ContentSource contentSource;
		int type2;
		if (type == typeof(WebContentSource))
		{
			contentSource = new WebContentSource(this, name);
			type2 = 0;
		}
		else if (type == typeof(SharePointContentSource))
		{
			contentSource = new SharePointContentSource(this, wssCrawlStyle, name);
			type2 = 1;
		}
		else if (type == typeof(LotusNotesContentSource))
		{
			contentSource = new LotusNotesContentSource(this, name);
			type2 = 2;
		}
		else if (type == typeof(FileShareContentSource))
		{
			contentSource = new FileShareContentSource(this, name);
			type2 = 3;
		}
		else if (type == typeof(ExchangePublicFolderContentSource))
		{
			contentSource = new ExchangePublicFolderContentSource(this, name);
			type2 = 4;
		}
		else if (type == typeof(CustomContentSource))
		{
			contentSource = new CustomContentSource(this, name);
			type2 = 5;
		}
		else if (type == typeof(BusinessDataContentSource))
		{
			contentSource = new BusinessDataContentSource(this, name);
			type2 = 9;
		}
		else
		{
			if (!(type == typeof(CustomConnectorContentSource)))
			{
				throw new ArgumentException("type", string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.UnknownContentSourceType), new object[1] { type.ToString() }));
			}
			contentSource = new CustomConnectorContentSource(this, name);
			type2 = 8;
		}
		int id = Parent.SearchApplication.SearchApi.AddContentSource(type2, wssCrawlStyle, name);
		contentSource.SetId(id);
		contentSources.Add(contentSource);
		return contentSource;
	}

	public ContentSource Create(Type type, string name)
	{
		return Create(type, SharePointCrawlBehavior.CrawlVirtualServers, name);
	}

	public bool Exists(string name)
	{
		return contentSources.Exists((ContentSource current) => 0 == string.Compare(current.Name, name, StringComparison.InvariantCultureIgnoreCase));
	}

	public bool Exists(int id)
	{
		return contentSources.Exists((ContentSource current) => current.Id == id);
	}

	public void Update()
	{
		Parent.SearchApplication.SearchApi.SetContentSourcesMetadata(tag);
	}
}
