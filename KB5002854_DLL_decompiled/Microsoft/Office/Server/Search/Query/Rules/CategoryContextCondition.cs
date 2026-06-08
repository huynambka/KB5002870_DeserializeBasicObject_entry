using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CategoryContextCondition : ContextCondition
{
	[DataMember]
	public Guid TermId { get; private set; }

	[DataMember]
	public Guid TermSetId { get; private set; }

	[DataMember]
	public Guid TermStoreId { get; private set; }

	internal override ContextConditionType Type => ContextConditionType.Category;

	internal CategoryContextCondition(QueryRule parent, Guid id, Guid termId, Guid termSetId, Guid termStoreId)
		: base(parent, id)
	{
		TermId = termId;
		TermSetId = termSetId;
		TermStoreId = termStoreId;
	}

	internal override ContextCondition Copy(QueryRule targetParent)
	{
		return new CategoryContextCondition(targetParent, Guid.NewGuid(), TermId, TermSetId, TermStoreId);
	}

	internal override void Validate()
	{
	}

	public override string ToString()
	{
		return $"Context Condition: Type={Type}, Id={base.Id}, TermId={TermId}. ";
	}
}
