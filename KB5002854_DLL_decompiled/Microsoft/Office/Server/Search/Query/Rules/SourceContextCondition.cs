using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SourceContextCondition : ContextCondition
{
	private Guid _sourceId;

	[DataMember]
	public Guid SourceId
	{
		get
		{
			return _sourceId;
		}
		internal set
		{
			_sourceId = value;
		}
	}

	internal override ContextConditionType Type => ContextConditionType.Source;

	internal SourceContextCondition(QueryRule parent, Guid id, Guid sourceId)
		: base(parent, id)
	{
		SourceId = sourceId;
	}

	internal override ContextCondition Copy(QueryRule targetParent)
	{
		return new SourceContextCondition(targetParent, Guid.NewGuid(), SourceId);
	}

	internal override void Validate()
	{
	}

	public override string ToString()
	{
		return $"Context Condition: Type={Type}, Id={base.Id}, SourceId={SourceId}. ";
	}
}
