using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPResourceTrackingRuleKey : SPAutoSerializingObject
{
	private class Comparer : IEqualityComparer<SPResourceTrackingRuleKey>
	{
		private static StringComparer s_nameComparer = StringComparer.OrdinalIgnoreCase;

		internal Comparer()
		{
		}

		bool IEqualityComparer<SPResourceTrackingRuleKey>.Equals(SPResourceTrackingRuleKey key1, SPResourceTrackingRuleKey key2)
		{
			if (key1.m_kind == key2.m_kind)
			{
				return s_nameComparer.Equals(key1.m_appliesTo, key2.m_appliesTo);
			}
			return false;
		}

		int IEqualityComparer<SPResourceTrackingRuleKey>.GetHashCode(SPResourceTrackingRuleKey key)
		{
			if (key.m_appliesTo == null)
			{
				return key.m_kind.GetHashCode();
			}
			return key.m_kind.GetHashCode() ^ s_nameComparer.GetHashCode(key.m_appliesTo);
		}
	}

	[Persisted]
	private SPResourceKind m_kind;

	[Persisted]
	private string m_appliesTo;

	internal static IEqualityComparer<SPResourceTrackingRuleKey> DefaultComparer => new Comparer();

	internal SPResourceKind Kind => m_kind;

	internal string AppliesTo => m_appliesTo;

	public SPResourceTrackingRuleKey()
	{
	}

	internal SPResourceTrackingRuleKey(SPResourceKind kind, string appliesTo)
	{
		m_kind = kind;
		m_appliesTo = appliesTo;
	}
}
