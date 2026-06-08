using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser.Aggregation;

public sealed class GroupByPropertyNode
{
	private IList<GroupByPropertyNode> childTransformations = new List<GroupByPropertyNode>();

	private IEdmTypeReference typeReference;

	public string Name { get; private set; }

	public SingleValueNode Expression { get; private set; }

	public IEdmTypeReference TypeReference
	{
		get
		{
			if (Expression == null)
			{
				return null;
			}
			return typeReference;
		}
	}

	public IList<GroupByPropertyNode> ChildTransformations
	{
		get
		{
			return childTransformations;
		}
		set
		{
			childTransformations = value;
		}
	}

	public GroupByPropertyNode(string name, SingleValueNode expression)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		Name = name;
		Expression = expression;
	}

	public GroupByPropertyNode(string name, SingleValueNode expression, IEdmTypeReference type)
		: this(name, expression)
	{
		typeReference = type;
	}
}
