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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001146 RID: 4422
	internal class StsEditorsTableRequestProcessor : RequestExecutor
	{
		// Token: 0x0600B153 RID: 45395 RVA: 0x00477F20 File Offset: 0x00476120
		public StsEditorsTableRequestProcessor(DisposalEscrow disposal)
		{
			this._disposal = disposal;
		}

		// Token: 0x0600B154 RID: 45396 RVA: 0x00477F53 File Offset: 0x00476153
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.EditorsTable;
		}

		// Token: 0x0600B155 RID: 45397 RVA: 0x00478190 File Offset: 0x00476390
		protected override void OnExecuteRequest(Request request)
		{
			if (request.Completed)
			{
				return;
			}
			if (this.m_spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason, 0U));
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
						if ((this.m_spFile.EffectiveRawPermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EditListItems)
						{
							flag = true;
							SPSite spsite = new SPSite(this.m_spFile.Web.Site.ID);
							this._disposal.Add(spsite);
							SPWeb spweb = spsite.OpenWeb(this.m_spFile.Web.ID);
							if (spweb != null)
							{
								this._disposal.Add(spweb);
								this.m_spFile = spweb.GetFile(this.m_spFile.Path);
							}
						}
						JoinEditingSessionRequest joinEditingSessionRequest = request as JoinEditingSessionRequest;
						if (joinEditingSessionRequest != null)
						{
							if (flag && joinEditingSessionRequest.Input.AsEditor)
							{
								throw new ErrorException(CobaltUtils.AccessDeniedError(this.m_spFile.Web.Site, request), 0U);
							}
							this.HandleJoinEditingSession(joinEditingSessionRequest, out numEditorsInTable);
							return;
						}
						else
						{
							RefreshEditingSessionRequest refreshEditingSessionRequest = request as RefreshEditingSessionRequest;
							if (refreshEditingSessionRequest != null)
							{
								if (flag && refreshEditingSessionRequest.Input.AsEditor)
								{
									throw new ErrorException(CobaltUtils.AccessDeniedError(this.m_spFile.Web.Site, request), 0U);
								}
								this.HandleRefreshEditingSession(refreshEditingSessionRequest, out numEditorsInTable);
								return;
							}
							else
							{
								LeaveEditingSessionRequest leaveEditingSessionRequest = request as LeaveEditingSessionRequest;
								if (leaveEditingSessionRequest != null)
								{
									this.HandleLeaveEditingSession(leaveEditingSessionRequest, out numEditorsInTable);
									return;
								}
								UpdateEditorMetadataRequest updateEditorMetadataRequest = request as UpdateEditorMetadataRequest;
								if (updateEditorMetadataRequest != null)
								{
									this.HandleUpdateEditorMetadata(updateEditorMetadataRequest, out numEditorsInTable);
									return;
								}
								RemoveEditorMetadataRequest removeEditorMetadataRequest = request as RemoveEditorMetadataRequest;
								if (removeEditorMetadataRequest != null)
								{
									this.HandleRemoveEditorMetadata(removeEditorMetadataRequest, out numEditorsInTable);
									return;
								}
								EnumerateEditorsRequest enumerateEditorsRequest = request as EnumerateEditorsRequest;
								if (enumerateEditorsRequest != null)
								{
									this.HandleEnumerateEditorsTable(enumerateEditorsRequest, out numEditorsInTable);
									return;
								}
								EditorsPropertyCheckRequest editorsPropertyCheckRequest = request as EditorsPropertyCheckRequest;
								if (editorsPropertyCheckRequest != null)
								{
									this.HandleEditorsPropertyCheck(editorsPropertyCheckRequest);
									return;
								}
								request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported, 0U));
								return;
							}
						}
					});
				}
				catch (FileNotFoundException)
				{
					request.SetCompletedWithError(new Error(ErrorValue.FileNotFound, 0U));
				}
				catch (UnauthorizedAccessException ex)
				{
					request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(this.m_spFile.Web.Site, request), ex.Message, 0U));
				}
				catch (ErrorException ex2)
				{
					request.SetCompletedWithError(ex2.Error);
				}
				catch (Exception ex3)
				{
					HostServices.Instance.CompleteRequestWithError(request, ex3);
				}
			}
			this.WriteEditorsTableConciseEntry(request, numEditorsInTable);
			MetricCollector.NumericAdd("Coauth.NumberOfEditors", (long)numEditorsInTable);
			MetricCollector.NumericAdd("Coauth.EditorsTableCommitCount", 1L);
		}

		// Token: 0x0600B156 RID: 45398 RVA: 0x00478308 File Offset: 0x00476508
		private void WriteEditorsTableConciseEntry(Request request, int numEditorsInTable)
		{
			try
			{
				string text = "";
				string text2 = (this.m_spFile.Exists ? this.m_spFile.FullPath.ToString() : "FILE_NOT_FOUND");
				string text3 = "Unknown";
				if (this.m_spFile.Web != null && this.m_spFile.Web.CurrentUser != null && this.m_spFile.Web.CurrentUser.LoginName != null)
				{
					text3 = this.m_spFile.Web.CurrentUser.LoginName;
				}
				JoinEditingSessionRequest joinEditingSessionRequest;
				string text4;
				string text5;
				LeaveEditingSessionRequest leaveEditingSessionRequest;
				RefreshEditingSessionRequest refreshEditingSessionRequest;
				UpdateEditorMetadataRequest updateEditorMetadataRequest;
				RemoveEditorMetadataRequest removeEditorMetadataRequest;
				if ((joinEditingSessionRequest = request as JoinEditingSessionRequest) != null)
				{
					text4 = "JoinSession";
					text5 = joinEditingSessionRequest.Input.ClientId.ToString();
					text += string.Format(CultureInfo.InvariantCulture, "[AsEditor={0}] [Timeout={1}]", new object[]
					{
						joinEditingSessionRequest.Input.AsEditor,
						joinEditingSessionRequest.Input.Timeout
					});
				}
				else if ((leaveEditingSessionRequest = request as LeaveEditingSessionRequest) != null)
				{
					text4 = "LeaveSession";
					text5 = leaveEditingSessionRequest.Input.ClientId.ToString();
				}
				else if ((refreshEditingSessionRequest = request as RefreshEditingSessionRequest) != null)
				{
					text4 = "RefreshSession";
					text5 = refreshEditingSessionRequest.Input.ClientId.ToString();
					text += string.Format(CultureInfo.InvariantCulture, "[AsEditor={0}] [Timeout={1}]", new object[]
					{
						refreshEditingSessionRequest.Input.AsEditor,
						refreshEditingSessionRequest.Input.Timeout
					});
				}
				else if ((updateEditorMetadataRequest = request as UpdateEditorMetadataRequest) != null)
				{
					text4 = "UpdateMetadata";
					text5 = updateEditorMetadataRequest.Input.ClientId.ToString();
					text += string.Format(CultureInfo.InvariantCulture, "[Key={0}] [Value={1}]", new object[]
					{
						updateEditorMetadataRequest.Input.Key,
						updateEditorMetadataRequest.Input.Value
					});
				}
				else if ((removeEditorMetadataRequest = request as RemoveEditorMetadataRequest) != null)
				{
					text4 = "RemoveMetadata";
					text5 = removeEditorMetadataRequest.Input.ClientId.ToString();
					text += string.Format(CultureInfo.InvariantCulture, "[Key={0}]", new object[] { removeEditorMetadataRequest.Input.Key });
				}
				else if (request is EnumerateEditorsRequest)
				{
					text4 = "Enumerate";
					text5 = "Unknown";
				}
				else
				{
					text5 = (text4 = "Unknown");
				}
				string text6 = string.Format(CultureInfo.InvariantCulture, "EditorsTableConcise [Action={0} Result={1}] [Url={2}] [ClientId={3}] [UserAgent={4} BuildNumber={5}] [Username={6}] [TotalEditors={7}] {8}", new object[]
				{
					text4,
					request.CompletedSuccessfully ? "Success" : request.Error.ToString(),
					text2,
					text5,
					request.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.UserAgent.Description,
					request.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.UserAgent.ClientBuildNumber,
					text3,
					numEditorsInTable,
					text
				});
				ULS.SendTraceTag(17363787U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, text6);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363788U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Writing editor's table concise log threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[]
				{
					ex.Message.ToString(),
					ex.StackTrace
				});
			}
		}

		// Token: 0x0600B157 RID: 45399 RVA: 0x004786BC File Offset: 0x004768BC
		private void HandleJoinEditingSession(JoinEditingSessionRequest joinEditing, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleJoinEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 241))
			{
				using (new SPMonitoredScope("Cobalt: JoinEditingSession", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = joinEditing.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							if (!cobaltBlob.IsEndingSession())
							{
								bool asEditor = joinEditing.Input.AsEditor;
								cobaltBlob.AddClient(joinEditing.Input.ClientId, this.m_spFile, asEditor, joinEditing.Input.Timeout);
								try
								{
									cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
								}
								catch (ErrorException ex2)
								{
									StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex2);
									continue;
								}
								joinEditing.SetCompletedSuccessfully();
								numEditorsInTable = cobaltBlob.CountOfClients();
								return;
							}
						}
						joinEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B158 RID: 45400 RVA: 0x00478898 File Offset: 0x00476A98
		private void HandleRefreshEditingSession(RefreshEditingSessionRequest refreshEditing, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleRefreshEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 301))
			{
				using (new SPMonitoredScope("Cobalt: JoinEditingSession", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = refreshEditing.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							if (!cobaltBlob.IsEndingSession())
							{
								bool asEditor = refreshEditing.Input.AsEditor;
								cobaltBlob.AddClient(refreshEditing.Input.ClientId, this.m_spFile, asEditor, refreshEditing.Input.Timeout);
								try
								{
									cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
								}
								catch (ErrorException ex2)
								{
									StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex2);
									continue;
								}
								refreshEditing.SetCompletedSuccessfully();
								numEditorsInTable = cobaltBlob.CountOfClients();
								return;
							}
						}
						refreshEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B159 RID: 45401 RVA: 0x00478A74 File Offset: 0x00476C74
		private void HandleLeaveEditingSession(LeaveEditingSessionRequest leaveEditing, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleLeaveEditingSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 365))
			{
				using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = leaveEditing.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							if (!cobaltBlob.IsEndingSession())
							{
								cobaltBlob.RemoveClient(leaveEditing.Input.ClientId, this.m_spFile);
								try
								{
									cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
								}
								catch (ErrorException ex2)
								{
									StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex2);
									continue;
								}
								leaveEditing.SetCompletedSuccessfully();
								numEditorsInTable = cobaltBlob.CountOfClients();
								return;
							}
						}
						leaveEditing.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B15A RID: 45402 RVA: 0x00478C34 File Offset: 0x00476E34
		private void HandleUpdateEditorMetadata(UpdateEditorMetadataRequest updateMetadata, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleUpdateEditorMetadata", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 424))
			{
				using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = updateMetadata.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							if (!cobaltBlob.IsEndingSession())
							{
								cobaltBlob.AddProperty(updateMetadata.Input.ClientId, this.m_spFile, updateMetadata.Input.Key, updateMetadata.Input.Value);
								try
								{
									cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
								}
								catch (ErrorException ex2)
								{
									StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex2);
									continue;
								}
								updateMetadata.SetCompletedSuccessfully();
								numEditorsInTable = cobaltBlob.CountOfClients();
								return;
							}
						}
						updateMetadata.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B15B RID: 45403 RVA: 0x00478E0C File Offset: 0x0047700C
		private void HandleRemoveEditorMetadata(RemoveEditorMetadataRequest removeMetadata, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleRemoveEditorMetadata", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 487))
			{
				using (new SPMonitoredScope("Cobalt: LeaveEditingSession", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = removeMetadata.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							if (!cobaltBlob.IsEndingSession())
							{
								cobaltBlob.ClearProperty(removeMetadata.Input.ClientId, this.m_spFile, removeMetadata.Input.Key);
								try
								{
									cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
								}
								catch (ErrorException ex2)
								{
									StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex2);
									continue;
								}
								removeMetadata.SetCompletedSuccessfully();
								numEditorsInTable = cobaltBlob.CountOfClients();
								return;
							}
						}
						removeMetadata.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B15C RID: 45404 RVA: 0x00478FE4 File Offset: 0x004771E4
		private void HandleEnumerateEditorsTable(EnumerateEditorsRequest enumerateEditorsRequest, out int numEditorsInTable)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleEnumerateEditorsTable", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 549))
			{
				using (new SPMonitoredScope("Cobalt: EnumerateEditorsTable", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
						numEditorsInTable = -1;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								cobaltBlob.RoundtripId = enumerateEditorsRequest.GenericRequestBatchOption.Input.CorrelationId ?? this.m_roundtripId;
								numEditorsInTable = cobaltBlob.CountOfClients();
							}
							catch (ErrorException ex)
							{
								StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
								continue;
							}
							ulong num;
							ArrayGuid arrayGuid;
							EditorsTable.GetChangeCountFromToken(enumerateEditorsRequest.Input.ChangeToken, out num, out arrayGuid);
							List<EditorsTableEntryNew> list;
							if (num == 0UL || cobaltBlob.Waterline != num || arrayGuid != new ArrayGuid(StsEditorsTableRequestProcessor.ChangeTokenGuid, false, null))
							{
								list = cobaltBlob.EditorsTableAsDictionary.Values.Where<EditorsTableEntryNew>((EditorsTableEntryNew x) => !x.HasTimedOut()).ToList<EditorsTableEntryNew>();
							}
							else
							{
								list = null;
							}
							enumerateEditorsRequest.Output = new EnumerateEditorsRequest.OutputType
							{
								Editors = list,
								UpdatedChangeToken = EditorsTable.GetChangeToken(cobaltBlob.Waterline, new ArrayGuid(StsEditorsTableRequestProcessor.ChangeTokenGuid, false, null))
							};
							enumerateEditorsRequest.SetCompletedSuccessfully();
							numEditorsInTable = cobaltBlob.CountOfClients();
							return;
						}
						enumerateEditorsRequest.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
					}
				}
			}
		}

		// Token: 0x0600B15D RID: 45405 RVA: 0x004791F8 File Offset: 0x004773F8
		private void HandleEditorsPropertyCheck(EditorsPropertyCheckRequest request)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "HandleEditorsPropertyCheck", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\EditorsTableRequestProcessor.cs", 608))
			{
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					int i = 0;
					CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(this.m_spFile, disposalEscrow);
					EditorsTableBlob editorsTableBlob = null;
					while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
					{
						i++;
						try
						{
							editorsTableBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(false);
							break;
						}
						catch (ErrorException ex)
						{
							StsEditorsTableRequestProcessor.OnFailedStoreOperation(this.m_spFile, ex);
						}
					}
					if (editorsTableBlob == null)
					{
						throw new ErrorException(ErrorValue.StoreBusyRetryLater, 0U);
					}
					foreach (EditorsTableEntryNew editorsTableEntryNew in editorsTableBlob.EditorsTableAsDictionary.Values)
					{
						if (request.Input.ExcludeClients == null || !request.Input.ExcludeClients.Contains(editorsTableEntryNew.ClientId))
						{
							foreach (Property property in (request.Input.RequiredProperties ?? ImmutableList<Property>.Empty))
							{
								PropertyValue propertyValue;
								if (!editorsTableEntryNew.Properties.TryGetValue(property.Id, out propertyValue) || !propertyValue.Equals(property.Value))
								{
									request.SetCompletedWithError(new Error(ErrorValue.OperationNotCompatibleWithAllEditors, 0U));
									return;
								}
							}
						}
					}
					request.SetCompletedSuccessfully();
				}
			}
		}

		// Token: 0x0600B15E RID: 45406 RVA: 0x004793E4 File Offset: 0x004775E4
		internal static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
		{
			if (e.Error.ErrorValue == ErrorValue.CoherencyFailure || e.Error.ErrorValue == ErrorValue.StoreBusyRetryLater)
			{
				spFile.Dirty();
				return;
			}
			throw e;
		}

		// Token: 0x17003541 RID: 13633
		// (get) Token: 0x0600B15F RID: 45407 RVA: 0x0047940C File Offset: 0x0047760C
		// (set) Token: 0x0600B160 RID: 45408 RVA: 0x00479414 File Offset: 0x00477614
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x17003542 RID: 13634
		// (get) Token: 0x0600B161 RID: 45409 RVA: 0x0047941D File Offset: 0x0047761D
		// (set) Token: 0x0600B162 RID: 45410 RVA: 0x00479425 File Offset: 0x00477625
		public RequestIdTracker RequestTracker
		{
			get
			{
				return this._requestTracker;
			}
			set
			{
				this._requestTracker = value;
			}
		}

		// Token: 0x17003543 RID: 13635
		// (get) Token: 0x0600B163 RID: 45411 RVA: 0x0047942E File Offset: 0x0047762E
		// (set) Token: 0x0600B164 RID: 45412 RVA: 0x00479436 File Offset: 0x00477636
		public Roundtrip Roundtrip
		{
			get
			{
				return this._roundtrip;
			}
			set
			{
				this._roundtrip = value;
			}
		}

		// Token: 0x0400658A RID: 25994
		private readonly DisposalEscrow _disposal;

		// Token: 0x0400658B RID: 25995
		private readonly string m_roundtripId = Guid.NewGuid().ToString();

		// Token: 0x0400658C RID: 25996
		private static readonly Guid ChangeTokenGuid = new Guid("{202D99CF-B677-470C-A0F7-236A9538B934}");

		// Token: 0x0400658D RID: 25997
		private Roundtrip _roundtrip;

		// Token: 0x0400658E RID: 25998
		private RequestIdTracker _requestTracker;

		// Token: 0x0400658F RID: 25999
		private SPFile m_spFile;
	}
}
