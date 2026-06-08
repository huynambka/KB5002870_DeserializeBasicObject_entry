using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006B8 RID: 1720
	[Guid("C5269E43-8EE6-4225-B21F-F00F650CD19E")]
	internal class SPCrossFarmJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600436E RID: 17262 RVA: 0x00215FB0 File Offset: 0x002141B0
		static SPCrossFarmJobDefinition()
		{
			ICrossFarmMessageHandler instance = SPTrackedItemMessageHandler.Instance;
			SPCrossFarmJobDefinition.HandlerMap.Add(instance.MessageType, instance);
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x0021601A File Offset: 0x0021421A
		public SPCrossFarmJobDefinition()
		{
			this.requestSerializer = new DataContractJsonSerializer(typeof(AddCrossFarmMessageRequest));
			this.responseDeserializer = new DataContractJsonSerializer(typeof(AddCrossFarmMessageResponse));
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x0021604C File Offset: 0x0021424C
		public SPCrossFarmJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06004371 RID: 17265 RVA: 0x00216057 File Offset: 0x00214257
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSPCrossFarmJob", new object[0]);
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x00216069 File Offset: 0x00214269
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionSPCrossFarmJob", new object[0]);
			}
		}

		// Token: 0x06004373 RID: 17267 RVA: 0x0021607B File Offset: 0x0021427B
		public override Guid WorkItemType()
		{
			return SPCrossFarmJobDefinition.SPCrossFarmtWorkItemType;
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06004374 RID: 17268 RVA: 0x00216082 File Offset: 0x00214282
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x00216088 File Offset: 0x00214288
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			SPCrossFarmMessagePayload spcrossFarmMessagePayload = null;
			Dictionary<string, object> dictionary = null;
			try
			{
				spcrossFarmMessagePayload = SPCrossFarmMessagePayload.Deserialize(workItem.BinaryPayload);
				dictionary = spcrossFarmMessagePayload.CustomInfoToLog();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(36227016U, ULSCat.msoulscat_WSS_General, ex);
			}
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.ProcessWorkItem", TaggingUtilities.ReserveTag(22426435U), TaggingUtilities.ReserveTag(22426436U), TaggingUtilities.ReserveTag(22426437U), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_TimerJob, SPOperationId.CrossFarm_TimerJob_ProcessCrossFarmMessage, SPLogType.Engagement, dictionary))
			{
				try
				{
					if (jobState != null && jobState.ShouldStop)
					{
						ULS.SendTraceTag(19539205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The job is stopped processing as instructed by timer service.");
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22426438U), "Job state is STOP", dictionary);
						return false;
					}
					if (spcrossFarmMessagePayload == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22918045U), "WorkItemMessage is NULL/Empty", dictionary);
						ULS.SendTraceTag(22918046U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The WorkItemMessage is NULL/Empty: WorkItemId: {1}", new object[] { workItem.Id });
						workItems.DeleteWorkItem(workItem.Id);
						return true;
					}
					spcrossFarmMessagePayload.RetryCount++;
					ULS.SendTraceTag(19539206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing SPCrossFarm work item : {0}, {1}, {2}", new object[] { workItem.Id, spcrossFarmMessagePayload.MessageType, spcrossFarmMessagePayload.Id });
					this.WriteUsageLog(TaggingUtilities.ReserveTag(22357725U), "ProcessCrossFarmMessageInJob", spcrossFarmMessagePayload);
					string userObjectId = spcrossFarmMessagePayload.UserObjectId;
					UserObjectTypeEnum userObjectType = spcrossFarmMessagePayload.UserObjectType;
					if (string.IsNullOrEmpty(userObjectId))
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426439U), "UserObjectId is NULL/Empty", dictionary);
						ULS.SendTraceTag(22390159U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user objectId passed is NULL/Empty: {0}, WorkItemId: {1}, MessageId: {2}", new object[] { userObjectId, workItem.Id, spcrossFarmMessagePayload.Id });
						workItems.DeleteWorkItem(workItem.Id);
						return true;
					}
					string text = string.Empty;
					if (userObjectType == UserObjectTypeEnum.TargetSiteUrl)
					{
						text = userObjectId;
					}
					else if (userObjectType == UserObjectTypeEnum.Email)
					{
						text = this.GetPortalUrlByEmail(userObjectId, workItem);
					}
					else
					{
						text = this.GetPortalUrl(userObjectId, workItem);
					}
					if (string.IsNullOrEmpty(text))
					{
						if (!SPKillSwitch.IsActivated(SPCrossFarmJobDefinition.MakeNullPortalUrlsAsExpectedExceptionsKillSwitch, "1/10/2018", "MakeNullPortalUrlsAsExpectedExceptionsKillSwitch"))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36227017U), "TargetURL is NULL/Empty", dictionary);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426440U), "TargetURL is NULL/Empty", dictionary);
						}
						ULS.SendTraceTag(21233866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to load PortalUrl for User: {0}, WorkItemId: {1}, MessageId: {2}", new object[] { userObjectId, workItem.Id, spcrossFarmMessagePayload.Id });
						this.UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, spcrossFarmMessagePayload);
						return true;
					}
					ULS.SendTraceTag(24416418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserObjectId, UserObjectType and PortalURL : {0}, {1}, {2}", new object[]
					{
						userObjectId,
						userObjectType.ToString(),
						text
					});
					bool flag = this.ProcessMessage(text, workItem.Id, workItem.SiteId, workItem.BinaryPayload, spcrossFarmMessagePayload, spreliabilityMonitor);
					if (flag)
					{
						workItems.DeleteWorkItem(workItem.Id);
					}
					else
					{
						this.UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, spcrossFarmMessagePayload);
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426447U), ex2, dictionary);
					ULS.SendTraceTag(19539209U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message processing has failed with {0}", new object[] { ex2.ToString() });
					this.UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, spcrossFarmMessagePayload);
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x00216478 File Offset: 0x00214678
		private void UpdateRetryCountAndDeleteAfterMaxRetries(SPWorkItemCollection workItems, SPWorkItem workItem, SPCrossFarmMessagePayload workItemMessagePayload)
		{
			if (workItemMessagePayload.RetryCount > 8)
			{
				ULS.SendTraceTag(22918047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message is being deleted after max retries, workItemId: {0}, MessageId: {1}", new object[] { workItem.Id, workItemMessagePayload.Id });
				workItems.DeleteWorkItem(workItem.Id);
				return;
			}
			workItem.BinaryPayload = workItemMessagePayload.Serialize();
			workItem.Update();
			ULS.SendTraceTag(22918048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message retry count updated, workItemId: {0}, MessageId: {1}, Retry count: {2}", new object[] { workItem.Id, workItemMessagePayload.Id, workItemMessagePayload.RetryCount });
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x00216528 File Offset: 0x00214728
		private bool ProcessMessage(string targetUrl, Guid workItemId, Guid siteId, byte[] payload, SPCrossFarmMessagePayload workItemMessage, SPReliabilityMonitor monitor)
		{
			bool flag = false;
			if (this.IsTargetSiteInLocalFarm(targetUrl))
			{
				string messageType = workItemMessage.MessageType;
				if (string.IsNullOrEmpty(messageType))
				{
					ULS.SendTraceTag(23475798U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid message type is received for SPCrossFarm work item : {0}, MessageId: {1}", new object[] { workItemId, workItemMessage.Id });
					flag = true;
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475799U), "MessageType is Invalid.", workItemMessage.CustomInfoToLog());
					return flag;
				}
				ICrossFarmMessageHandler crossFarmMessageHandler;
				SPCrossFarmJobDefinition.HandlerMap.TryGetValue(messageType, out crossFarmMessageHandler);
				if (crossFarmMessageHandler == null)
				{
					ULS.SendTraceTag(23475800U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No valid handler defined for SPCrossFarm work item type : {0}, WorkItemId: {1}, MessageId: {2}", new object[] { messageType, workItemId, workItemMessage.Id });
					flag = true;
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475801U), "Could not find payloadhandler.", workItemMessage.CustomInfoToLog());
					return flag;
				}
				using (SPSite spsite = new SPSite(targetUrl))
				{
					using (new SPServiceContextScope(SPServiceContext.GetContext(spsite)))
					{
						if (SPKillSwitch.IsActivated(SPCrossFarmJobDefinition.SeparateQosForHandlersKillswitch, "3/27/2018", "SeparateQosForHandlersKillswitch"))
						{
							if (!crossFarmMessageHandler.ProcessMessage(workItemMessage.Id, workItemMessage.MessageContent))
							{
								monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24416419U), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
								ULS.SendTraceTag(24416448U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to process message in local farm. MessageId: {0}", new object[] { workItemMessage.Id });
							}
							else
							{
								flag = true;
								monitor.Success(workItemMessage.CustomInfoToLog());
							}
						}
						else
						{
							using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.GiveMessageToHandler", TaggingUtilities.ReserveTag(36767057U), TaggingUtilities.ReserveTag(36767058U), TaggingUtilities.ReserveTag(36767059U), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Handler, crossFarmMessageHandler.MessageOperationId, SPLogType.Engagement, null))
							{
								try
								{
									if (!crossFarmMessageHandler.ProcessMessage(workItemMessage.Id, workItemMessage.MessageContent))
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36767060U), "Handler has returned false to process message", workItemMessage.CustomInfoToLog());
										monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36767061U), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
										ULS.SendTraceTag(36767062U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to process message in local farm. MessageId: {0}", new object[] { workItemMessage.Id });
									}
									else
									{
										flag = true;
										monitor.Success(workItemMessage.CustomInfoToLog());
										spreliabilityMonitor.Success(workItemMessage.CustomInfoToLog());
										this.FireCrossFarmMessageLatencyQosEvent(workItemMessage, SPServiceContext.Current, crossFarmMessageHandler.MessageLatencyOperationId);
									}
								}
								catch (Exception ex)
								{
									monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36767063U), ex, workItemMessage.CustomInfoToLog());
									spreliabilityMonitor.UnexpectedFailure(ex, workItemMessage.CustomInfoToLog());
								}
							}
						}
					}
					return flag;
				}
			}
			if (!SPKillSwitch.IsActivated(SPCrossFarmJobDefinition.DisableProcessCrossFarmMessageFeature, "11/06/2017", "DisableProcessCrossFarmMessageFeature"))
			{
				if (!this.SendCrossFarmMessage(targetUrl, payload, workItemMessage.Id))
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475804U), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
					ULS.SendTraceTag(23475805U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send cross farm message. MessageId: {0}", new object[] { workItemMessage.Id });
				}
				else
				{
					flag = true;
					monitor.Success(workItemMessage.CustomInfoToLog());
				}
			}
			else
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23475806U), "Flight EnableAddCrossFarmMessageApi is disabled", workItemMessage.CustomInfoToLog());
				ULS.SendTraceTag(23475807U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Received a cross farm message. Message dropped [flight disabled]. MessageId: {0}", new object[] { workItemMessage.Id });
			}
			return flag;
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06004378 RID: 17272 RVA: 0x0021693C File Offset: 0x00214B3C
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x00216954 File Offset: 0x00214B54
		private bool SendCrossFarmMessage(string targetSiteUrl, byte[] messagePayload, string messageId)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.SendCrossFarmMessage", TaggingUtilities.ReserveTag(22426448U), TaggingUtilities.ReserveTag(22426449U), TaggingUtilities.ReserveTag(22426450U), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_TimerJob, SPOperationId.CrossFarm_TimerJob_SendCrossFarmMessage, SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(19539210U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The job is started sending a SPCrossFarm message for {0}, MessageId: {1}", new object[] { targetSiteUrl, messageId });
					if (string.IsNullOrEmpty(targetSiteUrl))
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426451U), "TargetSiteUrl is NULL/Empty", null);
						throw new ArgumentNullException("targetSiteUrl");
					}
					string text = SPUrlUtility.CombineUrl(targetSiteUrl, "_api/Web/addcrossfarmmessage");
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
					httpWebRequest.ContentType = "application/json";
					httpWebRequest.Accept = "application/json";
					httpWebRequest.Method = "POST";
					SPOAuth2BearerCredentials tenantCredentials = null;
					SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
					using (new SPServiceContextScope(context))
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							tenantCredentials = SPOAuth2BearerCredentials.Create();
						});
					}
					tenantCredentials.CrossTenant = true;
					httpWebRequest.PreAuthenticate = true;
					httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bearer";
					httpWebRequest.Credentials = tenantCredentials;
					SPCrossFarmMessagePayload spcrossFarmMessagePayload = SPCrossFarmMessagePayload.Deserialize(messagePayload);
					messagePayload = spcrossFarmMessagePayload.Serialize();
					string text2 = Convert.ToBase64String(messagePayload);
					AddCrossFarmMessageRequest crossFarmMessageRequest = this.GetCrossFarmMessageRequest(text2);
					this.SerializeToRequest(crossFarmMessageRequest, httpWebRequest);
					IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
					asyncResult.AsyncWaitHandle.WaitOne();
					using (WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult))
					{
						HttpWebResponse httpWebResponse = webResponse as HttpWebResponse;
						if (httpWebResponse != null)
						{
							ULS.SendTraceTag(21547166U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Response received from {0} HttpStatus: {1}:{2}, MessageId: {3}", new object[]
							{
								targetSiteUrl,
								httpWebResponse.StatusCode.ToString(),
								httpWebResponse.StatusDescription,
								messageId
							});
							using (Stream responseStream = httpWebResponse.GetResponseStream())
							{
								if (responseStream != null && responseStream.CanRead)
								{
									if (httpWebResponse.StatusCode != HttpStatusCode.OK)
									{
										AddCrossFarmMessageResponse addCrossFarmMessageResponse = this.responseDeserializer.ReadObject(responseStream) as AddCrossFarmMessageResponse;
										if (addCrossFarmMessageResponse != null)
										{
											ULS.SendTraceTag(21547167U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - AddCrossFarmMessageResult = {0}", new object[] { addCrossFarmMessageResponse.Result });
											if (addCrossFarmMessageResponse.Result)
											{
												spreliabilityMonitor.Success(null);
											}
											else
											{
												spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426452U), "Response is failure.", null);
											}
											return addCrossFarmMessageResponse.Result;
										}
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426453U), "Unable to read response object", null);
										ULS.SendTraceTag(21547168U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Unable to read response object");
										goto IL_0353;
									}
									else
									{
										spreliabilityMonitor.Success(null);
										using (StreamReader streamReader = new StreamReader(responseStream))
										{
											string text3 = streamReader.ReadToEnd();
											ULS.SendTraceTag(21547169U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - AddCrossFarmMessage returned: {0}", new object[] { text3 });
											return true;
										}
									}
								}
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426455U), "Unable to read response stream.", null);
								ULS.SendTraceTag(21547170U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Unable to read response stream");
								IL_0353:
								goto IL_03A1;
							}
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426456U), "No response received.", null);
						ULS.SendTraceTag(21547171U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition no response received from {0} for MessageId: {1}", new object[] { targetSiteUrl, messageId });
						IL_03A1:;
					}
				}
				catch (WebException ex)
				{
					HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
					if (httpWebResponse2 != null && httpWebResponse2.StatusCode == HttpStatusCode.NotFound)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23638155U), ex, null);
						ULS.SendTraceTag(23638156U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition has failed from job for MessageId: {0} and Site: {1} with Error {2} and deleting the work item.", new object[]
						{
							messageId,
							targetSiteUrl,
							ex.ToString()
						});
						return true;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966678U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426457U), ex2, null);
					ULS.SendTraceTag(19539212U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition has failed from job for MessageId: {0} and Site: {1} with Error {2}", new object[] { messageId, targetSiteUrl, ex2.Message });
					throw;
				}
				spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426458U), "Failed to send Cross farm message", null);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x00216EBC File Offset: 0x002150BC
		private void SerializeToRequest(AddCrossFarmMessageRequest requestObj, HttpWebRequest webRequest)
		{
			using (Stream requestStream = webRequest.GetRequestStream())
			{
				this.requestSerializer.WriteObject(requestStream, requestObj);
			}
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x00216EFC File Offset: 0x002150FC
		private AddCrossFarmMessageRequest GetCrossFarmMessageRequest(string message)
		{
			return new AddCrossFarmMessageRequest
			{
				MessagePayloadBase64 = message
			};
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x00216F18 File Offset: 0x00215118
		private bool IsTargetSiteInLocalFarm(string targetSiteUrl)
		{
			bool flag = false;
			SPSite spsite = null;
			try
			{
				spsite = new SPSite(targetSiteUrl);
				flag = true;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(19539213U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The targetSiteUrl {0} is not in Local farm.", new object[] { targetSiteUrl });
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return flag;
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x00216F84 File Offset: 0x00215184
		private string GetPortalUrl(string userObjectId, SPWorkItem workItem)
		{
			string text;
			try
			{
				using (SPSite spsite = new SPSite(workItem.SiteId))
				{
					SPServiceContext context = SPServiceContext.GetContext(spsite);
					using (new SPServiceContextScope(context))
					{
						DirectorySession directorySession = new DirectorySession();
						Guid userId = directorySession.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, userObjectId);
						if (userId == Guid.Empty)
						{
							ULS.SendTraceTag(21547200U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "UserId not retrieved from federated directory for UPN: '{0}'", new object[] { userObjectId });
							text = null;
						}
						else
						{
							User user = directorySession.GetUser(userId, new UserRequestSchema
							{
								Properties = { User.BuiltInSchema.Properties.PortalUrl }
							});
							if (user == null)
							{
								ULS.SendTraceTag(21233867U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User not retrieved from federated directory for UPN: '{0}'", new object[] { userObjectId });
								text = null;
							}
							else if (string.IsNullOrEmpty(user.PortalUrl))
							{
								ULS.SendTraceTag(21233868U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User PortalUrl Property not retrieved from federated directory for UPN: '{0}', ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", new object[]
								{
									userObjectId,
									spsite.ID,
									(spsite.SiteSubscription == null) ? "SiteSubscription = (null)" : ((spsite.SiteSubscription.Id == null) ? "SiteSubscription.Id = (null)" : spsite.SiteSubscription.Id.Id.ToString())
								});
								text = null;
							}
							else
							{
								text = user.PortalUrl;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to load User and Properties. userObjectId: '{0}'. Exception: '{1}'", new object[]
				{
					userObjectId,
					ex.ToString()
				});
				ULS.SendTraceTag(21233869U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, text2);
				throw;
			}
			return text;
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x002171AC File Offset: 0x002153AC
		private void WriteUsageLog(uint tag, string comment, SPCrossFarmMessagePayload messagePayload)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CrossFarmMessageId", messagePayload.Id);
			dictionary.Add("CrossFarmMessageType", messagePayload.MessageType);
			dictionary.Add("CrossFarmMessageRetryCount", messagePayload.RetryCount);
			SPReliabilityMonitorBase.WriteUsageTag(tag, comment, null, default(Guid), dictionary, null);
		}

		// Token: 0x0600437F RID: 17279 RVA: 0x0021720C File Offset: 0x0021540C
		private string GetPortalUrlByEmail(string userEmailId, SPWorkItem workItem)
		{
			string text;
			try
			{
				using (SPSite spsite = new SPSite(workItem.SiteId))
				{
					SPServiceContext context = SPServiceContext.GetContext(spsite);
					using (new SPServiceContextScope(context))
					{
						DirectorySession directorySession = new DirectorySession(ClientType.CrossFarmMessagingPipeline, DirectorySessionOptions.AllowCrossTenantRequest, null);
						List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>
						{
							new KeyValuePair<string, object>(User.BuiltInSchema.Properties.Mail, userEmailId)
						};
						IEnumerable<User> users = directorySession.GetUsers(list, MatchOption.Exact, new UserRequestSchema
						{
							Properties = { User.BuiltInSchema.Properties.PortalUrl }
						});
						if (users == null || !users.Any<User>())
						{
							ULS.SendTraceTag(22390160U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User not retrieved from federated directory for Email: '{0}'", new object[] { userEmailId });
							text = null;
						}
						else
						{
							User user = users.FirstOrDefault<User>();
							if (string.IsNullOrEmpty(user.PortalUrl))
							{
								ULS.SendTraceTag(22390161U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User PortalUrl Property not retrieved from federated directory for Email: '{0}', ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", new object[]
								{
									userEmailId,
									spsite.ID,
									(spsite.SiteSubscription == null) ? "SiteSubscription = (null)" : ((spsite.SiteSubscription.Id == null) ? "SiteSubscription.Id = (null)" : spsite.SiteSubscription.Id.Id.ToString())
								});
								text = null;
							}
							else
							{
								text = user.PortalUrl;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to load User and Properties. userEmailId: '{0}'. Exception: '{1}'", new object[]
				{
					userEmailId,
					ex.ToString()
				});
				ULS.SendTraceTag(22390162U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, text2);
				throw;
			}
			return text;
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x00217424 File Offset: 0x00215624
		private void FireCrossFarmMessageLatencyQosEvent(SPCrossFarmMessagePayload workItemMessage, SPServiceContext serviceContext, SPOperationId operation)
		{
			TimeSpan timeSpan = DateTime.UtcNow - workItemMessage.CreatedDateTime;
			this.FireLatencyQosEvent(serviceContext, timeSpan, SPOperationId.CrossFarm_TimerJob_Latency);
			this.FireLatencyQosEvent(serviceContext, timeSpan, operation);
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x00217458 File Offset: 0x00215658
		private void FireLatencyQosEvent(SPServiceContext serviceContext, TimeSpan latency, SPOperationId operationId)
		{
			NullableEnum nullableEnum = SPScenarioId.SharePoint;
			NullableEnum nullableEnum2 = SPComponentId.CrossFarm;
			NullableEnum nullableEnum3 = SPFeatureId.CrossFarm_TimerJob;
			NullableEnum nullableEnum4 = operationId;
			NullableEnum nullableEnum5 = nullableEnum;
			NullableEnum nullableEnum6 = nullableEnum2;
			NullableEnum nullableEnum7 = nullableEnum3;
			NullableEnum nullableEnum8 = null;
			string text = null;
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(nullableEnum4, nullableEnum5, nullableEnum6, nullableEnum7, nullableEnum8, null, false, text, default(Guid), default(Guid));
			this.SetSubscriptionAndCorrelationId(incomingRequestQosEvent, serviceContext);
			incomingRequestQosEvent.LatencyMs = (int)latency.TotalMilliseconds;
			incomingRequestQosEvent.SetResult(QosErrorType.Success, "0", 0, null);
			SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "FireLatencyQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\CrossFarm\\SPCrossFarmJobDefinition.cs", 876);
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x00217500 File Offset: 0x00215700
		private void SetSubscriptionAndCorrelationId(IncomingRequestQosEvent qosEvent, SPServiceContext serviceContext)
		{
			Guid guid = Guid.Empty;
			Guid empty = Guid.Empty;
			if (serviceContext != null && serviceContext.SiteSubscriptionId != null)
			{
				guid = serviceContext.SiteSubscriptionId;
			}
			qosEvent.SiteSubscriptionId = guid;
			qosEvent.CorrelationId = ULS.CorrelationGetVisibleID();
		}

		// Token: 0x04002B07 RID: 11015
		private const int MaxRetryCount = 8;

		// Token: 0x04002B08 RID: 11016
		internal const string DefaultName = "SPCrossFarmJobDefinition";

		// Token: 0x04002B09 RID: 11017
		private const string CrossFarmApiEndpoint = "_api/Web/addcrossfarmmessage";

		// Token: 0x04002B0A RID: 11018
		private const string ApplicationJsonContentType = "application/json";

		// Token: 0x04002B0B RID: 11019
		private const string UrlSeperator = "/";

		// Token: 0x04002B0C RID: 11020
		internal static readonly Guid SPCrossFarmtWorkItemType = new Guid("35CCF254-DFD8-4B08-BE86-F67E7903215F");

		// Token: 0x04002B0D RID: 11021
		private static Dictionary<string, ICrossFarmMessageHandler> HandlerMap = new Dictionary<string, ICrossFarmMessageHandler>();

		// Token: 0x04002B0E RID: 11022
		private DataContractJsonSerializer requestSerializer;

		// Token: 0x04002B0F RID: 11023
		private DataContractJsonSerializer responseDeserializer;

		// Token: 0x04002B10 RID: 11024
		private static readonly Guid DisableProcessCrossFarmMessageFeature = new Guid("1C91AF21-B15F-4731-84EA-F0B6543AB2D4");

		// Token: 0x04002B11 RID: 11025
		private static readonly Guid MakeNullPortalUrlsAsExpectedExceptionsKillSwitch = new Guid("5E7EA884-CB89-4594-ADFD-943240E196C4");

		// Token: 0x04002B12 RID: 11026
		private static readonly Guid SeparateQosForHandlersKillswitch = new Guid("0D4E6013-0758-4006-9B6C-8CE2418DBDCD");
	}
}
