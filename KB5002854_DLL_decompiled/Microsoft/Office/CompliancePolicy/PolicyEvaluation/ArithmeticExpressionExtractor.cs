using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class ArithmeticExpressionExtractor : NumericFeatureExtractor
{
	private enum ArithmeticOperation
	{
		Add,
		Subtract,
		Multiply,
		Divide,
		DivideAndScale,
		Modulo
	}

	private const string LeftTargetAttribute = "leftTarget";

	private const string RightTargetAttribute = "rightTarget";

	private static readonly Dictionary<ArithmeticOperation, Func<long, long, long>> operationTable = new Dictionary<ArithmeticOperation, Func<long, long, long>>
	{
		{
			ArithmeticOperation.Add,
			(long left, long right) => left + right
		},
		{
			ArithmeticOperation.Subtract,
			(long left, long right) => left - right
		},
		{
			ArithmeticOperation.Multiply,
			(long left, long right) => left * right
		},
		{
			ArithmeticOperation.Divide,
			(long left, long right) => (long)((double)left / (double)right)
		},
		{
			ArithmeticOperation.DivideAndScale,
			(long left, long right) => (long)(1000.0 * ((double)left / (double)right))
		},
		{
			ArithmeticOperation.Modulo,
			(long left, long right) => left % right
		}
	};

	private readonly NumericTargetProperty leftTarget;

	private readonly NumericTargetProperty rightTarget;

	private readonly Func<long, long, long> operationFunc;

	private ArithmeticExpressionExtractor(NumericFeatureExtractorData data, CreationContext context, NumericTargetProperty leftTarget, NumericTargetProperty rightTarget, Func<long, long, long> operationFunc)
		: base(data, context)
	{
		this.leftTarget = leftTarget;
		this.rightTarget = rightTarget;
		this.operationFunc = operationFunc;
	}

	public static NumericFeatureExtractor CreateAdd(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.Add, data, context);
	}

	public static NumericFeatureExtractor CreateSubtract(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.Subtract, data, context);
	}

	public static NumericFeatureExtractor CreateMultiply(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.Multiply, data, context);
	}

	public static NumericFeatureExtractor CreateDivide(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.Divide, data, context);
	}

	public static NumericFeatureExtractor CreateDivideAndScale(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.DivideAndScale, data, context);
	}

	public static NumericFeatureExtractor CreateModulo(NumericFeatureExtractorData data, CreationContext context)
	{
		return Create(ArithmeticOperation.Modulo, data, context);
	}

	public override void Link(LinkingContext context)
	{
		leftTarget.Link(context);
		rightTarget.Link(context);
	}

	protected override long OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return operationFunc(leftTarget.Evaluate(evaluationContext), rightTarget.Evaluate(evaluationContext));
	}

	private static NumericFeatureExtractor Create(ArithmeticOperation operation, NumericFeatureExtractorData data, CreationContext context)
	{
		return new ArithmeticExpressionExtractor(data, context, NumericTargetProperty.Create(LoaderUtilities.GetStringProperty(data.Properties, "leftTarget", data.Name), data.Name), NumericTargetProperty.Create(LoaderUtilities.GetStringProperty(data.Properties, "rightTarget", data.Name), data.Name), operationTable[operation]);
	}
}
