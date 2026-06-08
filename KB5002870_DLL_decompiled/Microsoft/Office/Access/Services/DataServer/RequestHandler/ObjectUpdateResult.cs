using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal class ObjectUpdateResult
{
	public AccessObject SqlObject { get; private set; }

	public AccessObject InputObject { get; private set; }

	public UpdateResultType ResultType { get; set; }

	private ObjectUpdateResult(AccessObject sqlObject, AccessObject inputObject, UpdateResultType resultType)
	{
		SqlObject = sqlObject;
		InputObject = inputObject;
		ResultType = resultType;
	}

	public static ObjectUpdateResult CreateMissingObjectResult(AccessObject inputObject)
	{
		return new ObjectUpdateResult(null, inputObject, UpdateResultType.FailedDueToMissingObject);
	}

	public static ObjectUpdateResult CreateVersionMismatchResult(AccessObject sqlObject, AccessObject inputObject)
	{
		return new ObjectUpdateResult(sqlObject, inputObject, UpdateResultType.FailedDueToVersionMismatch);
	}

	public static ObjectUpdateResult CreateSuccessfulResult(AccessObject sqlObject, AccessObject inputObject)
	{
		return new ObjectUpdateResult(sqlObject, inputObject, UpdateResultType.Successful);
	}

	public static ObjectUpdateResult CreateUpdateNotAttemptedResult(AccessObject sqlObject, AccessObject inputObject)
	{
		return new ObjectUpdateResult(sqlObject, inputObject, UpdateResultType.UpdateNotAttempted);
	}
}
