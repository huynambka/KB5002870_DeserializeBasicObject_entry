using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class ODataPathParser
{
	internal static readonly Regex ContentIdRegex = PlatformHelper.CreateCompiled("^\\$[0-9]+$", RegexOptions.Singleline);

	private static readonly IList<string> EmptyList = new List<string>();

	private readonly Queue<string> segmentQueue = new Queue<string>();

	private readonly List<ODataPathSegment> parsedSegments = new List<ODataPathSegment>();

	private readonly ODataUriParserConfiguration configuration;

	private bool nextSegmentMustReferToMetadata;

	internal ODataPathParser(ODataUriParserConfiguration configuration)
	{
		this.configuration = configuration;
	}

	internal static void ExtractSegmentIdentifierAndParenthesisExpression(string segmentText, out string identifier, out string parenthesisExpression)
	{
		int num = segmentText.IndexOf('(');
		if (num < 0)
		{
			identifier = segmentText;
			parenthesisExpression = null;
		}
		else
		{
			if (segmentText[segmentText.Length - 1] != ')')
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			identifier = segmentText.Substring(0, num);
			parenthesisExpression = segmentText.Substring(num + 1, segmentText.Length - identifier.Length - 2);
		}
		if (identifier.Length == 0)
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_EmptySegmentInRequestUrl);
		}
	}

	internal IList<ODataPathSegment> ParsePath(ICollection<string> segments)
	{
		foreach (string segment in segments)
		{
			segmentQueue.Enqueue(segment);
		}
		string segmentText = null;
		try
		{
			while (TryGetNextSegmentText(out segmentText))
			{
				if (parsedSegments.Count == 0)
				{
					CreateFirstSegment(segmentText);
				}
				else
				{
					CreateNextSegment(segmentText);
				}
			}
		}
		catch (ODataUnrecognizedPathException ex)
		{
			ex.ParsedSegments = parsedSegments;
			ex.CurrentSegment = segmentText;
			ex.UnparsedSegments = segmentQueue.ToList();
			throw;
		}
		List<ODataPathSegment> list = new List<ODataPathSegment>(parsedSegments.Count);
		foreach (ODataPathSegment parsedSegment in parsedSegments)
		{
			list.Add(parsedSegment);
		}
		parsedSegments.Clear();
		return list;
	}

	private static bool TryBindingParametersAndMatchingOperationImport(string identifier, string parenthesisExpression, ODataUriParserConfiguration configuration, out ICollection<OperationSegmentParameter> boundParameters, out IEdmOperationImport matchingFunctionImport)
	{
		matchingFunctionImport = null;
		ICollection<FunctionParameterToken> splitParameters = null;
		if (!string.IsNullOrEmpty(parenthesisExpression))
		{
			if (!FunctionParameterParser.TrySplitOperationParameters(parenthesisExpression, configuration, out splitParameters))
			{
				IEdmOperationImport matchingOperationImport = null;
				if (FunctionOverloadResolver.ResolveOperationImportFromList(identifier, EmptyList, configuration.Model, out matchingOperationImport, configuration.Resolver))
				{
					IEdmTypeReference returnType = matchingOperationImport.Operation.ReturnType;
					IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((returnType is IEdmCollectionTypeReference) ? returnType : null);
					if (val != null && EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val)))
					{
						matchingFunctionImport = matchingOperationImport;
						boundParameters = null;
						return true;
					}
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
				}
				boundParameters = null;
				return false;
			}
		}
		else
		{
			splitParameters = new Collection<FunctionParameterToken>();
		}
		if (FunctionOverloadResolver.ResolveOperationImportFromList(identifier, splitParameters.Select((FunctionParameterToken k) => k.ParameterName).ToList(), configuration.Model, out matchingFunctionImport, configuration.Resolver))
		{
			IEdmOperation operation = matchingFunctionImport.Operation;
			boundParameters = FunctionCallBinder.BindSegmentParameters(configuration, operation, splitParameters);
			return true;
		}
		boundParameters = null;
		return false;
	}

	private static bool TryBindingParametersAndMatchingOperation(string identifier, string parenthesisExpression, IEdmType bindingType, ODataUriParserConfiguration configuration, out ICollection<OperationSegmentParameter> boundParameters, out IEdmOperation matchingOperation)
	{
		if (identifier != null && identifier.IndexOf(".", StringComparison.Ordinal) == -1 && (object)configuration.Resolver.GetType() == typeof(ODataUriResolver))
		{
			boundParameters = null;
			matchingOperation = null;
			return false;
		}
		matchingOperation = null;
		ICollection<FunctionParameterToken> splitParameters;
		if (!string.IsNullOrEmpty(parenthesisExpression))
		{
			if (!FunctionParameterParser.TrySplitOperationParameters(parenthesisExpression, configuration, out splitParameters))
			{
				IEdmOperation matchingOperation2 = null;
				if (FunctionOverloadResolver.ResolveOperationFromList(identifier, new List<string>(), bindingType, configuration.Model, out matchingOperation2, configuration.Resolver))
				{
					IEdmTypeReference returnType = matchingOperation2.ReturnType;
					IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((returnType is IEdmCollectionTypeReference) ? returnType : null);
					if (val != null && EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val)))
					{
						matchingOperation = matchingOperation2;
						boundParameters = null;
						return true;
					}
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
				}
				boundParameters = null;
				return false;
			}
		}
		else
		{
			splitParameters = new Collection<FunctionParameterToken>();
		}
		if (FunctionOverloadResolver.ResolveOperationFromList(identifier, splitParameters.Select((FunctionParameterToken k) => k.ParameterName).ToList(), bindingType, configuration.Model, out matchingOperation, configuration.Resolver))
		{
			boundParameters = FunctionCallBinder.BindSegmentParameters(configuration, matchingOperation, splitParameters);
			return true;
		}
		boundParameters = null;
		return false;
	}

	private static void CheckSingleResult(bool isSingleResult, string identifier)
	{
		if (!isSingleResult)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_CannotQueryCollections(identifier));
		}
	}

	private bool TryGetNextSegmentText(out string segmentText)
	{
		return TryGetNextSegmentText(previousSegmentWasEscapeMarker: false, out segmentText);
	}

	private bool TryGetNextSegmentText(bool previousSegmentWasEscapeMarker, out string segmentText)
	{
		if (segmentQueue.Count == 0)
		{
			segmentText = null;
			return false;
		}
		segmentText = segmentQueue.Dequeue();
		if (segmentText == "$")
		{
			nextSegmentMustReferToMetadata = true;
			return TryGetNextSegmentText(previousSegmentWasEscapeMarker: true, out segmentText);
		}
		if (!previousSegmentWasEscapeMarker)
		{
			nextSegmentMustReferToMetadata = false;
		}
		if (parsedSegments.Count > 0)
		{
			ThrowIfMustBeLeafSegment(parsedSegments[parsedSegments.Count - 1]);
		}
		return true;
	}

	private bool TryHandleAsKeySegment(string segmentText)
	{
		ODataPathSegment previous = parsedSegments[parsedSegments.Count - 1];
		KeySegment previousKeySegment = FindPreviousKeySegment();
		if (!nextSegmentMustReferToMetadata && SegmentKeyHandler.TryHandleSegmentAsKey(segmentText, previous, previousKeySegment, configuration.UrlKeyDelimiter, configuration.Resolver, out var keySegment, configuration.EnableUriTemplateParsing))
		{
			parsedSegments.Add(keySegment);
			return true;
		}
		return false;
	}

	private KeySegment FindPreviousKeySegment()
	{
		return (KeySegment)parsedSegments.LastOrDefault((ODataPathSegment s) => s is KeySegment);
	}

	private void ThrowIfMustBeLeafSegment(ODataPathSegment previous)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (previous is OperationImportSegment operationImportSegment)
		{
			foreach (IEdmOperationImport operationImport in operationImportSegment.OperationImports)
			{
				if (ExtensionMethods.IsActionImport(operationImport) || (ExtensionMethods.IsFunctionImport(operationImport) && !((IEdmFunctionImport)operationImport).Function.IsComposable))
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_MustBeLeafSegment(previous.Identifier));
				}
			}
		}
		if (previous is OperationSegment operationSegment)
		{
			foreach (IEdmOperation operation in operationSegment.Operations)
			{
				if (ExtensionMethods.IsAction(operation) || (ExtensionMethods.IsFunction(operation) && !((IEdmFunction)operation).IsComposable))
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_MustBeLeafSegment(previous.Identifier));
				}
			}
		}
		if (previous.TargetKind == RequestTargetKind.Batch || previous.TargetKind == RequestTargetKind.Metadata || previous.TargetKind == RequestTargetKind.PrimitiveValue || previous.TargetKind == RequestTargetKind.DynamicValue || previous.TargetKind == RequestTargetKind.EnumValue || previous.TargetKind == RequestTargetKind.MediaResource || previous.TargetKind == RequestTargetKind.VoidOperation || previous.TargetKind == RequestTargetKind.Nothing)
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_MustBeLeafSegment(previous.Identifier));
		}
	}

	private bool TryCreateCountSegment(string segmentText)
	{
		ExtractSegmentIdentifierAndParenthesisExpression(segmentText, out var identifier, out var parenthesisExpression);
		if (!IdentifierIs("$count", identifier))
		{
			return false;
		}
		if (parenthesisExpression != null)
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		ODataPathSegment oDataPathSegment = parsedSegments[parsedSegments.Count - 1];
		if ((oDataPathSegment.TargetKind != RequestTargetKind.Resource || oDataPathSegment.SingleResult) && oDataPathSegment.TargetKind != RequestTargetKind.Collection)
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CountNotSupported(oDataPathSegment.Identifier));
		}
		parsedSegments.Add(CountSegment.Instance);
		return true;
	}

	private bool TryCreateEntityReferenceSegment(string text)
	{
		ExtractSegmentIdentifierAndParenthesisExpression(text, out var identifier, out var parenthesisExpression);
		if (!IdentifierIs("$ref", identifier))
		{
			return false;
		}
		if (parenthesisExpression != null)
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		Stack<KeySegment> stack = new Stack<KeySegment>();
		while (parsedSegments[parsedSegments.Count - 1] is KeySegment item)
		{
			stack.Push(item);
			parsedSegments.Remove(item);
		}
		ODataPathSegment oDataPathSegment = parsedSegments[parsedSegments.Count - 1];
		if (!(oDataPathSegment is NavigationPropertySegment { TargetKind: RequestTargetKind.Resource } navigationPropertySegment))
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.PathParser_EntityReferenceNotSupported(oDataPathSegment.Identifier));
		}
		parsedSegments.Remove(oDataPathSegment);
		IEdmPathExpression bindingPath;
		IEdmNavigationSource val = parsedSegments[parsedSegments.Count - 1].TargetEdmNavigationSource.FindNavigationTarget(navigationPropertySegment.NavigationProperty, BindingPathHelper.MatchBindingPath, parsedSegments, out bindingPath);
		if (val == null)
		{
			throw ExceptionUtil.CreateResourceNotFoundError(((IEdmNamedElement)navigationPropertySegment.NavigationProperty).Name);
		}
		NavigationPropertyLinkSegment item2 = new NavigationPropertyLinkSegment(navigationPropertySegment.NavigationProperty, val);
		parsedSegments.Add(item2);
		while (stack.Count > 0)
		{
			parsedSegments.Add(stack.Pop());
		}
		if (TryGetNextSegmentText(out var _))
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_MustBeLeafSegment("$ref"));
		}
		return true;
	}

	private bool TryBindKeyFromParentheses(string parenthesesSection)
	{
		if (parenthesesSection == null)
		{
			return false;
		}
		ODataPathSegment previous = parsedSegments[parsedSegments.Count - 1];
		KeySegment previousKeySegment = FindPreviousKeySegment();
		if (!SegmentKeyHandler.TryCreateKeySegmentFromParentheses(previous, previousKeySegment, parenthesesSection, configuration.Resolver, out var keySegment, configuration.EnableUriTemplateParsing))
		{
			return false;
		}
		parsedSegments.Add(keySegment);
		return true;
	}

	private bool TryCreateValueSegment(string text)
	{
		ExtractSegmentIdentifierAndParenthesisExpression(text, out var identifier, out var parenthesisExpression);
		if (!IdentifierIs("$value", identifier))
		{
			return false;
		}
		if (parenthesisExpression != null)
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		ODataPathSegment oDataPathSegment = parsedSegments[parsedSegments.Count - 1];
		ODataPathSegment oDataPathSegment2 = new ValueSegment(oDataPathSegment.EdmType);
		if (oDataPathSegment.TargetKind == RequestTargetKind.Primitive || oDataPathSegment.TargetKind == RequestTargetKind.Enum)
		{
			oDataPathSegment2.CopyValuesFrom(oDataPathSegment);
		}
		else
		{
			oDataPathSegment2.TargetEdmType = oDataPathSegment.TargetEdmType;
		}
		oDataPathSegment2.Identifier = "$value";
		oDataPathSegment2.SingleResult = true;
		CheckSingleResult(oDataPathSegment.SingleResult, oDataPathSegment.Identifier);
		if (oDataPathSegment.TargetKind == RequestTargetKind.Primitive)
		{
			oDataPathSegment2.TargetKind = RequestTargetKind.PrimitiveValue;
		}
		else if (oDataPathSegment.TargetKind == RequestTargetKind.Enum)
		{
			oDataPathSegment2.TargetKind = RequestTargetKind.EnumValue;
		}
		else if (oDataPathSegment.TargetKind == RequestTargetKind.Dynamic)
		{
			oDataPathSegment2.TargetKind = RequestTargetKind.DynamicValue;
		}
		else
		{
			oDataPathSegment2.TargetKind = RequestTargetKind.MediaResource;
		}
		parsedSegments.Add(oDataPathSegment2);
		return true;
	}

	private void CreateDynamicPathSegment(ODataPathSegment previous, string identifier, string parenthesisExpression)
	{
		if (configuration.ParseDynamicPathSegmentFunc != null)
		{
			ICollection<ODataPathSegment> collection = configuration.ParseDynamicPathSegmentFunc(previous, identifier, parenthesisExpression);
			parsedSegments.AddRange(collection);
			return;
		}
		if (previous == null)
		{
			throw ExceptionUtil.CreateResourceNotFoundError(identifier);
		}
		CheckSingleResult(previous.SingleResult, previous.Identifier);
		if (previous.TargetEdmType != null && !previous.TargetEdmType.IsOpenType())
		{
			throw ExceptionUtil.CreateResourceNotFoundError(identifier);
		}
		if (parenthesisExpression != null)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.OpenNavigationPropertiesNotSupportedOnOpenTypes(identifier));
		}
		ODataPathSegment item = new DynamicPathSegment(identifier);
		parsedSegments.Add(item);
	}

	private void CreateNamedStreamSegment(ODataPathSegment previous, IEdmProperty streamProperty)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		ODataPathSegment oDataPathSegment = new PropertySegment((IEdmStructuralProperty)streamProperty);
		oDataPathSegment.TargetKind = RequestTargetKind.MediaResource;
		oDataPathSegment.SingleResult = true;
		oDataPathSegment.TargetEdmType = previous.TargetEdmType;
		parsedSegments.Add(oDataPathSegment);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri parsing does not go through the same resolvers/settings that payload reading/writing does.")]
	private void CreateFirstSegment(string segmentText)
	{
		ExtractSegmentIdentifierAndParenthesisExpression(segmentText, out var identifier, out var parenthesisExpression);
		if (IdentifierIs("$metadata", identifier))
		{
			if (parenthesisExpression != null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			parsedSegments.Add(MetadataSegment.Instance);
			return;
		}
		if (IdentifierIs("$batch", identifier))
		{
			if (parenthesisExpression != null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			parsedSegments.Add(BatchSegment.Instance);
			return;
		}
		if (IdentifierIs("$count", identifier))
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_CountOnRoot);
		}
		if (configuration.BatchReferenceCallback != null && ContentIdRegex.IsMatch(identifier))
		{
			if (parenthesisExpression != null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			BatchReferenceSegment batchReferenceSegment = configuration.BatchReferenceCallback(identifier);
			if (batchReferenceSegment != null)
			{
				parsedSegments.Add(batchReferenceSegment);
				return;
			}
		}
		if (!TryCreateSegmentForNavigationSource(identifier, parenthesisExpression) && !TryCreateSegmentForOperationImport(identifier, parenthesisExpression))
		{
			CreateDynamicPathSegment(null, identifier, parenthesisExpression);
		}
	}

	private bool TryCreateSegmentForNavigationSource(string identifier, string parenthesisExpression)
	{
		ODataPathSegment oDataPathSegment = null;
		IEdmNavigationSource val = configuration.Resolver.ResolveNavigationSource(configuration.Model, identifier);
		IEdmEntitySet entitySet;
		IEdmSingleton singleton;
		if ((entitySet = (IEdmEntitySet)(object)((val is IEdmEntitySet) ? val : null)) != null)
		{
			EntitySetSegment entitySetSegment = new EntitySetSegment(entitySet);
			entitySetSegment.Identifier = identifier;
			oDataPathSegment = entitySetSegment;
		}
		else if ((singleton = (IEdmSingleton)(object)((val is IEdmSingleton) ? val : null)) != null)
		{
			SingletonSegment singletonSegment = new SingletonSegment(singleton);
			singletonSegment.Identifier = identifier;
			oDataPathSegment = singletonSegment;
		}
		if (oDataPathSegment != null)
		{
			parsedSegments.Add(oDataPathSegment);
			TryBindKeyFromParentheses(parenthesisExpression);
			return true;
		}
		return false;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri parsing does not go through the same resolvers/settings that payload reading/writing does.")]
	[SuppressMessage("Microsoft.Globalization", "CA1305:Do not use string.format", Justification = "Will be removed when string freeze is over.")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "IEdmModel", Justification = "The spelling is correct.")]
	private bool TryCreateSegmentForOperationImport(string identifier, string parenthesisExpression)
	{
		if (!TryBindingParametersAndMatchingOperationImport(identifier, parenthesisExpression, configuration, out var boundParameters, out var matchingFunctionImport))
		{
			return false;
		}
		IEdmTypeReference returnType = matchingFunctionImport.Operation.ReturnType;
		IEdmEntitySetBase entitySet = null;
		if (returnType != null)
		{
			entitySet = matchingFunctionImport.GetTargetEntitySet(null, configuration.Model);
		}
		ODataPathSegment oDataPathSegment = new OperationImportSegment(matchingFunctionImport, entitySet, boundParameters);
		parsedSegments.Add(oDataPathSegment);
		TryBindKeySegmentIfNoResolvedParametersAndParathesisValueExsts(parenthesisExpression, returnType, boundParameters, oDataPathSegment);
		return true;
	}

	private void TryBindKeySegmentIfNoResolvedParametersAndParathesisValueExsts(string parenthesisExpression, IEdmTypeReference returnType, ICollection<OperationSegmentParameter> resolvedParameters, ODataPathSegment segment)
	{
		IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((returnType is IEdmCollectionTypeReference) ? returnType : null);
		if (val != null && EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val)) && resolvedParameters == null && parenthesisExpression != null && TryBindKeyFromParentheses(parenthesisExpression))
		{
			ThrowIfMustBeLeafSegment(segment);
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri parsing does not go through the same resolvers/settings that payload reading/writing does.")]
	[SuppressMessage("Microsoft.Globalization", "CA1305:Do not use string.format", Justification = "Will be removed when string freeze is over.")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "IEdmModel", Justification = "The spelling is correct.")]
	private bool TryCreateSegmentForOperation(ODataPathSegment previousSegment, string identifier, string parenthesisExpression)
	{
		IEdmType val = previousSegment?.EdmType;
		if (!TryBindingParametersAndMatchingOperation(identifier, parenthesisExpression, val, configuration, out var boundParameters, out var matchingOperation))
		{
			return false;
		}
		if (!UriEdmHelpers.IsBindingTypeValid(val))
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_OperationSegmentBoundToANonEntityType);
		}
		if (previousSegment != null && val == null)
		{
			throw new ODataException(Strings.FunctionCallBinder_CallingFunctionOnOpenProperty(identifier));
		}
		IEdmTypeReference returnType = matchingOperation.ReturnType;
		IEdmEntitySetBase entitySet = null;
		if (returnType != null)
		{
			IEdmNavigationSource source = previousSegment?.TargetEdmNavigationSource;
			entitySet = matchingOperation.GetTargetEntitySet(source, configuration.Model);
		}
		if (previousSegment is BatchReferenceSegment)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_BatchedActionOnEntityCreatedInSameChangeset(identifier));
		}
		OperationSegment operationSegment = new OperationSegment(matchingOperation, boundParameters, entitySet);
		operationSegment.Identifier = identifier;
		ODataPathSegment oDataPathSegment = operationSegment;
		parsedSegments.Add(oDataPathSegment);
		TryBindKeySegmentIfNoResolvedParametersAndParathesisValueExsts(parenthesisExpression, returnType, boundParameters, oDataPathSegment);
		return true;
	}

	private void CreateNextSegment(string text)
	{
		if (TryCreateValueSegment(text))
		{
			return;
		}
		ODataPathSegment oDataPathSegment = parsedSegments[parsedSegments.Count - 1];
		if (oDataPathSegment.TargetKind == RequestTargetKind.Primitive)
		{
			throw ExceptionUtil.ResourceNotFoundError(Strings.RequestUriProcessor_ValueSegmentAfterScalarPropertySegment(oDataPathSegment.Identifier, text));
		}
		if (TryCreateEntityReferenceSegment(text) || TryCreateCountSegment(text))
		{
			return;
		}
		ExtractSegmentIdentifierAndParenthesisExpression(text, out var identifier, out var parenthesisExpression);
		if (oDataPathSegment.SingleResult && oDataPathSegment.TargetEdmType != null && TryBindProperty(identifier, out var projectedProperty))
		{
			CheckSingleResult(oDataPathSegment.SingleResult, oDataPathSegment.Identifier);
			CreatePropertySegment(oDataPathSegment, projectedProperty, parenthesisExpression);
		}
		else if (!TryCreateTypeNameSegment(oDataPathSegment, identifier, parenthesisExpression) && !TryCreateSegmentForOperation(oDataPathSegment, identifier, parenthesisExpression) && (!configuration.UrlKeyDelimiter.EnableKeyAsSegment || !TryHandleAsKeySegment(text)))
		{
			if (configuration.EnableUriTemplateParsing && UriTemplateParser.IsValidTemplateLiteral(text))
			{
				parsedSegments.Add(new PathTemplateSegment(text));
			}
			else
			{
				CreateDynamicPathSegment(oDataPathSegment, identifier, parenthesisExpression);
			}
		}
	}

	private bool TryBindProperty(string identifier, out IEdmProperty projectedProperty)
	{
		ODataPathSegment oDataPathSegment = parsedSegments[parsedSegments.Count - 1];
		projectedProperty = null;
		IEdmType targetEdmType = oDataPathSegment.TargetEdmType;
		IEdmStructuredType val = (IEdmStructuredType)(object)((targetEdmType is IEdmStructuredType) ? targetEdmType : null);
		if (val == null)
		{
			IEdmType targetEdmType2 = oDataPathSegment.TargetEdmType;
			IEdmCollectionType val2 = (IEdmCollectionType)(object)((targetEdmType2 is IEdmCollectionType) ? targetEdmType2 : null);
			if (val2 != null)
			{
				IEdmType definition = val2.ElementType.Definition;
				val = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
			}
		}
		if (val == null)
		{
			return false;
		}
		projectedProperty = configuration.Resolver.ResolveProperty(val, identifier);
		return projectedProperty != null;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri parsing does not go through the same resolvers/settings that payload reading/writing does.")]
	private bool TryCreateTypeNameSegment(ODataPathSegment previous, string identifier, string parenthesisExpression)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		IEdmType val;
		if (previous.TargetEdmType == null || (val = (IEdmType)(object)UriEdmHelpers.FindTypeFromModel(configuration.Model, identifier, configuration.Resolver)) == null)
		{
			return false;
		}
		IEdmType val2 = previous.TargetEdmType;
		if ((int)val2.TypeKind == 4)
		{
			val2 = ((IEdmCollectionType)val2).ElementType.Definition;
		}
		if (!EdmTypeSemantics.IsOrInheritsFrom(val, val2) && !EdmTypeSemantics.IsOrInheritsFrom(val2, val))
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_InvalidTypeIdentifier_UnrelatedType(ExtensionMethods.FullTypeName(val), ExtensionMethods.FullTypeName(val2)));
		}
		IEdmType val3 = val;
		if ((int)previous.EdmType.TypeKind == 4)
		{
			IEdmEntityType val4 = (IEdmEntityType)(object)((val3 is IEdmEntityType) ? val3 : null);
			if (val4 != null)
			{
				val3 = (IEdmType)new EdmCollectionType((IEdmTypeReference)new EdmEntityTypeReference(val4, false));
			}
			else
			{
				IEdmComplexType val5 = (IEdmComplexType)(object)((val3 is IEdmComplexType) ? val3 : null);
				if (val5 == null)
				{
					throw new ODataException(Strings.PathParser_TypeCastOnlyAllowedAfterStructuralCollection(identifier));
				}
				val3 = (IEdmType)new EdmCollectionType((IEdmTypeReference)new EdmComplexTypeReference(val5, false));
			}
		}
		TypeSegment typeSegment = new TypeSegment(val3, previous.EdmType, previous.TargetEdmNavigationSource);
		typeSegment.Identifier = identifier;
		typeSegment.TargetKind = previous.TargetKind;
		typeSegment.SingleResult = previous.SingleResult;
		typeSegment.TargetEdmType = val;
		ODataPathSegment item = typeSegment;
		parsedSegments.Add(item);
		TryBindKeyFromParentheses(parenthesisExpression);
		return true;
	}

	[SuppressMessage("Microsoft.Globalization", "CA1305:Do not use string.format", Justification = "Will be removed when string freeze is over.")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "IEdmModel", Justification = "The spelling is correct.")]
	private void CreatePropertySegment(ODataPathSegment previous, IEdmProperty property, string queryPortion)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		if (EdmTypeSemantics.IsStream(property.Type))
		{
			if (queryPortion != null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			CreateNamedStreamSegment(previous, property);
			return;
		}
		ODataPathSegment oDataPathSegment = null;
		if ((int)property.PropertyKind == 2)
		{
			IEdmNavigationProperty val = (IEdmNavigationProperty)property;
			IEdmNavigationSource val2 = null;
			if (previous.TargetEdmNavigationSource != null)
			{
				val2 = previous.TargetEdmNavigationSource.FindNavigationTarget(val, BindingPathHelper.MatchBindingPath, parsedSegments, out var _);
			}
			if ((int)ExtensionMethods.TargetMultiplicity(val) == 2 && val2 is IEdmUnknownEntitySet)
			{
				throw new ODataException(Strings.RequestUriProcessor_TargetEntitySetNotFound(((IEdmNamedElement)property).Name));
			}
			oDataPathSegment = new NavigationPropertySegment(val, val2);
		}
		else
		{
			oDataPathSegment = new PropertySegment((IEdmStructuralProperty)property);
			EdmTypeKind val3 = ExtensionMethods.TypeKind(property.Type);
			switch (val3 - 3)
			{
			case 0:
				oDataPathSegment.TargetKind = RequestTargetKind.Resource;
				oDataPathSegment.TargetEdmNavigationSource = previous.TargetEdmNavigationSource;
				break;
			case 1:
				if (property.Type.IsStructuredCollectionType())
				{
					oDataPathSegment.TargetKind = RequestTargetKind.Resource;
					oDataPathSegment.TargetEdmNavigationSource = previous.TargetEdmNavigationSource;
				}
				oDataPathSegment.TargetKind = RequestTargetKind.Collection;
				break;
			case 3:
				oDataPathSegment.TargetKind = RequestTargetKind.Enum;
				break;
			default:
				oDataPathSegment.TargetKind = RequestTargetKind.Primitive;
				break;
			}
		}
		parsedSegments.Add(oDataPathSegment);
		if (queryPortion != null && (!EdmTypeSemantics.IsCollection(property.Type) || !EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(property.Type)))))
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		TryBindKeyFromParentheses(queryPortion);
	}

	private bool IdentifierIs(string expected, string identifier)
	{
		return string.Equals(expected, identifier, configuration.EnableCaseInsensitiveUriFunctionIdentifier ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
	}
}
