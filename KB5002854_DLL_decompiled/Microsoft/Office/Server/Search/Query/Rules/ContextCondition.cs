using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ContextCondition
{
	internal QueryRule Parent { get; set; }

	[DataMember]
	public Guid Id { get; internal set; }

	internal abstract ContextConditionType Type { get; }

	protected ContextCondition(QueryRule parent, Guid id)
	{
		Parent = parent;
		Id = id;
	}

	internal abstract ContextCondition Copy(QueryRule targetParent);

	internal abstract void Validate();
}
