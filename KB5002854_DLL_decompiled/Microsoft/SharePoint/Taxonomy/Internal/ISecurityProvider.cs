using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal interface ISecurityProvider
{
	TaxonomyRights GetTaxonomyRights(SPAcl<TaxonomyRights> acl);

	void DeserializePermission(IDataReader dataReader, SPAcl<TaxonomyRights> acl, List<Guid> siteCollectionIds, SharedUrlStringCollection siteCollectionUrls);

	void DeserializePermissions(IDataReader dataReader, SPAcl<TaxonomyRights> acl);

	SPAce<TaxonomyRights> AddPermission(SPAcl<TaxonomyRights> acl, string principalName, TaxonomyRights grantedPermissions);

	void AddPermissions(SPAcl<TaxonomyRights> acl, ICollection<KeyValuePair<string, TaxonomyRights>> permissions);

	void SetPermissions(string principalName, TaxonomyRights rights, bool doAppend, SPAcl<TaxonomyRights> acl);
}
