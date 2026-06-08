using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class SpatialValidatorImplementation : SpatialPipeline
{
	private class NestedValidator : DrawBoth
	{
		private enum PipelineCall
		{
			SetCoordinateSystem,
			Begin,
			BeginPoint,
			BeginLineString,
			BeginPolygon,
			BeginMultiPoint,
			BeginMultiLineString,
			BeginMultiPolygon,
			BeginCollection,
			BeginFullGlobe,
			BeginFigure,
			LineTo,
			EndFigure,
			End
		}

		private abstract class ValidatorState
		{
			internal abstract void ValidateTransition(PipelineCall transition, NestedValidator validator);

			protected static void ThrowExpected(PipelineCall transition, PipelineCall actual)
			{
				throw new FormatException(Strings.Validator_UnexpectedCall(transition, actual));
			}

			protected static void ThrowExpected(PipelineCall transition1, PipelineCall transition2, PipelineCall actual)
			{
				throw new FormatException(Strings.Validator_UnexpectedCall2(transition1, transition2, actual));
			}

			protected static void ThrowExpected(PipelineCall transition1, PipelineCall transition2, PipelineCall transition3, PipelineCall actual)
			{
				throw new FormatException(Strings.Validator_UnexpectedCall2(string.Concat(transition1, ", ", transition2), transition3, actual));
			}
		}

		private class SetCoordinateSystemState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				if (transition == PipelineCall.SetCoordinateSystem)
				{
					validator.Call(BeginSpatial);
				}
				else
				{
					ValidatorState.ThrowExpected(PipelineCall.SetCoordinateSystem, transition);
				}
			}
		}

		private class BeginGeoState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.BeginPoint:
					validator.Jump(PointStart);
					break;
				case PipelineCall.BeginLineString:
					validator.Jump(LineStringStart);
					break;
				case PipelineCall.BeginPolygon:
					validator.Jump(PolygonStart);
					break;
				case PipelineCall.BeginMultiPoint:
					validator.Jump(MultiPoint);
					break;
				case PipelineCall.BeginMultiLineString:
					validator.Jump(MultiLineString);
					break;
				case PipelineCall.BeginMultiPolygon:
					validator.Jump(MultiPolygon);
					break;
				case PipelineCall.BeginCollection:
					validator.Jump(Collection);
					break;
				case PipelineCall.BeginFullGlobe:
					if (validator.depth != 1)
					{
						throw new FormatException(Strings.Validator_FullGlobeInCollection);
					}
					validator.Jump(FullGlobe);
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.Begin, transition);
					break;
				}
			}
		}

		private class PointStartState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.BeginFigure:
					validator.Jump(PointBuilding);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.BeginFigure, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class PointBuildingState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.LineTo:
					if (validator.pointCount != 0)
					{
						ValidatorState.ThrowExpected(PipelineCall.EndFigure, transition);
					}
					break;
				case PipelineCall.EndFigure:
					if (validator.pointCount == 0)
					{
						ValidatorState.ThrowExpected(PipelineCall.BeginFigure, transition);
					}
					validator.Jump(PointEnd);
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.EndFigure, transition);
					break;
				}
			}
		}

		private class PointEndState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				if (transition == PipelineCall.End)
				{
					validator.Return();
				}
				else
				{
					ValidatorState.ThrowExpected(PipelineCall.End, transition);
				}
			}
		}

		private class LineStringStartState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.BeginFigure:
					validator.Jump(LineStringBuilding);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.BeginFigure, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class LineStringBuildingState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.LineTo:
					break;
				case PipelineCall.EndFigure:
					if (validator.pointCount < 2)
					{
						throw new FormatException(Strings.Validator_LineStringNeedsTwoPoints);
					}
					validator.Jump(LineStringEnd);
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.LineTo, PipelineCall.EndFigure, transition);
					break;
				}
			}
		}

		private class LineStringEndState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				if (transition == PipelineCall.End)
				{
					validator.Return();
				}
				else
				{
					ValidatorState.ThrowExpected(PipelineCall.End, transition);
				}
			}
		}

		private class PolygonStartState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.BeginFigure:
					validator.Jump(PolygonBuilding);
					break;
				case PipelineCall.End:
					validator.ringCount = 0;
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.BeginFigure, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class PolygonBuildingState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.LineTo:
					break;
				case PipelineCall.EndFigure:
					validator.ringCount++;
					if (validator.processingGeography)
					{
						ValidateGeographyPolygon(validator.pointCount, validator.initialFirstCoordinate, validator.initialSecondCoordinate, validator.mostRecentFirstCoordinate, validator.mostRecentSecondCoordinate);
					}
					else
					{
						ValidateGeometryPolygon(validator.pointCount, validator.initialFirstCoordinate, validator.initialSecondCoordinate, validator.mostRecentFirstCoordinate, validator.mostRecentSecondCoordinate);
					}
					validator.Jump(PolygonStart);
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.LineTo, PipelineCall.EndFigure, transition);
					break;
				}
			}
		}

		private class MultiPointState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.SetCoordinateSystem:
					break;
				case PipelineCall.BeginPoint:
					validator.Call(PointStart);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.SetCoordinateSystem, PipelineCall.BeginPoint, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class MultiLineStringState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.SetCoordinateSystem:
					break;
				case PipelineCall.BeginLineString:
					validator.Call(LineStringStart);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.SetCoordinateSystem, PipelineCall.BeginLineString, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class MultiPolygonState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.SetCoordinateSystem:
					break;
				case PipelineCall.BeginPolygon:
					validator.Call(PolygonStart);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				default:
					ValidatorState.ThrowExpected(PipelineCall.SetCoordinateSystem, PipelineCall.BeginPolygon, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class CollectionState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				switch (transition)
				{
				case PipelineCall.SetCoordinateSystem:
					break;
				case PipelineCall.BeginPoint:
					validator.Call(PointStart);
					break;
				case PipelineCall.BeginLineString:
					validator.Call(LineStringStart);
					break;
				case PipelineCall.BeginPolygon:
					validator.Call(PolygonStart);
					break;
				case PipelineCall.BeginMultiPoint:
					validator.Call(MultiPoint);
					break;
				case PipelineCall.BeginMultiLineString:
					validator.Call(MultiLineString);
					break;
				case PipelineCall.BeginMultiPolygon:
					validator.Call(MultiPolygon);
					break;
				case PipelineCall.BeginCollection:
					validator.Call(Collection);
					break;
				case PipelineCall.End:
					validator.Return();
					break;
				case PipelineCall.BeginFullGlobe:
					throw new FormatException(Strings.Validator_FullGlobeInCollection);
				default:
					ValidatorState.ThrowExpected(PipelineCall.SetCoordinateSystem, PipelineCall.Begin, PipelineCall.End, transition);
					break;
				}
			}
		}

		private class FullGlobeState : ValidatorState
		{
			internal override void ValidateTransition(PipelineCall transition, NestedValidator validator)
			{
				if (transition == PipelineCall.End)
				{
					validator.Return();
					return;
				}
				throw new FormatException(Strings.Validator_FullGlobeCannotHaveElements);
			}
		}

		private const int MaxGeometryCollectionDepth = 28;

		private static readonly ValidatorState CoordinateSystem = new SetCoordinateSystemState();

		private static readonly ValidatorState BeginSpatial = new BeginGeoState();

		private static readonly ValidatorState PointStart = new PointStartState();

		private static readonly ValidatorState PointBuilding = new PointBuildingState();

		private static readonly ValidatorState PointEnd = new PointEndState();

		private static readonly ValidatorState LineStringStart = new LineStringStartState();

		private static readonly ValidatorState LineStringBuilding = new LineStringBuildingState();

		private static readonly ValidatorState LineStringEnd = new LineStringEndState();

		private static readonly ValidatorState PolygonStart = new PolygonStartState();

		private static readonly ValidatorState PolygonBuilding = new PolygonBuildingState();

		private static readonly ValidatorState MultiPoint = new MultiPointState();

		private static readonly ValidatorState MultiLineString = new MultiLineStringState();

		private static readonly ValidatorState MultiPolygon = new MultiPolygonState();

		private static readonly ValidatorState Collection = new CollectionState();

		private static readonly ValidatorState FullGlobe = new FullGlobeState();

		private readonly Stack<ValidatorState> stack = new Stack<ValidatorState>(16);

		private CoordinateSystem validationCoordinateSystem;

		private int ringCount;

		private double initialFirstCoordinate;

		private double initialSecondCoordinate;

		private double mostRecentFirstCoordinate;

		private double mostRecentSecondCoordinate;

		private bool processingGeography;

		private int pointCount;

		private int depth;

		public NestedValidator()
		{
			InitializeObject();
		}

		protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			ValidatorState validatorState = stack.Peek();
			Execute(PipelineCall.SetCoordinateSystem);
			if (validatorState == CoordinateSystem)
			{
				validationCoordinateSystem = coordinateSystem;
			}
			else if (validationCoordinateSystem != coordinateSystem)
			{
				throw new FormatException(Strings.Validator_SridMismatch);
			}
			return coordinateSystem;
		}

		protected override SpatialType OnBeginGeography(SpatialType shape)
		{
			if (depth > 0 && !processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeometry);
			}
			processingGeography = true;
			BeginShape(shape);
			return shape;
		}

		protected override void OnEndGeography()
		{
			Execute(PipelineCall.End);
			if (!processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeometry);
			}
			depth--;
		}

		protected override SpatialType OnBeginGeometry(SpatialType shape)
		{
			if (depth > 0 && processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeography);
			}
			processingGeography = false;
			BeginShape(shape);
			return shape;
		}

		protected override void OnEndGeometry()
		{
			Execute(PipelineCall.End);
			if (processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeography);
			}
			depth--;
		}

		protected override GeographyPosition OnBeginFigure(GeographyPosition position)
		{
			BeginFigure(ValidateGeographyPosition, position.Latitude, position.Longitude, position.Z, position.M);
			return position;
		}

		protected override GeometryPosition OnBeginFigure(GeometryPosition position)
		{
			BeginFigure(ValidateGeometryPosition, position.X, position.Y, position.Z, position.M);
			return position;
		}

		protected override void OnEndFigure()
		{
			Execute(PipelineCall.EndFigure);
		}

		protected override void OnReset()
		{
			InitializeObject();
		}

		protected override GeographyPosition OnLineTo(GeographyPosition position)
		{
			if (processingGeography)
			{
				ValidateGeographyPosition(position.Latitude, position.Longitude, position.Z, position.M);
			}
			AddControlPoint(position.Latitude, position.Longitude);
			if (!processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeometry);
			}
			return position;
		}

		protected override GeometryPosition OnLineTo(GeometryPosition position)
		{
			if (!processingGeography)
			{
				ValidateGeometryPosition(position.X, position.Y, position.Z, position.M);
			}
			AddControlPoint(position.X, position.Y);
			if (processingGeography)
			{
				throw new FormatException(Strings.Validator_UnexpectedGeography);
			}
			return position;
		}

		private static bool IsFinite(double value)
		{
			if (!double.IsNaN(value))
			{
				return !double.IsInfinity(value);
			}
			return false;
		}

		[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
		private static bool IsPointValid(double first, double second, double? z, double? m)
		{
			if (IsFinite(first) && IsFinite(second) && (!z.HasValue || IsFinite(z.Value)))
			{
				if (m.HasValue)
				{
					return IsFinite(m.Value);
				}
				return true;
			}
			return false;
		}

		private static void ValidateOnePosition(double first, double second, double? z, double? m)
		{
			if (!IsPointValid(first, second, z, m))
			{
				throw new FormatException(Strings.Validator_InvalidPointCoordinate(first, second, z, m));
			}
		}

		private static void ValidateGeographyPosition(double latitude, double longitude, double? z, double? m)
		{
			ValidateOnePosition(latitude, longitude, z, m);
			if (!IsLatitudeValid(latitude))
			{
				throw new FormatException(Strings.Validator_InvalidLatitudeCoordinate(latitude));
			}
			if (!IsLongitudeValid(longitude))
			{
				throw new FormatException(Strings.Validator_InvalidLongitudeCoordinate(longitude));
			}
		}

		private static void ValidateGeometryPosition(double x, double y, double? z, double? m)
		{
			ValidateOnePosition(x, y, z, m);
		}

		private static bool IsLatitudeValid(double latitude)
		{
			if (latitude >= -90.0)
			{
				return latitude <= 90.0;
			}
			return false;
		}

		private static bool IsLongitudeValid(double longitude)
		{
			if (longitude >= -15069.0)
			{
				return longitude <= 15069.0;
			}
			return false;
		}

		private static void ValidateGeographyPolygon(int numOfPoints, double initialFirstCoordinate, double initialSecondCoordinate, double mostRecentFirstCoordinate, double mostRecentSecondCoordinate)
		{
			if (numOfPoints < 4 || initialFirstCoordinate != mostRecentFirstCoordinate || !AreLongitudesEqual(initialSecondCoordinate, mostRecentSecondCoordinate))
			{
				throw new FormatException(Strings.Validator_InvalidPolygonPoints);
			}
		}

		private static void ValidateGeometryPolygon(int numOfPoints, double initialFirstCoordinate, double initialSecondCoordinate, double mostRecentFirstCoordinate, double mostRecentSecondCoordinate)
		{
			if (numOfPoints < 4 || initialFirstCoordinate != mostRecentFirstCoordinate || initialSecondCoordinate != mostRecentSecondCoordinate)
			{
				throw new FormatException(Strings.Validator_InvalidPolygonPoints);
			}
		}

		private static bool AreLongitudesEqual(double left, double right)
		{
			if (left != right)
			{
				return (left - right) % 360.0 == 0.0;
			}
			return true;
		}

		private void BeginFigure(Action<double, double, double?, double?> validate, double x, double y, double? z, double? m)
		{
			validate(x, y, z, m);
			Execute(PipelineCall.BeginFigure);
			pointCount = 0;
			TrackPosition(x, y);
		}

		private void BeginShape(SpatialType type)
		{
			depth++;
			switch (type)
			{
			case SpatialType.Point:
				Execute(PipelineCall.BeginPoint);
				break;
			case SpatialType.LineString:
				Execute(PipelineCall.BeginLineString);
				break;
			case SpatialType.Polygon:
				Execute(PipelineCall.BeginPolygon);
				break;
			case SpatialType.MultiPoint:
				Execute(PipelineCall.BeginMultiPoint);
				break;
			case SpatialType.MultiLineString:
				Execute(PipelineCall.BeginMultiLineString);
				break;
			case SpatialType.MultiPolygon:
				Execute(PipelineCall.BeginMultiPolygon);
				break;
			case SpatialType.Collection:
				Execute(PipelineCall.BeginCollection);
				break;
			case SpatialType.FullGlobe:
				if (!processingGeography)
				{
					throw new FormatException(Strings.Validator_InvalidType(type));
				}
				Execute(PipelineCall.BeginFullGlobe);
				break;
			default:
				throw new FormatException(Strings.Validator_InvalidType(type));
			}
		}

		private void AddControlPoint(double first, double second)
		{
			Execute(PipelineCall.LineTo);
			TrackPosition(first, second);
		}

		private void TrackPosition(double first, double second)
		{
			if (pointCount == 0)
			{
				initialFirstCoordinate = first;
				initialSecondCoordinate = second;
			}
			mostRecentFirstCoordinate = first;
			mostRecentSecondCoordinate = second;
			pointCount++;
		}

		private void Execute(PipelineCall transition)
		{
			ValidatorState validatorState = stack.Peek();
			validatorState.ValidateTransition(transition, this);
		}

		private void InitializeObject()
		{
			depth = 0;
			initialFirstCoordinate = 0.0;
			initialSecondCoordinate = 0.0;
			mostRecentFirstCoordinate = 0.0;
			mostRecentSecondCoordinate = 0.0;
			pointCount = 0;
			validationCoordinateSystem = null;
			ringCount = 0;
			stack.Clear();
			stack.Push(CoordinateSystem);
		}

		private void Call(ValidatorState state)
		{
			if (stack.Count > 28)
			{
				throw new FormatException(Strings.Validator_NestingOverflow(28));
			}
			stack.Push(state);
		}

		private void Return()
		{
			stack.Pop();
		}

		private void Jump(ValidatorState state)
		{
			stack.Pop();
			stack.Push(state);
		}
	}

	internal const double MaxLongitude = 15069.0;

	internal const double MaxLatitude = 90.0;

	private readonly NestedValidator geographyValidatorInstance = new NestedValidator();

	private readonly NestedValidator geometryValidatorInstance = new NestedValidator();

	public override GeographyPipeline GeographyPipeline => geographyValidatorInstance.GeographyPipeline;

	public override GeometryPipeline GeometryPipeline => geometryValidatorInstance.GeometryPipeline;
}
