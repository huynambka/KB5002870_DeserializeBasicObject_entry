using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsOperationImport : CsdlSemanticsElement, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private sealed class OperationImportPathExpression : EdmPathExpression, IEdmLocatable
	{
		public EdmLocation Location { get; set; }

		internal OperationImportPathExpression(string path)
			: base(path)
		{
		}
	}

	private readonly CsdlOperationImport operationImport;

	private readonly CsdlSemanticsEntityContainer container;

	private readonly Cache<CsdlSemanticsOperationImport, IEdmExpression> entitySetCache = new Cache<CsdlSemanticsOperationImport, IEdmExpression>();

	private static readonly Func<CsdlSemanticsOperationImport, IEdmExpression> ComputeEntitySetFunc = (CsdlSemanticsOperationImport me) => me.ComputeEntitySet();

	public IEdmOperation Operation { get; private set; }

	public override CsdlSemanticsModel Model => container.Context.Model;

	public override CsdlElement Element => operationImport;

	public string Name => operationImport.Name;

	public IEdmEntityContainer Container => container;

	public IEdmExpression EntitySet => entitySetCache.GetValue(this, ComputeEntitySetFunc, null);

	public abstract EdmContainerElementKind ContainerElementKind { get; }

	protected CsdlSemanticsOperationImport(CsdlSemanticsEntityContainer container, CsdlOperationImport operationImport, IEdmOperation operation)
		: base(operationImport)
	{
		this.container = container;
		this.operationImport = operationImport;
		Operation = operation;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, container.Context);
	}

	private IEdmExpression ComputeEntitySet()
	{
		if (operationImport.EntitySet != null)
		{
			OperationImportPathExpression operationImportPathExpression = new OperationImportPathExpression(operationImport.EntitySet);
			operationImportPathExpression.Location = base.Location;
			return operationImportPathExpression;
		}
		return null;
	}
}
