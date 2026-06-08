using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM.SearchSubscriptionSettings;

internal static class SearchSubscriptionSettingsUtils
{
	[DataContract]
	public sealed class SearchSubscriptionSettingsPayload
	{
		[DataMember]
		public IDictionary<string, object> Settings { get; set; }
	}

	public static byte[] SerializeSettings(IDictionary<string, object> settings)
	{
		if (settings != null)
		{
			try
			{
				SearchSubscriptionSettingsPayload searchSubscriptionSettingsPayload = new SearchSubscriptionSettingsPayload();
				searchSubscriptionSettingsPayload.Settings = settings;
				SearchSubscriptionSettingsPayload graph = searchSubscriptionSettingsPayload;
				MemoryStream memoryStream = new MemoryStream();
				using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
				{
					DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchSubscriptionSettingsPayload));
					dataContractSerializer.WriteObject(gZipStream, graph);
					gZipStream.Flush();
				}
				return memoryStream.GetBuffer();
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20304792u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Monitorable, "Unable to serialize settings: {0}", Logs.ExceptionInfo(ex3));
			}
		}
		return null;
	}

	public static IDictionary<string, object> DeserializeSettings(byte[] buffer)
	{
		if (buffer != null)
		{
			try
			{
				MemoryStream stream = new MemoryStream(buffer);
				using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchSubscriptionSettingsPayload));
				SearchSubscriptionSettingsPayload searchSubscriptionSettingsPayload = (SearchSubscriptionSettingsPayload)dataContractSerializer.ReadObject(stream2);
				return searchSubscriptionSettingsPayload.Settings;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20304793u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Monitorable, "Unable to deserialize settings: {0}", Logs.ExceptionInfo(ex3));
			}
		}
		return null;
	}
}
