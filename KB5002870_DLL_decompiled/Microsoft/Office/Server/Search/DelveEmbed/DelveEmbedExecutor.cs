using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveEmbed.DataAccess;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal class DelveEmbedExecutor
{
	private readonly DelveEmbedContext delveEmbedContext;

	private readonly HttpContext httpContext;

	public DelveEmbedExecutor(HttpContext context)
	{
		delveEmbedContext = new DelveEmbedContext(context);
		httpContext = HttpContext.Current;
	}

	public async Task<EmbedItem> GetEmbedDataAsync(int version, Uri url, string locale)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveEmbed-Request-GetEmbedData", TaggingUtilities.ReserveTag(8409732u), TaggingUtilities.ReserveTag(8409733u), TaggingUtilities.ReserveTag(8409734u), (SPLogType)0);
		Stopwatch stopWatch = Stopwatch.StartNew();
		bool success = false;
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				if (url == null)
				{
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8409735u), "URL must be provided.");
					throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.URLNotFoundInDelveEmbedRequest, "Embed request contains null url");
				}
				DelveEmbedContext.SetUserLocale(locale);
				DelveEmbedProviderVersion1 delveEmbedProvider = new DelveEmbedProviderVersion1(delveEmbedContext);
				EmbedItem item = await delveEmbedProvider.GetEmbedDocumentRepresentation(url).ConfigureAwait(continueOnCapturedContext: false);
				if (item != null)
				{
					EmbedItem result = ConvertToVersion(item, version);
					success = true;
					monitor.Success();
					return result;
				}
				throw new DelveEmbedInternalServerErrorException(DelveEmbedErrorCode.EmbedNotGeneratedForUnexpectedReason, "Embed for requested URL is not generated");
			}
			catch (Exception e)
			{
				monitor.DelveEmbedFailure(e, TaggingUtilities.ReserveTag(8409736u), TaggingUtilities.ReserveTag(8409737u));
				throw;
			}
		}
		finally
		{
			CreateUsageLogData(success, stopWatch, version, "DelveEmbed");
		}
	}

	private static T ConvertToVersion<T>(T value, int version) where T : IVersionable<T>
	{
		if (version < 1)
		{
			return value.ToVersion(version);
		}
		return value;
	}

	private void CreateUsageLogData(bool success, Stopwatch stopWatch, int version, string callerName, params KeyValuePair<string, string>[] parameters)
	{
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("apiversion", version.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("milliseconds", stopWatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("success", success.ToString(CultureInfo.InvariantCulture));
			Dictionary<string, string> dictionary2 = dictionary;
			string value = httpContext.Request.QueryString["ctx"];
			if (!string.IsNullOrEmpty(value))
			{
				dictionary2["ctx"] = value;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				KeyValuePair<string, string> keyValuePair = parameters[i];
				dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
			}
			string text = JsonConvert.SerializeObject((object)dictionary2);
			string output = string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { callerName, text });
			ULS.SendTraceTag(8409738u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, output);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8409739u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "CreateusageLogData for {0} failed with exception {1}", callerName, ex);
		}
	}
}
