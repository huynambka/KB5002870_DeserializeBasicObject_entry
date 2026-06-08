using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.ConnectedServices.Identity;

[DataContract]
[Serializable]
public class Scope
{
	private const string ScopeNullMsg = "Given Scope cannot be null.";

	private static readonly char[] ScopeItemDelimiters;

	public static readonly Scope None;

	public static readonly Scope All;

	public static readonly string RawAllScopeString;

	public static readonly string RawNoneScopeString;

	private string _scope;

	private bool _containsAllScope;

	private SortedSet<string> _sortedScope;

	private static readonly char[] s_properCapabilityStartDelimiters;

	private static readonly char[] s_properCapabilityEndDelimiters;

	[DataMember]
	public string RawScope
	{
		get
		{
			return _scope;
		}
		set
		{
			VerifyRawScopeFormat(value);
			_scope = value;
			if (!string.Equals(_scope, RawAllScopeString, StringComparison.OrdinalIgnoreCase))
			{
				_sortedScope = new SortedSet<string>(_scope.Split(ScopeItemDelimiters, StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);
				_scope = string.Join(",", _sortedScope);
			}
			else
			{
				_containsAllScope = true;
			}
		}
	}

	public IEnumerable<string> ScopeItemsList => ToScopeItemsArray();

	static Scope()
	{
		ScopeItemDelimiters = new char[2] { ',', ' ' };
		RawAllScopeString = "*";
		RawNoneScopeString = string.Empty;
		s_properCapabilityStartDelimiters = new char[0];
		s_properCapabilityEndDelimiters = new char[1] { '.' };
		None = new Scope(RawNoneScopeString);
		All = new Scope();
	}

	internal Scope()
		: this(RawAllScopeString)
	{
	}

	public Scope(string rawScope)
	{
		RawScope = rawScope;
	}

	private Scope(SortedSet<string> scopeItemSet)
	{
		if (scopeItemSet == null)
		{
			throw new ArgumentNullException("scopeItemSet", "Given Scope Item Set cannot be null");
		}
		_sortedScope = scopeItemSet;
		_scope = string.Join(",", _sortedScope);
	}

	private static void VerifyRawScopeFormat(string rawScope)
	{
		if (rawScope == null)
		{
			throw new ArgumentNullException("rawScope", "Given scope string parameter cannot be a null string.");
		}
	}

	public static Scope Intersection(Scope scp, Scope other)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (other == null)
		{
			throw new ArgumentNullException("other", "Given Scope cannot be null.");
		}
		if (scp._containsAllScope && other._containsAllScope)
		{
			return All;
		}
		if (scp._containsAllScope)
		{
			return new Scope(new SortedSet<string>(other._sortedScope));
		}
		if (other._containsAllScope)
		{
			return new Scope(new SortedSet<string>(scp._sortedScope));
		}
		SortedSet<string> sortedSet = new SortedSet<string>(scp._sortedScope, StringComparer.OrdinalIgnoreCase);
		sortedSet.IntersectWith(other._sortedScope);
		return new Scope(sortedSet);
	}

	private static void UnionInternal(SortedSet<string> scpItems, SortedSet<string> otherItems)
	{
		if (scpItems == null)
		{
			throw new ArgumentNullException("scpItems", "Given Scope cannot be null.");
		}
		if (otherItems == null)
		{
			throw new ArgumentNullException("otherItems", "Given Scope cannot be null.");
		}
		foreach (string otherItem in otherItems)
		{
			scpItems.Add(otherItem);
		}
	}

	public static bool Contains(Scope scp, Scope other)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (other == null)
		{
			throw new ArgumentNullException("other", "Given Scope cannot be null.");
		}
		if (scp._containsAllScope)
		{
			return true;
		}
		if (other._containsAllScope)
		{
			return false;
		}
		return other._sortedScope.IsSubsetOf(scp._sortedScope);
	}

	public static bool ContainsScopeItem(Scope scp, string scpItem)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (string.IsNullOrEmpty(scpItem))
		{
			throw new ArgumentNullException("scpItem", "Given Scope Item cannot be empty or null");
		}
		if (scp._containsAllScope)
		{
			return true;
		}
		return scp._sortedScope.Contains(scpItem);
	}

	public static bool Equals(Scope scp, Scope other)
	{
		if (scp == null && other == null)
		{
			return true;
		}
		if (scp == null || other == null)
		{
			return false;
		}
		if (scp._containsAllScope || other._containsAllScope)
		{
			if (scp._containsAllScope && other._containsAllScope)
			{
				return true;
			}
			return false;
		}
		if (scp.GetHashCode() != other.GetHashCode())
		{
			return false;
		}
		return scp._sortedScope.SetEquals(other._sortedScope);
	}

	public static ScopeItemMatches GetMatchesInfo(Scope scp, Scope other)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (other == null)
		{
			throw new ArgumentNullException("other", "Given Scope cannot be null.");
		}
		if (other.ContainsSet(scp))
		{
			return ScopeItemMatches.All;
		}
		Scope scp2 = scp.Intersect(other);
		if (Equals(scp2, None))
		{
			return ScopeItemMatches.None;
		}
		return ScopeItemMatches.Some;
	}

	public static Scope FilterMap(Scope scp, IReadOnlyDictionary<string, string> mappings)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (mappings == null)
		{
			throw new ArgumentNullException("mappings");
		}
		if (scp.Equals(All) || scp.Equals(None))
		{
			return scp;
		}
		SortedSet<string> sortedSet = new SortedSet<string>();
		foreach (string item in scp._sortedScope)
		{
			string value = null;
			if (mappings.TryGetValue(item, out value) && !string.IsNullOrWhiteSpace(value))
			{
				sortedSet.Add(value);
			}
		}
		return new Scope(sortedSet);
	}

	public static Scope ExpandMap(Scope scp, IReadOnlyDictionary<string, Scope> mappings)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (mappings == null)
		{
			throw new ArgumentNullException("mappings");
		}
		if (scp.Equals(All) || scp.Equals(None))
		{
			return scp;
		}
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in scp._sortedScope)
		{
			Scope value = null;
			if (mappings.TryGetValue(item, out value) && value != null)
			{
				if (value.Equals(All))
				{
					return All;
				}
				if (!value.Equals(None))
				{
					UnionInternal(sortedSet, value._sortedScope);
				}
			}
			else
			{
				sortedSet.Add(item);
			}
		}
		return new Scope(sortedSet);
	}

	public static bool ContainsCapability(Scope scp, string capability)
	{
		if (scp == null)
		{
			throw new ArgumentNullException("scp", "Given Scope cannot be null.");
		}
		if (string.IsNullOrEmpty(capability))
		{
			throw new ArgumentNullException("capability");
		}
		if (scp.Equals(All))
		{
			return true;
		}
		if (scp.Equals(None))
		{
			return false;
		}
		capability = capability.Trim();
		int length = capability.Length;
		foreach (string item in scp._sortedScope)
		{
			int num = item.IndexOf(capability, StringComparison.OrdinalIgnoreCase);
			int index = checked(num + length);
			if (IsProperCapabilityStartIndex(num, item) && IsProperCapabilityEndIndex(index, item))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsProperCapabilityStartIndex(int index, string scopeItem)
	{
		if (index >= 0 && index < scopeItem.Length)
		{
			if (index != 0)
			{
				return s_properCapabilityStartDelimiters.Contains(scopeItem[checked(index - 1)]);
			}
			return true;
		}
		return false;
	}

	private static bool IsProperCapabilityEndIndex(int index, string scopeItem)
	{
		if (index >= 0 && index < scopeItem.Length)
		{
			return s_properCapabilityEndDelimiters.Contains(scopeItem[index]);
		}
		return false;
	}

	public Scope Intersect(Scope other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other", "Given Scope cannot be null.");
		}
		return Intersection(this, other);
	}

	public bool ContainsSet(Scope other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other", "Given Scope cannot be null.");
		}
		return Contains(this, other);
	}

	public Scope FilterMap(IReadOnlyDictionary<string, string> mappings)
	{
		return FilterMap(this, mappings);
	}

	public Scope ExpandMap(IReadOnlyDictionary<string, Scope> mappings)
	{
		return ExpandMap(this, mappings);
	}

	public bool ContainsCapability(string capability)
	{
		return ContainsCapability(this, capability);
	}

	public string[] ToScopeItemsArray()
	{
		if (!_containsAllScope)
		{
			return _sortedScope.ToArray();
		}
		return null;
	}

	public bool ContainsScopeItem(string scpItem)
	{
		return ContainsScopeItem(this, scpItem);
	}

	public override bool Equals(object obj)
	{
		Scope scope = obj as Scope;
		if (scope == null)
		{
			string text = obj as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					scope = new Scope(text);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		if (scope != null && Equals(this, scope))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return RawScope.GetHashCode();
	}

	public override string ToString()
	{
		return RawScope;
	}
}
