using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LookupTableItem
{
	public string ResourceId { get; set; }

	public Guid UniqueId { get; set; }

	public string Name { get; set; }

	public double? DefaultWeight { get; set; }

	public int? DefaultBackColor { get; set; }

	public int? DefaultForeColor { get; set; }

	public LookupTableItem(Guid itemId, string resourceId)
	{
		CommonInitializer(itemId, resourceId, null, null, null);
	}

	public LookupTableItem(Guid itemId, string resourceId, double weight, int backColor, int foreColor)
	{
		CommonInitializer(itemId, resourceId, weight, backColor, foreColor);
	}

	private void CommonInitializer(Guid itemId, string resourceId, double? weight, int? backColor, int? foreColor)
	{
		UniqueId = itemId;
		ResourceId = resourceId;
		DefaultWeight = weight;
		DefaultBackColor = backColor;
		DefaultForeColor = foreColor;
	}
}
