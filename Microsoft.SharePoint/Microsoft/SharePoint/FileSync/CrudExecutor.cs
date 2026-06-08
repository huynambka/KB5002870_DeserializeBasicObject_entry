using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003442 RID: 13378
	internal class CrudExecutor
	{
		// Token: 0x0601F313 RID: 127763 RVA: 0x00AB98EA File Offset: 0x00AB7AEA
		protected static void RegisterCrudOperation(WriteMode type, ICrudOperation crudExecutor)
		{
			CrudExecutor.s_crudOperationMap[type] = crudExecutor;
		}

		// Token: 0x0601F314 RID: 127764 RVA: 0x00AB9914 File Offset: 0x00AB7B14
		public static SyncQueryResults ExecuteChangeBatchOperation(SPList list, List<SyncChange> workList, SyncRequestContext requestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			SyncQueryResults syncQueryResults2 = new SyncQueryResults();
			string text = string.Empty;
			using (new SPMonitoredScope("CrudExecutor.ExecuteChangeBatchOperation"))
			{
				if (requestContext != null && list != null && requestContext.Headers.TryGetValue(HeaderType.XSubscriptionIdToNotNotify, out text) && !string.IsNullOrEmpty(text))
				{
					list.ParentWeb.Request.SetNotificationIdToIgnore(text);
				}
				else
				{
					text = string.Empty;
				}
				foreach (SyncChange syncChange in workList)
				{
					syncQueryResults = CrudExecutor.ExecuteCrudOperation(list, syncChange, requestContext);
					syncQueryResults2.AddRange(syncQueryResults.AsEnumerable<SyncRecordBase>().ToList<SyncRecordBase>());
				}
				syncQueryResults.Clear();
				syncQueryResults.AddRange(syncQueryResults2.AsEnumerable<SyncRecordBase>().ToList<SyncRecordBase>());
			}
			List<SyncChange> list2 = (from item in syncQueryResults
				where (item as SyncChange).WriteStatus != WriteStatus.Success
				select item as SyncChange).ToList<SyncChange>();
			int count = list2.Count;
			int num = syncQueryResults.Count - count;
			ULS.SendTraceTag(4317517U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudExecutor.ExecuteChangeBatchOperation: [Done] ItemCount=[{0}], NumSucess=[{1}], NumFailed=[{2}], SyncStatus=[{3}], QuotaState=[{4}], SyncToken=[{5}], XSubscriptionIdToNotNotify=[{6}]", new object[] { syncQueryResults.Count, num, count, syncQueryResults.SyncStatus, syncQueryResults.QuotaState, syncQueryResults.SyncToken, text });
			return syncQueryResults;
		}

		// Token: 0x0601F315 RID: 127765 RVA: 0x00AB9AD8 File Offset: 0x00AB7CD8
		protected static SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange syncChange, SyncRequestContext requestContext)
		{
			if (syncChange == null)
			{
				return new SyncQueryResults();
			}
			ICrudOperation crudOperation;
			if (CrudExecutor.s_crudOperationMap.TryGetValue(syncChange.WriteMode, out crudOperation))
			{
				using (new SPMonitoredScope("CrudExecutor.ExecuteChangeBatchOperation[" + syncChange.WriteMode.ToString() + "]"))
				{
					if (!list.ParentWeb.Site.ContentDatabase.SupportsExtraETagChecks)
					{
						throw new SyncException(3004, "CrudOperations: Requires ContentDB SupportsExtraETagChecks");
					}
					ULS.SendTraceTag(5837655U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudExecutor.ExecuteCrudOperation: Executing crud action: WriteMode={0} View={1} RefId={2}", new object[] { syncChange.WriteMode, syncChange.View, syncChange.ResourceID });
					return crudOperation.ExecuteCrudOperation(list, syncChange, requestContext);
				}
			}
			ULS.SendTraceTag(4485265U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudExecutor.ExecuteCrudOperation: No ICrudOperation registered for CrudType: {0}", new object[] { syncChange.WriteMode });
			throw new SyncNotSupportedException("CrudExecutor: crud operation not found.");
		}

		// Token: 0x04019AB6 RID: 105142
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
	}
}
