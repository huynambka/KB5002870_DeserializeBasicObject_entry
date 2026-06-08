using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200244D RID: 9293
	internal static class SPWebhookUtilities
	{
		// Token: 0x06016DD5 RID: 93653 RVA: 0x008BA6FC File Offset: 0x008B88FC
		internal static Guid AddWebhook(SPList list, string callbackUrl, string context, DateTime expirationDateTime, Type customERType = null, string resourceData = null)
		{
			if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				ULS.SendTraceTag(21763594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to add a webhook subscription for callback url {0}, expiration {1}", new object[]
				{
					callbackUrl,
					expirationDateTime.ToUniversalTime()
				});
			}
			SPWebhookUtilities.ValidateNotificationUrlValue(callbackUrl);
			SPWebhookUtilities.ValidateClientStateValue(context);
			SPWebhookUtilities.ValidateExpirationDateTimeValue(expirationDateTime);
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_AddWebhook", TaggingUtilities.ReserveTag(18409297U), TaggingUtilities.ReserveTag(18409298U), TaggingUtilities.ReserveTag(18409299U), SPLogType.Diagnostic, null))
			{
				int num = 0;
				foreach (SPEventReceiverDefinition speventReceiverDefinition in SPWebhookUtilities.WebhookEventReceivers(list))
				{
					if (speventReceiverDefinition.Url == callbackUrl)
					{
						SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
						if (spwebhookProperties.TryDeserializeFromString(speventReceiverDefinition.Data))
						{
							spreliabilityMonitor.Success(null);
							return spwebhookProperties.Id;
						}
					}
					if (speventReceiverDefinition.Type == SPEventReceiverType.ItemAdded)
					{
						num++;
					}
				}
				if (num >= 100)
				{
					string @string = SPResource.GetString("WebHookTooManySubscriptionsForResource", new object[] { 100 });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18912071U), @string, null);
					throw new InvalidOperationException(@string)
					{
						Data = { { "SPResourceString", "WebHookTooManySubscriptionsForResource" } }
					};
				}
				if (!SPWebhookUtilities.ValidateCallbackUrl(callbackUrl, context))
				{
					ULS.SendTraceTag(17313858U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Callback url did not validate {0}", new object[] { callbackUrl });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409300U), "Callback url did not validate", null);
					throw new InvalidOperationException(SPResource.GetString("WebHookNotificationUrlValidationFailed", new object[] { callbackUrl }));
				}
				string text = null;
				int num2 = 0;
				bool flag = false;
				SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
				if (spappRequestContext != null)
				{
					flag = spappRequestContext.IsAppOnlyRequest;
					text = spappRequestContext.AppIdentifier;
				}
				if (!flag && list != null && list.ParentWeb != null && list.ParentWeb.CurrentUser != null)
				{
					num2 = list.ParentWeb.CurrentUser.ID;
				}
				Guid guid;
				if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
				{
					guid = SPWebhookUtilities.AddWebhookEventReceivers(list, callbackUrl, context, expirationDateTime, num2, text, customERType, resourceData);
				}
				else
				{
					try
					{
						guid = SPWebhookUtilities.AddWebhookEventReceivers(list, callbackUrl, context, expirationDateTime, num2, text, customERType, resourceData);
					}
					catch (UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763595U), "Did not have permission to add event receivers for webhook", null);
						throw;
					}
				}
				spreliabilityMonitor.Success(null);
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x06016DD6 RID: 93654 RVA: 0x008BA9DC File Offset: 0x008B8BDC
		private static void RemoveWebhooks(SPList list, Guid id, bool deleteExpiredWebhooks)
		{
			bool flag = SPKillSwitch.IsActivated(SPWebhookUtilities.DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers");
			if (!flag && deleteExpiredWebhooks && !Guid.Empty.Equals(id))
			{
				throw new ArgumentException("deleteExpiredWebhooks");
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_RemoveWebhook", TaggingUtilities.ReserveTag(19251401U), TaggingUtilities.ReserveTag(19251402U), TaggingUtilities.ReserveTag(19251403U), SPLogType.Diagnostic, null))
			{
				Stack<SPEventReceiverDefinition> stack = new Stack<SPEventReceiverDefinition>();
				bool flag2 = false;
				HashSet<Guid> hashSet = new HashSet<Guid>();
				foreach (SPEventReceiverDefinition speventReceiverDefinition in SPWebhookUtilities.WebhookEventReceivers(list))
				{
					SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
					if (spwebhookProperties.TryDeserializeFromString(speventReceiverDefinition.Data) && ((!flag && deleteExpiredWebhooks && spwebhookProperties.ExpirationDateTime.ToUniversalTime() < DateTime.UtcNow) || spwebhookProperties.Id == id))
					{
						stack.Push(speventReceiverDefinition);
						bool flag3;
						if (!flag)
						{
							flag3 = !hashSet.Contains(spwebhookProperties.Id);
						}
						else
						{
							flag3 = !flag2;
						}
						if (flag3)
						{
							string text = string.Empty;
							try
							{
								Uri uri = new Uri(speventReceiverDefinition.Url);
								text = uri.Host;
							}
							catch (UriFormatException)
							{
							}
							SPUserEngagement.WriteLog("WebhooksRemoveWebhook", new Dictionary<string, object>
							{
								{ "SubId", id },
								{ "ListId", list.ID },
								{
									"WebId",
									list.ParentWeb.ID
								},
								{
									"SiteId",
									list.ParentWeb.Site.ID
								},
								{ "TenantId", spwebhookProperties.TenantId },
								{ "AppId", speventReceiverDefinition.AppIdentifier },
								{ "CallbackHost", text }
							});
							if (!flag)
							{
								hashSet.Add(spwebhookProperties.Id);
							}
							else
							{
								flag2 = true;
							}
						}
					}
				}
				if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
				{
					while (stack.Count > 0)
					{
						SPEventReceiverDefinition speventReceiverDefinition2 = stack.Pop();
						speventReceiverDefinition2.Delete();
					}
				}
				else
				{
					bool flag4 = SPKillSwitch.IsActivated(SPWebhookUtilities.DoNotBlockAllErDeletesOnSingleFailureKillSwitch, "20171117", "DoNotBlockAllErDeletesOnSingleFailureKillSwitch");
					int count = stack.Count;
					List<Exception> list2 = new List<Exception>();
					while (stack.Count > 0)
					{
						try
						{
							SPEventReceiverDefinition speventReceiverDefinition3 = stack.Pop();
							speventReceiverDefinition3.Delete();
						}
						catch (Exception ex)
						{
							if (ex is UnauthorizedAccessException)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763596U), "Did not have permission to delete event receivers for webhook", null);
							}
							if (flag4)
							{
								throw;
							}
							list2.Add(ex);
						}
					}
					ULS.SendTraceTag(25731670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully deleted {0} of {1} event receivers", new object[]
					{
						count - list2.Count,
						count
					});
					if (list2.Count > 0)
					{
						throw new AggregateException("At least one event receiver failed to delete", list2);
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06016DD7 RID: 93655 RVA: 0x008BAD70 File Offset: 0x008B8F70
		internal static void RemoveExpiredWebhooks(SPList list)
		{
			SPWebhookUtilities.RemoveWebhooks(list, Guid.Empty, true);
		}

		// Token: 0x06016DD8 RID: 93656 RVA: 0x008BAD7E File Offset: 0x008B8F7E
		internal static void RemoveWebhook(SPList list, Guid id)
		{
			SPWebhookUtilities.RemoveWebhooks(list, id, false);
		}

		// Token: 0x06016DD9 RID: 93657 RVA: 0x008BAD88 File Offset: 0x008B8F88
		internal static void UpdateWebhook(SPList list, Guid id, string notificationUrl, string context, DateTime expirationDateTime, string resourceData = null)
		{
			if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookUpdateResourceDataKillSwitchId, "10/20/2017", "Pass resourceData when updating web hooks"))
			{
				SPWebhookUtilities.UpdateWebhook(list, id, notificationUrl, context, expirationDateTime, true, resourceData);
				return;
			}
			SPWebhookUtilities.UpdateWebhook(list, id, notificationUrl, context, expirationDateTime, true, null);
		}

		// Token: 0x06016DDA RID: 93658 RVA: 0x008BADBC File Offset: 0x008B8FBC
		private static void UpdateWebhook(SPList list, Guid id, string notificationUrl, string context, DateTime expirationDateTime, bool setExpirationDateTime, string resourceData = null)
		{
			if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				ULS.SendTraceTag(21763597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to update a webhook subscription for ID {0}, callback url {1}, expiration {2}", new object[]
				{
					id,
					notificationUrl,
					expirationDateTime.ToUniversalTime()
				});
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_UpdateWebhook", TaggingUtilities.ReserveTag(18409301U), TaggingUtilities.ReserveTag(18409302U), TaggingUtilities.ReserveTag(18409303U), SPLogType.Diagnostic, null))
			{
				Stack<SPEventReceiverDefinition> stack = new Stack<SPEventReceiverDefinition>();
				bool flag = false;
				bool flag2 = false;
				foreach (SPEventReceiverDefinition speventReceiverDefinition in SPWebhookUtilities.WebhookEventReceivers(list))
				{
					SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
					if (spwebhookProperties.TryDeserializeFromString(speventReceiverDefinition.Data) && spwebhookProperties.Id == id)
					{
						bool flag3 = false;
						bool flag4 = false;
						if (speventReceiverDefinition.Url != notificationUrl)
						{
							if (!flag)
							{
								if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
								{
									ULS.SendTraceTag(21763598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to validate callback url {0}", new object[] { notificationUrl });
								}
								SPWebhookUtilities.ValidateNotificationUrlValue(notificationUrl);
								if (!SPWebhookUtilities.ValidateCallbackUrl(notificationUrl, context))
								{
									ULS.SendTraceTag(17313859U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Callback url did not validate {0}", new object[] { notificationUrl });
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409304U), "Callback url did not validate", null);
									throw new InvalidOperationException(SPResource.GetString("WebHookNotificationUrlValidationFailed", new object[] { notificationUrl }));
								}
								flag = true;
							}
							speventReceiverDefinition.Url = notificationUrl;
							flag3 = true;
						}
						if (resourceData != spwebhookProperties.Resource)
						{
							SPWebhookUtilities.ValidateResourceData(resourceData);
							spwebhookProperties.Resource = resourceData;
							flag3 = true;
						}
						if (context != spwebhookProperties.Context)
						{
							SPWebhookUtilities.ValidateClientStateValue(context);
							spwebhookProperties.Context = context;
							flag3 = true;
						}
						if (setExpirationDateTime && expirationDateTime != spwebhookProperties.ExpirationDateTime)
						{
							SPWebhookUtilities.ValidateExpirationDateTimeValue(expirationDateTime);
							flag4 = expirationDateTime > spwebhookProperties.ExpirationDateTime;
							spwebhookProperties.ExpirationDateTime = expirationDateTime;
							flag3 = true;
						}
						if (flag3)
						{
							speventReceiverDefinition.Data = spwebhookProperties.SerializeToString();
							stack.Push(speventReceiverDefinition);
							if (!flag2)
							{
								string text = string.Empty;
								try
								{
									Uri uri = new Uri(speventReceiverDefinition.Url);
									text = uri.Host;
								}
								catch (UriFormatException)
								{
								}
								SPUserEngagement.WriteLog("WebhooksUpdateWebhook", new Dictionary<string, object>
								{
									{ "SubId", id },
									{ "ListId", list.ID },
									{
										"WebId",
										list.ParentWeb.ID
									},
									{
										"SiteId",
										list.ParentWeb.Site.ID
									},
									{ "TenantId", spwebhookProperties.TenantId },
									{ "AppId", speventReceiverDefinition.AppIdentifier },
									{ "CallbackHost", text },
									{ "IsRenewal", flag4 }
								});
								flag2 = true;
							}
						}
					}
				}
				if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
				{
					while (stack.Count > 0)
					{
						SPEventReceiverDefinition speventReceiverDefinition2 = stack.Pop();
						speventReceiverDefinition2.Update();
					}
				}
				else
				{
					try
					{
						while (stack.Count > 0)
						{
							SPEventReceiverDefinition speventReceiverDefinition3 = stack.Pop();
							speventReceiverDefinition3.Update();
						}
					}
					catch (UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763599U), "Did not have permission to update event receivers for webhook", null);
						throw;
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06016DDB RID: 93659 RVA: 0x008BB1F0 File Offset: 0x008B93F0
		internal static void ConfigureHttpWebRequest(HttpWebRequest webRequest, int timeoutInMs, string context)
		{
			webRequest.Method = "POST";
			webRequest.Timeout = timeoutInMs;
			webRequest.ReadWriteTimeout = timeoutInMs;
			webRequest.AllowAutoRedirect = false;
			if (!string.IsNullOrEmpty(context))
			{
				webRequest.Headers["ClientState"] = context;
			}
			SPWebhookUtilities.ConfigurePushChannelHttpWebRequestIfApplicable(webRequest);
		}

		// Token: 0x06016DDC RID: 93660 RVA: 0x008BB23C File Offset: 0x008B943C
		internal static void ConfigurePushChannelHttpWebRequestIfApplicable(HttpWebRequest webRequest)
		{
			if (PushChannelManager.AddAuthenticationIfPushChannelRequest(webRequest))
			{
				SPUserEngagement.WriteLog("WebhooksConfigureHttpWebRequest-AddPushChannelAuth", new Dictionary<string, object> { 
				{
					"CallbackHost",
					webRequest.RequestUri.Host
				} });
			}
		}

		// Token: 0x06016DDD RID: 93661 RVA: 0x008BB460 File Offset: 0x008B9660
		internal static IEnumerable<SPEventReceiverDefinition> WebhookEventReceivers(SPList list)
		{
			foreach (object obj in list.EventReceivers)
			{
				SPEventReceiverDefinition eventReceiver = (SPEventReceiverDefinition)obj;
				if (eventReceiver.Name == SPWebhookUtilities.SPWebhookEventReceiverName || (eventReceiver.Assembly == SPWebhookUtilities.SPVroomWebhookItemEventReceiverAssemblyFullName && eventReceiver.Class == SPWebhookUtilities.SPVroomWebhookItemEventReceiverClassFullName))
				{
					yield return eventReceiver;
				}
			}
			yield break;
		}

		// Token: 0x06016DDE RID: 93662 RVA: 0x008BB480 File Offset: 0x008B9680
		private static Guid AddWebhookEventReceivers(SPList list, string callbackUrl, string context, DateTime expirationDateTime, int userId, string appIdentifier, Type customERType = null, string resourceData = null)
		{
			SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
			spwebhookProperties.Context = context;
			spwebhookProperties.ExpirationDateTime = expirationDateTime;
			spwebhookProperties.Resource = resourceData;
			if (list != null && list.ParentWeb != null && list.ParentWeb.Site != null && list.ParentWeb.Site.SiteSubscription != null && list.ParentWeb.Site.SiteSubscription.Id != null)
			{
				spwebhookProperties.TenantId = list.ParentWeb.Site.SiteSubscription.Id.Id;
			}
			else
			{
				spwebhookProperties.TenantId = Guid.Empty;
			}
			spwebhookProperties.UserId = userId;
			foreach (object obj in Enum.GetValues(typeof(SPWebhookUtilities.SupportedEvents)))
			{
				SPWebhookUtilities.SupportedEvents supportedEvents = (SPWebhookUtilities.SupportedEvents)obj;
				SPEventReceiverDefinition speventReceiverDefinition = list.EventReceivers.Add();
				string text = SPWebhookUtilities.SPWebhookItemEventReceiverAssemblyFullName;
				string text2 = SPWebhookUtilities.SPWebhookItemEventReceiverClassFullName;
				if (customERType != null)
				{
					text = customERType.Assembly.FullName;
					text2 = customERType.FullName;
					if (!typeof(SPWebhookItemEventReceiver).IsAssignableFrom(customERType))
					{
						string text3 = string.Format("Type {0} does not derive from {1} so cannot be used as a webhook event receiver", customERType.FullName, SPWebhookUtilities.SPWebhookItemEventReceiverClassFullName);
						ULS.SendTraceTag(25514954U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
						throw new ArgumentException(text3, "customERType");
					}
				}
				speventReceiverDefinition.Name = SPWebhookUtilities.SPWebhookEventReceiverName;
				speventReceiverDefinition.Assembly = text;
				speventReceiverDefinition.Class = text2;
				speventReceiverDefinition.Type = (SPEventReceiverType)supportedEvents;
				speventReceiverDefinition.Synchronization = SPEventReceiverSynchronization.Asynchronous;
				speventReceiverDefinition.AppIdentifier = appIdentifier;
				speventReceiverDefinition.Url = callbackUrl;
				speventReceiverDefinition.UrlUse = SPEventReceiverUrlUse.DataOnly;
				speventReceiverDefinition.Data = spwebhookProperties.SerializeToString();
				speventReceiverDefinition.Update();
			}
			string text4 = string.Empty;
			try
			{
				Uri uri = new Uri(callbackUrl);
				text4 = uri.Host;
			}
			catch (UriFormatException)
			{
			}
			SPUserEngagement.WriteLog("WebhooksAddWebhookEventReceivers", new Dictionary<string, object>
			{
				{ "SubId", spwebhookProperties.Id },
				{ "ListId", list.ID },
				{
					"WebId",
					list.ParentWeb.ID
				},
				{
					"SiteId",
					list.ParentWeb.Site.ID
				},
				{ "TenantId", spwebhookProperties.TenantId },
				{ "AppId", appIdentifier },
				{ "CallbackHost", text4 }
			});
			return spwebhookProperties.Id;
		}

		// Token: 0x06016DDF RID: 93663 RVA: 0x008BB734 File Offset: 0x008B9934
		private static bool ValidateCallbackUrl(string callbackUrl, string context)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_ValidateCallbackUrl", TaggingUtilities.ReserveTag(18409305U), TaggingUtilities.ReserveTag(18409306U), TaggingUtilities.ReserveTag(18409307U), SPLogType.Diagnostic, null))
			{
				string text = Guid.NewGuid().ToString();
				Uri uri = null;
				try
				{
					UriBuilder uriBuilder = new UriBuilder(new Uri(callbackUrl));
					string text2 = string.Format("{0}={1}", "validationtoken", text);
					if (uriBuilder.Query != null && uriBuilder.Query.Length > 1)
					{
						uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + text2;
					}
					else
					{
						uriBuilder.Query = text2;
					}
					uri = uriBuilder.Uri;
				}
				catch (UriFormatException ex)
				{
					string text3 = "Caught exception creating the callback validation URL.  Failing validation.";
					ULS.SendExceptionTag(18113303U, ULSCat.msoulscat_WSS_General, ex, text3, new object[0]);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409308U), text3, null);
					return false;
				}
				if (uri == null)
				{
					string text4 = "Validation URL is null.  Failing validation.";
					ULS.SendTraceTag(18113304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text4);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409309U), text4, null);
					flag = false;
				}
				else
				{
					HttpWebRequest httpWebRequest;
					try
					{
						httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uri, SPContext.Current);
					}
					catch (SPException ex2)
					{
						string text5 = "Caught SPException calling SPWebRequest.SafeCreate.  This exception type is typically thrown for a blocked request (loopback or intranet).  Failing validation.";
						ULS.SendExceptionTag(19251404U, ULSCat.msoulscat_WSS_General, ex2, text5, new object[0]);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251405U), text5, null);
						return false;
					}
					SPWebhookUtilities.ConfigureHttpWebRequest(httpWebRequest, 5000, context);
					httpWebRequest.ContentLength = 0L;
					try
					{
						using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
						{
							SPWebhookUtilities.LogHttpWebResponse(httpWebResponse);
							if (httpWebResponse.StatusCode != HttpStatusCode.OK)
							{
								string text6 = string.Format(CultureInfo.InvariantCulture, "Response code returned by callback validation was not OK [{0}].  Failing validation.", new object[] { httpWebResponse.StatusCode });
								ULS.SendTraceTag(18113305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text6);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409310U), text6, null);
								flag = false;
							}
							else
							{
								using (Stream responseStream = httpWebResponse.GetResponseStream())
								{
									using (StreamReader streamReader = new StreamReader(responseStream))
									{
										int length = text.Length;
										char[] array = new char[length];
										int num = streamReader.ReadBlock(array, 0, length);
										if (num < length)
										{
											string text7 = string.Format(CultureInfo.InvariantCulture, "Challenge response contained fewer characters [{0}] than expected [{1}].  Failing validation.", new object[] { num, length });
											ULS.SendTraceTag(18113306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text7);
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409311U), text7, null);
											flag = false;
										}
										else if (!streamReader.EndOfStream)
										{
											string text8 = string.Format(CultureInfo.InvariantCulture, "Challenge response contains more characters than expected [{0}].  Failing validation.", new object[] { length });
											ULS.SendTraceTag(18113307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text8);
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409312U), text8, null);
											flag = false;
										}
										else
										{
											string text9 = new string(array);
											if (!string.Equals(text9, text, StringComparison.Ordinal))
											{
												string text10 = "Challenge response did not equal expected value.  Failing validation.";
												ULS.SendTraceTag(18113308U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text10);
												spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409313U), text10, null);
												flag = false;
											}
											else
											{
												ULS.SendTraceTag(18113309U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callback validation passed.");
												spreliabilityMonitor.Success(null);
												flag = true;
											}
										}
									}
								}
							}
						}
					}
					catch (WebException ex3)
					{
						SPWebhookUtilities.LogValidationWebException(ex3);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409314U), "Caught WebException calling the webhook to validate it.  Failing validation.", null);
						flag = false;
					}
					catch (Exception ex4)
					{
						string text11 = "Caught Exception calling the webhook to validate it.  Failing validation.";
						ULS.SendExceptionTag(18113310U, ULSCat.msoulscat_WSS_General, ex4, text11, new object[0]);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409315U), text11, null);
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x06016DE0 RID: 93664 RVA: 0x008BBBFC File Offset: 0x008B9DFC
		private static void LogValidationWebException(WebException webException)
		{
			if (webException != null)
			{
				if (webException.Status == WebExceptionStatus.Timeout)
				{
					ULS.SendTraceTag(18113311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a timeout calling the webhook to validate it.");
				}
				ULS.SendExceptionTag(18113312U, ULSCat.msoulscat_WSS_General, webException, "Caught WebException calling the webhook to validate it.  Failing validation.", new object[0]);
				SPWebhookUtilities.LogWebException(webException);
			}
		}

		// Token: 0x06016DE1 RID: 93665 RVA: 0x008BBC50 File Offset: 0x008B9E50
		internal static void LogWebException(WebException webException)
		{
			if (webException != null)
			{
				ULS.SendTraceTag(18113313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebException.Status: {0}", new object[] { webException.Status.ToString() });
				ULS.SendTraceTag(18113314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebException.Message: {0}", new object[] { webException.Message });
				SPWebhookUtilities.LogHttpWebResponse(webException.Response as HttpWebResponse);
			}
		}

		// Token: 0x06016DE2 RID: 93666 RVA: 0x008BBCC8 File Offset: 0x008B9EC8
		internal static void LogHttpWebResponse(HttpWebResponse httpWebResponse)
		{
			if (httpWebResponse != null)
			{
				ULS.SendTraceTag(18113315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.StatusCode: {0}", new object[] { httpWebResponse.StatusCode.ToString() });
				ULS.SendTraceTag(18113344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.ContentType: {0}", new object[] { httpWebResponse.ContentType });
				ULS.SendTraceTag(18113345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.ContentLength: {0}", new object[] { httpWebResponse.ContentLength });
			}
		}

		// Token: 0x06016DE3 RID: 93667 RVA: 0x008BBD60 File Offset: 0x008B9F60
		private static void ValidateClientStateValue(string clientState)
		{
			int num = 80;
			if (clientState != null && clientState.Length > num)
			{
				string @string = SPResource.GetString("WebHookParameterValueTooLong", new object[] { "clientState" });
				throw new ArgumentException(@string, "clientState");
			}
		}

		// Token: 0x06016DE4 RID: 93668 RVA: 0x008BBDA4 File Offset: 0x008B9FA4
		private static void ValidateResourceData(string resourceData)
		{
			int num = 60;
			if (resourceData != null && resourceData.Length > num)
			{
				string @string = SPResource.GetString("WebHookParameterValueTooLong", new object[] { "resourceData" });
				throw new ArgumentException(@string, "resourceData");
			}
		}

		// Token: 0x06016DE5 RID: 93669 RVA: 0x008BBDE8 File Offset: 0x008B9FE8
		private static void ValidateExpirationDateTimeValue(DateTime expirationDateTime)
		{
			DateTime dateTime = expirationDateTime.ToUniversalTime();
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime2 = utcNow;
			DateTime dateTime3 = utcNow.AddDays(180.0).AddMinutes(90.0);
			if (dateTime < dateTime2)
			{
				string @string = SPResource.GetString("WebHookExpirationDateTimeTooEarly", new object[] { "expirationDateTime" });
				throw new ArgumentOutOfRangeException("expirationDateTime", @string);
			}
			if (dateTime > dateTime3)
			{
				string string2 = SPResource.GetString("WebHookExpirationDateTimeTooLate", new object[] { "expirationDateTime" });
				throw new ArgumentOutOfRangeException("expirationDateTime", string2);
			}
		}

		// Token: 0x06016DE6 RID: 93670 RVA: 0x008BBE94 File Offset: 0x008BA094
		private static void ValidateNotificationUrlValue(string notificationUrl)
		{
			if (notificationUrl != null)
			{
				if (notificationUrl.Length == 0)
				{
					string @string = SPResource.GetString("WebHookParameterValueEmpty", new object[] { "notificationUrl" });
					throw new ArgumentException(@string, "notificationUrl");
				}
				if (notificationUrl.Length > 1024)
				{
					string string2 = SPResource.GetString("WebHookParameterValueTooLong", new object[] { "notificationUrl" });
					throw new ArgumentException(string2, "notificationUrl");
				}
			}
		}

		// Token: 0x0400E9A5 RID: 59813
		private const int MaxSubscriptionsForResource = 100;

		// Token: 0x0400E9A6 RID: 59814
		internal const string ClientStateHeaderName = "ClientState";

		// Token: 0x0400E9A7 RID: 59815
		private const int ValidationTimeoutInMs = 5000;

		// Token: 0x0400E9A8 RID: 59816
		private const string ValidationChallengeQueryParameter = "validationtoken";

		// Token: 0x0400E9A9 RID: 59817
		internal const string EngagementPrefix = "Webhooks";

		// Token: 0x0400E9AA RID: 59818
		internal static readonly string SPWebhookEventReceiverName = typeof(SPWebhookItemEventReceiver).FullName;

		// Token: 0x0400E9AB RID: 59819
		private static readonly string SPWebhookItemEventReceiverAssemblyFullName = typeof(SPWebhookItemEventReceiver).Assembly.FullName;

		// Token: 0x0400E9AC RID: 59820
		private static readonly string SPWebhookItemEventReceiverClassFullName = typeof(SPWebhookItemEventReceiver).FullName;

		// Token: 0x0400E9AD RID: 59821
		private static readonly string SPVroomWebhookItemEventReceiverAssemblyFullName = "Microsoft.Vroom.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x0400E9AE RID: 59822
		private static readonly string SPVroomWebhookItemEventReceiverClassFullName = "Microsoft.Vroom.Providers.SPVroomWebhookItemEventReceiver";

		// Token: 0x0400E9AF RID: 59823
		private static readonly Guid WebhookConfigureKeepAliveKillSwitchId = new Guid("C8F97DEE-658F-43AD-8D6D-66295B9FCD37");

		// Token: 0x0400E9B0 RID: 59824
		internal static readonly Guid WebhookLoggingImprovementsFeb2017KillSwitchId = new Guid("03B8A12C-34BB-41C8-B962-637B335D13F5");

		// Token: 0x0400E9B1 RID: 59825
		internal static readonly Guid DeleteExpiredEventReceiversKillSwitch = new Guid("{18B21E21-EE62-4AC1-90A4-1A56263B09F2}");

		// Token: 0x0400E9B2 RID: 59826
		internal static readonly Guid WebhookUpdateResourceDataKillSwitchId = new Guid("85CF1693-6E64-49CE-8599-8D6C4F6F54E9");

		// Token: 0x0400E9B3 RID: 59827
		private static readonly Guid DoNotBlockAllErDeletesOnSingleFailureKillSwitch = Guid.Parse("fffb81b7-1a91-4044-9ca5-4603c9d9f365");

		// Token: 0x0200244E RID: 9294
		internal enum SupportedEvents
		{
			// Token: 0x0400E9B5 RID: 59829
			ItemAdded = 10001,
			// Token: 0x0400E9B6 RID: 59830
			ItemUpdated,
			// Token: 0x0400E9B7 RID: 59831
			ItemDeleted,
			// Token: 0x0400E9B8 RID: 59832
			ItemCheckedIn,
			// Token: 0x0400E9B9 RID: 59833
			ItemCheckedOut,
			// Token: 0x0400E9BA RID: 59834
			ItemUncheckedOut,
			// Token: 0x0400E9BB RID: 59835
			ItemAttachmentAdded,
			// Token: 0x0400E9BC RID: 59836
			ItemAttachmentDeleted,
			// Token: 0x0400E9BD RID: 59837
			ItemFileMoved,
			// Token: 0x0400E9BE RID: 59838
			ItemFileConverted,
			// Token: 0x0400E9BF RID: 59839
			ItemVersionDeleted
		}
	}
}
