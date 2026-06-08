using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

internal abstract class SpatialTreeBuilder<T> : TypeWashedPipeline where T : class, ISpatial
{
	private class SpatialBuilderNode
	{
		public List<SpatialBuilderNode> Children { get; private set; }

		public T Instance { get; set; }

		public SpatialBuilderNode Parent { get; private set; }

		public SpatialType Type { get; set; }

		public SpatialBuilderNode()
		{
			Children = new List<SpatialBuilderNode>();
		}

		internal SpatialBuilderNode CreateChildren(SpatialType type)
		{
			SpatialBuilderNode spatialBuilderNode = new SpatialBuilderNode();
			spatialBuilderNode.Parent = this;
			spatialBuilderNode.Type = type;
			SpatialBuilderNode spatialBuilderNode2 = spatialBuilderNode;
			Children.Add(spatialBuilderNode2);
			return spatialBuilderNode2;
		}
	}

	private List<T> currentFigure;

	private SpatialBuilderNode currentNode;

	private SpatialBuilderNode lastConstructedNode;

	public T ConstructedInstance
	{
		get
		{
			if (lastConstructedNode == null || lastConstructedNode.Instance == null || lastConstructedNode.Parent != null)
			{
				throw new InvalidOperationException(Strings.SpatialBuilder_CannotCreateBeforeDrawn);
			}
			return lastConstructedNode.Instance;
		}
	}

	public override bool IsGeography => PlatformHelper.IsAssignableFrom(typeof(Geography), typeof(T));

	public event Action<T> ProduceInstance;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	internal override void LineTo(double x, double y, double? z, double? m)
	{
		currentFigure.Add(CreatePoint(isEmpty: false, x, y, z, m));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		if (currentFigure == null)
		{
			currentFigure = new List<T>();
		}
		currentFigure.Add(CreatePoint(isEmpty: false, coordinate1, coordinate2, coordinate3, coordinate4));
	}

	internal override void BeginGeo(SpatialType type)
	{
		if (currentNode == null)
		{
			currentNode = new SpatialBuilderNode
			{
				Type = type
			};
			lastConstructedNode = null;
		}
		else
		{
			currentNode = currentNode.CreateChildren(type);
		}
	}

	internal override void EndFigure()
	{
		if (currentFigure.Count == 1)
		{
			SpatialBuilderNode spatialBuilderNode = currentNode.CreateChildren(SpatialType.Point);
			spatialBuilderNode.Instance = currentFigure[0];
		}
		else
		{
			SpatialBuilderNode spatialBuilderNode2 = currentNode.CreateChildren(SpatialType.LineString);
			spatialBuilderNode2.Instance = CreateShapeInstance(SpatialType.LineString, currentFigure);
		}
		currentFigure = null;
	}

	internal override void EndGeo()
	{
		switch (currentNode.Type)
		{
		case SpatialType.Point:
			currentNode.Instance = ((currentNode.Children.Count > 0) ? currentNode.Children[0].Instance : CreatePoint(isEmpty: true, double.NaN, double.NaN, null, null));
			break;
		case SpatialType.LineString:
			currentNode.Instance = ((currentNode.Children.Count > 0) ? currentNode.Children[0].Instance : CreateShapeInstance(SpatialType.LineString, new T[0]));
			break;
		case SpatialType.Polygon:
		case SpatialType.MultiPoint:
		case SpatialType.MultiLineString:
		case SpatialType.MultiPolygon:
		case SpatialType.Collection:
			currentNode.Instance = CreateShapeInstance(currentNode.Type, currentNode.Children.Select((SpatialBuilderNode node) => node.Instance));
			break;
		case SpatialType.FullGlobe:
			currentNode.Instance = CreateShapeInstance(SpatialType.FullGlobe, new T[0]);
			break;
		}
		TraverseUpTheTree();
		NotifyIfWeJustFinishedBuildingSomething();
	}

	internal override void Reset()
	{
		currentNode = null;
		currentFigure = null;
	}

	protected abstract T CreatePoint(bool isEmpty, double x, double y, double? z, double? m);

	protected abstract T CreateShapeInstance(SpatialType type, IEnumerable<T> spatialData);

	private void NotifyIfWeJustFinishedBuildingSomething()
	{
		if (currentNode == null && this.ProduceInstance != null)
		{
			this.ProduceInstance(lastConstructedNode.Instance);
		}
	}

	private void TraverseUpTheTree()
	{
		lastConstructedNode = currentNode;
		currentNode = currentNode.Parent;
	}
}
