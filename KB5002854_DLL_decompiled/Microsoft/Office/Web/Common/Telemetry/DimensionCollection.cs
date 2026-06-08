using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class DimensionCollection : IDimensionCollection
{
	[DataMember]
	private readonly Dictionary<string, string> _dimensions;

	public IReadOnlyDictionary<string, string> Dimensions => _dimensions;

	public IReadOnlyList<string> Names => Dimensions.Keys.ToArray();

	public DimensionCollection(Dictionary<string, string> dimensions)
	{
		if (dimensions == null)
		{
			throw new ArgumentNullException("dimensions");
		}
		_dimensions = dimensions;
	}

	public bool HasDimension(string name)
	{
		return Dimensions.ContainsKey(name);
	}

	public string GetDimension(string name)
	{
		if (!Dimensions.TryGetValue(name, out var value))
		{
			throw new ArgumentException($"Dimension with name '{name}' does not exist in the collection");
		}
		return value;
	}

	public bool TryGetDimension(string name, out string value)
	{
		return Dimensions.TryGetValue(name, out value);
	}

	public void UpdateDimension(string name, string value)
	{
		if (!TryUpdateDimension(name, value))
		{
			throw new ArgumentException($"Dimension with name '{name}' does not exist in the collection");
		}
	}

	public bool TryUpdateDimension(string name, string value)
	{
		if (!Dimensions.ContainsKey(name))
		{
			return false;
		}
		_dimensions[name] = value;
		return true;
	}
}
