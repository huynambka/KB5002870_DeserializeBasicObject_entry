using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.Telemetry;

public class DimensionMetadata
{
	private readonly List<Dimension> dimensions;

	private readonly Dictionary<string, IEnumerable<string>> dimensionGroups;

	public string RoleAlias { get; private set; }

	public string RoleInstanceAlias { get; private set; }

	public IEnumerable<Dimension> Dimensions => dimensions;

	public IReadOnlyDictionary<string, IEnumerable<string>> DimensionGroups => dimensionGroups;

	public DimensionMetadata(IEnumerable<Dimension> dimensions, Dictionary<string, IEnumerable<string>> dimensionGroups)
	{
		this.dimensions = dimensions.ToList();
		this.dimensionGroups = dimensionGroups;
		Validate();
	}

	private void Validate()
	{
		List<string> list = new List<string>();
		foreach (Dimension dimension in dimensions)
		{
			if (string.IsNullOrWhiteSpace(dimension.Name))
			{
				throw new ArgumentException("Dimension names must not be null or whitespace.");
			}
			if (list.Contains(dimension.Name))
			{
				throw new ArgumentException("Dimension names must be distinct. This dimension is duplicated: " + dimension.Name);
			}
			list.Add(dimension.Name);
			if (!dimension.IsIdentity)
			{
				continue;
			}
			if (dimension.IdentityType == DimensionIdentityType.Role)
			{
				if (RoleAlias != null)
				{
					throw new ArgumentException("Only one dimension can be a Role IdentityType.");
				}
				RoleAlias = dimension.Name;
			}
			if (dimension.IdentityType == DimensionIdentityType.RoleInstance)
			{
				if (RoleInstanceAlias != null)
				{
					throw new ArgumentException("Only one dimension can be a RoleInstance IdentityType.");
				}
				RoleInstanceAlias = dimension.Name;
			}
		}
		if (string.IsNullOrEmpty(RoleAlias))
		{
			throw new ArgumentException("There must be exactly one dimension must be of IdentityType.Role");
		}
		if (string.IsNullOrEmpty(RoleInstanceAlias))
		{
			throw new ArgumentException("There must be exactly one dimension must be of IdentityType.RoleInstance");
		}
		foreach (KeyValuePair<string, IEnumerable<string>> dimensionGroup in dimensionGroups)
		{
			foreach (string item in dimensionGroup.Value)
			{
				if (!list.Contains(item))
				{
					throw new ArgumentException("Dimensions in DimensionGroups must be in the list of dimensions");
				}
			}
		}
	}
}
