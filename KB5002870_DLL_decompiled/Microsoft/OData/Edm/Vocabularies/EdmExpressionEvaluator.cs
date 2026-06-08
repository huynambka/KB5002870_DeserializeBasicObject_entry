using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm.Csdl;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmExpressionEvaluator
{
	private class DelayedExpressionContext
	{
		private readonly EdmExpressionEvaluator expressionEvaluator;

		private readonly IEdmStructuredValue context;

		public DelayedExpressionContext(EdmExpressionEvaluator expressionEvaluator, IEdmStructuredValue context)
		{
			this.expressionEvaluator = expressionEvaluator;
			this.context = context;
		}

		public IEdmValue Eval(IEdmExpression expression)
		{
			return expressionEvaluator.Eval(expression, context);
		}
	}

	private abstract class DelayedValue : IEdmDelayedValue
	{
		private readonly DelayedExpressionContext context;

		private IEdmValue value;

		public abstract IEdmExpression Expression { get; }

		public IEdmValue Value
		{
			get
			{
				if (value == null)
				{
					value = context.Eval(Expression);
				}
				return value;
			}
		}

		public DelayedValue(DelayedExpressionContext context)
		{
			this.context = context;
		}
	}

	private class DelayedRecordProperty : DelayedValue, IEdmPropertyValue, IEdmDelayedValue
	{
		private readonly IEdmPropertyConstructor constructor;

		public string Name => constructor.Name;

		public override IEdmExpression Expression => constructor.Value;

		public DelayedRecordProperty(DelayedExpressionContext context, IEdmPropertyConstructor constructor)
			: base(context)
		{
			this.constructor = constructor;
		}
	}

	private class DelayedCollectionElement : DelayedValue
	{
		private readonly IEdmExpression expression;

		public override IEdmExpression Expression => expression;

		public DelayedCollectionElement(DelayedExpressionContext context, IEdmExpression expression)
			: base(context)
		{
			this.expression = expression;
		}
	}

	private class CastCollectionValue : EdmElement, IEdmCollectionValue, IEdmValue, IEdmElement, IEnumerable<IEdmDelayedValue>, IEnumerable
	{
		private class CastCollectionValueEnumerator : IEnumerator<IEdmDelayedValue>, IEnumerator, IDisposable
		{
			private class DelayedCast : IEdmDelayedValue
			{
				private readonly IEdmDelayedValue delayedValue;

				private readonly IEdmTypeReference targetType;

				private IEdmValue value;

				public IEdmValue Value
				{
					get
					{
						if (value == null)
						{
							value = Cast(targetType, delayedValue.Value);
						}
						return value;
					}
				}

				public DelayedCast(IEdmTypeReference targetType, IEdmDelayedValue value)
				{
					delayedValue = value;
					this.targetType = targetType;
				}
			}

			private readonly CastCollectionValue value;

			private readonly IEnumerator<IEdmDelayedValue> enumerator;

			public IEdmDelayedValue Current => new DelayedCast(value.targetCollectionType.ElementType(), enumerator.Current);

			object IEnumerator.Current => Current;

			public CastCollectionValueEnumerator(CastCollectionValue value)
			{
				this.value = value;
				enumerator = value.collectionValue.Elements.GetEnumerator();
			}

			bool IEnumerator.MoveNext()
			{
				return enumerator.MoveNext();
			}

			void IEnumerator.Reset()
			{
				enumerator.Reset();
			}

			void IDisposable.Dispose()
			{
				enumerator.Dispose();
			}
		}

		private readonly IEdmCollectionTypeReference targetCollectionType;

		private readonly IEdmCollectionValue collectionValue;

		IEnumerable<IEdmDelayedValue> IEdmCollectionValue.Elements => this;

		IEdmTypeReference IEdmValue.Type => targetCollectionType;

		EdmValueKind IEdmValue.ValueKind => EdmValueKind.Collection;

		public CastCollectionValue(IEdmCollectionTypeReference targetCollectionType, IEdmCollectionValue collectionValue)
		{
			this.targetCollectionType = targetCollectionType;
			this.collectionValue = collectionValue;
		}

		IEnumerator<IEdmDelayedValue> IEnumerable<IEdmDelayedValue>.GetEnumerator()
		{
			return new CastCollectionValueEnumerator(this);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new CastCollectionValueEnumerator(this);
		}
	}

	private readonly IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions;

	private readonly Dictionary<IEdmLabeledExpression, DelayedValue> labeledValues = new Dictionary<IEdmLabeledExpression, DelayedValue>();

	private readonly Func<string, IEdmValue[], IEdmValue> lastChanceOperationApplier;

	private readonly Func<IEdmModel, IEdmType, string, string, IEdmExpression> getAnnotationExpressionForType;

	private readonly Func<IEdmModel, IEdmType, string, string, string, IEdmExpression> getAnnotationExpressionForProperty;

	private readonly IEdmModel edmModel;

	private Func<string, IEdmModel, IEdmType> resolveTypeFromName = (string typeName, IEdmModel edmModel) => FindEdmType(typeName, edmModel);

	protected Func<string, IEdmModel, IEdmType> ResolveTypeFromName
	{
		get
		{
			return resolveTypeFromName;
		}
		set
		{
			resolveTypeFromName = value;
		}
	}

	public EdmExpressionEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions)
	{
		this.builtInFunctions = builtInFunctions;
	}

	public EdmExpressionEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions, Func<string, IEdmValue[], IEdmValue> lastChanceOperationApplier)
		: this(builtInFunctions)
	{
		this.lastChanceOperationApplier = lastChanceOperationApplier;
	}

	public EdmExpressionEvaluator(IDictionary<IEdmOperation, Func<IEdmValue[], IEdmValue>> builtInFunctions, Func<string, IEdmValue[], IEdmValue> lastChanceOperationApplier, Func<IEdmModel, IEdmType, string, string, IEdmExpression> getAnnotationExpressionForType, Func<IEdmModel, IEdmType, string, string, string, IEdmExpression> getAnnotationExpressionForProperty, IEdmModel edmModel)
		: this(builtInFunctions, lastChanceOperationApplier)
	{
		this.getAnnotationExpressionForType = getAnnotationExpressionForType;
		this.getAnnotationExpressionForProperty = getAnnotationExpressionForProperty;
		this.edmModel = edmModel;
	}

	public IEdmValue Evaluate(IEdmExpression expression)
	{
		EdmUtil.CheckArgumentNull(expression, "expression");
		return Eval(expression, null);
	}

	public IEdmValue Evaluate(IEdmExpression expression, IEdmStructuredValue context)
	{
		EdmUtil.CheckArgumentNull(expression, "expression");
		return Eval(expression, context);
	}

	public IEdmValue Evaluate(IEdmExpression expression, IEdmStructuredValue context, IEdmTypeReference targetType)
	{
		EdmUtil.CheckArgumentNull(expression, "expression");
		EdmUtil.CheckArgumentNull(targetType, "targetType");
		return Cast(targetType, Eval(expression, context));
	}

	protected static IEdmType FindEdmType(string edmTypeName, IEdmModel edmModel)
	{
		return edmModel.FindDeclaredType(edmTypeName);
	}

	private static bool InRange(long value, long min, long max)
	{
		if (value >= min)
		{
			return value <= max;
		}
		return false;
	}

	private static bool FitsInSingle(double value)
	{
		if (value >= -3.4028234663852886E+38)
		{
			return value <= 3.4028234663852886E+38;
		}
		return false;
	}

	private static bool MatchesType(IEdmTypeReference targetType, IEdmValue operand)
	{
		return MatchesType(targetType, operand, testPropertyTypes: true);
	}

	private static bool MatchesType(IEdmTypeReference targetType, IEdmValue operand, bool testPropertyTypes)
	{
		IEdmTypeReference type = operand.Type;
		EdmValueKind valueKind = operand.ValueKind;
		if (type != null && valueKind != EdmValueKind.Null && type.Definition.IsOrInheritsFrom(targetType.Definition))
		{
			return true;
		}
		switch (valueKind)
		{
		case EdmValueKind.Binary:
			if (targetType.IsBinary())
			{
				IEdmBinaryTypeReference edmBinaryTypeReference = targetType.AsBinary();
				if (!edmBinaryTypeReference.IsUnbounded && edmBinaryTypeReference.MaxLength.HasValue)
				{
					return edmBinaryTypeReference.MaxLength.Value >= ((IEdmBinaryValue)operand).Value.Length;
				}
				return true;
			}
			break;
		case EdmValueKind.Boolean:
			return targetType.IsBoolean();
		case EdmValueKind.Date:
			return targetType.IsDate();
		case EdmValueKind.DateTimeOffset:
			return targetType.IsDateTimeOffset();
		case EdmValueKind.Decimal:
			return targetType.IsDecimal();
		case EdmValueKind.Guid:
			return targetType.IsGuid();
		case EdmValueKind.Null:
			return targetType.IsNullable;
		case EdmValueKind.Duration:
			return targetType.IsDuration();
		case EdmValueKind.String:
			if (targetType.IsString())
			{
				IEdmStringTypeReference edmStringTypeReference = targetType.AsString();
				if (!edmStringTypeReference.IsUnbounded && edmStringTypeReference.MaxLength.HasValue)
				{
					return edmStringTypeReference.MaxLength.Value >= ((IEdmStringValue)operand).Value.Length;
				}
				return true;
			}
			break;
		case EdmValueKind.TimeOfDay:
			return targetType.IsTimeOfDay();
		case EdmValueKind.Floating:
			if (!targetType.IsDouble())
			{
				if (targetType.IsSingle())
				{
					return FitsInSingle(((IEdmFloatingValue)operand).Value);
				}
				return false;
			}
			return true;
		case EdmValueKind.Integer:
			if (targetType.TypeKind() == EdmTypeKind.Primitive)
			{
				switch (targetType.AsPrimitive().PrimitiveKind())
				{
				case EdmPrimitiveTypeKind.Int16:
					return InRange(((IEdmIntegerValue)operand).Value, -32768L, 32767L);
				case EdmPrimitiveTypeKind.Int32:
					return InRange(((IEdmIntegerValue)operand).Value, -2147483648L, 2147483647L);
				case EdmPrimitiveTypeKind.SByte:
					return InRange(((IEdmIntegerValue)operand).Value, -128L, 127L);
				case EdmPrimitiveTypeKind.Byte:
					return InRange(((IEdmIntegerValue)operand).Value, 0L, 255L);
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.Single:
					return true;
				}
			}
			break;
		case EdmValueKind.Collection:
		{
			if (!targetType.IsCollection())
			{
				break;
			}
			IEdmTypeReference targetType2 = targetType.AsCollection().ElementType();
			foreach (IEdmDelayedValue element in ((IEdmCollectionValue)operand).Elements)
			{
				if (!MatchesType(targetType2, element.Value))
				{
					return false;
				}
			}
			return true;
		}
		case EdmValueKind.Enum:
			return ((IEdmEnumValue)operand).Type.Definition.IsEquivalentTo(targetType.Definition);
		case EdmValueKind.Structured:
			if (targetType.IsStructured())
			{
				return AssertOrMatchStructuredType(targetType.AsStructured(), (IEdmStructuredValue)operand, testPropertyTypes, null);
			}
			break;
		}
		return false;
	}

	private static IEdmValue Cast(IEdmTypeReference targetType, IEdmValue operand)
	{
		IEdmTypeReference type = operand.Type;
		EdmValueKind valueKind = operand.ValueKind;
		if ((type != null && valueKind != EdmValueKind.Null && type.Definition.IsOrInheritsFrom(targetType.Definition)) || targetType.TypeKind() == EdmTypeKind.None)
		{
			return operand;
		}
		bool flag = true;
		switch (valueKind)
		{
		case EdmValueKind.Collection:
			if (targetType.IsCollection())
			{
				return new CastCollectionValue(targetType.AsCollection(), (IEdmCollectionValue)operand);
			}
			flag = false;
			break;
		case EdmValueKind.Structured:
			if (targetType.IsStructured())
			{
				IEdmStructuredTypeReference edmStructuredTypeReference = targetType.AsStructured();
				List<IEdmPropertyValue> list = new List<IEdmPropertyValue>();
				flag = AssertOrMatchStructuredType(edmStructuredTypeReference, (IEdmStructuredValue)operand, testPropertyTypes: true, list);
				if (flag)
				{
					return new EdmStructuredValue(edmStructuredTypeReference, list);
				}
			}
			else
			{
				flag = false;
			}
			break;
		default:
			flag = MatchesType(targetType, operand);
			break;
		}
		if (!flag)
		{
			throw new InvalidOperationException(Strings.Edm_Evaluator_FailedTypeAssertion(targetType.ToTraceString()));
		}
		return operand;
	}

	private static bool AssertOrMatchStructuredType(IEdmStructuredTypeReference structuredTargetType, IEdmStructuredValue structuredValue, bool testPropertyTypes, List<IEdmPropertyValue> newProperties)
	{
		IEdmTypeReference type = structuredValue.Type;
		if (type != null && !structuredTargetType.StructuredDefinition().InheritsFrom(type.AsStructured().StructuredDefinition()))
		{
			return false;
		}
		HashSetInternal<IEdmPropertyValue> hashSetInternal = new HashSetInternal<IEdmPropertyValue>();
		foreach (IEdmStructuralProperty item in structuredTargetType.StructuralProperties())
		{
			IEdmPropertyValue edmPropertyValue = structuredValue.FindPropertyValue(item.Name);
			if (edmPropertyValue == null)
			{
				return false;
			}
			hashSetInternal.Add(edmPropertyValue);
			if (testPropertyTypes)
			{
				if (newProperties != null)
				{
					newProperties.Add(new EdmPropertyValue(edmPropertyValue.Name, Cast(item.Type, edmPropertyValue.Value)));
				}
				else if (!MatchesType(item.Type, edmPropertyValue.Value))
				{
					return false;
				}
			}
		}
		if (structuredTargetType.IsEntity())
		{
			foreach (IEdmNavigationProperty item2 in structuredTargetType.AsEntity().NavigationProperties())
			{
				IEdmPropertyValue edmPropertyValue2 = structuredValue.FindPropertyValue(item2.Name);
				if (edmPropertyValue2 == null)
				{
					return false;
				}
				if (testPropertyTypes && !MatchesType(item2.Type, edmPropertyValue2.Value, testPropertyTypes: false))
				{
					return false;
				}
				hashSetInternal.Add(edmPropertyValue2);
				newProperties?.Add(edmPropertyValue2);
			}
		}
		if (newProperties != null)
		{
			foreach (IEdmPropertyValue propertyValue in structuredValue.PropertyValues)
			{
				if (!hashSetInternal.Contains(propertyValue))
				{
					newProperties.Add(propertyValue);
				}
			}
		}
		return true;
	}

	private IEdmValue Eval(IEdmExpression expression, IEdmStructuredValue context)
	{
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.IntegerConstant:
			return (IEdmIntegerConstantExpression)expression;
		case EdmExpressionKind.StringConstant:
			return (IEdmStringConstantExpression)expression;
		case EdmExpressionKind.BinaryConstant:
			return (IEdmBinaryConstantExpression)expression;
		case EdmExpressionKind.BooleanConstant:
			return (IEdmBooleanConstantExpression)expression;
		case EdmExpressionKind.DateTimeOffsetConstant:
			return (IEdmDateTimeOffsetConstantExpression)expression;
		case EdmExpressionKind.DecimalConstant:
			return (IEdmDecimalConstantExpression)expression;
		case EdmExpressionKind.FloatingConstant:
			return (IEdmFloatingConstantExpression)expression;
		case EdmExpressionKind.GuidConstant:
			return (IEdmGuidConstantExpression)expression;
		case EdmExpressionKind.DurationConstant:
			return (IEdmDurationConstantExpression)expression;
		case EdmExpressionKind.DateConstant:
			return (IEdmDateConstantExpression)expression;
		case EdmExpressionKind.TimeOfDayConstant:
			return (IEdmTimeOfDayConstantExpression)expression;
		case EdmExpressionKind.Null:
			return (IEdmNullExpression)expression;
		case EdmExpressionKind.Path:
		{
			if (context == null)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoContextPath);
			}
			IEdmPathExpression edmPathExpression = (IEdmPathExpression)expression;
			IEdmValue edmValue = context;
			foreach (string pathSegment in edmPathExpression.PathSegments)
			{
				if (pathSegment.Contains("@"))
				{
					string[] array2 = pathSegment.Split('@');
					string text = array2[0];
					string text2 = array2[1];
					IEdmExpression edmExpression = null;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string[] array3 = text2.Split('#');
						if (array3.Length <= 2)
						{
							string text3 = array3[0];
							string text4 = ((array3.Length == 2) ? array3[1] : null);
							if (string.IsNullOrWhiteSpace(text) && getAnnotationExpressionForType != null)
							{
								edmExpression = getAnnotationExpressionForType(edmModel, context.Type.Definition, text3, text4);
							}
							else if (!string.IsNullOrWhiteSpace(text) && getAnnotationExpressionForProperty != null)
							{
								edmExpression = getAnnotationExpressionForProperty(edmModel, context.Type.Definition, text, text3, text4);
							}
						}
					}
					if (edmExpression == null)
					{
						edmValue = null;
						break;
					}
					edmValue = Eval(edmExpression, context);
					continue;
				}
				if (pathSegment == "$count")
				{
					if (edmValue is IEdmCollectionValue edmCollectionValue)
					{
						edmValue = new EdmIntegerConstant(edmCollectionValue.Elements.Count());
						continue;
					}
					edmValue = null;
					break;
				}
				if (pathSegment.Contains("."))
				{
					if (edmModel == null)
					{
						throw new InvalidOperationException(Strings.Edm_Evaluator_TypeCastNeedsEdmModel);
					}
					IEdmType edmType = resolveTypeFromName(pathSegment, edmModel);
					if (edmType == null)
					{
						edmValue = null;
						break;
					}
					IEdmTypeReference type2 = edmValue.Type;
					EdmValueKind valueKind = edmValue.ValueKind;
					switch (valueKind)
					{
					case EdmValueKind.Collection:
					{
						List<IEdmDelayedValue> list5 = new List<IEdmDelayedValue>();
						IEdmCollectionValue edmCollectionValue2 = edmValue as IEdmCollectionValue;
						foreach (IEdmDelayedValue element in edmCollectionValue2.Elements)
						{
							if (element.Value.Type.Definition.IsOrInheritsFrom(edmType))
							{
								list5.Add(element);
							}
						}
						edmValue = new EdmCollectionValue(new EdmCollectionTypeReference(new EdmCollectionType(edmType.GetTypeReference(isNullable: false))), list5);
						continue;
					}
					case EdmValueKind.Structured:
						if (valueKind != EdmValueKind.Structured || type2.Definition.IsOrInheritsFrom(edmType))
						{
							continue;
						}
						break;
					}
					edmValue = null;
					break;
				}
				edmValue = FindProperty(pathSegment, edmValue);
				if (edmValue != null)
				{
					continue;
				}
				throw new InvalidOperationException(Strings.Edm_Evaluator_UnboundPath(pathSegment));
			}
			return edmValue;
		}
		case EdmExpressionKind.PropertyPath:
		case EdmExpressionKind.NavigationPropertyPath:
		{
			EdmUtil.CheckArgumentNull(context, "context");
			IEdmPathExpression edmPathExpression2 = (IEdmPathExpression)expression;
			IEdmValue edmValue2 = context;
			{
				foreach (string pathSegment2 in edmPathExpression2.PathSegments)
				{
					edmValue2 = FindProperty(pathSegment2, edmValue2);
					if (edmValue2 == null)
					{
						throw new InvalidOperationException(Strings.Edm_Evaluator_UnboundPath(pathSegment2));
					}
				}
				return edmValue2;
			}
		}
		case EdmExpressionKind.FunctionApplication:
		{
			IEdmApplyExpression edmApplyExpression = (IEdmApplyExpression)expression;
			IEdmFunction appliedFunction = edmApplyExpression.AppliedFunction;
			if (appliedFunction != null)
			{
				IList<IEdmExpression> list2 = edmApplyExpression.Arguments.ToList();
				IEdmValue[] array = new IEdmValue[list2.Count()];
				int num2 = 0;
				foreach (IEdmExpression item in list2)
				{
					array[num2++] = Eval(item, context);
				}
				if (builtInFunctions.TryGetValue(appliedFunction, out var value2))
				{
					return value2(array);
				}
				if (lastChanceOperationApplier != null)
				{
					return lastChanceOperationApplier(appliedFunction.FullName(), array);
				}
			}
			throw new InvalidOperationException(Strings.Edm_Evaluator_UnboundFunction((appliedFunction != null) ? appliedFunction.ToTraceString() : string.Empty));
		}
		case EdmExpressionKind.If:
		{
			IEdmIfExpression edmIfExpression = (IEdmIfExpression)expression;
			if (((IEdmBooleanValue)Eval(edmIfExpression.TestExpression, context)).Value)
			{
				return Eval(edmIfExpression.TrueExpression, context);
			}
			return Eval(edmIfExpression.FalseExpression, context);
		}
		case EdmExpressionKind.IsType:
		{
			IEdmIsTypeExpression edmIsTypeExpression = (IEdmIsTypeExpression)expression;
			IEdmValue operand2 = Eval(edmIsTypeExpression.Operand, context);
			IEdmTypeReference type4 = edmIsTypeExpression.Type;
			return new EdmBooleanConstant(MatchesType(type4, operand2));
		}
		case EdmExpressionKind.Cast:
		{
			IEdmCastExpression edmCastExpression = (IEdmCastExpression)expression;
			IEdmValue operand = Eval(edmCastExpression.Operand, context);
			IEdmTypeReference type3 = edmCastExpression.Type;
			return Cast(type3, operand);
		}
		case EdmExpressionKind.Record:
		{
			IEdmRecordExpression edmRecordExpression = (IEdmRecordExpression)expression;
			DelayedExpressionContext context2 = new DelayedExpressionContext(this, context);
			List<IEdmPropertyValue> list4 = new List<IEdmPropertyValue>();
			foreach (IEdmPropertyConstructor property in edmRecordExpression.Properties)
			{
				list4.Add(new DelayedRecordProperty(context2, property));
			}
			return new EdmStructuredValue((edmRecordExpression.DeclaredType != null) ? edmRecordExpression.DeclaredType.AsStructured() : null, list4);
		}
		case EdmExpressionKind.Collection:
		{
			IEdmCollectionExpression edmCollectionExpression = (IEdmCollectionExpression)expression;
			DelayedExpressionContext delayedContext = new DelayedExpressionContext(this, context);
			List<IEdmDelayedValue> list3 = new List<IEdmDelayedValue>();
			foreach (IEdmExpression element2 in edmCollectionExpression.Elements)
			{
				list3.Add(MapLabeledExpressionToDelayedValue(element2, delayedContext, context));
			}
			return new EdmCollectionValue((edmCollectionExpression.DeclaredType != null) ? edmCollectionExpression.DeclaredType.AsCollection() : null, list3);
		}
		case EdmExpressionKind.LabeledExpressionReference:
			return MapLabeledExpressionToDelayedValue(((IEdmLabeledExpressionReferenceExpression)expression).ReferencedLabeledExpression, null, context).Value;
		case EdmExpressionKind.Labeled:
			return MapLabeledExpressionToDelayedValue(expression, new DelayedExpressionContext(this, context), context).Value;
		case EdmExpressionKind.EnumMember:
		{
			IEdmEnumMemberExpression edmEnumMemberExpression = (IEdmEnumMemberExpression)expression;
			List<IEdmEnumMember> list = edmEnumMemberExpression.EnumMembers.ToList();
			IEdmEnumType declaringType = list.First().DeclaringType;
			IEdmEnumTypeReference type = new EdmEnumTypeReference(declaringType, isNullable: false);
			if (list.Count() == 1)
			{
				return new EdmEnumValue(type, edmEnumMemberExpression.EnumMembers.Single());
			}
			if (!declaringType.IsFlags || !EdmEnumValueParser.IsEnumIntegerType(declaringType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Type {0} cannot be assigned with multi-values.", new object[1] { declaringType.FullName() }));
			}
			long num = 0L;
			foreach (IEdmEnumMember item2 in list)
			{
				long value = item2.Value.Value;
				num |= value;
			}
			return new EdmEnumValue(type, new EdmEnumMemberValue(num));
		}
		default:
			throw new InvalidOperationException(Strings.Edm_Evaluator_UnrecognizedExpressionKind(((int)expression.ExpressionKind).ToString(CultureInfo.InvariantCulture)));
		}
	}

	private IEdmDelayedValue MapLabeledExpressionToDelayedValue(IEdmExpression expression, DelayedExpressionContext delayedContext, IEdmStructuredValue context)
	{
		if (!(expression is IEdmLabeledExpression edmLabeledExpression))
		{
			return new DelayedCollectionElement(delayedContext, expression);
		}
		if (labeledValues.TryGetValue(edmLabeledExpression, out var value))
		{
			return value;
		}
		value = new DelayedCollectionElement(delayedContext ?? new DelayedExpressionContext(this, context), edmLabeledExpression.Expression);
		labeledValues[edmLabeledExpression] = value;
		return value;
	}

	private static IEdmValue FindProperty(string name, IEdmValue context)
	{
		IEdmValue result = null;
		if (context is IEdmStructuredValue edmStructuredValue)
		{
			IEdmPropertyValue edmPropertyValue = edmStructuredValue.FindPropertyValue(name);
			if (edmPropertyValue != null)
			{
				result = edmPropertyValue.Value;
			}
		}
		return result;
	}
}
