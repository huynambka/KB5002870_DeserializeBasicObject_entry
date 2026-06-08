using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal class MigrationIndexingApiHttpClient : AbstractAzureApiHttpClient, IMigrationIndexingApiClient
{
	private static readonly Regex HttpStatusCodeRegex = new Regex("HTTP/1\\.1 (\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex RetryAfterRegex = new Regex("Retry-After: (\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private readonly TimeSpan RetryAfterDefault = TimeSpan.FromMinutes(5.0);

	internal MigrationIndexingApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, string nodeName, int numberOfFlows)
		: base(messageHandler, (IAzureApiConfiguration)config, nodeName, string.Format(CultureInfo.InvariantCulture, "Azure Migration Broker (Indexing) {0}: ", new object[1] { ((IAzureApiConfiguration)config).FarmId }), "v1.0/batch", false, ((IAzureApiConfiguration)config).FrontendServiceTenant)
	{
		((AbstractAzureApiHttpClient)this).ConnectionLimit = Math.Max(2, numberOfFlows);
	}

	protected override Uri GetEndpointAddress(IAzureRequest request)
	{
		string targetContentFarm = ((MigrationDocument)(object)request).AzureFeedingItem.TargetContentFarm;
		string sCSEndpointUrl = ContentFarmCertManager.Instance.GetTargetContentFarmInfo(targetContentFarm).SCSEndpointUrl;
		return new Uri(sCSEndpointUrl);
	}

	protected override void OnSendDataHttpRequestMessageCreated(HttpRequestMessage message, IAzureRequest request, bool isBatchRequest)
	{
		AzureFeedingItem azureFeedingItem = ((MigrationDocument)(object)request).AzureFeedingItem;
		message.Headers.Add("X-Farm-Label", azureFeedingItem.TargetContentFarm);
		if (!isBatchRequest)
		{
			message.Headers.Add("X-Priority", azureFeedingItem.Priority.ToString());
			message.Headers.Add("X-Correlation-Id", azureFeedingItem.CorrelationId.ToString("B"));
			if (azureFeedingItem.Type == AzureFeedingItem.OperationType.Update)
			{
				message.Headers.Add("X-UpdateGroup", azureFeedingItem.UpdateGroup);
			}
		}
	}

	protected override void OnSendDataHttpRequestContentMessageCreated(HttpContent content, IAzureRequest reply)
	{
		AzureFeedingItem azureFeedingItem = ((MigrationDocument)(object)reply).AzureFeedingItem;
		content.Headers.Add("X-Farm-Label", azureFeedingItem.TargetContentFarm);
		content.Headers.Add("X-Priority", azureFeedingItem.Priority.ToString());
		content.Headers.Add("X-Correlation-Id", azureFeedingItem.CorrelationId.ToString("B"));
		if (azureFeedingItem.Type == AzureFeedingItem.OperationType.Update)
		{
			content.Headers.Add("X-UpdateGroup", azureFeedingItem.UpdateGroup);
		}
	}

	public void SendDocuments(string farm, IList<MigrationDocument> documents)
	{
		if (documents.Any())
		{
			HttpResponseMessage response = ((AbstractAzureApiHttpClient)this).SendData((IList<IAzureRequest>)documents.Cast<IAzureRequest>().ToList(), ((object)EnumUtils.Count<MigrationDocument>(typeof(ResultState), (IEnumerable<MigrationDocument>)documents, (Func<MigrationDocument, object>)((MigrationDocument r) => r.State))).ToString(), true);
			UpdateDocumentsStatus(documents, response);
		}
	}

	private void UpdateDocumentsStatus(IList<MigrationDocument> documents, HttpResponseMessage response)
	{
		string result = response.Content.ReadAsStringAsync().Result;
		if (response.StatusCode == (HttpStatusCode)429)
		{
			TimeSpan timeSpan = RetryAfterDefault;
			if (response.Headers.RetryAfter.Delta.HasValue)
			{
				timeSpan = response.Headers.RetryAfter.Delta.Value;
			}
			DateTime retryAfter = DateTime.UtcNow + timeSpan;
			{
				foreach (MigrationDocument document in documents)
				{
					document.AzureFeedingItem.SetStatusFromIndexingApiResponse(response.StatusCode, retryAfter);
				}
				return;
			}
		}
		IList<MigrationDocumentResult> list = ((documents.Count != 1) ? GetHttpMessages(result) : new MigrationDocumentResult[1]
		{
			new MigrationDocumentResult
			{
				StatusCode = response.StatusCode,
				Content = result
			}
		});
		if (list.Count != documents.Count)
		{
			ULS.SendTraceTag(17319494u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Azure Migration Broker: sent {0} documents but received {1} responses", new object[2] { documents.Count, list.Count });
			throw new InvalidOperationException("Unexpected number of responses received from indexing endpoint");
		}
		int num = 0;
		foreach (MigrationDocumentResult item in list)
		{
			documents[num].AzureFeedingItem.SetStatusFromIndexingApiResponse(item.StatusCode, item.RetryAfter);
			num++;
		}
	}

	private IList<MigrationDocumentResult> GetHttpMessages(string input)
	{
		int num = 38;
		List<MigrationDocumentResult> list = new List<MigrationDocumentResult>();
		if (input.Length < num)
		{
			return list;
		}
		string text = input.Substring(0, num);
		int num2 = num;
		while (num2 < input.Length)
		{
			int num3 = input.IndexOf(text, num2);
			if (num3 == -1)
			{
				break;
			}
			string text2 = input.Substring(num2, num3 - num2);
			MigrationDocumentResult migrationDocumentResult = new MigrationDocumentResult();
			migrationDocumentResult.StatusCode = GetHttpStatusCode(text2);
			if (migrationDocumentResult.StatusCode == HttpStatusCode.OK || migrationDocumentResult.StatusCode == HttpStatusCode.Accepted)
			{
				int num4 = text2.IndexOf("{");
				migrationDocumentResult.Content = text2.Substring(num4, text2.Length - num4 - 1);
			}
			if (migrationDocumentResult.StatusCode == (HttpStatusCode)429)
			{
				Match match = RetryAfterRegex.Match(text2);
				TimeSpan timeSpan = RetryAfterDefault;
				if (match.Success)
				{
					timeSpan = TimeSpan.FromSeconds(int.Parse(match.Groups[1].Value));
				}
				migrationDocumentResult.RetryAfter = DateTime.UtcNow + timeSpan;
			}
			list.Add(migrationDocumentResult);
			num2 = num3 + text.Length;
		}
		return list;
	}

	private HttpStatusCode GetHttpStatusCode(string input)
	{
		Match match = HttpStatusCodeRegex.Match(input);
		if (match.Success)
		{
			return (HttpStatusCode)int.Parse(match.Groups[1].Value);
		}
		ULS.SendTraceTag(8255514u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "{0}Unknown HttpStatusCode : {1}", new object[2]
		{
			((AbstractAzureApiHttpClient)this).LogPrefix,
			input
		});
		return HttpStatusCode.Unused;
	}
}
