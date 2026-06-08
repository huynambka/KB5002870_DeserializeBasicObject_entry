using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class EditorsTableHelper
{
	private readonly DisposalEscrow _disposalEscrow;

	private CobaltTransientDataBlobPartition<EditorsTableBlob> _editorsTablePartition;

	private EditorsTableBlob _editorsTableBlob;

	private readonly SPFile _file;

	public EditorsTableHelper(SPFile file)
	{
		_file = file;
		_disposalEscrow = new DisposalEscrow("SPHostFile: EditorsTableHelper");
		_editorsTablePartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(_file, _disposalEscrow);
		_editorsTableBlob = GetEditorsTableBlob();
	}

	public EditorsTable GetEditorsTable()
	{
		return new EditorsTable(_editorsTableBlob.EditorsTableAsDictionary);
	}

	public ulong GetChangeWaterline()
	{
		return _editorsTableBlob.Waterline;
	}

	public void CommitEditorsTableUpdate(EditorsTableUpdate editorsTableUpdate)
	{
		if (!_file.Exists)
		{
			throw new ErrorException(new Error(ErrorValue.FileNotFound));
		}
		SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = CobaltUtils.GrantAdditionalPermissionsInScopeIfRequred(_file.EffectiveRawPermissions, FilePartitionId.O14EditorsTable);
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "CommitEditorsTableUpdate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 928))
		{
			using (new SPMonitoredScope("SPHostFile: UpdateEditorsTableBlob", 15000u, new SPSqlQueryCounter()))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					using (_disposalEscrow)
					{
						using (grantAdditionalPermissionsInScope)
						{
							int num = 0;
							while (num < 8)
							{
								num++;
								try
								{
									UpdateEditorsTableBlobWithEditorsUpate(editorsTableUpdate);
									_editorsTablePartition.WriteCobaltBlob(_editorsTableBlob);
								}
								catch (ErrorException ex)
								{
									if (num == 8)
									{
										ULS.SendTraceTag(35129290u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to ever write EditorsTableBlob. RetryBlobLimit exceeded. : {0} {1}", ex.ToString(), ex.StackTrace);
										throw;
									}
									HostFileHelper.OnFailedStoreOperation(_file, ex);
									_editorsTablePartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(_file, _disposalEscrow);
									_editorsTableBlob = GetEditorsTableBlob();
									continue;
								}
								HostFileHelper.UpdateCoauthoringStatus(_file, _editorsTableBlob.CountOfClients() > 1);
								MetricCollector.NumericAdd("Coauth.NumberOfEditors", _editorsTableBlob.CountOfClients());
								MetricCollector.NumericAdd("Coauth.EditorsTableCommitCount", 1L);
								return;
							}
							throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater));
						}
					}
				}
			}
		}
	}

	private EditorsTableBlob GetEditorsTableBlob()
	{
		if (!_file.Exists)
		{
			return new EditorsTableBlob();
		}
		SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = CobaltUtils.GrantAdditionalPermissionsInScopeIfRequred(_file.EffectiveRawPermissions, FilePartitionId.O14EditorsTable);
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetEditorsTableBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 1006))
		{
			using (new SPMonitoredScope("SPHostFile: GetEditorsTableBlob", 15000u, new SPSqlQueryCounter()))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					using (grantAdditionalPermissionsInScope)
					{
						int num = 0;
						while (num < 8)
						{
							num++;
							try
							{
								return _editorsTablePartition.GetCobaltBlob(fCreateIfNotExists: true);
							}
							catch (ErrorException e)
							{
								if (num == 8)
								{
									throw;
								}
								HostFileHelper.OnFailedStoreOperation(_file, e);
							}
						}
						throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
					}
				}
			}
		}
	}

	private void UpdateEditorsTableBlobWithEditorsUpate(EditorsTableUpdate editorsTableUpdate)
	{
		EditorsTable editorsTable = new EditorsTable(_editorsTableBlob.EditorsTableAsDictionary);
		editorsTableUpdate.ApplyToEditorsTable(editorsTable);
		EditorsTableBlob.SerializableData serializableData = _editorsTableBlob._serializableData;
		serializableData.ClientTable = editorsTable.ToDictionary((KeyValuePair<ArrayGuid, EditorsTableEntryNew> pair) => pair.Key.ToGuid(), (KeyValuePair<ArrayGuid, EditorsTableEntryNew> pair) => new EditorsTableEntry(pair.Value));
		_editorsTableBlob._serializableData = serializableData;
	}
}
