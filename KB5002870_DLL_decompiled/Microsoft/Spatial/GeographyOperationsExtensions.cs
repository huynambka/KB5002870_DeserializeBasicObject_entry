using System.Linq;

namespace Microsoft.Spatial;

public static class GeographyOperationsExtensions
{
	public static double? Distance(this Geography operand1, Geography operand2)
	{
		return OperationsFor(operand1, operand2).IfValidReturningNullable((SpatialOperations ops) => ops.Distance(operand1, operand2));
	}

	public static double? Length(this Geography operand)
	{
		return OperationsFor(operand).IfValidReturningNullable((SpatialOperations ops) => ops.Length(operand));
	}

	public static bool? Intersects(this Geography operand1, Geography operand2)
	{
		return OperationsFor(operand1, operand2).IfValidReturningNullable((SpatialOperations ops) => ops.Intersects(operand1, operand2));
	}

	private static SpatialOperations OperationsFor(params Geography[] operands)
	{
		if (operands.Any((Geography operand) => operand == null))
		{
			return null;
		}
		return operands[0].Creator.VerifyAndGetNonNullOperations();
	}
}
