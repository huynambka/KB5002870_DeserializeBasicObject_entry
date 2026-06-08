using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmToClrEvaluator : EdmExpressionEvaluator
{
	private EdmToClrConverter edmToClrConverter = new EdmToClrConverter();

	public EdmToClrConverter EdmToClrConverter
	{
		get
		{
			return edmToClrConverter;
		}
		set
		{
			EdmUtil.CheckArgumentNull(value, "value");
			edmToClrConverter = value;
		}
	}

	public EdmToClrEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions)
		: base(builtInFunctions)
	{
	}

	public EdmToClrEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions, Func<string, IEdmValue[], IEdmValue> lastChanceOperationApplier)
		: base(builtInFunctions, lastChanceOperationApplier)
	{
	}

	public EdmToClrEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions, Func<string, IEdmValue[], IEdmValue> lastChanceOperationApplier, Func<IEdmModel, IEdmType, string, string, IEdmExpression> getAnnotationExpressionForType, Func<IEdmModel, IEdmType, string, string, string, IEdmExpression> getAnnotationExpressionForProperty, IEdmModel edmModel)
		: base(builtInFunctions, lastChanceOperationApplier, getAnnotationExpressionForType, getAnnotationExpressionForProperty, edmModel)
	{
		base.ResolveTypeFromName = ResolveEdmTypeFromName;
	}

	public T EvaluateToClrValue<T>(IEdmExpression expression)
	{
		IEdmValue edmValue = Evaluate(expression);
		return edmToClrConverter.AsClrValue<T>(edmValue);
	}

	public T EvaluateToClrValue<T>(IEdmExpression expression, IEdmStructuredValue context)
	{
		IEdmValue edmValue = Evaluate(expression, context);
		return edmToClrConverter.AsClrValue<T>(edmValue);
	}

	public T EvaluateToClrValue<T>(IEdmExpression expression, IEdmStructuredValue context, IEdmTypeReference targetType)
	{
		IEdmValue edmValue = Evaluate(expression, context, targetType);
		return edmToClrConverter.AsClrValue<T>(edmValue);
	}

	internal IEdmType ResolveEdmTypeFromName(string edmTypeName, IEdmModel edmModel)
	{
		string clrTypeName = null;
		if (edmToClrConverter.TryGetClrTypeNameDelegate(edmModel, edmTypeName, out clrTypeName))
		{
			return EdmExpressionEvaluator.FindEdmType(clrTypeName, edmModel);
		}
		return null;
	}
}
