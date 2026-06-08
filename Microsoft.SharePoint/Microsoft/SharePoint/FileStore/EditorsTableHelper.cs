using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001132 RID: 4402
	internal class EditorsTableHelper
	{
		// Token: 0x0600B0A0 RID: 45216 RVA: 0x00470808 File Offset: 0x0046EA08
		public EditorsTableHelper(SPFile file)
		{
			this._file = file;
			this._disposalEscrow = new DisposalEscrow("SPHostFile: EditorsTableHelper");
			this._editorsTablePartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this._file, this._disposalEscrow);
			this._editorsTableBlob = this.GetEditorsTableBlob();
		}

		// Token: 0x0600B0A1 RID: 45217 RVA: 0x00470855 File Offset: 0x0046EA55
		public EditorsTable GetEditorsTable()
		{
			return new EditorsTable(this._editorsTableBlob.EditorsTableAsDictionary);
		}

		// Token: 0x0600B0A2 RID: 45218 RVA: 0x00470867 File Offset: 0x0046EA67
		public ulong GetChangeWaterline()
		{
			return this._editorsTableBlob.Waterline;
		}

		// Token: 0x0600B0A3 RID: 45219 RVA: 0x00470874 File Offset: 0x0046EA74
		public void CommitEditorsTableUpdate(EditorsTableUpdate editorsTableUpdate)
		{
			if (!this._file.Exists)
			{
				throw new ErrorException(new Error(ErrorValue.FileNotFound, 0U), 0U);
			}
			SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = CobaltUtils.GrantAdditionalPermissionsInScopeIfRequred(this._file.EffectiveRawPermissions, FilePartitionId.O14EditorsTable);
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "CommitEditorsTableUpdate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 928))
			{
				using (new SPMonitoredScope("SPHostFile: UpdateEditorsTableBlob", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						using (this._disposalEscrow)
						{
							using (grantAdditionalPermissionsInScope)
							{
								int i = 0;
								while (i < 8)
								{
									i++;
									try
									{
										this.UpdateEditorsTableBlobWithEditorsUpate(editorsTableUpdate);
										this._editorsTablePartition.WriteCobaltBlob(this._editorsTableBlob);
									}
									catch (ErrorException ex)
									{
										if (i == 8)
										{
											ULS.SendTraceTag(35129290U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to ever write EditorsTableBlob. RetryBlobLimit exceeded. : {0} {1}", new object[]
											{
												ex.ToString(),
												ex.StackTrace
											});
											throw;
										}
										HostFileHelper.OnFailedStoreOperation(this._file, ex);
										this._editorsTablePartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this._file, this._disposalEscrow);
										this._editorsTableBlob = this.GetEditorsTableBlob();
										continue;
									}
									HostFileHelper.UpdateCoauthoringStatus(this._file, this._editorsTableBlob.CountOfClients() > 1);
									MetricCollector.NumericAdd("Coauth.NumberOfEditors", (long)this._editorsTableBlob.CountOfClients());
									MetricCollector.NumericAdd("Coauth.EditorsTableCommitCount", 1L);
									return;
								}
								throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, 0U), 0U);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B0A4 RID: 45220 RVA: 0x00470AB8 File Offset: 0x0046ECB8
		private EditorsTableBlob GetEditorsTableBlob()
		{
			if (!this._file.Exists)
			{
				return new EditorsTableBlob();
			}
			SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = CobaltUtils.GrantAdditionalPermissionsInScopeIfRequred(this._file.EffectiveRawPermissions, FilePartitionId.O14EditorsTable);
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetEditorsTableBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 1006))
			{
				using (new SPMonitoredScope("SPHostFile: GetEditorsTableBlob", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						using (grantAdditionalPermissionsInScope)
						{
							int i = 0;
							while (i < 8)
							{
								i++;
								EditorsTableBlob cobaltBlob;
								try
								{
									cobaltBlob = this._editorsTablePartition.GetCobaltBlob(true);
								}
								catch (ErrorException ex)
								{
									if (i == 8)
									{
										throw;
									}
									HostFileHelper.OnFailedStoreOperation(this._file, ex);
									continue;
								}
								return cobaltBlob;
							}
							throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U), 0U);
						}
					}
				}
			}
			EditorsTableBlob editorsTableBlob;
			return editorsTableBlob;
		}

		// Token: 0x0600B0A5 RID: 45221 RVA: 0x00470C20 File Offset: 0x0046EE20
		private void UpdateEditorsTableBlobWithEditorsUpate(EditorsTableUpdate editorsTableUpdate)
		{
			EditorsTable editorsTable = new EditorsTable(this._editorsTableBlob.EditorsTableAsDictionary);
			editorsTableUpdate.ApplyToEditorsTable(editorsTable);
			EditorsTableBlob.SerializableData serializableData = this._editorsTableBlob._serializableData;
			serializableData.ClientTable = editorsTable.ToDictionary<KeyValuePair<ArrayGuid, EditorsTableEntryNew>, Guid, EditorsTableEntry>((KeyValuePair<ArrayGuid, EditorsTableEntryNew> pair) => pair.Key.ToGuid(), (KeyValuePair<ArrayGuid, EditorsTableEntryNew> pair) => new EditorsTableEntry(pair.Value));
			this._editorsTableBlob._serializableData = serializableData;
		}

		// Token: 0x0400654C RID: 25932
		private readonly DisposalEscrow _disposalEscrow;

		// Token: 0x0400654D RID: 25933
		private CobaltTransientDataBlobPartition<EditorsTableBlob> _editorsTablePartition;

		// Token: 0x0400654E RID: 25934
		private EditorsTableBlob _editorsTableBlob;

		// Token: 0x0400654F RID: 25935
		private readonly SPFile _file;
	}
}
