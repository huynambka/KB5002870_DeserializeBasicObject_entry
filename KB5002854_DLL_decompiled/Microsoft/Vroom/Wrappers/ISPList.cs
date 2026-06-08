using System;
using System.Collections.Generic;
using System.Web.OData.Query;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPList
{
	string BaseTemplate { get; }

	bool ContentTypesEnabled { get; }

	DateTimeOffset? Created { get; }

	ISPUser Creator { get; }

	string Description { get; }

	string ETag { get; }

	bool Hidden { get; }

	Guid Id { get; }

	bool IsSystemList { get; }

	bool IsPersonalSite { get; }

	DateTimeOffset? Modified { get; }

	DateTimeOffset? LastItemModifiedDate { get; }

	ISPUser Modifier { get; }

	string PeekTitle { get; }

	ISPFolder RootFolder { get; }

	Guid RootFolderUniqueId { get; }

	string Title { get; }

	string Url { get; }

	ISPWeb Web { get; set; }

	bool DoesUserHavePermissions(SPBasePermissions permissions);

	ISPListItem GetItem(ISPQuery query);

	IEnumerable<ISPListItem> GetItems(ISPQuery query, ODataQueryOptions queryOptions);
}
