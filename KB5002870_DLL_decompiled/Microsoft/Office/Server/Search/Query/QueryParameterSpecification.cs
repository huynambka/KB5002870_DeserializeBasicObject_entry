using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryParameterSpecification
{
	[DataMember]
	internal List<string> _Parameters;

	[DataMember]
	public SearchObjectOwner Owner { get; private set; }

	public IEnumerable<string> Parameters => _Parameters;

	[DataMember]
	public DateTime LastModified { get; private set; }

	[DataMember]
	public bool IsDeleted { get; private set; }

	public QueryParameterSpecification(SearchObjectOwner owner, DateTime lastModified, bool isDeleted)
	{
		Owner = owner;
		_Parameters = new List<string>();
		LastModified = lastModified;
		IsDeleted = isDeleted;
	}
}
