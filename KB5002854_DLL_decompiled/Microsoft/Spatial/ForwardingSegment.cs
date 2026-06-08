using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class ForwardingSegment : SpatialPipeline
{
	internal class GeographyForwarder : GeographyPipeline
	{
		private readonly ForwardingSegment segment;

		private GeographyPipeline Current => segment.current;

		private GeographyPipeline Next => segment.next;

		public GeographyForwarder(ForwardingSegment segment)
		{
			this.segment = segment;
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			DoAction(delegate(CoordinateSystem val)
			{
				Current.SetCoordinateSystem(val);
			}, delegate(CoordinateSystem val)
			{
				Next.SetCoordinateSystem(val);
			}, coordinateSystem);
		}

		public override void BeginGeography(SpatialType type)
		{
			DoAction(delegate(SpatialType val)
			{
				Current.BeginGeography(val);
			}, delegate(SpatialType val)
			{
				Next.BeginGeography(val);
			}, type);
		}

		public override void EndGeography()
		{
			DoAction(Current.EndGeography, Next.EndGeography);
		}

		public override void BeginFigure(GeographyPosition position)
		{
			Util.CheckArgumentNull(position, "position");
			DoAction(delegate(GeographyPosition val)
			{
				Current.BeginFigure(val);
			}, delegate(GeographyPosition val)
			{
				Next.BeginFigure(val);
			}, position);
		}

		public override void EndFigure()
		{
			DoAction(Current.EndFigure, Next.EndFigure);
		}

		public override void LineTo(GeographyPosition position)
		{
			Util.CheckArgumentNull(position, "position");
			DoAction(delegate(GeographyPosition val)
			{
				Current.LineTo(val);
			}, delegate(GeographyPosition val)
			{
				Next.LineTo(val);
			}, position);
		}

		public override void Reset()
		{
			DoAction(Current.Reset, Next.Reset);
		}

		private void DoAction<T>(Action<T> handler, Action<T> delegation, T argument)
		{
			ForwardingSegment.DoAction(handler, (Action)Current.Reset, delegation, (Action)Next.Reset, argument);
		}

		private void DoAction(Action handler, Action delegation)
		{
			ForwardingSegment.DoAction(handler, (Action)Current.Reset, delegation, (Action)Next.Reset);
		}
	}

	internal class GeometryForwarder : GeometryPipeline
	{
		private readonly ForwardingSegment segment;

		private GeometryPipeline Current => segment.current;

		private GeometryPipeline Next => segment.next;

		public GeometryForwarder(ForwardingSegment segment)
		{
			this.segment = segment;
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			DoAction(delegate(CoordinateSystem val)
			{
				Current.SetCoordinateSystem(val);
			}, delegate(CoordinateSystem val)
			{
				Next.SetCoordinateSystem(val);
			}, coordinateSystem);
		}

		public override void BeginGeometry(SpatialType type)
		{
			DoAction(delegate(SpatialType val)
			{
				Current.BeginGeometry(val);
			}, delegate(SpatialType val)
			{
				Next.BeginGeometry(val);
			}, type);
		}

		public override void EndGeometry()
		{
			DoAction(Current.EndGeometry, Next.EndGeometry);
		}

		public override void BeginFigure(GeometryPosition position)
		{
			Util.CheckArgumentNull(position, "position");
			DoAction(delegate(GeometryPosition val)
			{
				Current.BeginFigure(val);
			}, delegate(GeometryPosition val)
			{
				Next.BeginFigure(val);
			}, position);
		}

		public override void EndFigure()
		{
			DoAction(Current.EndFigure, Next.EndFigure);
		}

		public override void LineTo(GeometryPosition position)
		{
			Util.CheckArgumentNull(position, "position");
			DoAction(delegate(GeometryPosition val)
			{
				Current.LineTo(val);
			}, delegate(GeometryPosition val)
			{
				Next.LineTo(val);
			}, position);
		}

		public override void Reset()
		{
			DoAction(Current.Reset, Next.Reset);
		}

		private void DoAction<T>(Action<T> handler, Action<T> delegation, T argument)
		{
			ForwardingSegment.DoAction(handler, (Action)Current.Reset, delegation, (Action)Next.Reset, argument);
		}

		private void DoAction(Action handler, Action delegation)
		{
			ForwardingSegment.DoAction(handler, (Action)Current.Reset, delegation, (Action)Next.Reset);
		}
	}

	private class NoOpGeographyPipeline : GeographyPipeline
	{
		public override void LineTo(GeographyPosition position)
		{
		}

		public override void BeginFigure(GeographyPosition position)
		{
		}

		public override void BeginGeography(SpatialType type)
		{
		}

		public override void EndFigure()
		{
		}

		public override void EndGeography()
		{
		}

		public override void Reset()
		{
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
		}
	}

	private class NoOpGeometryPipeline : GeometryPipeline
	{
		public override void LineTo(GeometryPosition position)
		{
		}

		public override void BeginFigure(GeometryPosition position)
		{
		}

		public override void BeginGeometry(SpatialType type)
		{
		}

		public override void EndFigure()
		{
		}

		public override void EndGeometry()
		{
		}

		public override void Reset()
		{
		}

		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
		}
	}

	internal static readonly SpatialPipeline SpatialPipelineNoOp = new SpatialPipeline(new NoOpGeographyPipeline(), new NoOpGeometryPipeline());

	private readonly SpatialPipeline current;

	private SpatialPipeline next = SpatialPipelineNoOp;

	private GeographyForwarder geographyForwarder;

	private GeometryForwarder geometryForwarder;

	public override GeographyPipeline GeographyPipeline => geographyForwarder ?? (geographyForwarder = new GeographyForwarder(this));

	public override GeometryPipeline GeometryPipeline => geometryForwarder ?? (geometryForwarder = new GeometryForwarder(this));

	public GeographyPipeline NextDrawGeography => next;

	public GeometryPipeline NextDrawGeometry => next;

	public ForwardingSegment(SpatialPipeline current)
	{
		this.current = current;
	}

	public ForwardingSegment(GeographyPipeline currentGeography, GeometryPipeline currentGeometry)
		: this(new SpatialPipeline(currentGeography, currentGeometry))
	{
	}

	public override SpatialPipeline ChainTo(SpatialPipeline destination)
	{
		Util.CheckArgumentNull(destination, "destination");
		next = destination;
		destination.StartingLink = base.StartingLink;
		return destination;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "We're calling this correctly")]
	private static void DoAction(Action handler, Action handlerReset, Action delegation, Action delegationReset)
	{
		try
		{
			handler();
		}
		catch (Exception e)
		{
			if (Util.IsCatchableExceptionType(e))
			{
				handlerReset();
				delegationReset();
			}
			throw;
		}
		try
		{
			delegation();
		}
		catch (Exception e2)
		{
			if (Util.IsCatchableExceptionType(e2))
			{
				handlerReset();
			}
			throw;
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "We're calling this correctly")]
	private static void DoAction<T>(Action<T> handler, Action handlerReset, Action<T> delegation, Action delegationReset, T argument)
	{
		try
		{
			handler(argument);
		}
		catch (Exception e)
		{
			if (Util.IsCatchableExceptionType(e))
			{
				handlerReset();
				delegationReset();
			}
			throw;
		}
		try
		{
			delegation(argument);
		}
		catch (Exception e2)
		{
			if (Util.IsCatchableExceptionType(e2))
			{
				handlerReset();
			}
			throw;
		}
	}
}
