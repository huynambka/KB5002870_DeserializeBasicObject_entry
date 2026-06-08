using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal static class LayerHelper
{
	internal enum LayerFilters
	{
		Format,
		Lock,
		Visible
	}

	private static char[] LayerMemberDelimiter = new char[1] { ';' };

	private static Color defaultColor = Color.FromRgb(255, 255, 255);

	public static Color LayerFillColor(Layer layer)
	{
		if (!layer.Color.Equals(defaultColor))
		{
			return defaultColor;
		}
		return Color.FromRgb(0, 0, 0);
	}

	public static Layer GetLayerForFilter(Shape shape, LayerFilters filterType)
	{
		if (!(shape.Page is Page))
		{
			return null;
		}
		SortedSet<int> layerIndicesForShape = GetLayerIndicesForShape(shape);
		if (layerIndicesForShape == null)
		{
			return null;
		}
		return GetLayerForFilter((Page)shape.Page, layerIndicesForShape, filterType);
	}

	public static Layer GetLayerForFilter(Page page, SortedSet<int> sortedShapeLayers, LayerFilters filterType)
	{
		if (sortedShapeLayers == null || sortedShapeLayers.Count == 0)
		{
			return null;
		}
		Layer layer = null;
		bool flag = true;
		LayerList layers = page.Layers;
		if (layers == null)
		{
			return null;
		}
		foreach (int sortedShapeLayer in sortedShapeLayers)
		{
			if (flag)
			{
				Layer layer2 = (Layer)layers.GetValue(sortedShapeLayer);
				if (layer2.Status == 0)
				{
					layer = layer2;
					flag = false;
					if (filterType == LayerFilters.Lock && layer.Lock)
					{
						break;
					}
				}
				continue;
			}
			Layer layer3 = (Layer)layers.GetValue(sortedShapeLayer);
			switch (filterType)
			{
			case LayerFilters.Format:
				if (!layer3.Color.Equals(layer.Color))
				{
					layer = null;
				}
				goto end_IL_00b5;
			case LayerFilters.Lock:
				if (!layer3.Lock)
				{
					break;
				}
				layer = layer3;
				goto end_IL_00b5;
			case LayerFilters.Visible:
				if (layer3.Visible == layer.Visible)
				{
					break;
				}
				layer = null;
				goto end_IL_00b5;
			}
			continue;
			end_IL_00b5:
			break;
		}
		if (layer != null && IsDefaultValueForFilter(layer, filterType))
		{
			layer = null;
		}
		return layer;
	}

	public static SortedSet<int> GetLayerIndicesForShape(Shape shape)
	{
		SortedSet<int> sortedSet = null;
		if (!(shape.Page is Page page))
		{
			return sortedSet;
		}
		string text = string.Empty;
		TreePath treePath = new TreePath(VisSectionIndices.visSectionObject, VisRowIndices.visRowLayerMem, VisCellIndices.visXFormPinX);
		if (shape.TryResolvePath(treePath, out var resolvedTreePath))
		{
			object obj = shape.RetrieveValue(resolvedTreePath);
			if (!Entry.IsEmptyValue(obj))
			{
				text = (string)obj;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return sortedSet;
		}
		LayerList layers = page.Layers;
		string[] array = text.Split(LayerMemberDelimiter);
		int result = 0;
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (int.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out result) && result < layers.Count && result >= 0)
			{
				if (sortedSet == null)
				{
					sortedSet = new SortedSet<int>();
				}
				sortedSet.Add(result);
			}
		}
		return sortedSet;
	}

	private static bool IsDefaultValueForFilter(Layer layer, LayerFilters filterType)
	{
		switch (filterType)
		{
		case LayerFilters.Format:
			if (!layer.Color.Equals(Color.Empty))
			{
				return false;
			}
			break;
		case LayerFilters.Lock:
			if (layer.Lock)
			{
				return false;
			}
			break;
		case LayerFilters.Visible:
			if (!layer.Visible)
			{
				return false;
			}
			break;
		}
		return true;
	}
}
