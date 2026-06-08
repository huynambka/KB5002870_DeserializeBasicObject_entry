using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class RefinerConfiguration : IEquatable<RefinerConfiguration>
{
	private RefinerType type;

	private RefinerAnchoring anchoring;

	private int cutoffMaxBuckets;

	private int divisor;

	private int intervals;

	private int resolution;

	private ManagedProperty property;

	[DataMember]
	public RefinerType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	[DataMember]
	public RefinerAnchoring Anchoring
	{
		get
		{
			return anchoring;
		}
		set
		{
			anchoring = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	[DataMember]
	public int CutoffMaxBuckets
	{
		get
		{
			return cutoffMaxBuckets;
		}
		set
		{
			cutoffMaxBuckets = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	[DataMember]
	public int Divisor
	{
		get
		{
			return divisor;
		}
		set
		{
			divisor = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	[DataMember]
	public int Intervals
	{
		get
		{
			return intervals;
		}
		set
		{
			intervals = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	[DataMember]
	public int Resolution
	{
		get
		{
			return resolution;
		}
		set
		{
			resolution = value;
			if (property != null)
			{
				property.MarkAsChanged();
			}
		}
	}

	public RefinerConfiguration()
	{
		Type = RefinerType.Deep;
		Anchoring = RefinerAnchoring.Auto;
		CutoffMaxBuckets = 1000;
		Divisor = 1;
		Intervals = 4;
		Resolution = 1;
	}

	internal RefinerConfiguration(RefinerType type, RefinerAnchoring anchoring, int cutoffMaxBuckets, int divisor, int intervals, int resolution, ManagedProperty property)
	{
		this.type = type;
		this.anchoring = anchoring;
		this.cutoffMaxBuckets = cutoffMaxBuckets;
		this.divisor = divisor;
		this.intervals = intervals;
		this.resolution = resolution;
		this.property = property;
	}

	internal RefinerConfiguration(ManagedProperty property)
		: this()
	{
		this.property = property;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as RefinerConfiguration);
	}

	public bool Equals(RefinerConfiguration other)
	{
		if (Type == other.Type && Anchoring == other.Anchoring && CutoffMaxBuckets == other.CutoffMaxBuckets && Divisor == other.Divisor && Intervals == other.Intervals)
		{
			return Resolution == other.Resolution;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 0;
		num ^= Type.GetHashCode();
		num ^= Anchoring.GetHashCode();
		num ^= CutoffMaxBuckets.GetHashCode();
		num ^= Divisor.GetHashCode();
		num ^= Intervals.GetHashCode();
		return num ^ Resolution.GetHashCode();
	}
}
