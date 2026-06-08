using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface IVariationsLog
{
	bool AutoCommit { get; set; }

	LongRunningOperationJob.OperationType TypeOfOperation { get; set; }

	void AddSuccess(string successMessage);

	void AddError(string errorMessage);

	void LogErrors(List<VariationCreateUpdateError> errors);

	void CloseSiteAndWeb();

	void Update();
}
