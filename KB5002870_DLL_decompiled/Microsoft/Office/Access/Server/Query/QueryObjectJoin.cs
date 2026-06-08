using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectJoin : QueryObjectElement
{
	internal class JoinKeyPair : IEquatable<JoinKeyPair>
	{
		internal QueryObjectSourceField LeftProperty { get; private set; }

		internal QueryObjectSourceField RightProperty { get; private set; }

		internal JoinKeyPair(QueryObjectSourceField leftProperty, QueryObjectSourceField rightProperty)
		{
			LeftProperty = leftProperty;
			RightProperty = rightProperty;
		}

		public bool Equals(JoinKeyPair other)
		{
			if (LeftProperty == other.LeftProperty)
			{
				return RightProperty == other.RightProperty;
			}
			return false;
		}
	}

	private const int DefaultJoinKeyListSize = 3;

	private QueryObjectSource m_leftSource;

	private QueryObjectSource m_rightSource;

	private QueryObjectJoinType m_type;

	private List<JoinKeyPair> m_keys;

	internal QueryObjectSource Left => m_leftSource;

	internal QueryObjectSource Right => m_rightSource;

	internal QueryObjectJoinType Type => m_type;

	internal ICollection<JoinKeyPair> KeyPairs => m_keys;

	internal QueryObjectJoin(QueryObjectSourceField leftProperty, QueryObjectSourceField rightProperty, QueryObjectJoinType type)
	{
		if (leftProperty == null)
		{
			throw new ArgumentNullException("leftProperty");
		}
		if (rightProperty == null)
		{
			throw new ArgumentNullException("rightProperty");
		}
		if (leftProperty.Source == rightProperty.Source)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
		}
		m_keys = new List<JoinKeyPair>(3);
		m_keys.Add(new JoinKeyPair(leftProperty, rightProperty));
		m_leftSource = leftProperty.Source;
		m_rightSource = rightProperty.Source;
		m_type = type;
	}

	internal bool ContainsJoinPair(QueryObjectSourceField leftProperty, QueryObjectSourceField rightProperty)
	{
		return m_keys.Contains(new JoinKeyPair(leftProperty, rightProperty));
	}
}
