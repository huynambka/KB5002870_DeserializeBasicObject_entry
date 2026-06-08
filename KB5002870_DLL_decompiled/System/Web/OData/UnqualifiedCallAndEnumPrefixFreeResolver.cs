using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData;

internal class UnqualifiedCallAndEnumPrefixFreeResolver : ODataUriResolver
{
	private readonly StringAsEnumResolver _stringAsEnum = new StringAsEnumResolver();

	private readonly UnqualifiedODataUriResolver _unqualified = new UnqualifiedODataUriResolver();

	private bool _enableCaseInsensitive;

	public override bool EnableCaseInsensitive
	{
		get
		{
			return _enableCaseInsensitive;
		}
		set
		{
			_enableCaseInsensitive = value;
			((ODataUriResolver)_stringAsEnum).EnableCaseInsensitive = _enableCaseInsensitive;
			((ODataUriResolver)_unqualified).EnableCaseInsensitive = _enableCaseInsensitive;
		}
	}

	public override IEnumerable<IEdmOperation> ResolveBoundOperations(IEdmModel model, string identifier, IEdmType bindingType)
	{
		return ((ODataUriResolver)_unqualified).ResolveBoundOperations(model, identifier, bindingType);
	}

	public override void PromoteBinaryOperandTypes(BinaryOperatorKind binaryOperatorKind, ref SingleValueNode leftNode, ref SingleValueNode rightNode, out IEdmTypeReference typeReference)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((ODataUriResolver)_stringAsEnum).PromoteBinaryOperandTypes(binaryOperatorKind, ref leftNode, ref rightNode, ref typeReference);
	}

	public override IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IDictionary<string, string> namedValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		return ((ODataUriResolver)_stringAsEnum).ResolveKeys(type, namedValues, convertFunc);
	}

	public override IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IList<string> positionalValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		return ((ODataUriResolver)_stringAsEnum).ResolveKeys(type, positionalValues, convertFunc);
	}

	public override IDictionary<IEdmOperationParameter, SingleValueNode> ResolveOperationParameters(IEdmOperation operation, IDictionary<string, SingleValueNode> input)
	{
		return ((ODataUriResolver)_stringAsEnum).ResolveOperationParameters(operation, input);
	}
}
