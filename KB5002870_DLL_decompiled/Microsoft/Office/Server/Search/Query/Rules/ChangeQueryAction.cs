using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangeQueryAction : QueryAction
{
	[DataMember]
	internal QueryTransform _QueryTransform;

	internal override QueryActionType Type => QueryActionType.ChangeQuery;

	public QueryTransform QueryTransform
	{
		get
		{
			return _QueryTransform;
		}
		internal set
		{
			_QueryTransform = value;
			_QueryTransform.Parent = this;
		}
	}

	public bool EnableOnAllPages => (_EnableOnClickThroughOptions & QueryActionEnableOnClickThroughOptions.NextPage) == QueryActionEnableOnClickThroughOptions.NextPage;

	public bool EnableOnRefinement => (_EnableOnClickThroughOptions & QueryActionEnableOnClickThroughOptions.Refinement) == QueryActionEnableOnClickThroughOptions.Refinement;

	internal override QueryRule Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (_QueryTransform != null)
			{
				_QueryTransform.ParentRule = value;
			}
		}
	}

	internal ChangeQueryAction(QueryRule parent)
		: base(parent)
	{
		_QueryTransform = new QueryTransform(this);
		_EnableOnClickThroughOptions = QueryActionEnableOnClickThroughOptions.NextPage | QueryActionEnableOnClickThroughOptions.Refinement;
	}

	internal ChangeQueryAction(ChangeQueryAction source, QueryRule parent)
		: base(parent)
	{
		if (source._QueryTransform != null)
		{
			_QueryTransform = source._QueryTransform.Copy(this);
		}
	}

	internal override QueryAction Copy(QueryRule targetParent)
	{
		return new ChangeQueryAction(this, targetParent);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ChangeQueryAction: Id={0}", base.Id);
		if (_QueryTransform != null)
		{
			stringBuilder.AppendFormat(", QueryTransform: {0}", QueryTransform.ToString());
		}
		stringBuilder.Append(". ");
		return stringBuilder.ToString();
	}
}
