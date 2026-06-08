using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class FunctionCallBinder : BinderBase
{
	private static readonly string[] UnboundFunctionNames = new string[2] { "cast", "isof" };

	internal FunctionCallBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
		: base(bindMethod, state)
	{
	}

	internal static void TypePromoteArguments(FunctionSignatureWithReturnType signature, List<QueryNode> argumentNodes)
	{
		for (int i = 0; i < argumentNodes.Count; i++)
		{
			SingleValueNode source = (SingleValueNode)argumentNodes[i];
			IEdmTypeReference targetTypeReference = signature.ArgumentTypes[i];
			argumentNodes[i] = MetadataBindingUtils.ConvertToTypeIfNeeded(source, targetTypeReference);
		}
	}

	internal static SingleValueNode[] ValidateArgumentsAreSingleValue(string functionName, List<QueryNode> argumentNodes)
	{
		ExceptionUtils.CheckArgumentNotNull(functionName, "functionCallToken");
		ExceptionUtils.CheckArgumentNotNull(argumentNodes, "argumentNodes");
		SingleValueNode[] array = new SingleValueNode[argumentNodes.Count];
		for (int i = 0; i < argumentNodes.Count; i++)
		{
			if (!(argumentNodes[i] is SingleValueNode singleValueNode))
			{
				throw new ODataException(Strings.MetadataBinder_FunctionArgumentNotSingleValue(functionName));
			}
			array[i] = singleValueNode;
		}
		return array;
	}

	internal static FunctionSignatureWithReturnType MatchSignatureToUriFunction(string functionName, SingleValueNode[] argumentNodes, FunctionSignatureWithReturnType[] signatures)
	{
		IEdmTypeReference[] array = argumentNodes.Select((SingleValueNode s) => s.TypeReference).ToArray();
		int argumentCount = array.Length;
		FunctionSignatureWithReturnType functionSignatureWithReturnType;
		if (array.All((IEdmTypeReference a) => a == null) && argumentCount > 0)
		{
			functionSignatureWithReturnType = signatures.FirstOrDefault((FunctionSignatureWithReturnType candidateFunction) => candidateFunction.ArgumentTypes.Count() == argumentCount);
			if (functionSignatureWithReturnType == null)
			{
				throw new ODataException(Strings.FunctionCallBinder_CannotFindASuitableOverload(functionName, array.Count()));
			}
			functionSignatureWithReturnType = new FunctionSignatureWithReturnType(null, functionSignatureWithReturnType.ArgumentTypes);
		}
		else
		{
			functionSignatureWithReturnType = TypePromotionUtils.FindBestFunctionSignature(signatures, argumentNodes);
			if (functionSignatureWithReturnType == null)
			{
				throw new ODataException(Strings.MetadataBinder_NoApplicableFunctionFound(functionName, UriFunctionsHelper.BuildFunctionSignatureListDescription(functionName, signatures)));
			}
		}
		return functionSignatureWithReturnType;
	}

	internal static FunctionSignatureWithReturnType[] GetUriFunctionSignatures(string functionName)
	{
		FunctionSignatureWithReturnType[] signatures = null;
		FunctionSignatureWithReturnType[] signatures2 = null;
		bool flag = CustomUriFunctions.TryGetCustomFunction(functionName, out signatures);
		bool flag2 = BuiltInUriFunctions.TryGetBuiltInFunction(functionName, out signatures2);
		if (!flag && !flag2)
		{
			throw new ODataException(Strings.MetadataBinder_UnknownFunction(functionName));
		}
		if (!flag)
		{
			return signatures2;
		}
		if (!flag2)
		{
			return signatures;
		}
		return signatures2.Concat(signatures).ToArray();
	}

	internal QueryNode BindFunctionCall(FunctionCallToken functionCallToken)
	{
		ExceptionUtils.CheckArgumentNotNull(functionCallToken, "functionCallToken");
		ExceptionUtils.CheckArgumentNotNull(functionCallToken.Name, "functionCallToken.Name");
		QueryNode parent = null;
		if (state.ImplicitRangeVariable != null)
		{
			parent = ((functionCallToken.Source == null) ? NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable) : bindMethod(functionCallToken.Source));
		}
		if (TryBindIdentifier(functionCallToken.Name, functionCallToken.Arguments, parent, state, out var boundFunction))
		{
			return boundFunction;
		}
		if (TryBindIdentifier(functionCallToken.Name, functionCallToken.Arguments, null, state, out boundFunction))
		{
			return boundFunction;
		}
		List<QueryNode> argumentNodes = new List<QueryNode>(functionCallToken.Arguments.Select((FunctionParameterToken ar) => bindMethod(ar)));
		return BindAsUriFunction(functionCallToken, argumentNodes);
	}

	internal bool TryBindEndPathAsFunctionCall(EndPathToken endPathToken, QueryNode parent, BindingState state, out QueryNode boundFunction)
	{
		return TryBindIdentifier(endPathToken.Identifier, null, parent, state, out boundFunction);
	}

	internal bool TryBindInnerPathAsFunctionCall(InnerPathToken innerPathToken, QueryNode parent, out QueryNode boundFunction)
	{
		return TryBindIdentifier(innerPathToken.Identifier, null, parent, state, out boundFunction);
	}

	internal bool TryBindDottedIdentifierAsFunctionCall(DottedIdentifierToken dottedIdentifierToken, SingleValueNode parent, out QueryNode boundFunction)
	{
		return TryBindIdentifier(dottedIdentifierToken.Identifier, null, parent, state, out boundFunction);
	}

	private QueryNode BindAsUriFunction(FunctionCallToken functionCallToken, List<QueryNode> argumentNodes)
	{
		if (functionCallToken.Source != null)
		{
			throw new ODataException(Strings.FunctionCallBinder_UriFunctionMustHaveHaveNullParent(functionCallToken.Name));
		}
		string text = (state.Configuration.EnableCaseInsensitiveUriFunctionIdentifier ? functionCallToken.Name.ToLowerInvariant() : functionCallToken.Name);
		if (IsUnboundFunction(text))
		{
			return CreateUnboundFunctionNode(text, argumentNodes);
		}
		FunctionSignatureWithReturnType[] uriFunctionSignatures = GetUriFunctionSignatures(text);
		SingleValueNode[] argumentNodes2 = ValidateArgumentsAreSingleValue(text, argumentNodes);
		FunctionSignatureWithReturnType functionSignatureWithReturnType = MatchSignatureToUriFunction(text, argumentNodes2, uriFunctionSignatures);
		if (functionSignatureWithReturnType.ReturnType != null)
		{
			TypePromoteArguments(functionSignatureWithReturnType, argumentNodes);
		}
		if (functionSignatureWithReturnType.ReturnType != null && EdmTypeSemantics.IsStructured(functionSignatureWithReturnType.ReturnType))
		{
			return new SingleResourceFunctionCallNode(text, new ReadOnlyCollection<QueryNode>(argumentNodes), EdmTypeSemantics.AsStructured(functionSignatureWithReturnType.ReturnType), null);
		}
		return new SingleValueFunctionCallNode(text, new ReadOnlyCollection<QueryNode>(argumentNodes), functionSignatureWithReturnType.ReturnType);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri Parser does not need to go through the ODL behavior knob.")]
	private bool TryBindIdentifier(string identifier, IEnumerable<FunctionParameterToken> arguments, QueryNode parent, BindingState state, out QueryNode boundFunction)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		boundFunction = null;
		IEdmType bindingType = null;
		SingleValueNode singleValueNode = parent as SingleValueNode;
		if (singleValueNode != null)
		{
			if (singleValueNode.TypeReference != null)
			{
				bindingType = singleValueNode.TypeReference.Definition;
			}
		}
		else if (parent is CollectionNode collectionNode)
		{
			bindingType = ((IEdmTypeReference)collectionNode.CollectionType).Definition;
		}
		if (!UriEdmHelpers.IsBindingTypeValid(bindingType))
		{
			return false;
		}
		if (identifier.IndexOf(".", StringComparison.Ordinal) == -1 && (object)base.Resolver.GetType() == typeof(ODataUriResolver))
		{
			return false;
		}
		List<FunctionParameterToken> list = ((arguments == null) ? new List<FunctionParameterToken>() : arguments.ToList());
		if (!FunctionOverloadResolver.ResolveOperationFromList(identifier, list.Select((FunctionParameterToken ar) => ar.ParameterName).ToList(), bindingType, state.Model, out var matchingOperation, base.Resolver))
		{
			return false;
		}
		if (singleValueNode != null && singleValueNode.TypeReference == null)
		{
			throw new ODataException(Strings.FunctionCallBinder_CallingFunctionOnOpenProperty(identifier));
		}
		if (ExtensionMethods.IsAction(matchingOperation))
		{
			return false;
		}
		IEdmFunction val = (IEdmFunction)matchingOperation;
		ICollection<FunctionParameterToken> source = HandleComplexOrCollectionParameterValueIfExists(state.Configuration.Model, (IEdmOperation)(object)val, list, state.Configuration.Resolver.EnableCaseInsensitive);
		IEnumerable<QueryNode> source2 = source.Select((FunctionParameterToken p) => bindMethod(p));
		source2 = source2.ToList();
		IEdmTypeReference returnType = ((IEdmOperation)val).ReturnType;
		IEdmEntitySetBase navigationSource = null;
		if (parent is SingleResourceNode singleResourceNode)
		{
			navigationSource = ((IEdmOperation)(object)val).GetTargetEntitySet(singleResourceNode.NavigationSource, state.Model);
		}
		string name = ExtensionMethods.FullName((IEdmSchemaElement)(object)val);
		if (EdmTypeSemantics.IsEntity(returnType))
		{
			boundFunction = new SingleResourceFunctionCallNode(name, (IEnumerable<IEdmFunction>)(object)new IEdmFunction[1] { val }, source2, (IEdmStructuredTypeReference)(IEdmEntityTypeReference)returnType.Definition.ToTypeReference(), (IEdmNavigationSource)(object)navigationSource, parent);
		}
		else if (returnType.IsStructuredCollection())
		{
			IEdmCollectionTypeReference returnedCollectionTypeReference = (IEdmCollectionTypeReference)returnType;
			boundFunction = new CollectionResourceFunctionCallNode(name, (IEnumerable<IEdmFunction>)(object)new IEdmFunction[1] { val }, source2, returnedCollectionTypeReference, navigationSource, parent);
		}
		else if (EdmTypeSemantics.IsCollection(returnType))
		{
			IEdmCollectionTypeReference returnedCollectionType = (IEdmCollectionTypeReference)returnType;
			boundFunction = new CollectionFunctionCallNode(name, (IEnumerable<IEdmFunction>)(object)new IEdmFunction[1] { val }, source2, returnedCollectionType, parent);
		}
		else
		{
			boundFunction = new SingleValueFunctionCallNode(name, (IEnumerable<IEdmFunction>)(object)new IEdmFunction[1] { val }, source2, returnType, parent);
		}
		return true;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Parameter type is needed here to check whether can be convert from source")]
	internal static List<OperationSegmentParameter> BindSegmentParameters(ODataUriParserConfiguration configuration, IEdmOperation functionOrOpertion, ICollection<FunctionParameterToken> segmentParameterTokens)
	{
		ICollection<FunctionParameterToken> collection = HandleComplexOrCollectionParameterValueIfExists(configuration.Model, functionOrOpertion, segmentParameterTokens, configuration.Resolver.EnableCaseInsensitive, configuration.EnableUriTemplateParsing);
		BindingState bindingState = new BindingState(configuration);
		bindingState.ImplicitRangeVariable = null;
		bindingState.RangeVariables.Clear();
		MetadataBinder metadataBinder = new MetadataBinder(bindingState);
		List<OperationSegmentParameter> list = new List<OperationSegmentParameter>();
		IDictionary<string, SingleValueNode> dictionary = new Dictionary<string, SingleValueNode>(StringComparer.Ordinal);
		foreach (FunctionParameterToken item2 in collection)
		{
			if (item2.ValueToken is EndPathToken)
			{
				throw new ODataException(Strings.MetadataBinder_ParameterNotInScope(string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
				{
					item2.ParameterName,
					(item2.ValueToken as EndPathToken).Identifier
				})));
			}
			SingleValueNode value = (SingleValueNode)metadataBinder.Bind(item2.ValueToken);
			if (!dictionary.ContainsKey(item2.ParameterName))
			{
				dictionary.Add(item2.ParameterName, value);
			}
		}
		IDictionary<IEdmOperationParameter, SingleValueNode> dictionary2 = configuration.Resolver.ResolveOperationParameters(functionOrOpertion, dictionary);
		foreach (KeyValuePair<IEdmOperationParameter, SingleValueNode> item3 in dictionary2)
		{
			SingleValueNode boundNode = item3.Value;
			IEdmTypeReference edmTypeReference = boundNode.GetEdmTypeReference();
			if (edmTypeReference != null && !TryRewriteIntegralConstantNode(ref boundNode, item3.Key.Type))
			{
				boundNode = MetadataBindingUtils.ConvertToTypeIfNeeded(boundNode, item3.Key.Type);
			}
			OperationSegmentParameter item = new OperationSegmentParameter(((IEdmNamedElement)item3.Key).Name, boundNode);
			list.Add(item);
		}
		return list;
	}

	private static bool TryRewriteIntegralConstantNode(ref SingleValueNode boundNode, IEdmTypeReference targetType)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if (targetType == null || (!EdmTypeSemantics.IsByte(targetType) && !EdmTypeSemantics.IsSByte(targetType) && !EdmTypeSemantics.IsInt16(targetType)))
		{
			return false;
		}
		if (!(boundNode is ConstantNode { TypeReference: var typeReference } constantNode))
		{
			return false;
		}
		if (typeReference == null || !EdmTypeSemantics.IsInt32(typeReference))
		{
			return false;
		}
		int num = (int)constantNode.Value;
		object obj = null;
		EdmPrimitiveTypeKind val = EdmTypeSemantics.PrimitiveKind(targetType);
		if ((int)val != 3)
		{
			if ((int)val != 8)
			{
				if ((int)val == 11 && num >= -128 && num <= 127)
				{
					obj = (sbyte)num;
				}
			}
			else if (num >= -32768 && num <= 32767)
			{
				obj = (short)num;
			}
		}
		else if (num >= 0 && num <= 255)
		{
			obj = (byte)num;
		}
		if (obj == null)
		{
			return false;
		}
		boundNode = new ConstantNode(obj, constantNode.LiteralText, targetType);
		return true;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Parameter type is needed to convert from uri literal.")]
	private static ICollection<FunctionParameterToken> HandleComplexOrCollectionParameterValueIfExists(IEdmModel model, IEdmOperation operation, ICollection<FunctionParameterToken> parameterTokens, bool enableCaseInsensitive, bool enableUriTemplateParsing = false)
	{
		ICollection<FunctionParameterToken> collection = new Collection<FunctionParameterToken>();
		foreach (FunctionParameterToken parameterToken in parameterTokens)
		{
			IEdmOperationParameter val = operation.FindParameter(parameterToken.ParameterName);
			FunctionParameterToken functionParameterToken;
			if (enableCaseInsensitive && val == null)
			{
				val = ODataUriResolver.ResolveOpearationParameterNameCaseInsensitive(operation, parameterToken.ParameterName);
				functionParameterToken = new FunctionParameterToken(((IEdmNamedElement)val).Name, parameterToken.ValueToken);
			}
			else
			{
				functionParameterToken = parameterToken;
			}
			if (functionParameterToken.ValueToken is FunctionParameterAliasToken functionParameterAliasToken)
			{
				functionParameterAliasToken.ExpectedParameterType = val.Type;
			}
			LiteralToken literalToken = functionParameterToken.ValueToken as LiteralToken;
			string text = null;
			if (literalToken != null && literalToken.Value is string value && !string.IsNullOrEmpty(literalToken.OriginalText))
			{
				ExpressionLexer expressionLexer = new ExpressionLexer(literalToken.OriginalText, moveToFirstToken: true, useSemicolonDelimeter: false, parsingFunctionParameters: true);
				if (expressionLexer.CurrentToken.Kind == ExpressionTokenKind.BracketedExpression || expressionLexer.CurrentToken.Kind == ExpressionTokenKind.BracedExpression)
				{
					object value2;
					if (enableUriTemplateParsing && UriTemplateParser.TryParseLiteral(expressionLexer.CurrentToken.Text, val.Type, out var expression))
					{
						value2 = expression;
					}
					else
					{
						if (EdmTypeSemantics.IsStructured(val.Type) || val.Type.IsStructuredCollectionType())
						{
							collection.Add(functionParameterToken);
							continue;
						}
						value2 = ODataUriUtils.ConvertFromUriLiteral(value, ODataVersion.V4, model, val.Type);
					}
					LiteralToken valueToken = new LiteralToken(value2, literalToken.OriginalText);
					FunctionParameterToken item = new FunctionParameterToken(functionParameterToken.ParameterName, valueToken);
					collection.Add(item);
					continue;
				}
			}
			collection.Add(functionParameterToken);
		}
		return collection;
	}

	private static bool IsUnboundFunction(string functionName)
	{
		return UnboundFunctionNames.Contains(functionName);
	}

	private SingleValueNode CreateUnboundFunctionNode(string functionCallTokenName, List<QueryNode> args)
	{
		IEdmTypeReference val = null;
		switch (functionCallTokenName)
		{
		case "isof":
			val = ValidateAndBuildIsOfArgs(state, ref args);
			break;
		case "cast":
			val = ValidateAndBuildCastArgs(state, ref args);
			if (EdmTypeSemantics.IsStructured(val))
			{
				SingleResourceNode singleResourceNode = args.ElementAt(0) as SingleResourceNode;
				return new SingleResourceFunctionCallNode(functionCallTokenName, args, EdmTypeSemantics.AsStructured(val), singleResourceNode?.NavigationSource);
			}
			break;
		}
		return new SingleValueFunctionCallNode(functionCallTokenName, args, val);
	}

	private static IEdmTypeReference ValidateAndBuildCastArgs(BindingState state, ref List<QueryNode> args)
	{
		return ValidateIsOfOrCast(state, isCast: true, ref args);
	}

	private static IEdmTypeReference ValidateAndBuildIsOfArgs(BindingState state, ref List<QueryNode> args)
	{
		return ValidateIsOfOrCast(state, isCast: false, ref args);
	}

	private static IEdmTypeReference ValidateIsOfOrCast(BindingState state, bool isCast, ref List<QueryNode> args)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Invalid comparison between Unknown and I4
		if (args.Count != 1 && args.Count != 2)
		{
			throw new ODataErrorException(Strings.MetadataBinder_CastOrIsOfExpressionWithWrongNumberOfOperands(args.Count));
		}
		ConstantNode constantNode = args.Last() as ConstantNode;
		IEdmTypeReference val = null;
		if (constantNode != null)
		{
			val = TryGetTypeReference(state.Model, constantNode.Value as string, state.Configuration.Resolver);
		}
		if (val == null)
		{
			throw new ODataException(Strings.MetadataBinder_CastOrIsOfFunctionWithoutATypeArgument);
		}
		if (EdmTypeSemantics.IsCollection(val))
		{
			throw new ODataException(Strings.MetadataBinder_CastOrIsOfCollectionsNotSupported);
		}
		if (args.Count == 1)
		{
			args = new List<QueryNode>
			{
				new ResourceRangeVariableReferenceNode(state.ImplicitRangeVariable.Name, state.ImplicitRangeVariable as ResourceRangeVariable),
				args[0]
			};
		}
		else if (!(args[0] is SingleValueNode))
		{
			throw new ODataException(Strings.MetadataBinder_CastOrIsOfCollectionsNotSupported);
		}
		if (isCast && args.Count == 2)
		{
			if (args[0].GetEdmTypeReference() is IEdmEnumTypeReference && !string.Equals(constantNode.Value as string, "Edm.String", StringComparison.Ordinal))
			{
				throw new ODataException(Strings.CastBinder_EnumOnlyCastToOrFromString);
			}
			if (val is IEdmEnumTypeReference)
			{
				IEdmTypeReference edmTypeReference = args[0].GetEdmTypeReference();
				if (edmTypeReference != null)
				{
					IEdmPrimitiveTypeReference val2 = (IEdmPrimitiveTypeReference)(object)((edmTypeReference is IEdmPrimitiveTypeReference) ? edmTypeReference : null);
					if (val2 != null)
					{
						IEdmType definition = ((IEdmTypeReference)val2).Definition;
						IEdmPrimitiveType val3 = (IEdmPrimitiveType)(object)((definition is IEdmPrimitiveType) ? definition : null);
						if (val3 != null && (int)val3.PrimitiveKind == 13)
						{
							goto IL_0175;
						}
					}
					throw new ODataException(Strings.CastBinder_EnumOnlyCastToOrFromString);
				}
			}
		}
		goto IL_0175;
		IL_0175:
		if (isCast)
		{
			return val;
		}
		return (IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true);
	}

	private static IEdmTypeReference TryGetTypeReference(IEdmModel model, string fullTypeName, ODataUriResolver resolver)
	{
		IEdmTypeReference val = ((IEdmType)(object)UriEdmHelpers.FindTypeFromModel(model, fullTypeName, resolver)).ToTypeReference();
		if (val == null)
		{
			if (fullTypeName.StartsWith("Collection", StringComparison.Ordinal))
			{
				string[] array = fullTypeName.Split('(');
				string qualifiedName = array[1].Split(')')[0];
				return (IEdmTypeReference)(object)EdmCoreModel.GetCollection(((IEdmType)(object)UriEdmHelpers.FindTypeFromModel(model, qualifiedName, resolver)).ToTypeReference());
			}
			return null;
		}
		return val;
	}
}
