using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal class ObjectUpdater
{
	private readonly IObjectStore store;

	private readonly List<AccessObject> objects;

	public ObjectUpdater(IObjectStore store, IEnumerable<AccessObject> objects)
	{
		this.store = store;
		this.objects = objects.ToList();
	}

	public List<ObjectUpdateResult> UpdateObjects(IApplicationContext context)
	{
		Dictionary<AccessObject, ObjectUpdateResult> dictionary = new Dictionary<AccessObject, ObjectUpdateResult>();
		foreach (AccessObject @object in objects)
		{
			AccessObject accessObject = store.GetObject<AccessObject>(@object.ID);
			if (accessObject == null)
			{
				dictionary.Add(@object, ObjectUpdateResult.CreateMissingObjectResult(@object));
			}
			else if (@object.Version != accessObject.Version)
			{
				ULS.SendTraceTag(7128974u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: Save Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject.Version, @object.Version);
				dictionary.Add(@object, ObjectUpdateResult.CreateVersionMismatchResult(accessObject, @object));
			}
			else
			{
				dictionary.Add(@object, ObjectUpdateResult.CreateUpdateNotAttemptedResult(accessObject, @object));
			}
		}
		IEnumerable<ObjectUpdateResult> source = dictionary.Values.Where((ObjectUpdateResult obj) => obj.ResultType == UpdateResultType.FailedDueToMissingObject || obj.ResultType == UpdateResultType.FailedDueToVersionMismatch);
		if (!source.Any())
		{
			foreach (AccessObject object2 in objects)
			{
				AccessObject sqlObject = dictionary[object2].SqlObject;
				string customerAction = CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Update, object2.ObjectType);
				context.LogCustomerAction(customerAction);
				store.Update(sqlObject, object2.Description, object2.DefinitionNode);
				dictionary[object2].ResultType = UpdateResultType.Successful;
			}
		}
		return dictionary.Values.ToList();
	}
}
