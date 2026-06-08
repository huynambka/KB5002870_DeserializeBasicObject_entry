using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.OData.Edm.Validation;

internal class DuplicateOperationValidator
{
	private readonly HashSetInternal<string> functionsParameterNameHash = new HashSetInternal<string>();

	private readonly HashSetInternal<string> functionsParameterTypeHash = new HashSetInternal<string>();

	private readonly HashSetInternal<string> actionsNameHash = new HashSetInternal<string>();

	private readonly ValidationContext context;

	internal DuplicateOperationValidator(ValidationContext context)
	{
		this.context = context;
	}

	public static bool IsDuplicateOperation(IEdmOperation operation, IEnumerable<IEdmOperation> candidateDuplicateOperations)
	{
		DuplicateOperationValidator duplicateOperationValidator = new DuplicateOperationValidator(null);
		foreach (IEdmOperation candidateDuplicateOperation in candidateDuplicateOperations)
		{
			duplicateOperationValidator.ValidateNotDuplicate(candidateDuplicateOperation, skipError: true);
		}
		return duplicateOperationValidator.ValidateNotDuplicate(operation, skipError: true);
	}

	public bool ValidateNotDuplicate(IEdmOperation operation, bool skipError)
	{
		bool result = false;
		string p = operation.FullName();
		if (operation is IEdmFunction edmFunction)
		{
			string text = BuildInternalUniqueParameterNameFunctionString(edmFunction);
			if (functionsParameterNameHash.Contains(text))
			{
				result = true;
				if (!skipError)
				{
					context.AddError(edmFunction.Location(), EdmErrorCode.DuplicateFunctions, edmFunction.IsBound ? Strings.EdmModel_Validator_Semantic_ModelDuplicateBoundFunctionParameterNames(p) : Strings.EdmModel_Validator_Semantic_ModelDuplicateUnBoundFunctionsParameterNames(p));
				}
			}
			else
			{
				functionsParameterNameHash.Add(text);
			}
			string text2 = BuildInternalUniqueParameterTypeFunctionString(edmFunction);
			if (functionsParameterTypeHash.Contains(text2))
			{
				result = true;
				if (!skipError)
				{
					context.AddError(edmFunction.Location(), EdmErrorCode.DuplicateFunctions, edmFunction.IsBound ? Strings.EdmModel_Validator_Semantic_ModelDuplicateBoundFunctionParameterTypes(p) : Strings.EdmModel_Validator_Semantic_ModelDuplicateUnBoundFunctionsParameterTypes(p));
				}
			}
			else
			{
				functionsParameterTypeHash.Add(text2);
			}
		}
		else
		{
			IEdmAction edmAction = operation as IEdmAction;
			string text3 = BuildInternalUniqueActionString(edmAction);
			if (actionsNameHash.Contains(text3))
			{
				result = true;
				if (!skipError)
				{
					context.AddError(edmAction.Location(), EdmErrorCode.DuplicateActions, edmAction.IsBound ? Strings.EdmModel_Validator_Semantic_ModelDuplicateBoundActions(p) : Strings.EdmModel_Validator_Semantic_ModelDuplicateUnBoundActions(p));
				}
			}
			else
			{
				actionsNameHash.Add(text3);
			}
		}
		return result;
	}

	private static string BuildInternalUniqueParameterNameFunctionString(IEdmFunction function)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(function.IsBound);
		stringBuilder.Append("-");
		stringBuilder.Append(function.Namespace);
		stringBuilder.Append("-");
		stringBuilder.Append(function.Name);
		stringBuilder.Append("-");
		if (!function.Parameters.Any())
		{
			return stringBuilder.ToString();
		}
		if (function.IsBound)
		{
			IEdmOperationParameter edmOperationParameter = function.Parameters.FirstOrDefault();
			stringBuilder.Append(edmOperationParameter.Type.FullName());
			stringBuilder.Append("-");
			foreach (IEdmOperationParameter item in from p in function.Parameters.Skip(1)
				orderby p.Name
				select p)
			{
				stringBuilder.Append(item.Name);
				stringBuilder.Append("-");
			}
		}
		else
		{
			foreach (IEdmOperationParameter item2 in function.Parameters.OrderBy((IEdmOperationParameter p) => p.Name))
			{
				stringBuilder.Append(item2.Name);
				stringBuilder.Append("-");
			}
		}
		return stringBuilder.ToString();
	}

	private static string BuildInternalUniqueParameterTypeFunctionString(IEdmFunction function)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(function.IsBound);
		stringBuilder.Append("-");
		stringBuilder.Append(function.Namespace);
		stringBuilder.Append("-");
		stringBuilder.Append(function.Name);
		stringBuilder.Append("-");
		foreach (IEdmOperationParameter parameter in function.Parameters)
		{
			stringBuilder.Append(parameter.Type.FullName());
			stringBuilder.Append("-");
		}
		return stringBuilder.ToString();
	}

	private static string BuildInternalUniqueActionString(IEdmAction action)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(action.IsBound);
		stringBuilder.Append("-");
		stringBuilder.Append(action.Namespace);
		stringBuilder.Append("-");
		stringBuilder.Append(action.Name);
		stringBuilder.Append("-");
		if (!action.Parameters.Any())
		{
			return stringBuilder.ToString();
		}
		if (action.IsBound)
		{
			IEdmOperationParameter edmOperationParameter = action.Parameters.FirstOrDefault();
			stringBuilder.Append(edmOperationParameter.Type.FullName());
		}
		return stringBuilder.ToString();
	}
}
