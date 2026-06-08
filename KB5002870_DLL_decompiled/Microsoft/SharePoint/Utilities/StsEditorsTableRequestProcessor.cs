using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class StsEditorsTableRequestProcessor : RequestExecutor
{
	private readonly DisposalEscrow _disposal;

	private readonly string m_roundtripId = Guid.NewGuid().ToString();

	private static readonly Guid ChangeTokenGuid = new Guid("{202D99CF-B677-470C-A0F7-236A9538B934}");

	private Roundtrip _roundtrip;

	private RequestIdTracker _requestTracker;

	private SPFile m_spFile;

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public RequestIdTracker RequestTracker
	{
		get
		{
			return _requestTracker;
		}
		set
		{
			_requestTracker = value;
		}
	}

	public Roundtrip Roundtrip
	{
		get
		{
			return _roundtrip;
		}
		set
		{
			_roundtrip = value;
		}
	}

	public StsEditorsTableRequestProcessor(DisposalEscrow disposal)
	{
		_disposal = disposal;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.EditorsTable;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request.Completed)
		{
			return;
		}
		if (m_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason));
			return;
		}
		int numEditorsInTable = -1;
		using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
		{
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					bool flag = false;
					if ((m_spFile.EffectiveRawPermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EditListItems)
					{
						flag = true;
						SPSite sPSite = new SPSite(m_spFile.Web.Site.ID);
						_disposal.Add(sPSite);
						SPWeb sPWeb = sPSite.OpenWeb(m_spFile.Web.ID);
						if (sPWeb != null)
						{
							_disposal.Add(sPWeb);
							m_spFile = sPWeb.GetFile(m_spFile.Path);
						}
					}
					if (request is JoinEditingSessionRequest joinEditingSessionRequest)
					{
						if (flag && joinEditingSessionRequest.Input.AsEditor)
						{
							throw new ErrorException(CobaltUtils.AccessDeniedError(m_spFile.Web.Site, request));
						}
						HandleJoinEditingSession(joinEditingSessionRequest, out numEditorsInTable);
					}
					else if (request is RefreshEditingSessionRequest refreshEditingSessionRequest)
					{
						if (flag && refreshEditingSessionRequest.Input.AsEditor)
						{
							throw new ErrorException(CobaltUtils.AccessDeniedError(m_spFile.Web.Site, request));
						}
						HandleRefreshEditingSession(refreshEditingSessionRequest, out numEditorsInTable);
					}
					else if (request is LeaveEditingSessionRequest leaveEditing)
					{
						HandleLeaveEditingSession(leaveEditing, out numEditorsInTable);
					}
					else if (request is UpdateEditorMetadataRequest updateMetadata)
					{
						HandleUpdateEditorMetadata(updateMetadata, out numEditorsInTable);
					}
					else if (request is RemoveEditorMetadataRequest removeMetadata)
					{
						HandleRemoveEditorMetadata(removeMetadata, out numEditorsInTable);
					}
					else if (request is EnumerateEditorsRequest enumerateEditorsRequest)
					{
						HandleEnumerateEditorsTable(enumerateEditorsRequest, out numEditorsInTable);
					}
					else if (request is EditorsPropertyCheckRequest request2)
					{
						HandleEditorsPropertyCheck(request2);
					}
					else
					{
						request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
					}
				});
			}
			catch (FileNotFoundException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
			}
			catch (UnauthorizedAccessException ex2)
			{
				request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(m_spFile.Web.Site, request), ex2.Message));
			}
			catch (ErrorException ex3)
			{
				request.SetCompletedWithError(ex3.Error);
			}
			catch (Exception e)
			{
				HostServices.Instance.CompleteRequestWithError(request, e);
			}
		}
		WriteEditorsTableConciseEntry(request, numEditorsInTable);
		MetricCollector.NumericAdd("Coauth.NumberOfEditors", numEditorsInTable);
		MetricCollector.NumericAdd("Coauth.EditorsTableCommitCount", 1L);
	}

	private void WriteEditorsTableConciseEntry(Request request, int numEditorsInTable)
	{
		try
		{
			string text = "";
			string text2 = (m_spFile.Exists ? m_spFile.FullPath.ToString() : "FILE_NOT_FOUND");
			string text3 = "Unknown";
			if (m_spFile.Web != null && m_spFile.Web.CurrentUser != null && m_spFile.Web.CurrentUser.LoginName != null)
			{
				text3 = m_spFile.Web.CurrentUser.LoginName;
			}
			string text4;
			string text5;
			if (request is JoinEditingSessionRequest joinEditingSessionRequest)
			{
				text4 = "JoinSession";
				text5 = joinEditingSessionRequest.Input.ClientId.ToString();
				text += string.Format(CultureInfo.InvariantCulture, "[AsEditor={0}] [Timeout={1}]", new object[2]
				{
					joinEditingSessionRequest.Input.AsEditor,
					joinEditingSessionRequest.Input.Timeout
				});
			}
			else if (request is LeaveEditingSessionRequest leaveEditingSessionRequest)
			{
				text4 = "LeaveSession";
				text5 = leaveEditingSessionRequest.Input.ClientId.ToString();
			}
			else if (request is RefreshEditingSessionRequest refreshEditingSessionRequest)
			{
				text4 = "RefreshSession";
				text5 = refreshEditingSessionRequest.Input.ClientId.ToString();
				text += string.Format(CultureInfo.InvariantCulture, "[AsEditor={0}] [Timeout={1}]", new object[2]
				{
					refreshEditingSessionRequest.Input.AsEditor,
					refreshEditingSessionRequest.Input.Timeout
				});
			}
			else if (request is UpdateEditorMetadataRequest updateEditorMetadataRequest)
			{
				text4 = "UpdateMetadata";
				text5 = updateEditorMetadataRequest.Input.ClientId.ToString();
				text += string.Format(CultureInfo.InvariantCulture, "[Key={0}] [Value={1}]", new object[2]
				{
					updateEditorMetadataRequest.Input.Key,
					updateEditorMetadataRequest.Input.Value
				});
			}
			else if (request is RemoveEditorMetadataRequest removeEditorMetadataRequest)
			{
				text4 = "RemoveMetadata";
				text5 = removeEditorMetadataRequest.Input.ClientId.ToString();
				text += string.Format(CultureInfo.InvariantCulture, "[Key={0}]", new object[1] { removeEditorMetadataRequest.Input.Key });
			}
			else if (request is EnumerateEditorsRequest)
			{
				text4 = "Enumerate";
				text5 = "Unknown";
			}
			else
			{
				text4 = (text5 = "Unknown");
			}
			string output = string.Format(CultureInfo.InvariantCulture, "EditorsTableConcise [Action={0} Result={1}] [Url={2}] [ClientId={3}] [UserAgent={4} BuildNumber={5}] [Username={6}] [TotalEditors={7}] {8}", text4, request.CompletedSuccessfully ? "Success" : request.Error.ToString(), text2, text5, request.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.UserAgent.Description, request.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.UserAgent.ClientBuildNumber, text3, numEditorsInTable, text);
			ULS.SendTraceTag(17363787u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, output);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17363788u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Writing editor's table concise log threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", ex.Message.ToString(), ex.StackTrace);
		}
	}

	private void HandleJoinEditingSession(JoinEditingSessionRequest joinEditing, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleJoinEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 241))
		{
			using (new SPMonitoredScope("Cobalt: JoinEditingSession", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = joinEditing.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					if (!cobaltBlob.IsEndingSession())
					{
						bool asEditor = joinEditing.Input.AsEditor;
						cobaltBlob.AddClient(joinEditing.Input.ClientId, m_spFile, asEditor, joinEditing.Input.Timeout);
						try
						{
							cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
						}
						catch (ErrorException e2)
						{
							OnFailedStoreOperation(m_spFile, e2);
							continue;
						}
						joinEditing.SetCompletedSuccessfully();
						numEditorsInTable = cobaltBlob.CountOfClients();
						return;
					}
				}
				joinEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleRefreshEditingSession(RefreshEditingSessionRequest refreshEditing, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleRefreshEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 301))
		{
			using (new SPMonitoredScope("Cobalt: JoinEditingSession", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = refreshEditing.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					if (!cobaltBlob.IsEndingSession())
					{
						bool asEditor = refreshEditing.Input.AsEditor;
						cobaltBlob.AddClient(refreshEditing.Input.ClientId, m_spFile, asEditor, refreshEditing.Input.Timeout);
						try
						{
							cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
						}
						catch (ErrorException e2)
						{
							OnFailedStoreOperation(m_spFile, e2);
							continue;
						}
						refreshEditing.SetCompletedSuccessfully();
						numEditorsInTable = cobaltBlob.CountOfClients();
						return;
					}
				}
				refreshEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleLeaveEditingSession(LeaveEditingSessionRequest leaveEditing, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleLeaveEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 365))
		{
			using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = leaveEditing.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					if (!cobaltBlob.IsEndingSession())
					{
						cobaltBlob.RemoveClient(leaveEditing.Input.ClientId, m_spFile);
						try
						{
							cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
						}
						catch (ErrorException e2)
						{
							OnFailedStoreOperation(m_spFile, e2);
							continue;
						}
						leaveEditing.SetCompletedSuccessfully();
						numEditorsInTable = cobaltBlob.CountOfClients();
						return;
					}
				}
				leaveEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleUpdateEditorMetadata(UpdateEditorMetadataRequest updateMetadata, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleUpdateEditorMetadata", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 424))
		{
			using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = updateMetadata.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					if (!cobaltBlob.IsEndingSession())
					{
						cobaltBlob.AddProperty(updateMetadata.Input.ClientId, m_spFile, updateMetadata.Input.Key, updateMetadata.Input.Value);
						try
						{
							cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
						}
						catch (ErrorException e2)
						{
							OnFailedStoreOperation(m_spFile, e2);
							continue;
						}
						updateMetadata.SetCompletedSuccessfully();
						numEditorsInTable = cobaltBlob.CountOfClients();
						return;
					}
				}
				updateMetadata.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleRemoveEditorMetadata(RemoveEditorMetadataRequest removeMetadata, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleRemoveEditorMetadata", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 487))
		{
			using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = removeMetadata.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					if (!cobaltBlob.IsEndingSession())
					{
						cobaltBlob.ClearProperty(removeMetadata.Input.ClientId, m_spFile, removeMetadata.Input.Key);
						try
						{
							cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
						}
						catch (ErrorException e2)
						{
							OnFailedStoreOperation(m_spFile, e2);
							continue;
						}
						removeMetadata.SetCompletedSuccessfully();
						numEditorsInTable = cobaltBlob.CountOfClients();
						return;
					}
				}
				removeMetadata.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleEnumerateEditorsTable(EnumerateEditorsRequest enumerateEditorsRequest, out int numEditorsInTable)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleEnumerateEditorsTable", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 549))
		{
			using (new SPMonitoredScope("Cobalt: EnumerateEditorsTable", 15000u, new SPSqlQueryCounter()))
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				int num = 0;
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
				numEditorsInTable = -1;
				while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					num++;
					EditorsTableBlob cobaltBlob;
					try
					{
						cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: true);
						cobaltBlob.RoundtripId = enumerateEditorsRequest.GenericRequestBatchOption.Input.CorrelationId ?? m_roundtripId;
						numEditorsInTable = cobaltBlob.CountOfClients();
					}
					catch (ErrorException e)
					{
						OnFailedStoreOperation(m_spFile, e);
						continue;
					}
					EditorsTable.GetChangeCountFromToken(enumerateEditorsRequest.Input.ChangeToken, out var changeCount, out var guid);
					List<EditorsTableEntryNew> editors = ((changeCount != 0 && cobaltBlob.Waterline == changeCount && !(guid != new ArrayGuid(ChangeTokenGuid))) ? null : cobaltBlob.EditorsTableAsDictionary.Values.Where((EditorsTableEntryNew x) => !x.HasTimedOut()).ToList());
					enumerateEditorsRequest.Output = new EnumerateEditorsRequest.OutputType
					{
						Editors = editors,
						UpdatedChangeToken = EditorsTable.GetChangeToken(cobaltBlob.Waterline, new ArrayGuid(ChangeTokenGuid))
					};
					enumerateEditorsRequest.SetCompletedSuccessfully();
					numEditorsInTable = cobaltBlob.CountOfClients();
					return;
				}
				enumerateEditorsRequest.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
			}
		}
	}

	private void HandleEditorsPropertyCheck(EditorsPropertyCheckRequest request)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleEditorsPropertyCheck", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 608))
		{
			using DisposalEscrow disposalEscrow = new DisposalEscrow();
			int num = 0;
			CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(m_spFile, disposalEscrow);
			EditorsTableBlob editorsTableBlob = null;
			while (num < StsCoauthRequestProcessor.c_nRetryBlobLimit)
			{
				num++;
				try
				{
					editorsTableBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(fCreateIfNotExists: false);
				}
				catch (ErrorException e)
				{
					OnFailedStoreOperation(m_spFile, e);
					continue;
				}
				break;
			}
			if (editorsTableBlob == null)
			{
				throw new ErrorException(ErrorValue.StoreBusyRetryLater);
			}
			PropertyValue propertyValue = default(PropertyValue);
			foreach (EditorsTableEntryNew value in editorsTableBlob.EditorsTableAsDictionary.Values)
			{
				if (request.Input.ExcludeClients != null && request.Input.ExcludeClients.Contains(value.ClientId))
				{
					continue;
				}
				Enumerator<Property> enumerator2 = (request.Input.RequiredProperties ?? ImmutableList<Property>.Empty).GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						Property current2 = enumerator2.Current;
						if (!value.Properties.TryGetValue(current2.Id, ref propertyValue) || !propertyValue.Equals(current2.Value))
						{
							request.SetCompletedWithError(new Error(ErrorValue.OperationNotCompatibleWithAllEditors));
							return;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			request.SetCompletedSuccessfully();
		}
	}

	internal static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
	{
		if (e.Error.ErrorValue == ErrorValue.CoherencyFailure || e.Error.ErrorValue == ErrorValue.StoreBusyRetryLater)
		{
			spFile.Dirty();
			return;
		}
		throw e;
	}
}
