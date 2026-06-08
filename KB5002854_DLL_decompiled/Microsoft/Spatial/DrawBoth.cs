namespace Microsoft.Spatial;

internal abstract class DrawBoth
{
	private class DrawGeographyInput : GeographyPipeline
	{
		private readonly DrawBoth both;

		public DrawGeographyInput(DrawBoth both)
		{
			this.both = both;
		}

		public override void LineTo(GeographyPosition position)
		{
			both.OnLineTo(position);
		}

		public override void BeginFigure(GeographyPosition position)
		{
			both.OnBeginFigure(position);
		}

		public override void BeginGeography(SpatialType type)
		{
			both.OnBeginGeography(type);
		}

		public override void EndFigure()
		{
			both.OnEndFigure();
		}

		public override void EndGeography()
		{
			both.OnEndGeography();
		}

		public override void Reset()
		{
			both.OnReset();
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			both.OnSetCoordinateSystem(coordinateSystem);
		}
	}

	private class DrawGeometryInput : GeometryPipeline
	{
		private readonly DrawBoth both;

		public DrawGeometryInput(DrawBoth both)
		{
			this.both = both;
		}

		public override void LineTo(GeometryPosition position)
		{
			both.OnLineTo(position);
		}

		public override void BeginFigure(GeometryPosition position)
		{
			both.OnBeginFigure(position);
		}

		public override void BeginGeometry(SpatialType type)
		{
			both.OnBeginGeometry(type);
		}

		public override void EndFigure()
		{
			both.OnEndFigure();
		}

		public override void EndGeometry()
		{
			both.OnEndGeometry();
		}

		public override void Reset()
		{
			both.OnReset();
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			both.OnSetCoordinateSystem(coordinateSystem);
		}
	}

	public virtual GeographyPipeline GeographyPipeline => new DrawGeographyInput(this);

	public virtual GeometryPipeline GeometryPipeline => new DrawGeometryInput(this);

	public static implicit operator SpatialPipeline(DrawBoth both)
	{
		if (both != null)
		{
			return new SpatialPipeline(both.GeographyPipeline, both.GeometryPipeline);
		}
		return null;
	}

	protected virtual GeographyPosition OnLineTo(GeographyPosition position)
	{
		return position;
	}

	protected virtual GeometryPosition OnLineTo(GeometryPosition position)
	{
		return position;
	}

	protected virtual GeographyPosition OnBeginFigure(GeographyPosition position)
	{
		return position;
	}

	protected virtual GeometryPosition OnBeginFigure(GeometryPosition position)
	{
		return position;
	}

	protected virtual SpatialType OnBeginGeography(SpatialType type)
	{
		return type;
	}

	protected virtual SpatialType OnBeginGeometry(SpatialType type)
	{
		return type;
	}

	protected virtual void OnEndFigure()
	{
	}

	protected virtual void OnEndGeography()
	{
	}

	protected virtual void OnEndGeometry()
	{
	}

	protected virtual void OnReset()
	{
	}

	protected virtual CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		return coordinateSystem;
	}
}
