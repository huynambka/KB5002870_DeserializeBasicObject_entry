using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsOperation : CsdlSemanticsElement, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private sealed class OperationPathExpression : EdmPathExpression, IEdmLocatable
	{
		public EdmLocation Location { get; set; }

		internal OperationPathExpression(string path)
			: base(path)
		{
		}
	}

	private readonly CsdlOperation operation;

	private readonly Cache<CsdlSemanticsOperation, IEdmPathExpression> entitySetPathCache = new Cache<CsdlSemanticsOperation, IEdmPathExpression>();

	private static readonly Func<CsdlSemanticsOperation, IEdmPathExpression> ComputeEntitySetPathFunc = (CsdlSemanticsOperation me) => me.ComputeEntitySetPath();

	private readonly Cache<CsdlSemanticsOperation, IEdmTypeReference> returnTypeCache = new Cache<CsdlSemanticsOperation, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsOperation, IEdmTypeReference> ComputeReturnTypeFunc = (CsdlSemanticsOperation me) => me.ComputeReturnType();

	private readonly Cache<CsdlSemanticsOperation, IEnumerable<IEdmOperationParameter>> parametersCache = new Cache<CsdlSemanticsOperation, IEnumerable<IEdmOperationParameter>>();

	private static readonly Func<CsdlSemanticsOperation, IEnumerable<IEdmOperationParameter>> ComputeParametersFunc = (CsdlSemanticsOperation me) => me.ComputeParameters();

	public abstract EdmSchemaElementKind SchemaElementKind { get; }

	public override CsdlSemanticsModel Model => Context.Model;

	public string Name => operation.Name;

	public override CsdlElement Element => operation;

	public string Namespace => Context.Namespace;

	public bool IsBound => operation.IsBound;

	public IEdmPathExpression EntitySetPath => entitySetPathCache.GetValue(this, ComputeEntitySetPathFunc, null);

	public IEdmTypeReference ReturnType => returnTypeCache.GetValue(this, ComputeReturnTypeFunc, null);

	public IEnumerable<IEdmOperationParameter> Parameters => parametersCache.GetValue(this, ComputeParametersFunc, null);

	public CsdlSemanticsSchema Context { get; private set; }

	public CsdlSemanticsOperation(CsdlSemanticsSchema context, CsdlOperation operation)
		: base(operation)
	{
		Context = context;
		this.operation = operation;
	}

	public IEdmOperationParameter FindParameter(string name)
	{
		return Parameters.SingleOrDefault((IEdmOperationParameter p) => p.Name == name);
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, Context);
	}

	private IEdmPathExpression ComputeEntitySetPath()
	{
		if (operation.EntitySetPath != null)
		{
			OperationPathExpression operationPathExpression = new OperationPathExpression(operation.EntitySetPath);
			operationPathExpression.Location = base.Location;
			return operationPathExpression;
		}
		return null;
	}

	private IEdmTypeReference ComputeReturnType()
	{
		return CsdlSemanticsModel.WrapTypeReference(Context, operation.ReturnType);
	}

	private IEnumerable<IEdmOperationParameter> ComputeParameters()
	{
		List<IEdmOperationParameter> list = new List<IEdmOperationParameter>();
		foreach (CsdlOperationParameter parameter in operation.Parameters)
		{
			list.Add(new CsdlSemanticsOperationParameter(this, parameter));
		}
		return list;
	}
}
