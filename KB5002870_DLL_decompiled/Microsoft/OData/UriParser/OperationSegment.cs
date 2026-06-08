using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class OperationSegment : ODataPathSegment
{
	private static readonly IEdmType UnknownSentinel = (IEdmType)new EdmEnumType("Sentinel", "UndeterminableTypeMarker");

	private readonly ReadOnlyCollection<IEdmOperation> operations;

	private readonly ReadOnlyCollection<OperationSegmentParameter> parameters;

	private readonly IEdmEntitySetBase entitySet;

	private readonly IEdmType computedReturnEdmType;

	public IEnumerable<IEdmOperation> Operations => operations.AsEnumerable();

	public IEnumerable<OperationSegmentParameter> Parameters => parameters;

	public override IEdmType EdmType
	{
		get
		{
			if (object.ReferenceEquals(computedReturnEdmType, UnknownSentinel))
			{
				throw new ODataException(Strings.OperationSegment_ReturnTypeForMultipleOverloads);
			}
			return computedReturnEdmType;
		}
	}

	public IEdmEntitySetBase EntitySet => entitySet;

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public OperationSegment(IEdmOperation operation, IEdmEntitySetBase entitySet)
		: this()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmOperation>(operation, "operation");
		operations = new ReadOnlyCollection<IEdmOperation>((IList<IEdmOperation>)(object)new IEdmOperation[1] { operation });
		this.entitySet = entitySet;
		computedReturnEdmType = ((operation.ReturnType != null) ? operation.ReturnType.Definition : null);
		EnsureTypeAndSetAreCompatable();
		if (computedReturnEdmType != null)
		{
			base.TargetEdmNavigationSource = (IEdmNavigationSource)(object)entitySet;
			base.TargetEdmType = computedReturnEdmType;
			base.TargetKind = base.TargetEdmType.GetTargetKindFromType();
			base.SingleResult = (int)computedReturnEdmType.TypeKind != 4;
		}
		else
		{
			base.TargetEdmNavigationSource = null;
			base.TargetEdmType = null;
			base.TargetKind = RequestTargetKind.VoidOperation;
		}
	}

	public OperationSegment(IEdmOperation operation, IEnumerable<OperationSegmentParameter> parameters, IEdmEntitySetBase entitySet)
		: this(operation, entitySet)
	{
		this.parameters = new ReadOnlyCollection<OperationSegmentParameter>((parameters == null) ? new List<OperationSegmentParameter>() : parameters.ToList());
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public OperationSegment(IEnumerable<IEdmOperation> operations, IEdmEntitySetBase entitySet)
		: this()
	{
		ExceptionUtils.CheckArgumentNotNull(operations, "operations");
		this.operations = new ReadOnlyCollection<IEdmOperation>(operations.ToList());
		ExceptionUtils.CheckArgumentCollectionNotNullOrEmpty(this.operations, "operations");
		IEdmType typeSoFar = ((this.operations.First().ReturnType != null) ? this.operations.First().ReturnType.Definition : null);
		if (typeSoFar == null)
		{
			if (this.operations.Any((IEdmOperation operation) => operation.ReturnType != null))
			{
				typeSoFar = UnknownSentinel;
			}
		}
		else if (this.operations.Any((IEdmOperation operationImport) => !EdmElementComparer.IsEquivalentTo(typeSoFar, operationImport.ReturnType.Definition)))
		{
			typeSoFar = UnknownSentinel;
		}
		computedReturnEdmType = typeSoFar;
		this.entitySet = entitySet;
		EnsureTypeAndSetAreCompatable();
	}

	public OperationSegment(IEnumerable<IEdmOperation> operations, IEnumerable<OperationSegmentParameter> parameters, IEdmEntitySetBase entitySet)
		: this(operations, entitySet)
	{
		this.parameters = new ReadOnlyCollection<OperationSegmentParameter>((parameters == null) ? new List<OperationSegmentParameter>() : parameters.ToList());
	}

	private OperationSegment()
	{
		parameters = new ReadOnlyCollection<OperationSegmentParameter>(new List<OperationSegmentParameter>());
	}

	public override T TranslateWith<T>(PathSegmentTranslator<T> translator)
	{
		ExceptionUtils.CheckArgumentNotNull(translator, "translator");
		return translator.Translate(this);
	}

	public override void HandleWith(PathSegmentHandler handler)
	{
		ExceptionUtils.CheckArgumentNotNull(handler, "handler");
		handler.Handle(this);
	}

	internal override bool Equals(ODataPathSegment other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		if (other is OperationSegment operationSegment && operationSegment.Operations.SequenceEqual(Operations))
		{
			return operationSegment.EntitySet == entitySet;
		}
		return false;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	private void EnsureTypeAndSetAreCompatable()
	{
		if (entitySet != null && computedReturnEdmType != UnknownSentinel)
		{
			if (computedReturnEdmType == null)
			{
				throw new ODataException(Strings.OperationSegment_CannotReturnNull);
			}
			IEdmType definition = computedReturnEdmType;
			IEdmType obj = computedReturnEdmType;
			IEdmCollectionType val = (IEdmCollectionType)(object)((obj is IEdmCollectionType) ? obj : null);
			if (val != null)
			{
				definition = val.ElementType.Definition;
			}
			if (!EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet), definition) && !EdmTypeSemantics.IsOrInheritsFrom(definition, (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet)))
			{
				throw new ODataException(Strings.OperationSegment_CannotReturnNull);
			}
		}
	}
}
