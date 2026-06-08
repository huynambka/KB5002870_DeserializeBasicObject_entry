using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal sealed class SPGriffinUtilities
{
	private const string substrateEndpoint = "https://substrate.office.com/ipsubstrate/";

	private const string policyTipsPath = "https://substrate.office.com/ipsubstrate/policytip";

	private const string policyEvalInfoPath = "https://substrate.office.com/ipsubstrate/policyevalinfo";

	private const string overridePolicyTipPath = "https://substrate.office.com/ipsubstrate/overridepolicytip";

	private const string substratePolicyTipScopes = "IPSubstrate.PolicyTip.Read";

	private const string substratePolicyEvalInfoScopes = "IPSubstrate.PolicyEvaluationHistory.Read";

	private const string substrateOverridePolicyTipScopes = "IPSubstrate.PolicyTipOverride.ReadWrite";

	private static Guid DisableJsonSerializerKillSwitch = new Guid("43293F1A-67F8-4845-9F0B-CD9C15A10724");

	internal static Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> DeserializeActionData(string actionsPayload)
	{
		Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action = null;
		if ("SPAccessTimeControl".Equals(actionsPayload, StringComparison.OrdinalIgnoreCase))
		{
			action = new SPRuntimeAccessControlAction(new List<Argument>(), "SPAccessTimeControl");
		}
		else if ("BlockAccess".Equals(actionsPayload, StringComparison.OrdinalIgnoreCase))
		{
			action = new SPBlockAccessAction(new List<Argument>(), "BlockAccess");
		}
		if (action != null)
		{
			Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> dictionary = new Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>>();
			dictionary.Add(PolicyApplicationMode.ExecuteAction, new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> { action });
			return dictionary;
		}
		Dictionary<PolicyApplicationMode, List<ActionData>> dictionary2;
		try
		{
			dictionary2 = ((!SPKillSwitch.IsActivated(DisableJsonSerializerKillSwitch, "04/13/2018", "DisableJsonSerializerKillSwitch")) ? JsonConvert.DeserializeObject<Dictionary<PolicyApplicationMode, List<ActionData>>>(actionsPayload) : JsonUtils.Deserialize<Dictionary<PolicyApplicationMode, List<ActionData>>>(actionsPayload));
		}
		catch (SerializationException innerException)
		{
			throw new ArgumentException("Parameter actionsPayload is invalid", innerException);
		}
		IWorkloadExtensibility workloadExtensiblity = SPPolicyHelper.GetWorkloadExtensiblity();
		Loader loader = new Loader(workloadExtensiblity.TypeRegistration);
		Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> dictionary3 = new Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>>();
		foreach (KeyValuePair<PolicyApplicationMode, List<ActionData>> item in dictionary2)
		{
			List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> value = new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>();
			dictionary3.Add(item.Key, value);
			foreach (ActionData item2 in item.Value)
			{
				if (item2.Arguments == null)
				{
					item2.Arguments = new List<ArgumentData>();
				}
				if (item2.Properties == null)
				{
					item2.Properties = new Dictionary<string, string>();
				}
				dictionary3[item.Key].Add(loader.CreateAction(item2, workloadExtensiblity.CreationContext));
			}
		}
		return dictionary3;
	}

	internal static void ApplyDlpActionsImpl(string itemUrl, Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> actions, SPReliabilityMonitor monitor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(SPContext.Current.Site.Url);
			try
			{
				SPWeb val2 = val.OpenWeb(SPContext.Current.Web.Url);
				try
				{
					SPListItem listItem = val2.GetListItem(itemUrl);
					if (listItem == null)
					{
						throw new SPException("ApplyDlpActions: Item not found under the context web!", -2130247151);
					}
					ComplianceItem sourceItem = new SPListItemComplianceItem(listItem);
					PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(sourceItem);
					policyEvaluationContext.ExecutionLog = new SPExecutionLog();
					foreach (KeyValuePair<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> action in actions)
					{
						foreach (Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item in action.Value)
						{
							switch (action.Key)
							{
							case PolicyApplicationMode.ExecuteAction:
								ULS.SendTraceTag(36459220u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Executing action {0}", item.Name);
								item.Execute(policyEvaluationContext);
								break;
							case PolicyApplicationMode.UnExecuteAction:
								ULS.SendTraceTag(36459221u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnExecuting action {0}", item.Name);
								item.UnExecute(policyEvaluationContext);
								break;
							default:
								monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36459222u), new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Action '{0}' is not supported", new object[1] { item.Name })));
								break;
							}
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	internal static void ValidateSubstrateCallPreconditions(SPReliabilityMonitor monitor, string itemUrl, string actionsPayload)
	{
		if (string.IsNullOrWhiteSpace(itemUrl))
		{
			throw new ArgumentNullException("itemUrl");
		}
		if (string.IsNullOrWhiteSpace(actionsPayload))
		{
			throw new ArgumentNullException("Parameter actionsPayload must be set");
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new NotSupportedException("Only web callers are supported!");
		}
		Guid guid = new Guid("3513688A-D763-4A36-B559-30F36FD6A11D");
		if (SPKillSwitch.IsActivated(guid, "12/15/2017", "ShouldDisallowSubstrateCallsKillSwitch"))
		{
			ULS.SendTraceTag(36459223u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Substrate access unauthorized by the ShouldDisallowSubstrateCallsKillSwitch.");
			throw new UnauthorizedAccessException("Unauthorized by a killswitch");
		}
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(36459224u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "App context is null.");
			throw new UnauthorizedAccessException("Unauthorized app Context");
		}
		string clientId = SPAppRequestContext.Current.ClientId;
		if (string.IsNullOrWhiteSpace(clientId))
		{
			ULS.SendTraceTag(36459225u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "App Id is null.");
			throw new UnauthorizedAccessException("Unauthorized - empty app ID");
		}
		if (!"4C8F074C-E32B-4BA7-B072-0F39D71DAF51".Equals(clientId, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(36459226u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "App Id is invalid - {0}", new object[1] { clientId }));
			throw new UnauthorizedAccessException(string.Format(CultureInfo.InvariantCulture, "Unauthorized app ID {0}", new object[1] { clientId }));
		}
		Guid? tenantId = SPComplianceUtility.GetTenantId(SPContext.Current.Site);
		if (tenantId.HasValue)
		{
			monitor.SiteSubscriptionId = tenantId.Value;
		}
	}

	internal static SPDlpPolicyTip GetComplianceItemPolicyTipFromSubstrate(SPListItem item, string languageCultureName, string policyStoreUrl)
	{
		using (new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "GetComplianceItemPolicyTipFromSubstrate : itemId:{0}, itemUrl:{1}, clientApplication:{2}, clientVersion:{3}.", item.UniqueId, item.Url, SPComplianceUtility.GetOfficeClientApplication(), SPComplianceUtility.GetOfficeClientVersion()), TaggingUtilities.ReserveTag(36459227u), TaggingUtilities.ReserveTag(36459228u), TaggingUtilities.ReserveTag(36459229u), (SPLogType)0))
		{
			ExecutionLog executionLog = new SPExecutionLog();
			string correlationId = ULS.CorrelationGetVisibleID().ToString();
			SPDlpPolicyTip val = null;
			Tuple<Guid, Guid> tenantIds = GetTenantIds(item, policyStoreUrl, correlationId, executionLog);
			Guid? guid = tenantIds.Item1;
			Guid? guid2 = tenantIds.Item2;
			ComplianceItemPolicyTipInfo complianceItemPolicyTipInfo = new ComplianceItemPolicyTipInfo();
			complianceItemPolicyTipInfo.CorrelationId = correlationId;
			complianceItemPolicyTipInfo.TenantId = guid2.Value.ToString();
			complianceItemPolicyTipInfo.ItemId = item.UniqueId.ToString();
			complianceItemPolicyTipInfo.LanguageCultureName = languageCultureName;
			ComplianceItemPolicyTipInfo policyTipRequestData = complianceItemPolicyTipInfo;
			string routingHint = GetRoutingHint(guid2.Value, item);
			val = GetDlpPolicyTip(policyTipRequestData, guid2.Value, routingHint, executionLog);
			executionLog.LogOneEntry(TaggingUtilities.ReserveTag(36459231u), "GetComplianceItemPolicyTipFromSubstrate", guid.ToString(), correlationId, ExecutionLog.EventType.Information, "GetComplianceItemPolicyTipFromSubstrate", string.Format(CultureInfo.InvariantCulture, "GetComplianceItemPolicyTipFromSubstrate for item {0} tenant {1}. Tip: {2}", new object[3] { item.UniqueId, guid, val }), null);
			return val;
		}
	}

	internal static SPPolicyEvaluationInfo GetComplianceItemPolicyEvaluationInfo(SPListItem item, SPPolicyEvaluationInfoEnums infos, string policyStoreUrl)
	{
		using (new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "GetComplianceItemPolicyEvaluationInfo : itemId:{0}, itemUrl:{1}, clientApplication:{2}, clientVersion:{3}.", item.UniqueId, item.Url, SPComplianceUtility.GetOfficeClientApplication(), SPComplianceUtility.GetOfficeClientVersion()), TaggingUtilities.ReserveTag(36541328u), TaggingUtilities.ReserveTag(36541329u), TaggingUtilities.ReserveTag(36541330u), (SPLogType)0))
		{
			ExecutionLog executionLog = new SPExecutionLog();
			string correlationId = ULS.CorrelationGetVisibleID().ToString();
			SPPolicyEvaluationInfo sPPolicyEvaluationInfo = null;
			Tuple<Guid, Guid> tenantIds = GetTenantIds(item, policyStoreUrl, correlationId, executionLog);
			Guid? guid = tenantIds.Item1;
			Guid? guid2 = tenantIds.Item2;
			PolicyEvaluationHistoryInfo policyEvaluationHistoryInfo = new PolicyEvaluationHistoryInfo();
			policyEvaluationHistoryInfo.CorrelationId = correlationId;
			policyEvaluationHistoryInfo.TenantId = guid2.Value.ToString();
			policyEvaluationHistoryInfo.ItemId = item.UniqueId.ToString();
			policyEvaluationHistoryInfo.PolicyScenario = SPPolicyScenario.Dlp;
			policyEvaluationHistoryInfo.PolicyEvaluationInfoEnum = infos;
			PolicyEvaluationHistoryInfo requestData = policyEvaluationHistoryInfo;
			string routingHint = GetRoutingHint(guid2.Value, item);
			sPPolicyEvaluationInfo = GetDlpPolicyEvaluationInfo(requestData, guid2.Value, routingHint, executionLog);
			executionLog.LogOneEntry(TaggingUtilities.ReserveTag(36541331u), "GetComplianceItemPolicyEvaluationInfo", guid.ToString(), correlationId, ExecutionLog.EventType.Information, "GetComplianceItemPolicyEvaluationInfo", string.Format(CultureInfo.InvariantCulture, "GetComplianceItemPolicyEvaluationInfo for item {0} tenant {1}. result: {2}", new object[3] { item.UniqueId, guid, sPPolicyEvaluationInfo }), null);
			return sPPolicyEvaluationInfo;
		}
	}

	internal static DlpOverrideHelper.DlpOverrideResult SetComplianceItemUserAction(SPListItem item, SPPolicyTipOverrideUserAction userAction, string justification, IEnumerable<Guid> ruleIds, string policyStoreUrl)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		using (new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SetComplianceItemUserActionSubstrate: itemId:{0}, itemUrl:{1}, clientApplication:{2}, clientVersion:{3}.", item.UniqueId, item.Url, SPComplianceUtility.GetOfficeClientApplication(), SPComplianceUtility.GetOfficeClientVersion()), TaggingUtilities.ReserveTag(36541332u), TaggingUtilities.ReserveTag(36541333u), TaggingUtilities.ReserveTag(36541334u), (SPLogType)0))
		{
			DlpOverrideHelper.DlpOverrideResult dlpOverrideResult = DlpOverrideHelper.DlpOverrideResult.None;
			ExecutionLog executionLog = new SPExecutionLog();
			string text = ULS.CorrelationGetVisibleID().ToString();
			Tuple<Guid, Guid> tenantIds = GetTenantIds(item, policyStoreUrl, text, executionLog);
			Guid? guid = tenantIds.Item1;
			Guid? guid2 = tenantIds.Item2;
			if (!guid2.HasValue || !guid.HasValue)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "No tenant id available when processing item {0} in web {1} and site {2}", new object[3]
				{
					item.UniqueId,
					item.Web.ID,
					item.Web.Site.ID
				});
				executionLog.LogOneEntry(TaggingUtilities.ReserveTag(36541335u), "SetComplianceItemUserActionSubstrate", guid.ToString(), text.ToString(), ExecutionLog.EventType.Error, "no tenant id", text2, null);
				throw new SPException(text2);
			}
			OverridePolicyTipInfo overridePolicyTipInfo = new OverridePolicyTipInfo();
			overridePolicyTipInfo.CorrelationId = text;
			overridePolicyTipInfo.TenantId = guid2.Value.ToString();
			overridePolicyTipInfo.ItemId = item.UniqueId.ToString();
			overridePolicyTipInfo.Rules = ruleIds.Select((Guid ruleId) => ruleId.ToString()).ToArray();
			overridePolicyTipInfo.Justification = ((justification == null) ? string.Empty : justification);
			overridePolicyTipInfo.UserAction = userAction;
			OverridePolicyTipInfo overridePayload = overridePolicyTipInfo;
			string routingHint = GetRoutingHint(guid2.Value, item);
			dlpOverrideResult = OverridePolicyTip(overridePayload, guid.Value, routingHint, executionLog);
			executionLog.LogOneEntry(TaggingUtilities.ReserveTag(36541336u), "SetComplianceItemUserActionSubstrate", guid.ToString(), text, ExecutionLog.EventType.Information, "SetComplianceItemUserActionSubstrate", string.Format(CultureInfo.InvariantCulture, "SetComplianceItemUserActionSubstrate for item {0} tenant {1}. Result: {2}", new object[3] { item.UniqueId, guid, dlpOverrideResult }), null);
			return dlpOverrideResult;
		}
	}

	private static DlpOverrideHelper.DlpOverrideResult OverridePolicyTip(OverridePolicyTipInfo overridePayload, Guid spoTenantId, string routingHint, ExecutionLog logger)
	{
		//IL_03b3: Expected O, but got Unknown
		DlpOverrideHelper.DlpOverrideResult result = DlpOverrideHelper.DlpOverrideResult.None;
		try
		{
			string authenticationRealm = GetAuthenticationRealm();
			ICredentials oAuthCredentialsForCurrentUser = GetOAuthCredentialsForCurrentUser("IPSubstrate.PolicyTipOverride.ReadWrite", authenticationRealm);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://substrate.office.com/ipsubstrate/overridepolicytip");
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Credentials = oAuthCredentialsForCurrentUser;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers.Add("X-AnchorMailbox", routingHint);
			httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
			httpWebRequest.Method = "POST";
			string text = JsonUtils.Serialize(overridePayload);
			text = ((!SPKillSwitch.IsActivated(DisableJsonSerializerKillSwitch, "04/13/2018", "DisableJsonSerializerKillSwitch")) ? JsonConvert.SerializeObject((object)overridePayload) : JsonUtils.Serialize(overridePayload));
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "OverridePolicyTip request for tenant {0}/{1}: {2}, {3}", spoTenantId, overridePayload.TenantId, "https://substrate.office.com/ipsubstrate/overridepolicytip", text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541337u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042211u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text2);
			text2 = string.Format(CultureInfo.InvariantCulture, "OverridePolicyTip request headers for tenant {0}/{1} are {2}", new object[3]
			{
				spoTenantId,
				overridePayload.TenantId,
				GetRequestHeaderInfo(httpWebRequest.Headers)
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042240u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text2);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541342u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string text3;
			using (Stream stream2 = httpWebResponse.GetResponseStream())
			{
				using StreamReader streamReader = new StreamReader(stream2);
				text3 = streamReader.ReadToEnd();
			}
			text2 = string.Format(CultureInfo.InvariantCulture, "Override result tenant {0}/{1} is '{2}'", new object[3] { spoTenantId, overridePayload.TenantId, text3 });
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042241u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text2);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541345u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
			PolicyEvaluationHttpResult policyEvaluationHttpResult = null;
			if (!string.IsNullOrWhiteSpace(text3))
			{
				policyEvaluationHttpResult = JsonConvert.DeserializeObject<PolicyEvaluationHttpResult>(text3);
				if (policyEvaluationHttpResult.ResultType == PolicyEvaluationHttpResultType.Success && !string.IsNullOrWhiteSpace(policyEvaluationHttpResult.Payload))
				{
					result = JsonConvert.DeserializeObject<DlpOverrideHelper.DlpOverrideResult>(policyEvaluationHttpResult.Payload);
				}
				else
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "OverridePolicyTip failed for tenant {0}/{1}. Result: {2}. {3}", spoTenantId, overridePayload.TenantId, policyEvaluationHttpResult.ResultType, policyEvaluationHttpResult.Description);
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042242u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
					logger.LogOneEntry(TaggingUtilities.ReserveTag(36541376u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text2 = string.Format(CultureInfo.InvariantCulture, "[SPException]: Failed to override DLP Policy for tenant {0}/{1}. Exception: {2}", new object[3]
			{
				spoTenantId,
				overridePayload.TenantId,
				((object)ex2).ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042243u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541379u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
		}
		catch (WebException ex3)
		{
			string text4 = string.Empty;
			if (ex3.Response != null && ex3.Response.Headers != null)
			{
				text4 = GetRequestHeaderInfo(ex3.Response.Headers);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "[WebException]: Failed to override DLP Policy for tenant {0}/{1}. ResposeHeader: {2}, Exception: {3}", spoTenantId, overridePayload.TenantId, text4, ex3.ToString());
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042244u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541381u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
		}
		catch (Exception ex4)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "[Exception]: Failed to override DLP Policy for tenant {0}/{1}. Exception: {2}", new object[3]
			{
				spoTenantId,
				overridePayload.TenantId,
				ex4.ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042245u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541384u), "OverridePolicyTip", spoTenantId.ToString(), overridePayload.CorrelationId, ExecutionLog.EventType.Error, "no tag", text2, null);
		}
		return result;
	}

	private static SPDlpPolicyTip GetDlpPolicyTip(ComplianceItemPolicyTipInfo policyTipRequestData, Guid spoTenantId, string routingHint, ExecutionLog logger)
	{
		//IL_032e: Expected O, but got Unknown
		SPDlpPolicyTip result = null;
		try
		{
			string authenticationRealm = GetAuthenticationRealm();
			ICredentials oAuthCredentialsForCurrentUser = GetOAuthCredentialsForCurrentUser("IPSubstrate.PolicyTip.Read", authenticationRealm);
			string policyTipsRequestString = GetPolicyTipsRequestString(policyTipRequestData);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(policyTipsRequestString);
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Credentials = oAuthCredentialsForCurrentUser;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers.Add("X-AnchorMailbox", routingHint);
			httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
			httpWebRequest.Method = "GET";
			string text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyTip request for tenant {0}: {1}", new object[2] { spoTenantId, policyTipsRequestString });
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459232u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042246u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyTips request headers for tenant {0} are {1}", new object[2]
			{
				spoTenantId,
				GetRequestHeaderInfo(httpWebRequest.Headers)
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042247u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459265u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string text2;
			using (Stream stream = httpWebResponse.GetResponseStream())
			{
				using StreamReader streamReader = new StreamReader(stream);
				text2 = streamReader.ReadToEnd();
			}
			text = string.Format(CultureInfo.InvariantCulture, "Policy tips for tenant {0} are '{1}'", new object[2] { spoTenantId, text2 });
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042248u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459268u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			PolicyEvaluationHttpResult policyEvaluationHttpResult = null;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				policyEvaluationHttpResult = JsonConvert.DeserializeObject<PolicyEvaluationHttpResult>(text2);
				if (policyEvaluationHttpResult.ResultType == PolicyEvaluationHttpResultType.Success && !string.IsNullOrWhiteSpace(policyEvaluationHttpResult.Payload))
				{
					result = JsonConvert.DeserializeObject<SPDlpPolicyTip>(policyEvaluationHttpResult.Payload);
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyTip failed for tenant {0}/{1}. Result: {2}. {3}", spoTenantId, policyTipRequestData.TenantId, policyEvaluationHttpResult.ResultType, policyEvaluationHttpResult.Description);
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042249u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
					logger.LogOneEntry(TaggingUtilities.ReserveTag(36541390u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text = string.Format(CultureInfo.InvariantCulture, "[SPException]: Failed to retrieve DLP Policy Tips for tenant {0}. Exception: {1}", new object[2]
			{
				spoTenantId,
				((object)ex2).ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042250u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459271u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		catch (WebException ex3)
		{
			string text3 = string.Empty;
			if (ex3.Response != null && ex3.Response.Headers != null)
			{
				text3 = GetRequestHeaderInfo(ex3.Response.Headers);
			}
			string text = string.Format(CultureInfo.InvariantCulture, "[WebException]: Failed to retrieve DLP Policy Tips for tenant {0}. ResposeHeader: {1}, Exception: {2}", new object[3]
			{
				spoTenantId,
				text3,
				ex3.ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042251u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459274u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		catch (Exception ex4)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[Exception]: Failed to retrieve DLP Policy Tips for tenant {0}. Exception: {1}", new object[2]
			{
				spoTenantId,
				ex4.ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042252u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36459277u), "GetDlpPolicyTip", spoTenantId.ToString(), policyTipRequestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		return result;
	}

	private static SPPolicyEvaluationInfo GetDlpPolicyEvaluationInfo(PolicyEvaluationHistoryInfo requestData, Guid spoTenantId, string routingHint, ExecutionLog logger)
	{
		//IL_034c: Expected O, but got Unknown
		SPPolicyEvaluationInfo result = null;
		try
		{
			string authenticationRealm = GetAuthenticationRealm();
			ICredentials oAuthCredentialsForCurrentUser = GetOAuthCredentialsForCurrentUser("IPSubstrate.PolicyTip.Read", authenticationRealm);
			string policyEvaluationHistoryRequestString = GetPolicyEvaluationHistoryRequestString(requestData);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(policyEvaluationHistoryRequestString);
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Credentials = oAuthCredentialsForCurrentUser;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers.Add("X-AnchorMailbox", routingHint);
			httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
			httpWebRequest.Method = "GET";
			string text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyEvaluationInfo request for tenant {0}/{1}: {2}", new object[3] { spoTenantId, requestData.TenantId, policyEvaluationHistoryRequestString });
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541394u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042253u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyEvaluationInfo request headers for tenant {0}/{1} are {2}", new object[3]
			{
				spoTenantId,
				requestData.TenantId,
				GetRequestHeaderInfo(httpWebRequest.Headers)
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042254u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541399u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string text2;
			using (Stream stream = httpWebResponse.GetResponseStream())
			{
				using StreamReader streamReader = new StreamReader(stream);
				text2 = streamReader.ReadToEnd();
			}
			text = string.Format(CultureInfo.InvariantCulture, "Policy eval history for tenant {0}/{1} is '{2}'", new object[3] { spoTenantId, requestData.TenantId, text2 });
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042255u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541402u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
			PolicyEvaluationHttpResult policyEvaluationHttpResult = null;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				policyEvaluationHttpResult = JsonConvert.DeserializeObject<PolicyEvaluationHttpResult>(text2);
				if (policyEvaluationHttpResult.ResultType == PolicyEvaluationHttpResultType.Success && !string.IsNullOrWhiteSpace(policyEvaluationHttpResult.Payload))
				{
					result = JsonConvert.DeserializeObject<SPPolicyEvaluationInfo>(policyEvaluationHttpResult.Payload);
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "GetDlpPolicyEvaluationInfo failed for tenant {0}/{1}. Result: {2}. {3}", spoTenantId, requestData.TenantId, policyEvaluationHttpResult.ResultType, policyEvaluationHttpResult.Description);
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042256u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
					logger.LogOneEntry(TaggingUtilities.ReserveTag(36541405u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text = string.Format(CultureInfo.InvariantCulture, "[SPException]: Failed to retrieve DLP Policy History for tenant {0}/{1}. Exception: {2}", new object[3]
			{
				spoTenantId,
				requestData.TenantId,
				((object)ex2).ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042257u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541408u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		catch (WebException ex3)
		{
			string text3 = string.Empty;
			if (ex3.Response != null && ex3.Response.Headers != null)
			{
				text3 = GetRequestHeaderInfo(ex3.Response.Headers);
			}
			string text = string.Format(CultureInfo.InvariantCulture, "[WebException]: Failed to retrieve DLP Policy History for tenant {0}/{1}. ResposeHeader: {2}, Exception: {3}", spoTenantId, requestData.TenantId, text3, ex3.ToString());
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042258u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541411u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		catch (Exception ex4)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[Exception]: Failed to retrieve DLP Policy History for tenant {0}/{1}. Exception: {2}", new object[3]
			{
				spoTenantId,
				requestData.TenantId,
				ex4.ToString()
			});
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042259u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			logger.LogOneEntry(TaggingUtilities.ReserveTag(36541442u), "GetDlpPolicyEvaluationInfo", spoTenantId.ToString(), requestData.CorrelationId, ExecutionLog.EventType.Error, "no tag", text, null);
		}
		return result;
	}

	private static string GetRoutingHint(Guid msoTenantId, SPListItem listItem)
	{
		Guid iD = listItem.ParentList.ParentWeb.Site.ID;
		return string.Format(CultureInfo.InvariantCulture, "SPO:SPO_{0}@SPO_{1}", new object[2] { iD, msoTenantId });
	}

	private static string GetPolicyTipsRequestString(ComplianceItemPolicyTipInfo policyTipRequestData)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}?CorrelationId={1}&TenantId={2}&ItemId={3}&LanguageCultureName={4}", "https://substrate.office.com/ipsubstrate/policytip", HttpUtility.UrlEncode(policyTipRequestData.CorrelationId), HttpUtility.UrlEncode(policyTipRequestData.TenantId), HttpUtility.UrlEncode(policyTipRequestData.ItemId), HttpUtility.UrlEncode(policyTipRequestData.LanguageCultureName));
	}

	private static string GetPolicyEvaluationHistoryRequestString(PolicyEvaluationHistoryInfo requestData)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}?CorrelationId={1}&TenantId={2}&ItemId={3}&PolicyScenario={4}&PolicyEvaluationInfoEnum={5}", "https://substrate.office.com/ipsubstrate/policyevalinfo", HttpUtility.UrlEncode(requestData.CorrelationId), HttpUtility.UrlEncode(requestData.TenantId), HttpUtility.UrlEncode(requestData.ItemId), requestData.PolicyScenario, requestData.PolicyEvaluationInfoEnum);
	}

	internal static ICredentials GetOAuthCredentialsForCurrentUser(string scopes, string authenticationRealm)
	{
		ICredentials credentials = null;
		try
		{
			credentials = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, scopes, authenticationRealm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042260u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[Exception] Failed to get credentials for current user, scope {0}. Exception {1}", scopes, ex.ToString());
		}
		if (credentials != null)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042261u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Credentials for current user: {0}", credentials.ToString());
		}
		return credentials;
	}

	private static string GetAuthenticationRealm()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			throw new ArgumentNullException("ServiceContext.Current cannot be null");
		}
		return SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(current);
	}

	private static string GetRequestHeaderInfo(WebHeaderCollection headers)
	{
		string text = string.Empty;
		if (headers.AllKeys != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text2 in allKeys)
			{
				text = string.Join(",", text, string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
				{
					text2,
					headers[text2]
				}));
			}
		}
		return text;
	}

	private static Tuple<Guid, Guid> GetTenantIds(SPListItem item, string policyStoreUrl, string correlationId, ExecutionLog logger)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Guid? msoTenantId = null;
		Guid? spoTenantId = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
			try
			{
				spoTenantId = SPComplianceUtility.GetTenantId(SPContext.Current.Site);
				msoTenantId = SPComplianceUtility.GetMsoTenantId(val);
				if (!msoTenantId.HasValue || !spoTenantId.HasValue)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "No tenant id available when processing item {0} in web {1} and site {2}", new object[3]
					{
						item.UniqueId,
						item.Web.ID,
						item.Web.Site.ID
					});
					logger.LogOneEntry(TaggingUtilities.ReserveTag(36541445u), "GetComplianceItemPolicyTipFromSubstrate", spoTenantId.ToString(), correlationId.ToString(), ExecutionLog.EventType.Error, "no tenant id", text, null);
					throw new SPException(text);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return new Tuple<Guid, Guid>(spoTenantId.Value, msoTenantId.Value);
	}
}
