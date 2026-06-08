using System.Collections.Generic;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Helpers;

internal class ItemRecommendedExtended
{
	internal Item Item { get; set; }

	internal SortedDictionary<OrderByCondition, ValueWrapper> ParsedProperties { get; set; }

	internal SortedDictionary<OrderByCondition, double> ParsedPropertiesStandardDeviationNormalized { get; set; }

	internal SortedDictionary<OrderByCondition, double> ParsedPropertiesZeroToOneNormalized { get; set; }

	public override bool Equals(object obj)
	{
		if (obj is ItemRecommendedExtended itemRecommendedExtended)
		{
			return Item.Id.Equals(itemRecommendedExtended.Item.Id);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Item.Id.GetHashCode();
	}
}
