using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsDirectValueAnnotation : CsdlSemanticsElement, IEdmDirectValueAnnotation, IEdmNamedElement, IEdmElement
{
	private readonly CsdlDirectValueAnnotation annotation;

	private readonly CsdlSemanticsModel model;

	private readonly Cache<CsdlSemanticsDirectValueAnnotation, IEdmValue> valueCache = new Cache<CsdlSemanticsDirectValueAnnotation, IEdmValue>();

	private static readonly Func<CsdlSemanticsDirectValueAnnotation, IEdmValue> ComputeValueFunc = (CsdlSemanticsDirectValueAnnotation me) => me.ComputeValue();

	public override CsdlElement Element => annotation;

	public override CsdlSemanticsModel Model => model;

	public string NamespaceUri => annotation.NamespaceName;

	public string Name => annotation.Name;

	public object Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public CsdlSemanticsDirectValueAnnotation(CsdlDirectValueAnnotation annotation, CsdlSemanticsModel model)
		: base(annotation)
	{
		this.annotation = annotation;
		this.model = model;
	}

	private IEdmValue ComputeValue()
	{
		IEdmStringValue edmStringValue = new EdmStringConstant(new EdmStringTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.String), isNullable: false), annotation.Value);
		edmStringValue.SetIsSerializedAsElement(model, !annotation.IsAttribute);
		return edmStringValue;
	}
}
