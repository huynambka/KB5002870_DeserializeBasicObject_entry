using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Spatial;

public class CoordinateSystem
{
	internal enum Topology
	{
		Geography,
		Geometry
	}

	public static readonly CoordinateSystem DefaultGeometry;

	public static readonly CoordinateSystem DefaultGeography;

	private static readonly Dictionary<CompositeKey<int, Topology>, CoordinateSystem> References;

	private static readonly object referencesLock;

	private Topology topology;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Epsg", Justification = "This is not hungarian notation, but the widley accepted abreviation")]
	public int? EpsgId { get; internal set; }

	public string Id => EpsgId.Value.ToString(CultureInfo.InvariantCulture);

	public string Name { get; internal set; }

	[SuppressMessage("Microsoft.MSInternal", "CA908", Justification = "generic of int required")]
	[SuppressMessage("Microsoft.Performance", "CA1810", Justification = "Static Constructor required")]
	static CoordinateSystem()
	{
		DefaultGeometry = new CoordinateSystem(0, "Unitless Plane", Topology.Geometry);
		DefaultGeography = new CoordinateSystem(4326, "WGS84", Topology.Geography);
		referencesLock = new object();
		References = new Dictionary<CompositeKey<int, Topology>, CoordinateSystem>(EqualityComparer<CompositeKey<int, Topology>>.Default);
		AddRef(DefaultGeometry);
		AddRef(DefaultGeography);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "epsg", Justification = "This is not hungarian notation, but the widley accepted abreviation")]
	internal CoordinateSystem(int epsgId, string name, Topology topology)
	{
		this.topology = topology;
		EpsgId = epsgId;
		Name = name;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "epsg", Justification = "This is not hungarian notation, but the widley accepted abreviation")]
	public static CoordinateSystem Geography(int? epsgId)
	{
		if (!epsgId.HasValue)
		{
			return DefaultGeography;
		}
		return GetOrCreate(epsgId.Value, Topology.Geography);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "epsg", Justification = "This is not hungarian notation, but the widley accepted abreviation")]
	public static CoordinateSystem Geometry(int? epsgId)
	{
		if (!epsgId.HasValue)
		{
			return DefaultGeometry;
		}
		return GetOrCreate(epsgId.Value, Topology.Geometry);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}CoordinateSystem(EpsgId={1})", new object[2] { topology, EpsgId });
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wkt", Justification = "This is not hungarian notation, but the widley accepted abreviation")]
	public string ToWktId()
	{
		return "SRID=" + EpsgId + ";";
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as CoordinateSystem);
	}

	public bool Equals(CoordinateSystem other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (object.Equals(other.topology, topology))
		{
			return other.EpsgId.Equals(EpsgId);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (topology.GetHashCode() * 397) ^ (EpsgId.HasValue ? EpsgId.Value : 0);
	}

	internal bool TopologyIs(Topology expected)
	{
		return topology == expected;
	}

	private static CoordinateSystem GetOrCreate(int epsgId, Topology topology)
	{
		lock (referencesLock)
		{
			if (References.TryGetValue(KeyFor(epsgId, topology), out var value))
			{
				return value;
			}
			value = new CoordinateSystem(epsgId, "ID " + epsgId, topology);
			AddRef(value);
			return value;
		}
	}

	private static void AddRef(CoordinateSystem coords)
	{
		References.Add(KeyFor(coords.EpsgId.Value, coords.topology), coords);
	}

	private static CompositeKey<int, Topology> KeyFor(int epsgId, Topology topology)
	{
		return new CompositeKey<int, Topology>(epsgId, topology);
	}
}
