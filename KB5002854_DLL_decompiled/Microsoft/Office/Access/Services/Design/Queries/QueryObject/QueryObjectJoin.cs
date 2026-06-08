using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectJoin : QueryObjectJoinTreeNode
{
	internal class JoinKeyPair
	{
		internal QueryObjectSource LeftSource { get; private set; }

		internal QueryObjectSource RightSource { get; private set; }

		internal string LeftProperty { get; private set; }

		internal string RightProperty { get; private set; }

		internal JoinKeyPair(QueryObjectSource leftSource, QueryObjectSource rightSource, string leftProperty, string rightProperty)
		{
			LeftSource = leftSource;
			RightSource = rightSource;
			LeftProperty = leftProperty;
			RightProperty = rightProperty;
		}
	}

	internal enum QueryObjectJoinType : byte
	{
		Inner,
		LeftOuter,
		RightOuter,
		FullOuter
	}

	private QueryObjectJoinTreeNode m_leftChild;

	private QueryObjectJoinTreeNode m_rightChild;

	private QueryObjectJoinType m_type;

	private List<JoinKeyPair> m_keys;

	internal QueryObjectJoinTreeNode LeftChild => m_leftChild;

	internal QueryObjectJoinTreeNode RightChild => m_rightChild;

	internal QueryObjectJoinType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	internal ICollection<JoinKeyPair> KeyPairs => m_keys;

	internal QueryObjectJoin(QueryObjectJoin parent, QueryObjectJoinTreeNode leftChild, QueryObjectJoinTreeNode rightChild, QueryObjectJoinType type, JoinKeyPair joinKeyPair)
		: base(parent)
	{
		m_leftChild = leftChild;
		m_rightChild = rightChild;
		m_keys = new List<JoinKeyPair>();
		m_keys.Add(joinKeyPair);
		m_type = type;
	}

	internal bool ContainsJoinKeyPair(QueryObjectSource leftSource, QueryObjectSource rightSource, string leftProperty, string rightProperty)
	{
		return m_keys.Contains(new JoinKeyPair(leftSource, rightSource, leftProperty, rightProperty));
	}

	internal JoinKeyPair GetKeyPairAt(int index)
	{
		return m_keys[index];
	}

	internal void AddJoinKeyPair(JoinKeyPair joinKeyPair)
	{
		m_keys.Add(joinKeyPair);
	}
}
