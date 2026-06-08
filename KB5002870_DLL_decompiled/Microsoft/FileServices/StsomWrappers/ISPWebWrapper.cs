using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPWebWrapper : IDisposable, ISPFieldWrapperSource
{
	IEnumerable<ISPContentTypeWrapper> AvailableContentTypes { get; }

	DateTime Created { get; }

	string Description { get; set; }

	Guid ID { get; }

	bool IncludeStorageMetrics { get; set; }

	IEnumerable<ISPListWrapper> Lists { get; }

	DateTime Modified { get; }

	string Name { get; set; }

	ISPWebWrapper ParentWeb { get; }

	ISPSiteWrapper Site { get; }

	int TemplateId { get; }

	string Title { get; set; }

	string Url { get; }

	IEnumerable<ISPWebWrapper> Webs { get; }

	int WebTemplateId { get; }

	ISPContentTypeWrapper AddContentType(ISPContentTypeWrapper parentContentType, string name);

	ISPListWrapper AddList(string title, string description, SPListTemplateType templateType);

	IEnumerable<ISPListWrapper> GetAllDocumentLibraries();

	ISPContentTypeWrapper GetContentType(string id);

	ISPListWrapper GetDefaultDocumentLibrary();

	ISPListWrapper GetList(Guid id);

	ISPListWrapper GetList(string url);

	ISPListWrapper GetListByTitle(string title);

	ISPListItemWrapper GetListItem(Guid uniqueId);

	ISPListItemWrapper GetListItem(string url);

	void CheckPermissions(SPBasePermissions permissionMask);

	new void Update();
}
