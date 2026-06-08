using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class FlowTriggerActionHandler : BaseActionHandler
{
	private const int MAX_FLOW_URL_LENGTH = 1000;

	private const int MAX_FLOW_POST_LENGTH = 3000;

	private const string FLOW_HOST_PREFIX = "logic.azure.com";

	private const string REQUEST_METHOD = "POST";

	private const string REQUEST_CONTENT_TYPE = "application/json";

	private const int REQUEST_TIMEOUT = 1000;

	private const string NAME_FIELD_KEY = "name";

	private const string URL_FIELD_KEY = "url";

	private const string PARAMETERS_FIELD_KEY = "parameters";

	private const string PARAMETERS_POST_BODY_KEY = "parameters";

	private const string WEB_URL_POST_BODY_KEY = "webUrl";

	private const string WEB_TITLE_POST_BODY_KEY = "webTitle";

	private const string WEB_DESCRIPTION_POST_BODY_KEY = "webDescription";

	private const string CREATOR_EMAIL_POST_BODY_KEY = "creatorEmail";

	private const string CREATOR_NAME_POST_BODY_KEY = "creatorName";

	private const string CREATED_TIME_UTC_POST_BODY_KEY = "createdTimeUTC";

	public override string Verb => "triggerFlow";

	public override bool IsWebReusable => true;

	public FlowTriggerActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (!TryToObject<string>(SafelyGetToken(action, "name"), out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			objectOfDesiredType = string.Empty;
		}
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_FlowTrigger", objectOfDesiredType);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		yield return onExecuteInternal(web, action, binaryDataDict);
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("FlowTriggerActionHandler.onExecute", TaggingUtilities.ReserveTag(24524831u), TaggingUtilities.ReserveTag(24524832u), TaggingUtilities.ReserveTag(24524833u));
		try
		{
			JToken val = SafelyGetToken(action, "url");
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179158u), "Missing argument url");
				return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
			}
			if (!TryToObject<string>(val, out var objectOfDesiredType) || objectOfDesiredType == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179159u), "Incorrect type url");
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524835u), "FlowTriggerActionHandler.onExecute: Web was null");
				return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
			}
			Uri uri = null;
			try
			{
				uri = new Uri(objectOfDesiredType);
			}
			catch (UriFormatException ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524864u), ex);
			}
			if (uri == null)
			{
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			if (!uri.IsAbsoluteUri || !uri.Host.EndsWith("logic.azure.com", StringComparison.OrdinalIgnoreCase) || objectOfDesiredType.Length > 1000)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524865u), "FlowTriggerActionHandler.onExecute: invalid post url");
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			JObject val2 = new JObject();
			val2["webUrl"] = JToken.op_Implicit(web.Url);
			val2["webTitle"] = JToken.op_Implicit(web.Title);
			val2["webDescription"] = JToken.op_Implicit(web.Description);
			SPUser sPUser = null;
			try
			{
				sPUser = web.Author;
			}
			catch (SPException ex2)
			{
				if (ex2.ErrorCode == -2146232832)
				{
					ULS.SendTraceTag(35780195u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FlowTriggerActionHandler.onExecute: Failed to retrieve web author");
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35780224u), ex2);
				}
			}
			if (sPUser != null)
			{
				val2["creatorEmail"] = JToken.op_Implicit(sPUser.EmailWithFallback);
				val2["creatorName"] = JToken.op_Implicit(sPUser.Name);
			}
			else
			{
				val2["creatorEmail"] = JToken.op_Implicit(string.Empty);
				val2["creatorName"] = JToken.op_Implicit(string.Empty);
			}
			val2["createdTimeUTC"] = JToken.op_Implicit(web.Created.ToString(web.UICulture.DateTimeFormat));
			if (action.additionalData.TryGetValue("parameters", out var value) && value != null && (int)value.Type == 1)
			{
				JToken val3 = value.DeepClone();
				val2["parameters"] = val3;
			}
			string text = ((object)val2).ToString();
			if (text.Length > 3000)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24524866u), "FlowTriggerActionHandler.onExecute: post length too long");
				return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
			}
			return CreateAndSendRequest(uri, web, ((object)val2).ToString(), sPReliabilityMonitor);
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35780225u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private StageExecutionOutcome CreateAndSendRequest(Uri postUri, SPWeb web, string body, SPReliabilityMonitor monitor)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			if (!(SPWebRequest.SafeCreateWithoutContext(postUri, web, typeof(FlowTriggerActionHandler), "FlowTriggerActionHandler") is HttpWebRequest httpWebRequest2))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524867u), "FlowTriggerActionHandler.onExecute: failed to generate web request");
				return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
			}
			httpWebRequest2.Method = "POST";
			httpWebRequest2.Timeout = 1000;
			httpWebRequest2.ContentType = "application/json";
			using (Stream requestStream = httpWebRequest2.GetRequestStream())
			{
				WriteRequestPayload(requestStream, body);
			}
			using WebResponse webResponse = httpWebRequest2.GetResponse();
			return HandleResponse(webResponse as HttpWebResponse, monitor);
		}
		catch (WebException ex)
		{
			using WebResponse webResponse2 = ex.Response;
			return HandleResponse(webResponse2 as HttpWebResponse, monitor, ex);
		}
		catch (Exception ex2)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524868u), ex2);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private StageExecutionOutcome HandleResponse(HttpWebResponse httpResponse, SPReliabilityMonitor monitor, Exception exception = null)
	{
		if (httpResponse == null)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524869u), "FlowTriggerActionHandler.onExecute: didn't get HttpWebResponse", GetFailureInfo(null, exception));
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		int statusCode = (int)httpResponse.StatusCode;
		if (statusCode < 200 || statusCode >= 300)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24524870u), "FlowTriggerActionHandler.onExecute: didn't get HttpWebResponse", GetFailureInfo(httpResponse.StatusCode, exception));
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
		monitor.Success();
		return CommonOutcomes(PrefabOutcomes.SUCCESS);
	}

	private Dictionary<string, object> GetFailureInfo(HttpStatusCode? statusCode, Exception exception)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["statusCode"] = (statusCode.HasValue ? statusCode.Value.ToString() : string.Empty);
		dictionary["exception"] = ((exception != null) ? exception.ToString() : string.Empty);
		return dictionary;
	}

	private void WriteRequestPayload(Stream requestStream, string body)
	{
		using StreamWriter streamWriter = new StreamWriter(requestStream);
		streamWriter.Write(body);
	}
}
