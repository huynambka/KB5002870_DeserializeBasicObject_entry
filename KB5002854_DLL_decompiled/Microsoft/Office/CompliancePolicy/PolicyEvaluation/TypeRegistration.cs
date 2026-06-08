using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal class TypeRegistration : ITypeRegistration
{
	private static readonly TypeRegistration instance = new TypeRegistration();

	public static TypeRegistration Instance => instance;

	private IDictionary<string, CreateConditionFn> PredicateFactories { get; set; }

	private IDictionary<string, CreateTextExtractorFn> TextExtractorFactories { get; set; }

	private IDictionary<string, CreateNumericExtractorFn> NumericExtractorFactorties { get; set; }

	private IDictionary<string, CreateFunctionalProcessorFn> FunctionalProcessorFactories { get; set; }

	private IDictionary<string, CreateTextScanProcessorFn> TextScanProcessorFactories { get; set; }

	private TypeRegistration()
	{
		PredicateFactories = new Dictionary<string, CreateConditionFn>
		{
			{
				"true",
				TrueCondition.Create
			},
			{
				"false",
				FalseCondition.Create
			},
			{
				"not",
				NotCondition.Create
			},
			{
				"and",
				AndCondition.Create
			},
			{
				"or",
				OrCondition.Create
			},
			{
				"queryMatch",
				QueryPredicate.Create
			},
			{
				"equal",
				EqualPredicate.Create
			},
			{
				"exists",
				ExistsPredicate.Create
			},
			{
				"greaterThan",
				GreaterThanPredicate.Create
			},
			{
				"greaterThanOrEqual",
				GreaterThanOrEqualPredicate.Create
			},
			{
				"is",
				IsPredicate.Create
			},
			{
				"lessThan",
				LessThanPredicate.Create
			},
			{
				"lessThanOrEqual",
				LessThanOrEqualPredicate.Create
			},
			{
				"notEqual",
				NotEqualPredicate.Create
			},
			{
				"notExists",
				NotExistsPredicate.Create
			},
			{
				"textQueryMatch",
				TextQueryPredicate.Create
			},
			{
				"auditOperations",
				AuditOperationsPredicate.Create
			},
			{
				"NameValuesPairConfiguration",
				NameValuesPairConfigurationPredicate.Create
			},
			{
				"contentMetadataContains",
				ContentMetadataContainsPredicate.Create
			},
			{
				"isMemberOf",
				IsMemberOfPredicate.Create
			},
			{
				"containsDataClassification",
				ContentContainsSensitiveInformationPredicate.Create
			},
			{
				"containsClassification",
				(ConditionData data, CreationContext context, Loader loader) => new ContainsClassificationPredicate(data, context)
			},
			{
				"numericMatch",
				NumericMatchPredicate.Create
			},
			{
				"isEmpty",
				IsEmptyPredicate.Create
			},
			{
				"textScan",
				TextScanPredicate.Create
			}
		};
		TextExtractorFactories = new Dictionary<string, CreateTextExtractorFn>
		{
			{
				"textConstant",
				ConstantTextExtractor.Create
			},
			{
				"numberToText",
				NumberToTextExtractor.Create
			},
			{
				"concat",
				ConcatTextExtractor.Create
			},
			{
				"regexText",
				RegexTextExtractor.Create
			}
		};
		NumericExtractorFactorties = new Dictionary<string, CreateNumericExtractorFn>
		{
			{
				"numericConstant",
				ConstantNumericExtractor.Create
			},
			{
				"textToNumber",
				TextToNumberExtractor.Create
			},
			{
				"add",
				ArithmeticExpressionExtractor.CreateAdd
			},
			{
				"subtract",
				ArithmeticExpressionExtractor.CreateSubtract
			},
			{
				"multiply",
				ArithmeticExpressionExtractor.CreateMultiply
			},
			{
				"divide",
				ArithmeticExpressionExtractor.CreateDivide
			},
			{
				"modulo",
				ArithmeticExpressionExtractor.CreateModulo
			},
			{
				"divideAndScale",
				ArithmeticExpressionExtractor.CreateDivideAndScale
			}
		};
		TextScanProcessorFactories = new Dictionary<string, CreateTextScanProcessorFn> { 
		{
			"regexMatch",
			RegexMatchProcessor.Create
		} };
		FunctionalProcessorFactories = new Dictionary<string, CreateFunctionalProcessorFn>(0);
	}

	public bool IsWorkloadOverridableCondition(string conditionName)
	{
		switch (conditionName)
		{
		case "true":
		case "false":
		case "not":
		case "and":
		case "or":
			return false;
		default:
			return true;
		}
	}

	public bool TryGetConditionFactory(string conditionName, out CreateConditionFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("conditionName", conditionName);
		return PredicateFactories.TryGetValue(conditionName, out createFn);
	}

	public bool TryGetActionFactory(string actionName, out CreateActionFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("actionName", actionName);
		createFn = null;
		return false;
	}

	public bool TryGetTextExtractorFactory(string textExtractorName, out CreateTextExtractorFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("textExtractorName", textExtractorName);
		return TextExtractorFactories.TryGetValue(textExtractorName, out createFn);
	}

	public bool TryGetNumericExtractorFactory(string numericExtractorName, out CreateNumericExtractorFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("numericExtractorName", numericExtractorName);
		return NumericExtractorFactorties.TryGetValue(numericExtractorName, out createFn);
	}

	public bool TryGetFunctionalProcessorFactory(string functionalProcessorName, out CreateFunctionalProcessorFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("functionalProcessorName", functionalProcessorName);
		return FunctionalProcessorFactories.TryGetValue(functionalProcessorName, out createFn);
	}

	public bool TryGetTextScanProcessorFactory(string textScanProcessorName, out CreateTextScanProcessorFn createFn)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("textScanProcessorName", textScanProcessorName);
		return TextScanProcessorFactories.TryGetValue(textScanProcessorName, out createFn);
	}
}
