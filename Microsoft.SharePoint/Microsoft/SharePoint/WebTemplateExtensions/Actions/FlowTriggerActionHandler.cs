using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038EB RID: 14571
	internal class FlowTriggerActionHandler : BaseActionHandler
	{
		// Token: 0x06021BDD RID: 138205 RVA: 0x00BC1B1B File Offset: 0x00BBFD1B
		public FlowTriggerActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A979 RID: 43385
		// (get) Token: 0x06021BDE RID: 138206 RVA: 0x00BC1B24 File Offset: 0x00BBFD24
		public override string Verb
		{
			get
			{
				return "triggerFlow";
			}
		}

		// Token: 0x1700A97A RID: 43386
		// (get) Token: 0x06021BDF RID: 138207 RVA: 0x00BC1B2B File Offset: 0x00BBFD2B
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BE0 RID: 138208 RVA: 0x00BC1B30 File Offset: 0x00BBFD30
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string empty;
			if (!base.TryToObject<string>(base.SafelyGetToken(action, "name"), out empty) || empty == null)
			{
				empty = string.Empty;
			}
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_FlowTrigger", new object[] { empty });
			return new string[] { text };
		}

		// Token: 0x06021BE1 RID: 138209 RVA: 0x00BC1C84 File Offset: 0x00BBFE84
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			yield return this.onExecuteInternal(web, action, binaryDataDict);
			yield break;
		}

		// Token: 0x06021BE2 RID: 138210 RVA: 0x00BC1CB8 File Offset: 0x00BBFEB8
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("FlowTriggerActionHandler.onExecute", TaggingUtilities.ReserveTag(24524831U), TaggingUtilities.ReserveTag(24524832U), TaggingUtilities.ReserveTag(24524833U), SPLogType.Engagement, null))
			{
				try
				{
					JToken jtoken = base.SafelyGetToken(action, "url");
					string text;
					if (jtoken == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179158U), "Missing argument url", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else if (!base.TryToObject<string>(jtoken, out text) || text == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179159U), "Incorrect type url", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					else if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524835U), "FlowTriggerActionHandler.onExecute: Web was null", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
					}
					else
					{
						Uri uri = null;
						try
						{
							uri = new Uri(text);
						}
						catch (UriFormatException ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524864U), ex, null);
						}
						if (uri == null)
						{
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
						}
						else if (!uri.IsAbsoluteUri || !uri.Host.EndsWith("logic.azure.com", StringComparison.OrdinalIgnoreCase) || text.Length > 1000)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524865U), "FlowTriggerActionHandler.onExecute: invalid post url", null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
						}
						else
						{
							JObject jobject = new JObject();
							jobject["webUrl"] = web.Url;
							jobject["webTitle"] = web.Title;
							jobject["webDescription"] = web.Description;
							SPUser spuser = null;
							try
							{
								spuser = web.Author;
							}
							catch (SPException ex2)
							{
								if (ex2.ErrorCode == -2146232832)
								{
									ULS.SendTraceTag(35780195U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FlowTriggerActionHandler.onExecute: Failed to retrieve web author");
								}
								else
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35780224U), ex2, null);
								}
							}
							if (spuser != null)
							{
								jobject["creatorEmail"] = spuser.EmailWithFallback;
								jobject["creatorName"] = spuser.Name;
							}
							else
							{
								jobject["creatorEmail"] = string.Empty;
								jobject["creatorName"] = string.Empty;
							}
							jobject["createdTimeUTC"] = web.Created.ToString(web.UICulture.DateTimeFormat);
							JToken jtoken2;
							if (action.additionalData.TryGetValue("parameters", out jtoken2) && jtoken2 != null && jtoken2.Type == JTokenType.Object)
							{
								JToken jtoken3 = jtoken2.DeepClone();
								jobject["parameters"] = jtoken3;
							}
							string text2 = jobject.ToString();
							if (text2.Length > 3000)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24524866U), "FlowTriggerActionHandler.onExecute: post length too long", null);
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
							}
							else
							{
								stageExecutionOutcome = this.CreateAndSendRequest(uri, web, jobject.ToString(), spreliabilityMonitor);
							}
						}
					}
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35780225U), ex3, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BE3 RID: 138211 RVA: 0x00BC203C File Offset: 0x00BC023C
		private StageExecutionOutcome CreateAndSendRequest(Uri postUri, SPWeb web, string body, SPReliabilityMonitor monitor)
		{
			HttpWebRequest httpWebRequest = null;
			StageExecutionOutcome stageExecutionOutcome;
			try
			{
				httpWebRequest = SPWebRequest.SafeCreateWithoutContext(postUri, web, typeof(FlowTriggerActionHandler), "FlowTriggerActionHandler") as HttpWebRequest;
				if (httpWebRequest == null)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524867U), "FlowTriggerActionHandler.onExecute: failed to generate web request", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
				else
				{
					httpWebRequest.Method = "POST";
					httpWebRequest.Timeout = 1000;
					httpWebRequest.ContentType = "application/json";
					using (Stream requestStream = httpWebRequest.GetRequestStream())
					{
						this.WriteRequestPayload(requestStream, body);
					}
					using (WebResponse response = httpWebRequest.GetResponse())
					{
						stageExecutionOutcome = this.HandleResponse(response as HttpWebResponse, monitor, null);
					}
				}
			}
			catch (WebException ex)
			{
				using (WebResponse response2 = ex.Response)
				{
					stageExecutionOutcome = this.HandleResponse(response2 as HttpWebResponse, monitor, ex);
				}
			}
			catch (Exception ex2)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524868U), ex2, null);
				stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BE4 RID: 138212 RVA: 0x00BC217C File Offset: 0x00BC037C
		private StageExecutionOutcome HandleResponse(HttpWebResponse httpResponse, SPReliabilityMonitor monitor, Exception exception = null)
		{
			if (httpResponse == null)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524869U), "FlowTriggerActionHandler.onExecute: didn't get HttpWebResponse", this.GetFailureInfo(null, exception));
				return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
			}
			int statusCode = (int)httpResponse.StatusCode;
			if (statusCode < 200 || statusCode >= 300)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524870U), "FlowTriggerActionHandler.onExecute: didn't get HttpWebResponse", this.GetFailureInfo(new HttpStatusCode?(httpResponse.StatusCode), exception));
				return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
			}
			monitor.Success(null);
			return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
		}

		// Token: 0x06021BE5 RID: 138213 RVA: 0x00BC2210 File Offset: 0x00BC0410
		private Dictionary<string, object> GetFailureInfo(HttpStatusCode? statusCode, Exception exception)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["statusCode"] = ((statusCode != null) ? statusCode.Value.ToString() : string.Empty);
			dictionary["exception"] = ((exception != null) ? exception.ToString() : string.Empty);
			return dictionary;
		}

		// Token: 0x06021BE6 RID: 138214 RVA: 0x00BC226C File Offset: 0x00BC046C
		private void WriteRequestPayload(Stream requestStream, string body)
		{
			using (StreamWriter streamWriter = new StreamWriter(requestStream))
			{
				streamWriter.Write(body);
			}
		}

		// Token: 0x0401B1EE RID: 111086
		private const int MAX_FLOW_URL_LENGTH = 1000;

		// Token: 0x0401B1EF RID: 111087
		private const int MAX_FLOW_POST_LENGTH = 3000;

		// Token: 0x0401B1F0 RID: 111088
		private const string FLOW_HOST_PREFIX = "logic.azure.com";

		// Token: 0x0401B1F1 RID: 111089
		private const string REQUEST_METHOD = "POST";

		// Token: 0x0401B1F2 RID: 111090
		private const string REQUEST_CONTENT_TYPE = "application/json";

		// Token: 0x0401B1F3 RID: 111091
		private const int REQUEST_TIMEOUT = 1000;

		// Token: 0x0401B1F4 RID: 111092
		private const string NAME_FIELD_KEY = "name";

		// Token: 0x0401B1F5 RID: 111093
		private const string URL_FIELD_KEY = "url";

		// Token: 0x0401B1F6 RID: 111094
		private const string PARAMETERS_FIELD_KEY = "parameters";

		// Token: 0x0401B1F7 RID: 111095
		private const string PARAMETERS_POST_BODY_KEY = "parameters";

		// Token: 0x0401B1F8 RID: 111096
		private const string WEB_URL_POST_BODY_KEY = "webUrl";

		// Token: 0x0401B1F9 RID: 111097
		private const string WEB_TITLE_POST_BODY_KEY = "webTitle";

		// Token: 0x0401B1FA RID: 111098
		private const string WEB_DESCRIPTION_POST_BODY_KEY = "webDescription";

		// Token: 0x0401B1FB RID: 111099
		private const string CREATOR_EMAIL_POST_BODY_KEY = "creatorEmail";

		// Token: 0x0401B1FC RID: 111100
		private const string CREATOR_NAME_POST_BODY_KEY = "creatorName";

		// Token: 0x0401B1FD RID: 111101
		private const string CREATED_TIME_UTC_POST_BODY_KEY = "createdTimeUTC";
	}
}
