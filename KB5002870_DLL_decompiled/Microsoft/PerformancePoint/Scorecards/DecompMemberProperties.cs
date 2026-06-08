using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompMemberProperties
{
	private string _memberName;

	private readonly List<DecompMemberProperty> _properties;

	public string MemberName
	{
		get
		{
			return _memberName;
		}
		set
		{
			_memberName = value;
		}
	}

	public List<DecompMemberProperty> Properties => _properties;

	public DecompMemberProperties()
	{
		_properties = new List<DecompMemberProperty>();
	}
}
