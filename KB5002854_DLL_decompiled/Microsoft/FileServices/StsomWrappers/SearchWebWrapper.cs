using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SearchWebWrapper : ISPWebWrapper, IDisposable, ISPFieldWrapperSource
{
	public IEnumerable<ISPContentTypeWrapper> AvailableContentTypes
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public DateTime Created { get; private set; }

	public string Description { get; set; }

	public IEnumerable<ISPFieldWrapper> Fields
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Guid ID { get; private set; }

	public bool IncludeStorageMetrics
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public IEnumerable<ISPListWrapper> Lists
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public DateTime Modified { get; private set; }

	public string Name { get; set; }

	public ISPWebWrapper ParentWeb => null;

	public ISPSiteWrapper Site
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int TemplateId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Title { get; set; }

	public string Url { get; private set; }

	public IEnumerable<ISPWebWrapper> Webs
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int WebTemplateId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SearchWebWrapper()
	{
	}

	public SearchWebWrapper(DataRow searchResult)
	{
		Created = SearchHelper.GetDateTimeValue(searchResult, "Created");
		Description = SearchHelper.GetStringValue(searchResult, "Description");
		ID = SearchHelper.GetGuidValue(searchResult, "WebId");
		Modified = SearchHelper.GetDateTimeValue(searchResult, "LastModifiedTime");
		Title = SearchHelper.GetStringValue(searchResult, "SiteTitle");
		Url = SearchHelper.GetUrlValue(searchResult, "Path", requiresEncode: true);
		Name = FileServiceHelper.GetDecodedLastSegment(Url);
	}

	public void Dispose()
	{
	}

	public ISPContentTypeWrapper AddContentType(ISPContentTypeWrapper parentContentType, string name)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper AddField(ISPFieldWrapper field)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper AddField(string name, SPFieldType type, bool isRequired)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper AddLookupField(string name, Guid lookupListId, bool isRequired)
	{
		throw new NotImplementedException();
	}

	public ISPListWrapper AddList(string title, string description, SPListTemplateType templateType)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ISPListWrapper> GetAllDocumentLibraries()
	{
		throw new NotImplementedException();
	}

	public ISPContentTypeWrapper GetContentType(string id)
	{
		throw new NotImplementedException();
	}

	public ISPListWrapper GetDefaultDocumentLibrary()
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper GetAvailableField(Guid id)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper GetAvailableField(string name)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper GetField(Guid id)
	{
		throw new NotImplementedException();
	}

	public ISPFieldWrapper GetField(string name)
	{
		throw new NotImplementedException();
	}

	public ISPListWrapper GetList(Guid id)
	{
		throw new NotImplementedException();
	}

	public ISPListWrapper GetList(string url)
	{
		throw new NotImplementedException();
	}

	public ISPListWrapper GetListByTitle(string title)
	{
		throw new NotImplementedException();
	}

	public ISPListItemWrapper GetListItem(string url)
	{
		throw new NotImplementedException();
	}

	public ISPListItemWrapper GetListItem(Guid uniqueId)
	{
		throw new NotImplementedException();
	}

	public void CheckPermissions(SPBasePermissions permissionMask)
	{
	}

	public void Update()
	{
		throw new NotImplementedException();
	}
}
