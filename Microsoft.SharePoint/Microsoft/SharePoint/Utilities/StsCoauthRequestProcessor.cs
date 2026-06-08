using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001140 RID: 4416
	internal class StsCoauthRequestProcessor : RequestExecutor
	{
		// Token: 0x0600B10F RID: 45327 RVA: 0x0047456D File Offset: 0x0047276D
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.Coauth;
		}

		// Token: 0x0600B110 RID: 45328 RVA: 0x00474578 File Offset: 0x00472778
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
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					StsCoauthRequestProcessor.RequestHandler.HandleRequest(request, this.SpFile);
				}
			}
			catch (FileNotFoundException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound, 0U));
			}
			catch (CommunicationException ex)
			{
				if (ex.InnerException == null || (ex.InnerException.GetType() == typeof(HttpException) && ((HttpException)ex.InnerException).ErrorCode != -2147024809))
				{
					ULS.SendExceptionTag(17363587U, ULSCat.msoulscat_WSS_Cobalt, ex);
				}
				request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, ex.Message, 0U));
			}
			catch (UnauthorizedAccessException ex2)
			{
				request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(this.m_spFile.Web.Site, request), ex2.Message, 0U));
			}
			catch (Exception ex3)
			{
				HostServices.Instance.CompleteRequestWithError(request, ex3);
			}
		}

		// Token: 0x1700353C RID: 13628
		// (get) Token: 0x0600B111 RID: 45329 RVA: 0x004746C0 File Offset: 0x004728C0
		// (set) Token: 0x0600B112 RID: 45330 RVA: 0x004746C8 File Offset: 0x004728C8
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

		// Token: 0x0400657C RID: 25980
		private SPFile m_spFile;

		// Token: 0x0400657D RID: 25981
		internal static int c_nRetryBlobLimit = 8;

		// Token: 0x0400657E RID: 25982
		internal static ushort c_nRetryLimitForFailureType = 5;

		// Token: 0x0400657F RID: 25983
		internal static string s_DisableCoauthTransitions = "DisableCoauthTransitions";

		// Token: 0x02001141 RID: 4417
		private static class RequestHandler
		{
			// Token: 0x1700353D RID: 13629
			// (get) Token: 0x0600B115 RID: 45333 RVA: 0x004746F4 File Offset: 0x004728F4
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate> Handlers
			{
				get
				{
					if (StsCoauthRequestProcessor.RequestHandler.s_handlers == null)
					{
						StsCoauthRequestProcessor.RequestHandler.s_handlers = new Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate>
						{
							{
								typeof(WhoAmIRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleWhoAmI)
							},
							{
								typeof(ServerTimeRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleServerTime)
							},
							{
								typeof(LockStatusRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleLockStatus)
							},
							{
								typeof(GetExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(RefreshExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(ReleaseExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(CheckExclusiveLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(ConvertExclusiveLockToSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(ConvertExclusiveLockWithCoauthTransitionRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExclusiveLock)
							},
							{
								typeof(GetSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(ReleaseSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(RefreshSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(ConvertSchemaLockToExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(CheckSchemaLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(JoinCoauthoringRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(ExitCoauthoringRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(RefreshCoauthoringSessionRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(ConvertCoauthLockToExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(CheckCoauthLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(MarkCoauthTransitionCompleteRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							},
							{
								typeof(GetCoauthoringStatusRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleSchemaLock)
							}
						};
					}
					return StsCoauthRequestProcessor.RequestHandler.s_handlers;
				}
			}

			// Token: 0x1700353E RID: 13630
			// (get) Token: 0x0600B116 RID: 45334 RVA: 0x00474968 File Offset: 0x00472B68
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate> ExclusiveHandlers
			{
				get
				{
					if (StsCoauthRequestProcessor.RequestHandler.s_exclusiveHandlers == null)
					{
						StsCoauthRequestProcessor.RequestHandler.s_exclusiveHandlers = new Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate>
						{
							{
								typeof(GetExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleGetExclusiveLock)
							},
							{
								typeof(RefreshExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleRefreshExclusiveLock)
							},
							{
								typeof(ReleaseExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleReleaseExclusiveLock)
							},
							{
								typeof(CheckExclusiveLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleCheckExclusiveLock)
							},
							{
								typeof(ConvertExclusiveLockToSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleConvertExclusiveLockToSchemaLock)
							},
							{
								typeof(ConvertExclusiveLockWithCoauthTransitionRequest),
								new StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleConvertExclusiveLockWithCoauthTransitionRequest)
							}
						};
					}
					return StsCoauthRequestProcessor.RequestHandler.s_exclusiveHandlers;
				}
			}

			// Token: 0x1700353F RID: 13631
			// (get) Token: 0x0600B117 RID: 45335 RVA: 0x00474A38 File Offset: 0x00472C38
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate> SchemaHandlers
			{
				get
				{
					if (StsCoauthRequestProcessor.RequestHandler.s_schemaHandlers == null)
					{
						StsCoauthRequestProcessor.RequestHandler.s_schemaHandlers = new Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate>
						{
							{
								typeof(GetSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleGetSchemaLockRequest)
							},
							{
								typeof(ReleaseSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleReleaseSchemaLockRequest)
							},
							{
								typeof(RefreshSchemaLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleRefreshSchemaLockRequest)
							},
							{
								typeof(ConvertSchemaLockToExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleConvertSchemaLockToExclusiveLockRequest)
							},
							{
								typeof(CheckSchemaLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleCheckSchemaLockAvailabilityRequest)
							},
							{
								typeof(JoinCoauthoringRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleJoinCoauthoringRequest)
							},
							{
								typeof(ExitCoauthoringRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleExitCoauthoringRequest)
							},
							{
								typeof(RefreshCoauthoringSessionRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleRefreshCoauthoringSessionRequest)
							},
							{
								typeof(ConvertCoauthLockToExclusiveLockRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleConvertCoauthLockToExclusiveLockRequest)
							},
							{
								typeof(CheckCoauthLockAvailabilityRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleCheckCoauthLockAvailabilityRequest)
							},
							{
								typeof(MarkCoauthTransitionCompleteRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleMarkCoauthTransitionCompleteRequest)
							},
							{
								typeof(GetCoauthoringStatusRequest),
								new StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate(StsCoauthRequestProcessor.RequestHandler.HandleGetCoauthoringStatusRequest)
							}
						};
					}
					return StsCoauthRequestProcessor.RequestHandler.s_schemaHandlers;
				}
			}

			// Token: 0x0600B118 RID: 45336 RVA: 0x00474BB0 File Offset: 0x00472DB0
			public static void HandleRequest(Request request, SPFile spFile)
			{
				StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate requestHandlerDelegate;
				if (!StsCoauthRequestProcessor.RequestHandler.Handlers.TryGetValue(request.GetType(), out requestHandlerDelegate))
				{
					throw new ErrorException(ErrorValue.RequestNotSupported, 0U);
				}
				requestHandlerDelegate(request, spFile);
			}

			// Token: 0x0600B119 RID: 45337 RVA: 0x00474BE4 File Offset: 0x00472DE4
			private static void HandleWhoAmI(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleWhoAmI", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 338))
				{
					using (new SPMonitoredScope("Cobalt: WhoAmIRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						WhoAmIRequest whoAmIRequest = (WhoAmIRequest)request;
						whoAmIRequest.Output = new WhoAmIRequest.OutputType();
						SPUser currentUser = spFile.Web.CurrentUser;
						whoAmIRequest.Output.UserName = currentUser.Name;
						whoAmIRequest.Output.UserLogin = currentUser.LoginName;
						whoAmIRequest.Output.UserEmailAddress = currentUser.Email;
						whoAmIRequest.Output.UserIsAnonymous = currentUser.IsShareByEmailGuestUser || currentUser.IsShareByLinkGuestUser;
						try
						{
							whoAmIRequest.Output.UserSipAddress = currentUser.SipAddress;
						}
						catch (SystemException ex)
						{
							ULS.SendTraceTag(17363592U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "SystemException ignored getting SIP address in WhoAmI: {0}", new object[] { ex.Message.ToString() });
						}
						catch (ApplicationException ex2)
						{
							ULS.SendTraceTag(17363593U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "ApplicationException ignored getting SIP address in WhoAmI: {0}", new object[] { ex2.Message.ToString() });
						}
						whoAmIRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B11A RID: 45338 RVA: 0x00474D9C File Offset: 0x00472F9C
			private static void HandleServerTime(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleServerTime", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 369))
				{
					using (new SPMonitoredScope("Cobalt: ServerTimeRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						ServerTimeRequest serverTimeRequest = (ServerTimeRequest)request;
						serverTimeRequest.Output = new ServerTimeRequest.OutputType();
						serverTimeRequest.Output.ServerTime = SPUtility.GetServerNow(spFile.Web);
						serverTimeRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B11B RID: 45339 RVA: 0x00474E48 File Offset: 0x00473048
			private static void HandleLockStatus(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleLockStatus", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 381))
				{
					using (new SPMonitoredScope("Cobalt: LockStatusRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						LockStatusRequest lockStatusRequest = (LockStatusRequest)request;
						lockStatusRequest.Output = new LockStatusRequest.OutputType();
						switch (spFile.LockType)
						{
						case SPFile.SPLockType.Exclusive:
							lockStatusRequest.Output.LockType = LockType.ExclusiveLock;
							break;
						case SPFile.SPLockType.Shared:
							lockStatusRequest.Output.LockType = LockType.SchemaLock;
							break;
						default:
							lockStatusRequest.Output.LockType = LockType.None;
							break;
						}
						Guid guid;
						if (Guid.TryParse(spFile.LockId, out guid))
						{
							lockStatusRequest.Output.LockId = new LockId(guid);
						}
						if (spFile.LockType != SPFile.SPLockType.None)
						{
							lockStatusRequest.Output.LockedBy = spFile.LockedByUserIdentity;
						}
						lockStatusRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B11C RID: 45340 RVA: 0x00474F60 File Offset: 0x00473160
			private static void HandleExclusiveLock(Request request, SPFile spFile)
			{
				Guid empty = Guid.Empty;
				try
				{
					StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate requestHandlerDelegate;
					if (!StsCoauthRequestProcessor.RequestHandler.ExclusiveHandlers.TryGetValue(request.GetType(), out requestHandlerDelegate))
					{
						throw new ErrorException(ErrorValue.RequestNotSupported, 0U);
					}
					requestHandlerDelegate(request, spFile);
				}
				catch (SPFileLockException ex)
				{
					if (ex.Type == SPFileLockExceptionType.ExclusiveLockExists || ex.Type == SPFileLockExceptionType.SharedLockExists || (ex.Type == SPFileLockExceptionType.BadLockArguments && ex.LockId != null && !StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(empty, ex.LockId)))
					{
						request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyLockedOnServer, StsCoauthRequestProcessor.RequestHandler.GetLockedByUserIdentity(spFile), 0U));
					}
					else if (ex.Type == SPFileLockExceptionType.NoLockExists)
					{
						request.SetCompletedWithError(new Error(ErrorValue.FileNotLockedOnServer, ex.Message, 0U));
					}
					else
					{
						request.SetCompletedWithError(new Error(ErrorValue.LockRequestFail, ex.Message, 0U));
					}
				}
				catch (SPFileCheckOutException ex2)
				{
					if (ex2.Type == SPFileCheckOutExceptionType.NoCheckOutExists)
					{
						request.SetCompletedWithError(new Error(ErrorValue.DocumentCheckoutRequired, ex2.Message, 0U));
					}
					else if (spFile.CheckOutType != SPFile.SPCheckOutType.None)
					{
						if ((request is ConvertExclusiveLockToSchemaLockRequest || request is ConvertExclusiveLockWithCoauthTransitionRequest) && spFile.Web.CurrentUser.LoginName.Equals(spFile.CheckedOutByUser.LoginName, StringComparison.OrdinalIgnoreCase))
						{
							request.SetCompletedWithError(new Error(ErrorValue.ConvertToSchemaFailedFileCheckedOutByCurrentUser, 0U));
						}
						else
						{
							request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyCheckedOutOnServer, StsCoauthRequestProcessor.RequestHandler.GetCheckedOutByUserIdentity(spFile), 0U));
						}
					}
				}
			}

			// Token: 0x0600B11D RID: 45341 RVA: 0x004750C8 File Offset: 0x004732C8
			private static void HandleGetExclusiveLock(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleGetExclusiveLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 471))
				{
					using (new SPMonitoredScope("Cobalt: GetExclusiveLockRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						GetExclusiveLockRequest getExclusiveLockRequest = (GetExclusiveLockRequest)request;
						bool flag = false;
						try
						{
							spFile.Lock(SPFile.SPLockType.Exclusive, getExclusiveLockRequest.Input.ExclusiveLockId.ToString(), new TimeSpan(0, 0, (int)getExclusiveLockRequest.Input.Timeout));
						}
						catch (SPFileLockException ex)
						{
							if (ex.Type != SPFileLockExceptionType.ExclusiveLockExists || !getExclusiveLockRequest.Input.ExclusiveLockId.Equals(new LockId(ex.LockId)))
							{
								throw;
							}
							flag = true;
						}
						if (flag)
						{
							spFile.RefreshLock(getExclusiveLockRequest.Input.ExclusiveLockId.ToString(), new TimeSpan(0, 0, (int)getExclusiveLockRequest.Input.Timeout));
						}
						getExclusiveLockRequest.SetCompletedSuccessfully();
						try
						{
							SPAnalyticsUsageEntry.LogAnalyticsEvent(1, spFile.FullPath.ToString(), spFile.Web.Site);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(17363594U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SpAnalyticsUsageEntry.LogAnalyticsEvent threw {0} Callstack: {1}", new object[]
							{
								ex2.ToString(),
								ex2.StackTrace
							});
						}
					}
				}
			}

			// Token: 0x0600B11E RID: 45342 RVA: 0x00475298 File Offset: 0x00473498
			private static void HandleRefreshExclusiveLock(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleRefreshExclusiveLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 505))
				{
					using (new SPMonitoredScope("Cobalt: RefreshExclusiveLockRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						RefreshExclusiveLockRequest refreshExclusiveLockRequest = (RefreshExclusiveLockRequest)request;
						StsCoauthRequestProcessor.RequestHandler.FileLockThrottler fileLockThrottler = (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() ? null : StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current);
						string text = null;
						if (fileLockThrottler != null)
						{
							text = StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(refreshExclusiveLockRequest.Input.ExclusiveLockId.ToString(), spFile.UniqueId.ToString());
							if (fileLockThrottler.ShouldIThrottleClient(text))
							{
								ULS.SendTraceTag(17363595U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Throttling client {0} for making too many exclusive lock requests", new object[] { refreshExclusiveLockRequest.Input.ExclusiveLockId.ToString() });
								refreshExclusiveLockRequest.SetCompletedSuccessfully();
								return;
							}
						}
						bool flag = false;
						try
						{
							TimeSpan timeSpan = new TimeSpan(0, 0, (int)refreshExclusiveLockRequest.Input.Timeout);
							DateTime lockExpires = spFile.LockExpires;
							spFile.RefreshLock(refreshExclusiveLockRequest.Input.ExclusiveLockId.ToString(), timeSpan);
							if (fileLockThrottler != null && (DateTime.UtcNow + timeSpan - lockExpires).TotalMinutes < 5.0)
							{
								fileLockThrottler.RecordClientLockRequest(text, DateTime.UtcNow);
							}
						}
						catch (SPFileLockException ex)
						{
							if (ex.Type != SPFileLockExceptionType.NoLockExists)
							{
								throw;
							}
							flag = true;
						}
						if (flag)
						{
							spFile.Lock(SPFile.SPLockType.Exclusive, refreshExclusiveLockRequest.Input.ExclusiveLockId.ToString(), new TimeSpan(0, 0, (int)refreshExclusiveLockRequest.Input.Timeout));
						}
						refreshExclusiveLockRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B11F RID: 45343 RVA: 0x004754BC File Offset: 0x004736BC
			private static void HandleReleaseExclusiveLock(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleReleaseExclusiveLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 551))
				{
					using (new SPMonitoredScope("Cobalt: ReleaseExclusiveLockRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						ReleaseExclusiveLockRequest releaseExclusiveLockRequest = (ReleaseExclusiveLockRequest)request;
						spFile.ReleaseLock(releaseExclusiveLockRequest.Input.ExclusiveLockId.ToString());
						if (!CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() && StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current != null)
						{
							StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current.DeleteThrottlingInfo(StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(releaseExclusiveLockRequest.Input.ExclusiveLockId.ToString(), spFile.UniqueId.ToString()));
						}
						releaseExclusiveLockRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B120 RID: 45344 RVA: 0x004755B4 File Offset: 0x004737B4
			private static void HandleCheckExclusiveLock(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleCheckExclusiveLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 572))
				{
					using (new SPMonitoredScope("Cobalt: CheckExclusiveLockAvailabilityRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						CheckExclusiveLockAvailabilityRequest checkExclusiveLockAvailabilityRequest = (CheckExclusiveLockAvailabilityRequest)request;
						SPFile.SPLockType lockType = spFile.LockType;
						if (lockType != SPFile.SPLockType.None && (lockType != SPFile.SPLockType.Exclusive || !checkExclusiveLockAvailabilityRequest.Input.ExclusiveLockId.Equals(new LockId(spFile.LockId))))
						{
							checkExclusiveLockAvailabilityRequest.SetCompletedWithError(new Error(ErrorValue.FileAlreadyLockedOnServer, StsCoauthRequestProcessor.RequestHandler.GetLockedByUserIdentity(spFile), 0U));
						}
						else if (spFile.CheckOutType != SPFile.SPCheckOutType.None && !spFile.Web.CurrentUser.LoginName.Equals(spFile.CheckedOutByUser.LoginName))
						{
							checkExclusiveLockAvailabilityRequest.SetCompletedWithError(new Error(ErrorValue.FileAlreadyCheckedOutOnServer, StsCoauthRequestProcessor.RequestHandler.GetCheckedOutByUserIdentity(spFile), 0U));
						}
						else
						{
							checkExclusiveLockAvailabilityRequest.SetCompletedSuccessfully();
						}
					}
				}
			}

			// Token: 0x0600B121 RID: 45345 RVA: 0x004756CC File Offset: 0x004738CC
			private static void HandleConvertExclusiveLockToSchemaLock(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleConvertExclusiveLockToSchemaLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 596))
				{
					using (new SPMonitoredScope("Cobalt: ConvertExclusiveLockToSchemaLockRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						ConvertExclusiveLockToSchemaLockRequest convertExclusiveLockToSchemaLockRequest = (ConvertExclusiveLockToSchemaLockRequest)request;
						try
						{
							CoauthStatusType coauthStatusType = CoauthStatusType.None;
							Guid empty = Guid.Empty;
							StsCoauthRequestProcessor.RequestHandler.ConvertToSchemaAndAddClientToCoauthSession(spFile, convertExclusiveLockToSchemaLockRequest.Input.ExclusiveLockId.ToString(), convertExclusiveLockToSchemaLockRequest.Input.SchemaLockId.ToString(), convertExclusiveLockToSchemaLockRequest.Input.ClientId, convertExclusiveLockToSchemaLockRequest.Input.Timeout, false, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out empty, out coauthStatusType);
							convertExclusiveLockToSchemaLockRequest.SetCompletedSuccessfully();
						}
						catch (ErrorException ex)
						{
							convertExclusiveLockToSchemaLockRequest.SetCompletedWithError(ex.Error);
						}
					}
				}
			}

			// Token: 0x0600B122 RID: 45346 RVA: 0x004757F0 File Offset: 0x004739F0
			private static void HandleConvertExclusiveLockWithCoauthTransitionRequest(Request request, SPFile spFile)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleConvertExclusiveLockWithCoauthTransitionRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 625))
				{
					using (new SPMonitoredScope("Cobalt: ConvertExclusiveLockToSchemaLockRequest", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						ConvertExclusiveLockWithCoauthTransitionRequest convertExclusiveLockWithCoauthTransitionRequest = (ConvertExclusiveLockWithCoauthTransitionRequest)request;
						try
						{
							if (StsCoauthRequestProcessor.RequestHandler.FCoauthTransitionsDisabled(spFile))
							{
								throw new ErrorException(ErrorValue.RequestNotSupported, 0U);
							}
							convertExclusiveLockWithCoauthTransitionRequest.Output = new ConvertExclusiveLockWithCoauthTransitionRequest.OutputType();
							Guid guid;
							CoauthStatusType coauthStatusType;
							StsCoauthRequestProcessor.RequestHandler.ConvertToSchemaAndAddClientToCoauthSession(spFile, convertExclusiveLockWithCoauthTransitionRequest.Input.ExclusiveLockId.ToString(), convertExclusiveLockWithCoauthTransitionRequest.Input.SchemaLockId.ToString(), convertExclusiveLockWithCoauthTransitionRequest.Input.ClientId, convertExclusiveLockWithCoauthTransitionRequest.Input.Timeout, true, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out guid, out coauthStatusType);
							convertExclusiveLockWithCoauthTransitionRequest.Output.CoauthStatus = coauthStatusType;
							convertExclusiveLockWithCoauthTransitionRequest.Output.TransitionId = spFile.UniqueId;
							convertExclusiveLockWithCoauthTransitionRequest.SetCompletedSuccessfully();
						}
						catch (ErrorException ex)
						{
							convertExclusiveLockWithCoauthTransitionRequest.SetCompletedWithError(ex.Error);
						}
					}
				}
			}

			// Token: 0x0600B123 RID: 45347 RVA: 0x00475948 File Offset: 0x00473B48
			private static void HandleSchemaLock(Request request, SPFile spFile)
			{
				int i = 0;
				Guid empty = Guid.Empty;
				while (i < (int)StsCoauthRequestProcessor.c_nRetryLimitForFailureType)
				{
					i++;
					try
					{
						StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate schemaRequestHandlerDelegate;
						if (!StsCoauthRequestProcessor.RequestHandler.SchemaHandlers.TryGetValue(request.GetType(), out schemaRequestHandlerDelegate))
						{
							throw new ErrorException(ErrorValue.RequestNotSupported, 0U);
						}
						schemaRequestHandlerDelegate(request, spFile, out empty);
					}
					catch (SPFileLockException ex)
					{
						if ((ex.Type == SPFileLockExceptionType.SharedLockExists && (ex.LockId == null || StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(empty, ex.LockId))) || (ex.Type == SPFileLockExceptionType.NoLockExists && ex.LockId != null && StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(empty, ex.LockId)))
						{
							if (i < (int)StsCoauthRequestProcessor.c_nRetryLimitForFailureType)
							{
								ULS.SendTraceTag(17363596U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt: Sharepoint race condition caused SharedLockExists exception. Retrying request");
								continue;
							}
							request.SetCompletedWithError(new Error(ErrorValue.LockRequestFail, ex.Message, 0U));
						}
						else if (ex.Type == SPFileLockExceptionType.ExclusiveLockExists || ((ex.Type == SPFileLockExceptionType.SharedLockExists || (ex.Type == SPFileLockExceptionType.BadLockArguments && ex.LockId != null)) && !StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(empty, ex.LockId)))
						{
							string lockedByUserIdentity = StsCoauthRequestProcessor.RequestHandler.GetLockedByUserIdentity(spFile);
							request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyLockedOnServer, lockedByUserIdentity, 0U));
							StsCoauthRequestProcessor.RequestHandler.LogSchemaLockBlockedByExclusiveLock(ex.Type.ToString(), spFile, lockedByUserIdentity, ErrorValue.FileAlreadyLockedOnServer.ToString());
						}
						else if (ex.Type == SPFileLockExceptionType.NoLockExists)
						{
							request.SetCompletedWithError(new Error(ErrorValue.FileNotLockedOnServer, ex.Message, 0U));
						}
						else
						{
							request.SetCompletedWithError(new Error(ErrorValue.LockRequestFail, ex.Message, 0U));
						}
					}
					catch (SPFileCheckOutException ex2)
					{
						if (ex2.Type == SPFileCheckOutExceptionType.NoCheckOutExists)
						{
							request.SetCompletedWithError(new Error(ErrorValue.DocumentCheckoutRequired, 0U));
						}
						else if (spFile.CheckOutType != SPFile.SPCheckOutType.None)
						{
							string checkedOutByUserIdentity = StsCoauthRequestProcessor.RequestHandler.GetCheckedOutByUserIdentity(spFile);
							request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyCheckedOutOnServer, checkedOutByUserIdentity, 0U));
							StsCoauthRequestProcessor.RequestHandler.LogSchemaLockBlockedByExclusiveLock(ex2.Type.ToString(), spFile, checkedOutByUserIdentity, ErrorValue.FileAlreadyCheckedOutOnServer.ToString());
						}
						else
						{
							request.SetCompletedWithError(new Error(ErrorValue.LockRequestFail, ex2.Message, 0U));
						}
					}
					catch (ErrorException ex3)
					{
						request.SetCompletedWithError(ex3.Error);
					}
					catch (SPException ex4)
					{
						request.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(ex4.ErrorCode, ex4.Message, request));
					}
					catch (UnauthorizedAccessException ex5)
					{
						request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(spFile.Web.Site, request), ex5.Message, 0U));
					}
					return;
				}
			}

			// Token: 0x0600B124 RID: 45348 RVA: 0x00475C24 File Offset: 0x00473E24
			private static void HandleGetSchemaLockRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				GetSchemaLockRequest getSchemaLockRequest = (GetSchemaLockRequest)request;
				schemaLockId = getSchemaLockRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				getSchemaLockRequest.Output = new GetSchemaLockRequest.OutputType();
				LockType lockType;
				ExclusiveLockReturnReasonType exclusiveLockReturnReasonType;
				CoauthStatusType coauthStatusType;
				StsCoauthRequestProcessor.RequestHandler.JoinCoauthSession(spFile, getSchemaLockRequest.Input.SchemaLockId.ToString(), getSchemaLockRequest.Input.ExclusiveLockId.ToString(), getSchemaLockRequest.Input.ClientId, getSchemaLockRequest.Input.Timeout, getSchemaLockRequest.Input.AllowFallbackToExclusiveLock, false, !getSchemaLockRequest.Input.DoNotAddToEditorsTable, getSchemaLockRequest.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out lockType, out exclusiveLockReturnReasonType, out coauthStatusType);
				getSchemaLockRequest.Output.Lock = lockType;
				getSchemaLockRequest.Output.ExclusiveLockReturnReason = exclusiveLockReturnReasonType;
				getSchemaLockRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B125 RID: 45349 RVA: 0x00475D0C File Offset: 0x00473F0C
			private static void HandleReleaseSchemaLockRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				ReleaseSchemaLockRequest releaseSchemaLockRequest = (ReleaseSchemaLockRequest)request;
				schemaLockId = releaseSchemaLockRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.ExitCoauthSession(spFile, releaseSchemaLockRequest.Input.SchemaLockId.ToString(), releaseSchemaLockRequest.Input.ClientId, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber);
				releaseSchemaLockRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B126 RID: 45350 RVA: 0x00475D88 File Offset: 0x00473F88
			private static void HandleRefreshSchemaLockRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				RefreshSchemaLockRequest refreshSchemaLockRequest = (RefreshSchemaLockRequest)request;
				schemaLockId = refreshSchemaLockRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				refreshSchemaLockRequest.Output = new RefreshSchemaLockRequest.OutputType();
				CoauthStatusType coauthStatusType;
				LockType lockType;
				ExclusiveLockReturnReasonType exclusiveLockReturnReasonType;
				StsCoauthRequestProcessor.RequestHandler.RefreshCoauthSession(spFile, refreshSchemaLockRequest.Input.ClientId, refreshSchemaLockRequest.Input.SchemaLockId.ToString(), refreshSchemaLockRequest.Input.Timeout, false, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out coauthStatusType, out lockType, out exclusiveLockReturnReasonType);
				refreshSchemaLockRequest.Output.Lock = lockType;
				refreshSchemaLockRequest.Output.ExclusiveLockReturnReason = exclusiveLockReturnReasonType;
				refreshSchemaLockRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B127 RID: 45351 RVA: 0x00475E3C File Offset: 0x0047403C
			private static void HandleConvertSchemaLockToExclusiveLockRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				ConvertSchemaLockToExclusiveLockRequest convertSchemaLockToExclusiveLockRequest = (ConvertSchemaLockToExclusiveLockRequest)request;
				schemaLockId = convertSchemaLockToExclusiveLockRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.ConvertToExclusive(spFile, convertSchemaLockToExclusiveLockRequest.Input.SchemaLockId.ToString(), convertSchemaLockToExclusiveLockRequest.Input.ExclusiveLockId.ToString(), convertSchemaLockToExclusiveLockRequest.Input.ClientId, new TimeSpan(0, 0, (int)convertSchemaLockToExclusiveLockRequest.Input.Timeout), convertSchemaLockToExclusiveLockRequest.Input.ReleaseLockOnConversionFailure);
				convertSchemaLockToExclusiveLockRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B128 RID: 45352 RVA: 0x00475EE0 File Offset: 0x004740E0
			private static void HandleCheckSchemaLockAvailabilityRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				CheckSchemaLockAvailabilityRequest checkSchemaLockAvailabilityRequest = (CheckSchemaLockAvailabilityRequest)request;
				schemaLockId = checkSchemaLockAvailabilityRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.CheckLockAvailability(spFile, schemaLockId);
				checkSchemaLockAvailabilityRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B129 RID: 45353 RVA: 0x00475F28 File Offset: 0x00474128
			private static void HandleJoinCoauthoringRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				JoinCoauthoringRequest joinCoauthoringRequest = (JoinCoauthoringRequest)request;
				schemaLockId = joinCoauthoringRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				joinCoauthoringRequest.Output = new JoinCoauthoringRequest.OutputType();
				LockType lockType;
				ExclusiveLockReturnReasonType exclusiveLockReturnReasonType;
				CoauthStatusType coauthStatusType;
				StsCoauthRequestProcessor.RequestHandler.JoinCoauthSession(spFile, joinCoauthoringRequest.Input.SchemaLockId.ToString(), joinCoauthoringRequest.Input.ExclusiveLockId.ToString(), joinCoauthoringRequest.Input.ClientId, joinCoauthoringRequest.Input.Timeout, joinCoauthoringRequest.Input.AllowFallbackToExclusive, true, true, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out lockType, out exclusiveLockReturnReasonType, out coauthStatusType);
				joinCoauthoringRequest.Output.Lock = lockType;
				joinCoauthoringRequest.Output.ExclusiveLockReturnReason = exclusiveLockReturnReasonType;
				joinCoauthoringRequest.Output.CoauthStatus = coauthStatusType;
				joinCoauthoringRequest.Output.TransitionId = spFile.UniqueId;
				joinCoauthoringRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B12A RID: 45354 RVA: 0x00476024 File Offset: 0x00474224
			private static void HandleExitCoauthoringRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				ExitCoauthoringRequest exitCoauthoringRequest = (ExitCoauthoringRequest)request;
				schemaLockId = exitCoauthoringRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.ExitCoauthSession(spFile, exitCoauthoringRequest.Input.SchemaLockId.ToString(), exitCoauthoringRequest.Input.ClientId, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber);
				exitCoauthoringRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B12B RID: 45355 RVA: 0x004760A0 File Offset: 0x004742A0
			private static void HandleRefreshCoauthoringSessionRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				RefreshCoauthoringSessionRequest refreshCoauthoringSessionRequest = (RefreshCoauthoringSessionRequest)request;
				schemaLockId = refreshCoauthoringSessionRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				refreshCoauthoringSessionRequest.Output = new RefreshCoauthoringSessionRequest.OutputType();
				CoauthStatusType coauthStatusType;
				LockType lockType;
				ExclusiveLockReturnReasonType exclusiveLockReturnReasonType;
				StsCoauthRequestProcessor.RequestHandler.RefreshCoauthSession(spFile, refreshCoauthoringSessionRequest.Input.ClientId, refreshCoauthoringSessionRequest.Input.SchemaLockId.ToString(), refreshCoauthoringSessionRequest.Input.Timeout, true, request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber, out coauthStatusType, out lockType, out exclusiveLockReturnReasonType);
				refreshCoauthoringSessionRequest.Output.CoauthStatus = coauthStatusType;
				refreshCoauthoringSessionRequest.Output.Lock = lockType;
				refreshCoauthoringSessionRequest.Output.ExclusiveLockReturnReason = exclusiveLockReturnReasonType;
				refreshCoauthoringSessionRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B12C RID: 45356 RVA: 0x00476160 File Offset: 0x00474360
			private static void HandleConvertCoauthLockToExclusiveLockRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				ConvertCoauthLockToExclusiveLockRequest convertCoauthLockToExclusiveLockRequest = (ConvertCoauthLockToExclusiveLockRequest)request;
				schemaLockId = convertCoauthLockToExclusiveLockRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.ConvertToExclusive(spFile, convertCoauthLockToExclusiveLockRequest.Input.SchemaLockId.ToString(), convertCoauthLockToExclusiveLockRequest.Input.ExclusiveLockId.ToString(), convertCoauthLockToExclusiveLockRequest.Input.ClientId, new TimeSpan(0, 0, (int)convertCoauthLockToExclusiveLockRequest.Input.Timeout), convertCoauthLockToExclusiveLockRequest.Input.ReleaseLockOnConversionToExclusiveFailure);
				convertCoauthLockToExclusiveLockRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B12D RID: 45357 RVA: 0x00476204 File Offset: 0x00474404
			private static void HandleCheckCoauthLockAvailabilityRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				CheckCoauthLockAvailabilityRequest checkCoauthLockAvailabilityRequest = (CheckCoauthLockAvailabilityRequest)request;
				schemaLockId = checkCoauthLockAvailabilityRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
				StsCoauthRequestProcessor.RequestHandler.CheckLockAvailability(spFile, schemaLockId);
				checkCoauthLockAvailabilityRequest.SetCompletedSuccessfully();
			}

			// Token: 0x0600B12E RID: 45358 RVA: 0x0047624C File Offset: 0x0047444C
			private static void HandleMarkCoauthTransitionCompleteRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleMarkCoauthTransitionCompleteRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 920))
				{
					using (new SPMonitoredScope("Cobalt: MarkTransitionComplete", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							MarkCoauthTransitionCompleteRequest markCoauthTransitionCompleteRequest = (MarkCoauthTransitionCompleteRequest)request;
							schemaLockId = markCoauthTransitionCompleteRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
							int i = 0;
							CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
							while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
							{
								try
								{
									i++;
									SharedLockBlob cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(false);
									if (cobaltBlob != null && cobaltBlob.IsEndingSession())
									{
										markCoauthTransitionCompleteRequest.SetCompletedWithError(new Error(ErrorValue.LockRequestFail, 0U));
										return;
									}
									if (cobaltBlob == null || spFile.LockType != SPFile.SPLockType.Shared || !cobaltBlob.IsClientPresent(markCoauthTransitionCompleteRequest.Input.ClientId))
									{
										markCoauthTransitionCompleteRequest.SetCompletedWithError(new Error(ErrorValue.InvalidCoauthSession, 0U));
										return;
									}
									if (CoauthTransitionTable.Current != null)
									{
										CoauthTransitionTable.Current.RemoveDocIdFromTransitionTable(spFile.UniqueId);
									}
									markCoauthTransitionCompleteRequest.SetCompletedSuccessfully();
									return;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(17363597U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "HandleMarkCoauthTransitionCompleteRequest hit exception: {0}. ERROR HANDLED and IGNORED. Callstack: {1}", new object[]
									{
										ex.ToString(),
										ex.StackTrace
									});
									spFile.Dirty();
								}
							}
							markCoauthTransitionCompleteRequest.SetCompletedWithError(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U));
						}
					}
				}
			}

			// Token: 0x0600B12F RID: 45359 RVA: 0x00476450 File Offset: 0x00474650
			private static void HandleGetCoauthoringStatusRequest(Request request, SPFile spFile, out Guid schemaLockId)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleGetCoauthoringStatusRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 981))
				{
					using (new SPMonitoredScope("Cobalt: GetCoauthoringStatus", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						GetCoauthoringStatusRequest getCoauthoringStatusRequest = (GetCoauthoringStatusRequest)request;
						schemaLockId = getCoauthoringStatusRequest.Input.SchemaLockId.ToGuid().GetValueOrDefault();
						bool flag = CobaltUtils.IsFileCoauthoring(spFile);
						getCoauthoringStatusRequest.Output = new GetCoauthoringStatusRequest.OutputType
						{
							CoauthStatus = (flag ? CoauthStatusType.Coauthoring : CoauthStatusType.Alone)
						};
						getCoauthoringStatusRequest.SetCompletedSuccessfully();
					}
				}
			}

			// Token: 0x0600B130 RID: 45360 RVA: 0x00476528 File Offset: 0x00474728
			private static void ConvertToSchemaAndAddClientToCoauthSession(SPFile spFile, string exclusiveLockId, string schemaLockId, Guid clientId, uint timeout, bool doCoauthTransition, ProtocolVersionNumber protocolVersion, out Guid transitionId, out CoauthStatusType coauthStatus)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "ConvertToSchemaAndAddClientToCoauthSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1015))
				{
					using (new SPMonitoredScope("Cobalt: ExclusiveLockRequest ConvertToSchemaAndAddClientToCoauthSession", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							transitionId = Guid.Empty;
							coauthStatus = CoauthStatusType.None;
							bool disableCoauthoring = spFile.Web.Site.WebApplication.DisableCoauthoring;
							if (disableCoauthoring)
							{
								throw new ErrorException(ErrorValue.LockNotConvertedAsCoauthDisabled, 0U);
							}
							spFile.ConvertLock(SPFile.SPLockType.Exclusive, SPFile.SPLockType.Shared, exclusiveLockId, schemaLockId, new TimeSpan(0, 0, (int)timeout));
							int i = 0;
							CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
							while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
							{
								i++;
								bool flag = !StsCoauthRequestProcessor.RequestHandler.FCoauthTransitionsDisabled(spFile) && doCoauthTransition;
								SharedLockBlob cobaltBlob;
								try
								{
									cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								}
								catch (ErrorException ex)
								{
									StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
									continue;
								}
								int num = cobaltBlob.CountOfClients();
								if (!cobaltBlob.IsEndingSession())
								{
									bool flag2;
									cobaltBlob.AddClient(clientId, timeout, out flag2);
									List<object> list = new List<object>();
									if (flag)
									{
										transitionId = spFile.UniqueId;
										if (cobaltBlob.CountOfClients() == 1)
										{
											coauthStatus = CoauthStatusType.Alone;
											using (IEnumerator enumerator = spFile.Properties.Keys.GetEnumerator())
											{
												while (enumerator.MoveNext())
												{
													object obj = enumerator.Current;
													string text = obj as string;
													if (text != null && text.StartsWith(CobaltUtils.CachedNewAuthorInSessionPrefix))
													{
														list.Add(text);
													}
												}
												goto IL_01B3;
											}
										}
										cobaltBlob.SetDocumentCoauthored(true);
										if (cobaltBlob.CountOfClients() == 2 && num == 1 && CoauthTransitionTable.Current != null)
										{
											CoauthTransitionTable.Current.AddDocIdToTransitionTable(transitionId);
										}
										coauthStatus = CoauthStatusType.Coauthoring;
									}
									else
									{
										cobaltBlob.SetDocumentCoauthored(true);
									}
									try
									{
										IL_01B3:
										cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
									}
									catch (ErrorException ex2)
									{
										StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
										continue;
									}
									if (!StsCoauthRequestProcessor.RequestHandler.IsProtocolClientManagingEditorsTable(protocolVersion))
									{
										StsCoauthRequestProcessor.RequestHandler.TryAddToEditorsTable(spFile, clientId, timeout);
									}
									bool? flag3 = null;
									bool? flag4 = null;
									if (cobaltBlob.CountOfClients() > 1)
									{
										flag3 = new bool?(true);
									}
									if (!flag2)
									{
										flag4 = new bool?(true);
									}
									CobaltUtils.UpdateCachedValuesInPropertyBag(flag3, flag4, list, spFile, schemaLockId);
									return;
								}
							}
						}
						throw new ErrorException(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U);
					}
				}
			}

			// Token: 0x0600B131 RID: 45361 RVA: 0x00476820 File Offset: 0x00474A20
			private static void EnsureSchemaLock(SPFile spFile, string schemaLockId, string exclusiveLockId, Guid clientId, TimeSpan timeout, bool fAllowFallbackToExclusive, bool fCoauthSessionExists, out LockType lockType, out ExclusiveLockReturnReasonType exclusiveLockReturnReasonType)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "EnsureSchemaLock", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1171))
				{
					using (new SPMonitoredScope("Cobalt: CoauthSubRequest EnsureSchemaLock", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						lockType = LockType.None;
						exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.None;
						bool disableCoauthoring = spFile.Web.Site.WebApplication.DisableCoauthoring;
						if (!disableCoauthoring)
						{
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							if (fCoauthSessionExists)
							{
								try
								{
									if (DateTime.UtcNow.AddSeconds(timeout.TotalSeconds).CompareTo(spFile.LockExpires) > 0)
									{
										DateTime lockExpires = spFile.LockExpires;
										spFile.RefreshLock(schemaLockId, timeout);
										StsCoauthRequestProcessor.RequestHandler.FileLockThrottler fileLockThrottler = (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() ? null : StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current);
										if (fileLockThrottler != null && (DateTime.UtcNow + timeout - lockExpires).TotalMinutes < 5.0)
										{
											fileLockThrottler.RecordClientLockRequest(StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(clientId, spFile.UniqueId.ToString()), DateTime.UtcNow);
										}
									}
									else
									{
										string lockId = spFile.LockId;
										if (lockId == null)
										{
											flag = true;
										}
										else if (!lockId.Equals(schemaLockId))
										{
											throw new ErrorException(new Error(ErrorValue.FileAlreadyLockedOnServer, StsCoauthRequestProcessor.RequestHandler.GetLockedByUserIdentity(spFile), 0U), 0U);
										}
									}
									if (!flag)
									{
										lockType = LockType.SchemaLock;
										return;
									}
								}
								catch (SPFileLockException ex)
								{
									if (ex.Type == SPFileLockExceptionType.NoLockExists)
									{
										flag = true;
									}
									else
									{
										Guid guid;
										if ((ex.Type != SPFileLockExceptionType.ExclusiveLockExists && (ex.Type != SPFileLockExceptionType.BadLockArguments || ex.LockType != SPFile.SPLockType.Exclusive)) || !(spFile.Web.CurrentUser.LoginName == spFile.LockedByUser.LoginName) || !Guid.TryParse(exclusiveLockId, out guid) || !StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(guid, ex.LockId))
										{
											throw;
										}
										flag4 = true;
									}
								}
								catch (SPFileCheckOutException)
								{
									if (spFile.CheckOutType == SPFile.SPCheckOutType.None)
									{
										throw;
									}
									flag3 = true;
								}
							}
							if (!flag)
							{
								if (fCoauthSessionExists)
								{
									goto IL_028E;
								}
							}
							try
							{
								spFile.Lock(SPFile.SPLockType.Shared, schemaLockId, timeout);
								lockType = LockType.SchemaLock;
								return;
							}
							catch (SPFileLockException ex2)
							{
								Guid guid2;
								if (ex2.Type == SPFileLockExceptionType.SharedLockExists && Guid.TryParse(schemaLockId, out guid2) && StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(guid2, ex2.LockId))
								{
									flag2 = true;
								}
								else
								{
									if ((ex2.Type != SPFileLockExceptionType.ExclusiveLockExists && (ex2.Type != SPFileLockExceptionType.BadLockArguments || ex2.LockType != SPFile.SPLockType.Exclusive)) || !(spFile.Web.CurrentUser.LoginName == spFile.LockedByUser.LoginName) || !Guid.TryParse(schemaLockId, out guid2) || !StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(guid2, ex2.LockId))
									{
										throw;
									}
									flag4 = true;
								}
							}
							catch (SPFileCheckOutException)
							{
								if (spFile.CheckOutType == SPFile.SPCheckOutType.None)
								{
									throw;
								}
								flag3 = true;
							}
							IL_028E:
							if (flag2)
							{
								if (DateTime.UtcNow.AddSeconds(timeout.TotalSeconds).CompareTo(spFile.LockExpires) > 0)
								{
									spFile.RefreshLock(schemaLockId, timeout);
								}
								lockType = LockType.SchemaLock;
							}
							else if (flag3)
							{
								if (!fAllowFallbackToExclusive)
								{
									throw new ErrorException(new Error(ErrorValue.FileAlreadyCheckedOutOnServer, StsCoauthRequestProcessor.RequestHandler.GetCheckedOutByUserIdentity(spFile), 0U), 0U);
								}
								spFile.Lock(SPFile.SPLockType.Exclusive, exclusiveLockId, timeout);
								lockType = LockType.ExclusiveLock;
								exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CheckedOutByCurrentUser;
							}
							else
							{
								if (!flag4)
								{
									throw new ErrorException(ErrorValue.LockRequestFail, 0U);
								}
								spFile.RefreshLock(exclusiveLockId, timeout);
								if (spFile.Web.CurrentUser.LoginName == spFile.CheckedOutByUser.LoginName)
								{
									exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CheckedOutByCurrentUser;
								}
								else
								{
									exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CurrentUserHasExclusiveLock;
								}
								lockType = LockType.ExclusiveLock;
							}
						}
						else
						{
							if (!disableCoauthoring || !fAllowFallbackToExclusive)
							{
								throw new ErrorException(ErrorValue.FileNotLockedOnServer, 0U);
							}
							spFile.Lock(SPFile.SPLockType.Exclusive, exclusiveLockId, timeout);
							exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CoauthoringDisabled;
							lockType = LockType.ExclusiveLock;
						}
					}
				}
			}

			// Token: 0x0600B132 RID: 45362 RVA: 0x00476C4C File Offset: 0x00474E4C
			private static void JoinCoauthSession(SPFile spFile, string schemaLockId, string exclusiveLockId, Guid clientId, uint timeout, bool allowFallbackToExclusiveLock, bool doCoauthTransition, bool autoAddToEditorsTable, ProtocolVersionNumber protocolVersion, out LockType lockType, out ExclusiveLockReturnReasonType exclusiveLockReturnReason, out CoauthStatusType coauthStatusType)
			{
				lockType = LockType.None;
				exclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
				coauthStatusType = CoauthStatusType.None;
				StsCoauthRequestProcessor.RequestHandler.FileLockThrottler fileLockThrottler = (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() ? null : StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current);
				if (fileLockThrottler != null)
				{
					string text = StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(clientId, spFile.UniqueId.ToString());
					if (fileLockThrottler.ShouldIThrottleClient(text))
					{
						ULS.SendTraceTag(17363598U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Throttling client {0} for making too many schema lock requests", new object[] { clientId });
						return;
					}
				}
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					int i = 0;
					bool flag = false;
					int coauthoringMaxAuthors = spFile.Web.Site.WebApplication.WebService.CoauthoringMaxAuthors;
					CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
					while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
					{
						i++;
						SharedLockBlob cobaltBlob;
						try
						{
							cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
						}
						catch (ErrorException ex)
						{
							StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
							continue;
						}
						if (!cobaltBlob.IsEndingSession())
						{
							int num = cobaltBlob.CountOfClients();
							bool flag2 = num > 0;
							if (!flag)
							{
								StsCoauthRequestProcessor.RequestHandler.EnsureSchemaLock(spFile, schemaLockId, exclusiveLockId, clientId, new TimeSpan(0, 0, (int)timeout), allowFallbackToExclusiveLock, flag2, out lockType, out exclusiveLockReturnReason);
								if (lockType == LockType.ExclusiveLock)
								{
									return;
								}
								flag = true;
							}
							if (num == coauthoringMaxAuthors && !cobaltBlob.IsClientPresent(clientId))
							{
								throw new ErrorException(ErrorValue.NumberOfCoauthorsReachedMax, 0U);
							}
							bool flag3;
							cobaltBlob.AddClient(clientId, timeout, out flag3);
							List<object> list = new List<object>();
							if (doCoauthTransition)
							{
								if (cobaltBlob.CountOfClients() == 1)
								{
									coauthStatusType = CoauthStatusType.Alone;
									using (IEnumerator enumerator = spFile.Properties.Keys.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											object obj = enumerator.Current;
											string text2 = obj as string;
											if (text2 != null && text2.StartsWith(CobaltUtils.CachedNewAuthorInSessionPrefix))
											{
												list.Add(text2);
											}
										}
										goto IL_01ED;
									}
								}
								cobaltBlob.SetDocumentCoauthored(true);
								if (cobaltBlob.CountOfClients() == 2 && num == 1 && CoauthTransitionTable.Current != null)
								{
									CoauthTransitionTable.Current.AddDocIdToTransitionTable(spFile.UniqueId);
								}
								coauthStatusType = CoauthStatusType.Coauthoring;
							}
							else
							{
								cobaltBlob.SetDocumentCoauthored(true);
							}
							try
							{
								IL_01ED:
								cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
							}
							catch (ErrorException ex2)
							{
								StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
								continue;
							}
							if (autoAddToEditorsTable && !StsCoauthRequestProcessor.RequestHandler.IsProtocolClientManagingEditorsTable(protocolVersion))
							{
								StsCoauthRequestProcessor.RequestHandler.TryAddToEditorsTable(spFile, clientId, timeout);
							}
							bool? flag4 = null;
							if (cobaltBlob.CountOfClients() > 1)
							{
								flag4 = new bool?(true);
							}
							bool? flag5 = null;
							if (!flag3)
							{
								flag5 = new bool?(true);
							}
							CobaltUtils.UpdateCachedValuesInPropertyBag(flag4, flag5, list, spFile, schemaLockId);
							try
							{
								SPAnalyticsUsageEntry.LogAnalyticsEvent(1, spFile.FullPath.ToString(), spFile.Web.Site);
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(17363599U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SpAnalyticsUsageEntry.LogAnalyticsEvent threw {0} Callstack: {1}", new object[]
								{
									ex3.ToString(),
									ex3.StackTrace
								});
							}
							return;
						}
					}
				}
				throw new ErrorException(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U);
			}

			// Token: 0x0600B133 RID: 45363 RVA: 0x00476FAC File Offset: 0x004751AC
			private static void ExitCoauthSession(SPFile spFile, string schemaLockId, Guid clientId, ProtocolVersionNumber protocolVersion)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "ExitCoauthSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1532))
				{
					using (new SPMonitoredScope("Cobalt: ExitCoauthSession", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							int i = 0;
							CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
							while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
							{
								i++;
								SharedLockBlob cobaltBlob;
								try
								{
									cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(false);
								}
								catch (ErrorException ex)
								{
									StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
									continue;
								}
								if (cobaltBlob == null)
								{
									return;
								}
								if (!cobaltBlob.IsEndingSession())
								{
									string text;
									if (cobaltBlob.IsClientPresent(clientId, out text))
									{
										cobaltBlob.RemoveClient(clientId);
										if (cobaltBlob.CountOfClients() > 0)
										{
											try
											{
												cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
											}
											catch (ErrorException ex2)
											{
												StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
												continue;
											}
											if (!StsCoauthRequestProcessor.RequestHandler.IsProtocolClientManagingEditorsTable(protocolVersion))
											{
												StsCoauthRequestProcessor.RequestHandler.TryRemoveFromEditorsTable(spFile, clientId);
											}
										}
										else
										{
											cobaltBlob.SetEndingSessionFlag();
											try
											{
												cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
											}
											catch (ErrorException ex3)
											{
												StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex3);
												continue;
											}
											spFile.ReleaseLock(schemaLockId);
											cobaltTransientDataBlobPartition.DeleteNonDefaultCobaltBlobPartitions();
											if (!CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() && StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current != null)
											{
												StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current.DeleteThrottlingInfo(StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(clientId, spFile.UniqueId.ToString()));
											}
										}
										CobaltUtils.UpdateCachedValuesInPropertyBag(new bool?(cobaltBlob.CountOfClients() > 1), new bool?(false), null, spFile, (cobaltBlob.CountOfClients() > 0) ? schemaLockId : null);
										return;
									}
									ULS.SendTraceTag(22888979U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Client is not present in the SharedLockBlob. Reason: {0}", new object[] { text });
									throw new ErrorException(ErrorValue.InvalidCoauthSession, 0U);
								}
							}
						}
						throw new ErrorException(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U);
					}
				}
			}

			// Token: 0x0600B134 RID: 45364 RVA: 0x0047720C File Offset: 0x0047540C
			private static void RefreshCoauthSession(SPFile spFile, Guid clientId, string schemaLockId, uint timeout, bool doCoauthTransition, ProtocolVersionNumber protocolVersion, out CoauthStatusType coauthStatus, out LockType lockType, out ExclusiveLockReturnReasonType exclusiveLockReturnReason)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "RefreshCoauthSession", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1653))
				{
					using (new SPMonitoredScope("Cobalt: RefreshCoauthSession", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						coauthStatus = CoauthStatusType.None;
						lockType = LockType.None;
						exclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
						StsCoauthRequestProcessor.RequestHandler.FileLockThrottler fileLockThrottler = (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() ? null : StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.Current);
						if (fileLockThrottler != null)
						{
							string text = StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.ClientAndDocIdString(clientId, spFile.UniqueId.ToString());
							if (fileLockThrottler.ShouldIThrottleClient(text))
							{
								ULS.SendTraceTag(17363600U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Throttling client {0} for making too many schema lock requests", new object[] { clientId });
								return;
							}
						}
						StsCoauthRequestProcessor.RequestHandler.EnsureSchemaLock(spFile, schemaLockId, Guid.Empty.ToString(), clientId, new TimeSpan(0, 0, (int)timeout), false, true, out lockType, out exclusiveLockReturnReason);
						if (lockType != LockType.ExclusiveLock)
						{
							using (DisposalEscrow disposalEscrow = new DisposalEscrow())
							{
								int i = 0;
								CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
								while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
								{
									i++;
									SharedLockBlob cobaltBlob;
									try
									{
										cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
									}
									catch (ErrorException ex)
									{
										StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
										continue;
									}
									if (!cobaltBlob.IsEndingSession())
									{
										int num = cobaltBlob.CountOfClients();
										if (!cobaltBlob.IsClientPresent(clientId))
										{
											int coauthoringMaxAuthors = spFile.Web.Site.WebApplication.WebService.CoauthoringMaxAuthors;
											if (num == coauthoringMaxAuthors)
											{
												throw new ErrorException(ErrorValue.NumberOfCoauthorsReachedMax, 0U);
											}
										}
										bool flag;
										cobaltBlob.AddClient(clientId, timeout, out flag);
										if (doCoauthTransition)
										{
											if (cobaltBlob.CountOfClients() == 1)
											{
												coauthStatus = CoauthStatusType.Alone;
											}
											else
											{
												cobaltBlob.SetDocumentCoauthored(true);
												coauthStatus = CoauthStatusType.Coauthoring;
											}
										}
										try
										{
											cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
										}
										catch (ErrorException ex2)
										{
											StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
											continue;
										}
										if (!StsCoauthRequestProcessor.RequestHandler.IsProtocolClientManagingEditorsTable(protocolVersion))
										{
											StsCoauthRequestProcessor.RequestHandler.TryAddToEditorsTable(spFile, clientId, timeout);
										}
										if (cobaltBlob.CountOfClients() > 1)
										{
											CobaltUtils.UpdateCachedValuesInPropertyBag(new bool?(true), null, null, spFile, schemaLockId);
										}
										return;
									}
								}
							}
							throw new ErrorException(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U);
						}
					}
				}
			}

			// Token: 0x0600B135 RID: 45365 RVA: 0x004774B4 File Offset: 0x004756B4
			private static void ConvertToExclusive(SPFile spFile, string schemaLockId, string exclusiveLockId, Guid clientId, TimeSpan timeout, bool releaseLockOnConversionFailure)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "ConvertToExclusive", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1766))
				{
					using (new SPMonitoredScope("Cobalt: ConvertToExclusive", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							int i = 0;
							bool flag = false;
							CobaltTransientDataBlobPartition<SharedLockBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(spFile, disposalEscrow);
							while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
							{
								i++;
								SharedLockBlob cobaltBlob;
								try
								{
									cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(false);
								}
								catch (ErrorException ex)
								{
									StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
									continue;
								}
								if (cobaltBlob == null || spFile.LockType != SPFile.SPLockType.Shared || !cobaltBlob.IsClientPresent(clientId))
								{
									throw new ErrorException(ErrorValue.InvalidCoauthSession, 0U);
								}
								if (!cobaltBlob.IsEndingSession())
								{
									if (cobaltBlob.CountOfClients() != 1)
									{
										flag = true;
										if (!releaseLockOnConversionFailure)
										{
											throw new ErrorException(ErrorValue.MultipleClientsInCoauthSession, 0U);
										}
									}
									cobaltBlob.RemoveClient(clientId);
									if (!flag)
									{
										cobaltBlob.SetEndingSessionFlag();
									}
									try
									{
										cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
									}
									catch (ErrorException ex2)
									{
										StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
										continue;
									}
									if (releaseLockOnConversionFailure && flag)
									{
										throw new ErrorException(ErrorValue.ExitCoauthSessionAsConvertToExclusiveFailed, 0U);
									}
									spFile.ConvertLock(SPFile.SPLockType.Shared, SPFile.SPLockType.Exclusive, schemaLockId, exclusiveLockId, timeout);
									cobaltTransientDataBlobPartition.DeleteNonDefaultCobaltBlobPartitions();
									CobaltUtils.UpdateCachedValuesInPropertyBag(new bool?(false), new bool?(false), null, spFile, exclusiveLockId);
									return;
								}
							}
						}
						throw new ErrorException(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U);
					}
				}
			}

			// Token: 0x0600B136 RID: 45366 RVA: 0x00477698 File Offset: 0x00475898
			private static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
			{
				if (e.Error.ErrorValue == ErrorValue.CoherencyFailure || e.Error.ErrorValue == ErrorValue.StoreBusyRetryLater)
				{
					spFile.Dirty();
					return;
				}
				throw e;
			}

			// Token: 0x0600B137 RID: 45367 RVA: 0x004776C0 File Offset: 0x004758C0
			private static void CheckLockAvailability(SPFile spFile, Guid schemaLockId)
			{
				using (ComponentTracer.Create(ComponentId.SharePointCoauthProcessing, Log.Level.Verbose, "CheckLockAvailability", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CoauthRequestProcessor.cs", 1871))
				{
					using (new SPMonitoredScope("Cobalt: CheckLockAvailability", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter()
					}))
					{
						SPFile.SPLockType lockType = spFile.LockType;
						if (lockType != SPFile.SPLockType.None && (lockType != SPFile.SPLockType.Shared || !StsCoauthRequestProcessor.RequestHandler.AreGuidsEqual(schemaLockId, spFile.LockId)))
						{
							throw new ErrorException(new Error(ErrorValue.FileAlreadyLockedOnServer, StsCoauthRequestProcessor.RequestHandler.GetLockedByUserIdentity(spFile), 0U), 0U);
						}
						if (spFile.CheckOutType != SPFile.SPCheckOutType.None && spFile.Web.CurrentUser.LoginName != spFile.CheckedOutByUser.LoginName)
						{
							throw new ErrorException(ErrorValue.FileAlreadyCheckedOutOnServer, 0U);
						}
					}
				}
			}

			// Token: 0x0600B138 RID: 45368 RVA: 0x004777A8 File Offset: 0x004759A8
			private static bool TryAddToEditorsTable(SPFile spFile, Guid clientId, uint timeout)
			{
				bool flag;
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					try
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(spFile, disposalEscrow);
						ULS.SendTraceTag(17363601U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Trying to add client {0} to editors table.", new object[] { clientId });
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
							}
							catch (ErrorException ex)
							{
								StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
								continue;
							}
							if (cobaltBlob == null)
							{
								return false;
							}
							cobaltBlob.AddClient(clientId, spFile, true, timeout);
							try
							{
								cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
							}
							catch (ErrorException ex2)
							{
								StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
								continue;
							}
							return true;
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(17363602U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Failed to add editor: {0}", new object[] { ex3 });
					}
					flag = false;
				}
				return flag;
			}

			// Token: 0x0600B139 RID: 45369 RVA: 0x004778B0 File Offset: 0x00475AB0
			private static bool TryRemoveFromEditorsTable(SPFile spFile, Guid clientId)
			{
				bool flag;
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					try
					{
						int i = 0;
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(spFile, disposalEscrow);
						ULS.SendTraceTag(17363603U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Trying to remove client {0} from editors table.", new object[] { clientId });
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							EditorsTableBlob cobaltBlob;
							try
							{
								cobaltBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(false);
							}
							catch (ErrorException ex)
							{
								StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex);
								continue;
							}
							if (cobaltBlob == null)
							{
								return false;
							}
							cobaltBlob.RemoveClient(clientId, spFile);
							try
							{
								cobaltTransientDataBlobPartition.WriteCobaltBlob(cobaltBlob);
							}
							catch (ErrorException ex2)
							{
								StsCoauthRequestProcessor.RequestHandler.OnFailedStoreOperation(spFile, ex2);
								continue;
							}
							return true;
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(17363604U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Failed to add editor: {0}", new object[] { ex3 });
					}
					flag = false;
				}
				return flag;
			}

			// Token: 0x0600B13A RID: 45370 RVA: 0x004779B8 File Offset: 0x00475BB8
			private static void LogSchemaLockBlockedByExclusiveLock(string lockExceptionType, SPFile file, string lockedByUser, string reason)
			{
				try
				{
					if (!SPKillSwitch.IsActivated(StsCoauthRequestProcessor.RequestHandler.BlockedSchemaLockTelemetryKillSwitch, "6/5/2017", "BlockedSchemaLockTelemetry"))
					{
						string text = "";
						if (file.Web.CurrentUser != null)
						{
							if (file.Web.Site.WebApplication.UseClaimsAuthentication)
							{
								text = file.Web.CurrentUser.Name;
							}
							else
							{
								text = file.Web.CurrentUser.LoginName;
							}
						}
						bool flag = text == lockedByUser;
						string text2 = ((Path.GetExtension(file.Name) == null) ? string.Empty : Path.GetExtension(file.Name));
						SPUserEngagement.WriteLog("FileStoreSharedLockBlockedByExclusiveLock", new Dictionary<string, object>
						{
							{ "Reason", reason },
							{
								"DocId",
								file.UniqueId.ToString()
							},
							{ "FileExtension", text2 },
							{
								"LockId",
								Guid.Parse(file.LockId).ToString()
							},
							{
								"LockedDate",
								file.LockedDate.ToString("u", CultureInfo.InvariantCulture)
							},
							{
								"LockExpires",
								file.LockExpires.ToString("u", CultureInfo.InvariantCulture)
							},
							{ "LockExceptionType", lockExceptionType },
							{
								"IsSameUserBlockingAndRequesting",
								flag.ToString()
							},
							{
								"TimeDocLastModified",
								file.TimeLastModified.ToString("u", CultureInfo.InvariantCulture)
							}
						});
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23618378U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "StsCoauthRequestProcessor.LogSchemaLockBlockedByExclusiveLock threw {0} Callstack: {1}", new object[]
					{
						ex.ToString(),
						ex.StackTrace
					});
				}
			}

			// Token: 0x0600B13B RID: 45371 RVA: 0x00477BA8 File Offset: 0x00475DA8
			private static string GetLockedByUserIdentity(SPFile spfile)
			{
				if (spfile.Web.Site.WebApplication.UseClaimsAuthentication)
				{
					return spfile.LockedByUser.Name.ToString();
				}
				return spfile.LockedByUser.LoginName.ToString();
			}

			// Token: 0x0600B13C RID: 45372 RVA: 0x00477BE2 File Offset: 0x00475DE2
			private static string GetCheckedOutByUserIdentity(SPFile spfile)
			{
				if (spfile.Web.Site.WebApplication.UseClaimsAuthentication)
				{
					return spfile.CheckedOutByUser.Name.ToString();
				}
				return spfile.CheckedOutByUser.LoginName.ToString();
			}

			// Token: 0x0600B13D RID: 45373 RVA: 0x00477C1C File Offset: 0x00475E1C
			private static bool FCoauthTransitionsDisabled(SPFile spfile)
			{
				SPWebApplication webApplication = spfile.Web.Site.WebApplication;
				bool flag = false;
				if (spfile.Web.Site.WebApplication.Properties.ContainsKey(StsCoauthRequestProcessor.s_DisableCoauthTransitions))
				{
					try
					{
						flag = Convert.ToBoolean(webApplication.Properties[StsCoauthRequestProcessor.s_DisableCoauthTransitions], CultureInfo.InvariantCulture);
					}
					catch (InvalidCastException)
					{
					}
					catch (FormatException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
				return flag;
			}

			// Token: 0x0600B13E RID: 45374 RVA: 0x00477CAC File Offset: 0x00475EAC
			private static bool AreGuidsEqual(Guid guid1, string guid2)
			{
				Guid guid3;
				return Guid.TryParse(guid2, out guid3) && guid1.Equals(guid3);
			}

			// Token: 0x0600B13F RID: 45375 RVA: 0x00477CCD File Offset: 0x00475ECD
			private static bool IsProtocolClientManagingEditorsTable(ProtocolVersionNumber protocolVersion)
			{
				return protocolVersion.MajorVersion < 2 || protocolVersion.MinorVersion < 2;
			}

			// Token: 0x04006580 RID: 25984
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate> s_handlers;

			// Token: 0x04006581 RID: 25985
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.RequestHandlerDelegate> s_exclusiveHandlers;

			// Token: 0x04006582 RID: 25986
			private static Dictionary<Type, StsCoauthRequestProcessor.RequestHandler.SchemaRequestHandlerDelegate> s_schemaHandlers;

			// Token: 0x04006583 RID: 25987
			private static readonly Guid BlockedSchemaLockTelemetryKillSwitch = new Guid("2F86239F-65EA-4729-8257-B824C18E974C");

			// Token: 0x02001142 RID: 4418
			// (Invoke) Token: 0x0600B142 RID: 45378
			private delegate void RequestHandlerDelegate(Request request, SPFile spFile);

			// Token: 0x02001143 RID: 4419
			// (Invoke) Token: 0x0600B146 RID: 45382
			private delegate void SchemaRequestHandlerDelegate(Request request, SPFile spFile, out Guid schemaLockId);

			// Token: 0x02001144 RID: 4420
			private class FileLockThrottler : AsyncSingleton<StsCoauthRequestProcessor.RequestHandler.FileLockThrottler>
			{
				// Token: 0x17003540 RID: 13632
				// (get) Token: 0x0600B149 RID: 45385 RVA: 0x00477CF4 File Offset: 0x00475EF4
				public static StsCoauthRequestProcessor.RequestHandler.FileLockThrottler Current
				{
					get
					{
						return AsyncSingleton<StsCoauthRequestProcessor.RequestHandler.FileLockThrottler>.Singleton;
					}
				}

				// Token: 0x0600B14A RID: 45386 RVA: 0x00477CFB File Offset: 0x00475EFB
				public FileLockThrottler()
				{
					this.m_cache = new CobaltVelocityCaches.FileLockThrottlerCache(5.0);
				}

				// Token: 0x0600B14B RID: 45387 RVA: 0x00477D18 File Offset: 0x00475F18
				public bool ShouldIThrottleClient(string clientAndDocId)
				{
					return this.ConsecutiveClientLockRequests(clientAndDocId) > 30;
				}

				// Token: 0x0600B14C RID: 45388 RVA: 0x00477D34 File Offset: 0x00475F34
				public void RecordClientLockRequest(string clientAndDocId, DateTime lockTime)
				{
					StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent lastEvent = this.GetLastEvent(clientAndDocId);
					StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent fileLockEvent;
					if (lastEvent == null)
					{
						fileLockEvent = new StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent
						{
							LastLock = lockTime
						};
					}
					else
					{
						int num = (((lockTime - lastEvent.LastLock).TotalSeconds < 30.0) ? (lastEvent.ConsecutiveExcessivelyFrequentRequests + 1) : 0);
						fileLockEvent = new StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent
						{
							LastLock = lockTime,
							ConsecutiveExcessivelyFrequentRequests = num
						};
					}
					try
					{
						this.m_cache.Put(clientAndDocId, fileLockEvent);
						ULS.SendTraceTag(17363588U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Updated file lock throttling info to velocity: Time={0}, Attempts={1}", new object[] { fileLockEvent.LastLock, fileLockEvent.ConsecutiveExcessivelyFrequentRequests });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17363589U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Failed to record file lock throttling info to velocity: {0}", new object[] { ex });
					}
				}

				// Token: 0x0600B14D RID: 45389 RVA: 0x00477E2C File Offset: 0x0047602C
				public void DeleteThrottlingInfo(string clientAndDocId)
				{
					try
					{
						this.m_cache.Remove(clientAndDocId);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17363590U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Failed to delete file lock throttling info from velocity: {0}", new object[] { ex });
					}
				}

				// Token: 0x0600B14E RID: 45390 RVA: 0x00477E80 File Offset: 0x00476080
				public static string ClientAndDocIdString(Guid clientId, string docId)
				{
					return clientId.ToString("B") + docId;
				}

				// Token: 0x0600B14F RID: 45391 RVA: 0x00477E94 File Offset: 0x00476094
				public static string ClientAndDocIdString(string clientId, string docId)
				{
					return clientId + docId;
				}

				// Token: 0x0600B150 RID: 45392 RVA: 0x00477EA0 File Offset: 0x004760A0
				private StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent GetLastEvent(string clientAndDocId)
				{
					StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent fileLockEvent;
					try
					{
						StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent @object = this.m_cache.GetObject<StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent>(clientAndDocId);
						fileLockEvent = @object;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17363591U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Failed to retrieve file lock throttling info from velocity: {0}", new object[] { ex });
						fileLockEvent = null;
					}
					return fileLockEvent;
				}

				// Token: 0x0600B151 RID: 45393 RVA: 0x00477EF8 File Offset: 0x004760F8
				private int ConsecutiveClientLockRequests(string clientAndDocId)
				{
					StsCoauthRequestProcessor.RequestHandler.FileLockThrottler.FileLockEvent lastEvent = this.GetLastEvent(clientAndDocId);
					if (lastEvent == null)
					{
						return 0;
					}
					return lastEvent.ConsecutiveExcessivelyFrequentRequests;
				}

				// Token: 0x04006584 RID: 25988
				public const int LockRefreshWindowInSeconds = 30;

				// Token: 0x04006585 RID: 25989
				public const int ThresholdForConsecutiveLockRefreshRequestsInWindow = 30;

				// Token: 0x04006586 RID: 25990
				public const int ThrottlingTimeoutInMinutes = 5;

				// Token: 0x04006587 RID: 25991
				private readonly CobaltVelocityCaches.FileLockThrottlerCache m_cache;

				// Token: 0x02001145 RID: 4421
				[Serializable]
				private class FileLockEvent
				{
					// Token: 0x04006588 RID: 25992
					public int ConsecutiveExcessivelyFrequentRequests;

					// Token: 0x04006589 RID: 25993
					public DateTime LastLock;
				}
			}
		}
	}
}
