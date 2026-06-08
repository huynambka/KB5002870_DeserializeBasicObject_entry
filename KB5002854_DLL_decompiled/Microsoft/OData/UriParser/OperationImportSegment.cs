using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class OperationImportSegment : ODataPathSegment
{
	private static readonly IEdmType UnknownSentinel = (IEdmType)new EdmEnumType("Sentinel", "UndeterminableTypeMarker");

	private readonly ReadOnlyCollection<IEdmOperationImport> operationImports;

	private readonly ReadOnlyCollection<OperationSegmentParameter> parameters;

	private readonly IEdmEntitySetBase entitySet;

	private readonly IEdmType computedReturnEdmType;

	public IEnumerable<IEdmOperationImport> OperationImports => operationImports.AsEnumerable();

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
	public OperationImportSegment(IEdmOperationImport operationImport, IEdmEntitySetBase entitySet)
		: this()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmOperationImport>(operationImport, "operationImport");
		operationImports = new ReadOnlyCollection<IEdmOperationImport>((IList<IEdmOperationImport>)(object)new IEdmOperationImport[1] { operationImport });
		base.Identifier = ((IEdmNamedElement)operationImport).Name;
		this.entitySet = entitySet;
		computedReturnEdmType = ((operationImport.Operation.ReturnType != null) ? operationImport.Operation.ReturnType.Definition : null);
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

	public OperationImportSegment(IEdmOperationImport operationImport, IEdmEntitySetBase entitySet, IEnumerable<OperationSegmentParameter> parameters)
		: this(operationImport, entitySet)
	{
		this.parameters = new ReadOnlyCollection<OperationSegmentParameter>((parameters == null) ? new List<OperationSegmentParameter>() : parameters.ToList());
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public OperationImportSegment(IEnumerable<IEdmOperationImport> operationImports, IEdmEntitySetBase entitySet)
		: this()
	{
		ExceptionUtils.CheckArgumentNotNull(operationImports, "operations");
		this.operationImports = new ReadOnlyCollection<IEdmOperationImport>(operationImports.ToList());
		ExceptionUtils.CheckArgumentCollectionNotNullOrEmpty(this.operationImports, "operations");
		base.Identifier = ((IEdmNamedElement)this.operationImports.First()).Name;
		IEdmType typeSoFar = ((this.operationImports.First().Operation.ReturnType != null) ? this.operationImports.First().Operation.ReturnType.Definition : null);
		if (typeSoFar == null)
		{
			if (this.operationImports.Any((IEdmOperationImport operation) => operation.Operation.ReturnType != null))
			{
				typeSoFar = UnknownSentinel;
			}
		}
		else if (this.operationImports.Any((IEdmOperationImport operationImport) => !EdmElementComparer.IsEquivalentTo(typeSoFar, operationImport.Operation.ReturnType.Definition)))
		{
			typeSoFar = UnknownSentinel;
		}
		computedReturnEdmType = typeSoFar;
		this.entitySet = entitySet;
		EnsureTypeAndSetAreCompatable();
	}

	public OperationImportSegment(IEnumerable<IEdmOperationImport> operationImports, IEdmEntitySetBase entitySet, IEnumerable<OperationSegmentParameter> parameters)
		: this(operationImports, entitySet)
	{
		this.parameters = new ReadOnlyCollection<OperationSegmentParameter>((parameters == null) ? new List<OperationSegmentParameter>() : parameters.ToList());
	}

	private OperationImportSegment()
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
		if (other is OperationImportSegment operationImportSegment && operationImportSegment.OperationImports.SequenceEqual(OperationImports))
		{
			return operationImportSegment.EntitySet == entitySet;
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
