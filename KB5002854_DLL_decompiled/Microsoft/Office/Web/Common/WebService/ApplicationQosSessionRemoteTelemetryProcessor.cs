using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.Web.Common.Telemetry;

namespace Microsoft.Office.Web.Common.WebService;

public class ApplicationQosSessionRemoteTelemetryProcessor : ARemoteTelemetryPayloadProcessor
{
	public override HttpStatusCode ProcessTelemetryPayload(string payloadJson)
	{
		if (!string.IsNullOrEmpty(payloadJson))
		{
			QosSession qosSession = DeserializePayload(payloadJson);
			if (qosSession != null)
			{
				try
				{
					HealthRecorder.Record(qosSession);
					return HttpStatusCode.OK;
				}
				catch (Exception arg)
				{
					Log.TraceTag(36491537u, (LogCategory)913, Log.Level.Error, $"Failed to record qos session: {arg}");
				}
			}
		}
		return HttpStatusCode.BadRequest;
	}

	public QosSession DeserializePayload(string payloadJson)
	{
		QosSession result = null;
		try
		{
			DataContractJsonSerializer dataContractJsonSerializer = CreateSerializer();
			using MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(payloadJson));
			result = (QosSession)dataContractJsonSerializer.ReadObject(stream);
		}
		catch (Exception arg)
		{
			Log.TraceTag(36315525u, (LogCategory)913, Log.Level.Error, $"Failed to deserialize remote telemetry Qos payload json: {arg}");
		}
		return result;
	}

	internal static DataContractJsonSerializer CreateSerializer()
	{
		DataContractJsonSerializerSettings settings = new DataContractJsonSerializerSettings
		{
			UseSimpleDictionaryFormat = true
		};
		return new DataContractJsonSerializer(typeof(QosSession), settings);
	}
}
