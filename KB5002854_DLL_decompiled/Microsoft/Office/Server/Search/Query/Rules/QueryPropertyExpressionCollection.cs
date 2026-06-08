using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(QueryPropertyExpression))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryPropertyExpressionCollection : OrderedCollectionBase<QueryPropertyExpression>
{
	private QueryTransform parent;

	internal QueryTransform Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
			using IEnumerator<QueryPropertyExpression> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				QueryPropertyExpression current = enumerator.Current;
				current.Parent = value;
			}
		}
	}

	public override bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	internal QueryPropertyExpressionCollection(QueryTransform parent)
		: base(int.MaxValue)
	{
		this.parent = parent;
	}

	internal QueryPropertyExpressionCollection Copy(QueryTransform targetParent)
	{
		QueryPropertyExpressionCollection queryPropertyExpressionCollection = new QueryPropertyExpressionCollection(targetParent);
		using IEnumerator<QueryPropertyExpression> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			QueryPropertyExpression current = enumerator.Current;
			queryPropertyExpressionCollection.Add(current.Copy(targetParent));
		}
		return queryPropertyExpressionCollection;
	}

	protected override void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange();
		}
	}

	protected override void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}
}
