using System;

namespace Microsoft.PerformancePoint.Scorecards;

public class ElementLink
{
	private Guid guid;

	private int version;

	public Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public int Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public ElementLink()
	{
	}

	public ElementLink(Guid guid, int version)
	{
		this.guid = guid;
		this.version = version;
	}
}
