using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPListWrapper : ISPFieldWrapperSource
{
	SPListTemplateType BaseTemplate { get; }

	SPBaseType BaseType { get; }

	IEnumerable<string> ContentTypeOrder { get; set; }

	IEnumerable<ISPContentTypeWrapper> ContentTypes { get; }

	bool ContentTypesEnabled { get; set; }

	DateTime Created { get; }

	ISPUserWrapper Creator { get; }

	SPChangeToken CurrentChangeToken { get; }

	string Description { get; set; }

	string ETag { get; }

	bool Hidden { get; set; }

	Guid Id { get; }

	string ImageUrl { get; }

	bool IsSystemList { get; }

	DateTime Modified { get; }

	ISPUserWrapper Modifier { get; }

	string PeekTitle { get; }

	Hashtable Properties { get; }

	string Title { get; set; }

	string Url { get; }

	ISPWebWrapper Web { get; }

	SPResourcePath WebRelativePath { get; }

	ISPContentTypeWrapper AddContentType(ISPContentTypeWrapper contentType);

	ISPListItemWrapper AddListItem(IEnumerable<KeyValuePair<string, object>> columnValues);

	void Delete();

	ISPContentTypeWrapper GetContentType(string id);

	ISPListItemWrapper GetListItem(Guid id);

	ISPListItemWrapper GetListItem(int id);

	PagedResult<ISPListItemWrapper> GetListItems(RESTfulQuery query);

	new void Update();
}
