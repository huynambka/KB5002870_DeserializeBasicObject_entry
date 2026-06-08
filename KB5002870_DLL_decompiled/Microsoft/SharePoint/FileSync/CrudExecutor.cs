using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class CrudExecutor
{
	private static Dictionary<WriteMode, ICrudOperation> s_crudOperationMap = new Dictionary<WriteMode, ICrudOperation>
	{
		{
			WriteMode.Create,
			new CreateCrudOperation()
		},
		{
			WriteMode.Delete,
			new DeleteCrudOperation(WriteMode.Delete)
		},
		{
			WriteMode.DeleteIfEmpty,
			new DeleteCrudOperation(WriteMode.DeleteIfEmpty)
		},
		{
			WriteMode.Update,
			new UpdateCrudOperation()
		}
	};

	protected static void RegisterCrudOperation(WriteMode type, ICrudOperation crudExecutor)
	{
		s_crudOperationMap[type] = crudExecutor;
	}

	public static SyncQueryResults ExecuteChangeBatchOperation(SPList list, List<SyncChange> workList, SyncRequestContext requestContext)
	{
		int num = 0;
		int num2 = 0;
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		SyncQueryResults syncQueryResults2 = new SyncQueryResults();
		string value = string.Empty;
		using (new SPMonitoredScope("CrudExecutor.ExecuteChangeBatchOperation"))
		{
			if (requestContext != null && list != null && requestContext.Headers.TryGetValue(HeaderType.XSubscriptionIdToNotNotify, out value) && !string.IsNullOrEmpty(value))
			{
				list.ParentWeb.Request.SetNotificationIdToIgnore(value);
			}
			else
			{
				value = string.Empty;
			}
			foreach (SyncChange work in workList)
			{
				syncQueryResults = ExecuteCrudOperation(list, work, requestContext);
				syncQueryResults2.AddRange(syncQueryResults.AsEnumerable().ToList());
			}
			syncQueryResults.Clear();
			syncQueryResults.AddRange(syncQueryResults2.AsEnumerable().ToList());
		}
		List<SyncChange> list2 = (from item in syncQueryResults
			where (item as SyncChange).WriteStatus != WriteStatus.Success
			select item as SyncChange).ToList();
		num2 = list2.Count;
		num = syncQueryResults.Count - num2;
		ULS.SendTraceTag(4317517u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudExecutor.ExecuteChangeBatchOperation: [Done] ItemCount=[{0}], NumSucess=[{1}], NumFailed=[{2}], SyncStatus=[{3}], QuotaState=[{4}], SyncToken=[{5}], XSubscriptionIdToNotNotify=[{6}]", syncQueryResults.Count, num, num2, syncQueryResults.SyncStatus, syncQueryResults.QuotaState, syncQueryResults.SyncToken, value);
		return syncQueryResults;
	}

	protected static SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange syncChange, SyncRequestContext requestContext)
	{
		if (syncChange == null)
		{
			return new SyncQueryResults();
		}
		if (s_crudOperationMap.TryGetValue(syncChange.WriteMode, out var value))
		{
			using (new SPMonitoredScope("CrudExecutor.ExecuteChangeBatchOperation[" + syncChange.WriteMode.ToString() + "]"))
			{
				if (!list.ParentWeb.Site.ContentDatabase.SupportsExtraETagChecks)
				{
					throw new SyncException(3004, "CrudOperations: Requires ContentDB SupportsExtraETagChecks");
				}
				ULS.SendTraceTag(5837655u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudExecutor.ExecuteCrudOperation: Executing crud action: WriteMode={0} View={1} RefId={2}", syncChange.WriteMode, syncChange.View, syncChange.ResourceID);
				return value.ExecuteCrudOperation(list, syncChange, requestContext);
			}
		}
		ULS.SendTraceTag(4485265u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudExecutor.ExecuteCrudOperation: No ICrudOperation registered for CrudType: {0}", syncChange.WriteMode);
		throw new SyncNotSupportedException("CrudExecutor: crud operation not found.");
	}
}
