using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class FunctionOverloadResolver
{
	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "ExceptionUtils.IsCatchableExceptionType is being used correctly")]
	internal static bool ResolveOperationImportFromList(string identifier, IList<string> parameterNames, IEdmModel model, out IEdmOperationImport matchingOperationImport, ODataUriResolver resolver)
	{
		IList<IEdmOperationImport> list = null;
		IList<IEdmActionImport> actionImportItems = new List<IEdmActionImport>();
		try
		{
			list = ((parameterNames.Count <= 0) ? resolver.ResolveOperationImports(model, identifier).ToList() : resolver.ResolveOperationImports(model, identifier).RemoveActionImports(out actionImportItems).FilterFunctionsByParameterNames(parameterNames, resolver.EnableCaseInsensitive)
				.Cast<IEdmOperationImport>()
				.ToList());
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			throw new ODataException(Strings.FunctionOverloadResolver_FoundInvalidOperationImport(identifier), ex);
		}
		if (actionImportItems.Count > 0)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
		}
		if (list.Any((IEdmOperationImport f) => ExtensionMethods.IsActionImport(f)))
		{
			if (list.Count > 1)
			{
				if (list.Any((IEdmOperationImport o) => ExtensionMethods.IsFunctionImport(o)))
				{
					throw new ODataException(Strings.FunctionOverloadResolver_MultipleOperationImportOverloads(identifier));
				}
				throw new ODataException(Strings.FunctionOverloadResolver_MultipleActionImportOverloads(identifier));
			}
			if (parameterNames.Count() != 0)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
			}
			matchingOperationImport = list.Single();
			return true;
		}
		if (list.Count > 1 && parameterNames.Count == 0)
		{
			list = list.Where((IEdmOperationImport operationImport) => operationImport.Operation.Parameters.Count() == 0).ToList();
		}
		if (list.Count == 0)
		{
			matchingOperationImport = null;
			return false;
		}
		if (list.Count > 1)
		{
			throw new ODataException(Strings.FunctionOverloadResolver_MultipleOperationImportOverloads(identifier));
		}
		matchingOperationImport = list.Single();
		return matchingOperationImport != null;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "ExceptionUtils.IsCatchableExceptionType is being used correctly")]
	internal static bool ResolveOperationFromList(string identifier, IEnumerable<string> parameterNames, IEdmType bindingType, IEdmModel model, out IEdmOperation matchingOperation, ODataUriResolver resolver)
	{
		if (bindingType != null && bindingType.IsOpenType() && !identifier.Contains(".") && (object)resolver.GetType() == typeof(ODataUriResolver))
		{
			matchingOperation = null;
			return false;
		}
		IList<IEdmOperation> list = null;
		try
		{
			list = ((bindingType == null) ? resolver.ResolveUnboundOperations(model, identifier).ToList() : resolver.ResolveBoundOperations(model, identifier, bindingType).ToList());
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw new ODataException(Strings.FunctionOverloadResolver_FoundInvalidOperation(identifier), ex);
			}
			throw;
		}
		IList<IEdmAction> actionItems = new List<IEdmAction>();
		int num = parameterNames.Count();
		if (bindingType != null)
		{
			list = list.EnsureOperationsBoundWithBindingParameter().ToList();
		}
		list = ((num > 0) ? list.RemoveActions(out actionItems).FilterFunctionsByParameterNames(parameterNames, resolver.EnableCaseInsensitive).Cast<IEdmOperation>()
			.ToList() : ((bindingType == null) ? list.Where((IEdmOperation o) => (ExtensionMethods.IsFunction(o) && !o.Parameters.Any()) || ExtensionMethods.IsAction(o)).ToList() : list.Where((IEdmOperation o) => (ExtensionMethods.IsFunction(o) && o.Parameters.Count() == 1) || ExtensionMethods.IsAction(o)).ToList()));
		if (list.Count > 1)
		{
			list = list.FilterBoundOperationsWithSameTypeHierarchyToTypeClosestToBindingType(bindingType).ToList();
		}
		if (list.Any((IEdmOperation f) => ExtensionMethods.IsAction(f)))
		{
			if (list.Count > 1)
			{
				if (list.Any((IEdmOperation o) => ExtensionMethods.IsFunction(o)))
				{
					throw new ODataException(Strings.FunctionOverloadResolver_MultipleOperationOverloads(identifier));
				}
				throw new ODataException(Strings.FunctionOverloadResolver_MultipleActionOverloads(identifier));
			}
			if (parameterNames.Count() != 0)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
			}
			matchingOperation = list.Single();
			return true;
		}
		if (actionItems.Count > 0)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
		}
		if (list.Count > 1)
		{
			throw new ODataException(Strings.FunctionOverloadResolver_NoSingleMatchFound(identifier, string.Join(",", parameterNames.ToArray())));
		}
		matchingOperation = list.SingleOrDefault();
		return matchingOperation != null;
	}
}
