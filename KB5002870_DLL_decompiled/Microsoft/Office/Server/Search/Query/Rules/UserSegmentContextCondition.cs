using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserSegmentContextCondition : ContextCondition
{
	[DataMember]
	public Guid UserSegmentId { get; internal set; }

	internal override ContextConditionType Type => ContextConditionType.UserSegment;

	internal UserSegmentContextCondition(QueryRule parent, Guid id, Guid userSegmentId)
		: base(parent, id)
	{
		UserSegmentId = userSegmentId;
	}

	internal override ContextCondition Copy(QueryRule targetParent)
	{
		return new UserSegmentContextCondition(targetParent, Guid.NewGuid(), UserSegmentId);
	}

	internal override void Validate()
	{
	}

	public override string ToString()
	{
		return $"Context Condition: Type={Type}, Id={base.Id}, UserSegment={UserSegmentId}. ";
	}
}
