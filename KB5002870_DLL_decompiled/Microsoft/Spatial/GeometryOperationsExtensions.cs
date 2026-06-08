using System.Linq;

namespace Microsoft.Spatial;

public static class GeometryOperationsExtensions
{
	public static double? Distance(this Geometry operand1, Geometry operand2)
	{
		return OperationsFor(operand1, operand2).IfValidReturningNullable((SpatialOperations ops) => ops.Distance(operand1, operand2));
	}

	public static double? Length(this Geometry operand)
	{
		return OperationsFor(operand).IfValidReturningNullable((SpatialOperations ops) => ops.Length(operand));
	}

	public static bool? Intersects(this Geometry operand1, Geometry operand2)
	{
		return OperationsFor(operand1, operand2).IfValidReturningNullable((SpatialOperations ops) => ops.Intersects(operand1, operand2));
	}

	private static SpatialOperations OperationsFor(params Geometry[] operands)
	{
		if (operands.Any((Geometry operand) => operand == null))
		{
			return null;
		}
		return operands[0].Creator.VerifyAndGetNonNullOperations();
	}
}
