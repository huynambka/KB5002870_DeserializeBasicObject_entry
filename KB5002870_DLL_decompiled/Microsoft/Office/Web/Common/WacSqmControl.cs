using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class WacSqmControl
{
	internal delegate BWsaStreamEntry[] SqmStreamSortDelegate(BWsaStreamEntry[] streams);

	internal delegate string SqmLogMessagePostProcessor(string message, int maxMessageLimit);

	private const string KeynoteTransactionId = "KTXN";

	private static IWacSqmAdapter _wacSqmAdapter;

	private const uint AppModeBSqmDatapointId = 8721u;

	private const uint ReadingViewBSqmAppModeId = 1u;

	private const uint EditViewBSqmAppModeId = 2u;

	private const uint EditNewCollabBSqmAppModeId = 16u;

	internal const int ManagedULSMaxMessageLimit = 31000;

	private static Lazy<Guid> LocalSqmMachineId = new Lazy<Guid>(ReadLocalSqmMachineId, LazyThreadSafetyMode.PublicationOnly);

	public static bool BSqmLogsDirectlyToUls => Config.GetValue("BSqmLogsDirectlyToUlsIsEnabled", defaultValue: true);

	public static Guid GetSessionId()
	{
		return GetSessionId(new HttpContextWrapper(HttpContext.Current));
	}

	public static Guid GetSessionId(HttpContextBase context)
	{
		return new Guid(context.Items["X-UserSessionId"] as string);
	}

	public static void GetServerSideBSqmDataPoints(HttpContext context, BWsaData sqmData)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (sqmData == null)
		{
			throw new ArgumentNullException("sqmData");
		}
		IDictionary<Sqm.Datapoint, uint> commonDatapoints = GetWacSqmAdapter().GetCommonDatapoints();
		string text;
		checked
		{
			if (commonDatapoints != null)
			{
				foreach (KeyValuePair<Sqm.Datapoint, uint> item in commonDatapoints)
				{
					sqmData.serverDatapoints.Add((uint)item.Key, item.Value);
				}
			}
			BaseUser baseUser = IdentityEnvironment.UserAdapter.GetBaseUser(context);
			sqmData.userGuid = baseUser.UserGuid;
			sqmData.serverDatapoints.Add(8521u, (uint)(baseUser.IsAuthenticated ? 1 : 2));
			if (context.Request.UserAgent != null && context.Request.UserAgent.IndexOf("KTXN", StringComparison.Ordinal) >= 0)
			{
				sqmData.serverDatapoints.Add(8847u, 2u);
			}
			text = HttpContext.Current.Items["X-UserSessionId"] as string;
		}
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				byte[] array = new Guid(text).ToByteArray();
				uint value = (uint)((array[12] << 24) | (array[13] << 16) | (array[14] << 8) | array[15]);
				sqmData.serverDatapoints.Add(9128u, value);
			}
			catch (FormatException)
			{
			}
		}
		sqmData.EndTime = DateTime.UtcNow.ToFileTimeUtc();
		if (sqmData.StartTime > sqmData.EndTime)
		{
			Log.TraceTag(2476131u, (LogCategory)385, Log.Level.Warning, "SQM StartTime ({0}) is greater than EndTime ({1}), setting EndTime equal to StartTime", DateTime.FromFileTimeUtc(sqmData.StartTime).ToString("o"), DateTime.FromFileTimeUtc(sqmData.EndTime).ToString("o"));
			sqmData.EndTime = sqmData.StartTime;
		}
	}

	public static WacHostId GetWacHostId()
	{
		return GetWacSqmAdapter().WacHostId;
	}

	public static void GetSqmSettings(OfficeApplicationId applicationId, BaseUser user, out bool bsqmEnabled, out bool qosEnabled, out List<uint> qosCriterias)
	{
		qosCriterias = null;
		bool.TryParse(Config.GetValue("BSqmIsOptedIn", bool.FalseString), out bsqmEnabled);
		if (bsqmEnabled && SqmControl.IsSqmThrottled(checked((uint)applicationId), user.IsAuthenticated ? BitConverter.ToInt32(user.UserGuid.ToByteArray(), 12) : 0))
		{
			bsqmEnabled = false;
		}
		qosEnabled = Config.GetValue("SqmQoSEnabled", defaultValue: false);
		bool value = Config.GetValue("SqmQoSExtractionEnabled", defaultValue: false);
		if (bsqmEnabled)
		{
			qosEnabled = value;
		}
		else
		{
			qosEnabled = value & qosEnabled;
		}
		if (!qosEnabled)
		{
			return;
		}
		try
		{
			if (Config.TryGetValue<Dictionary<string, string>>("SqmQoSDataPointList", out var value2))
			{
				List<uint> list = new List<uint>();
				foreach (KeyValuePair<string, string> item in value2)
				{
					if (uint.TryParse(item.Key, out var result))
					{
						list.Add(result);
						continue;
					}
					Log.TraceTag(2433181u, (LogCategory)385, Log.Level.Warning, "Invalid QoS data point {0}.", item.Key);
				}
				if (list.Count > 0)
				{
					qosCriterias = list;
				}
				else
				{
					qosEnabled = false;
				}
			}
			else
			{
				qosEnabled = false;
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(2433182u, (LogCategory)385, Log.Level.Error, "Invalid SqmQoSDataPointList setting with exception {0}.", ex);
			if (ex is NullReferenceException)
			{
				qosEnabled = false;
				qosCriterias = null;
				return;
			}
			throw;
		}
	}

	private static IWacSqmAdapter GetWacSqmAdapter()
	{
		if (_wacSqmAdapter == null)
		{
			_wacSqmAdapter = Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.HostEnvironment.SqmAdapter as IWacSqmAdapter;
			if (_wacSqmAdapter == null)
			{
				throw new InvalidOperationException("SqmAdapter is not an IWacSqmAdapter");
			}
		}
		return _wacSqmAdapter;
	}

	private static Guid ReadLocalSqmMachineId()
	{
		ServiceInstance serviceInstance = ServiceInstanceFinder.GetLocalAgentInstances().FirstOrDefault((ServiceInstance serviceInstance2) => serviceInstance2.SqmMid != Guid.Empty);
		if (serviceInstance == null)
		{
			Log.TraceTag(7459421u, (LogCategory)760, Log.Level.Info, "Unable to read SQM machine id of the local machine");
			return Guid.Empty;
		}
		return serviceInstance.SqmMid;
	}

	public static void LogToUls(BWsaData bwsaData)
	{
		if (!BSqmLogsDirectlyToUls)
		{
			return;
		}
		try
		{
			bool value = Config.GetValue("BSqmLogsPrioritizeWacErrorDialogStream", defaultValue: true);
			bool value2 = Config.GetValue("BSqmLogsTruncateLongMessagesGracefully", defaultValue: true);
			string messageToLog = GetMessageToLog(new HttpContextWrapper(HttpContext.Current), bwsaData, value, value2);
			Log.TraceTag(1946823u, (LogCategory)760, Log.Level.Info, messageToLog);
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(7459422u, (LogCategory)760, ex, "Exception thrown while logging BSQM to ULS: {0}", ex.Message);
			if (ex.IsFatal())
			{
				throw;
			}
		}
	}

	internal static string GetMessageToLog(HttpContextBase context, BWsaData bwsaData, bool prioritizeWacErrorDialogStream, bool truncateLongMessagesGracefully)
	{
		SqmStreamSortDelegate streamSortFunc = (prioritizeWacErrorDialogStream ? new SqmStreamSortDelegate(PrioritizeWacErrorDialogStream) : ((SqmStreamSortDelegate)((BWsaStreamEntry[] streams) => streams)));
		SqmLogMessagePostProcessor logMessagePostProcessorFunc = (truncateLongMessagesGracefully ? new SqmLogMessagePostProcessor(TruncateMessagesThatExceedMaxLogMessageLimitGracefully) : ((SqmLogMessagePostProcessor)((string message, int limit) => message)));
		return GetMessageToLog(context, bwsaData, streamSortFunc, logMessagePostProcessorFunc);
	}

	internal static string GetMessageToLog(HttpContextBase context, BWsaData bwsaData, SqmStreamSortDelegate streamSortFunc, SqmLogMessagePostProcessor logMessagePostProcessorFunc)
	{
		StringBuilder stringBuilder = new StringBuilder(500);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SID:{0} UID:{1} ST:{2} ET:{3} MID:{4}", GetSessionId(context).ToString("B", CultureInfo.InvariantCulture), "(REDACTED)", DateTime.FromFileTimeUtc(bwsaData.StartTime), DateTime.FromFileTimeUtc(bwsaData.EndTime), LocalSqmMachineId.Value.ToString("B", CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(bwsaData.FlightId))
		{
			string[] array = bwsaData.FlightId.Split(';');
			foreach (string text in array)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " FID:{0}", new object[1] { text });
			}
		}
		BWsaDatapoint[] wsaDatapoints = bwsaData.wsaDatapoints;
		foreach (BWsaDatapoint bWsaDatapoint in wsaDatapoints)
		{
			AddDataPoint(stringBuilder, bWsaDatapoint.Id, bWsaDatapoint.Tic, bWsaDatapoint.Val);
		}
		foreach (KeyValuePair<uint, uint> serverDatapoint in bwsaData.serverDatapoints)
		{
			AddDataPoint(stringBuilder, serverDatapoint.Key, 2u, serverDatapoint.Value);
		}
		BWsaStreamEntry[] array2 = streamSortFunc(bwsaData.wsaStreams);
		checked
		{
			foreach (BWsaStreamEntry bWsaStreamEntry in array2)
			{
				if (bWsaStreamEntry.Rows.Length == 0)
				{
					continue;
				}
				int num = bWsaStreamEntry.Rows[0].Vals.Length;
				if (num <= 0)
				{
					continue;
				}
				WsaStreamRow[] rows = bWsaStreamEntry.Rows;
				foreach (WsaStreamRow wsaStreamRow in rows)
				{
					AddDataPoint(stringBuilder, bWsaStreamEntry.Id, wsaStreamRow.Tic, wsaStreamRow.Vals[0]);
					if (wsaStreamRow.Vals.Length != num)
					{
						throw new ArgumentException($"rows in a stream {bWsaStreamEntry.Id} don't have the same number of values", "bwsaData");
					}
					for (int k = 0; k < wsaStreamRow.Vals.Length; k++)
					{
						AddDataPointExtra(stringBuilder, k + 1, wsaStreamRow.Vals[k]);
					}
				}
			}
			string message = stringBuilder.ToString();
			return logMessagePostProcessorFunc(message, 31000);
		}
	}

	internal static BWsaStreamEntry[] PrioritizeWacErrorDialogStream(BWsaStreamEntry[] streams)
	{
		if (streams == null || streams.Length == 0)
		{
			return streams;
		}
		List<BWsaStreamEntry> list = new List<BWsaStreamEntry>(streams.Length);
		IEnumerable<BWsaStreamEntry> collection = streams.Where((BWsaStreamEntry x) => x.Id == 9134);
		IEnumerable<BWsaStreamEntry> collection2 = streams.Where((BWsaStreamEntry x) => x.Id != 9134);
		list.AddRange(collection);
		list.AddRange(collection2);
		streams = list.ToArray();
		return streams;
	}

	public static string TruncateMessagesThatExceedMaxLogMessageLimitGracefully(string message, int maxMessageLimit)
	{
		if (message.Length >= maxMessageLimit)
		{
			int num = message.LastIndexOf(" ", checked(maxMessageLimit - 1), StringComparison.InvariantCulture);
			if (num > 0)
			{
				int length = message.Length;
				message = message.Substring(0, num);
				Log.TraceTag(23343256u, (LogCategory)760, Log.Level.Info, $"Truncated ah1th tag : original={length}, truncated={message.Length} chars");
			}
			else
			{
				Log.TraceTag(23343257u, (LogCategory)760, Log.Level.Error, $"Could not understand ah1th message format : {message}");
			}
		}
		return message;
	}

	private static void AddDataPointExtra(StringBuilder sb, int position, uint value)
	{
		sb.AppendFormat(CultureInfo.InvariantCulture, ",V{0}:{1}", new object[2] { position, value });
	}

	private static void AddDataPoint(StringBuilder sb, uint id, uint ticks, uint value)
	{
		sb.AppendFormat(CultureInfo.InvariantCulture, " ID:{0},T:{1},V:{2}", new object[3] { id, ticks, value });
	}

	public static void LogSessionDataForWarmSignalsPipeline(HttpContextBase context, BWsaData bwsaData)
	{
		LogSessionDataForWarmSignalsPipeline(context, bwsaData, (IQosErrorClassification)(object)QosErrorClassification.Instance, Config.GetValue("BSqmSessionDataForWarmDataSignalsPipelineIsEnabled", defaultValue: true), Config.GetValue("BSqmSessionDataExcelModeFixupIsEnabled", defaultValue: true), Config.GetValue("BSqmSessionDataWordModeFixupIsEnabled", defaultValue: true));
	}

	internal unsafe static void LogSessionDataForWarmSignalsPipeline(HttpContextBase context, BWsaData bwsaData, IQosErrorClassification qosErrorClassification, bool bSqmSessionDataForWarmDataSignalsPipelineIsEnabled, bool bSqmSessionDataExcelModeFixupIsEnabled, bool bSqmSessionDataWordModeFixupIsEnabled)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Invalid comparison between Unknown and I4
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected I4, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Invalid comparison between Unknown and I4
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Invalid comparison between Unknown and I4
		if (!bSqmSessionDataForWarmDataSignalsPipelineIsEnabled)
		{
			return;
		}
		string value = context.Request.Headers["X-UserSessionId"];
		if (!string.IsNullOrEmpty(value))
		{
			Log.CorrelationAdd("UserSessionId", value);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Dictionary<string, object> dictionary2 = DataMiningLoggingUtils.ReadJsonString<object>(context.Request.Headers["X-SessionStartInfo-Json"]);
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, item.Key, item.Value);
			}
		}
		if (Config.GetValue("DataPlumberInfoInBexqvEnabled", defaultValue: false))
		{
			Dictionary<string, string> dictionary3 = DataMiningLoggingUtils.ReadJsonString<string>(context.Request.Headers["X-DataPlumber-Json"]);
			if (dictionary3 != null)
			{
				foreach (KeyValuePair<string, string> item2 in dictionary3)
				{
					DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, item2.Key, item2.Value);
				}
			}
		}
		if (!string.IsNullOrEmpty(bwsaData.FlightId))
		{
			List<string> value2 = new List<string>(bwsaData.FlightId.Split(';'));
			DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "Flights", value2);
		}
		List<object> list = new List<object>();
		HashSet<uint> hashSet = new HashSet<uint> { 0u };
		QosErrorType val = (QosErrorType)0;
		string text = "NoError";
		bool value3 = Config.GetValue("ErrorInfoIsJsonInBexqv", defaultValue: true);
		foreach (BWsaStreamEntry item3 in bwsaData.wsaStreams.Where((BWsaStreamEntry bsqmStream) => bsqmStream.Id == 9134))
		{
			WsaStreamRow[] rows = item3.Rows;
			foreach (WsaStreamRow wsaStreamRow in rows)
			{
				if (wsaStreamRow.Vals == null || wsaStreamRow.Vals.Length == 0)
				{
					continue;
				}
				uint num2 = wsaStreamRow.Vals[0];
				if (!hashSet.Add(num2))
				{
					continue;
				}
				QosError errorById = qosErrorClassification.GetErrorById(num2);
				if (errorById != null)
				{
					QosErrorType errorTypeById = qosErrorClassification.GetErrorTypeById(num2);
					if (value3)
					{
						list.Add(FormatJsonErrorObject(num2, errorTypeById, errorById.ErrorName));
					}
					else
					{
						list.Add(GetErrorPrefix(errorTypeById) + errorById.ErrorName);
					}
					switch (errorTypeById - 1)
					{
					case 2:
						val = (QosErrorType)3;
						text = $"{errorById.ErrorName} ({num2})";
						break;
					case 1:
						if ((int)val == 0 || (int)val == 1)
						{
							val = (QosErrorType)2;
							text = $"{errorById.ErrorName} ({num2})";
						}
						break;
					case 0:
						if ((int)val == 0)
						{
							val = (QosErrorType)1;
						}
						break;
					}
				}
				else if (value3)
				{
					list.Add(FormatJsonErrorObject(num2));
				}
				else
				{
					list.Add(num2.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
		if (Config.GetValue("LogEndTimeUtcSessionDurationMsIsEnabled", defaultValue: false))
		{
			string key = "EndTimeUtc";
			string key2 = "StartTimeUtc";
			dictionary.Add(key, DateTime.UtcNow.ToString("o"));
			if (dictionary.ContainsKey(key2) && dictionary[key2] != null)
			{
				DateTime dateTime = DateTime.ParseExact(dictionary[key2].ToString(), "o", CultureInfo.InvariantCulture, DateTimeStyles.None);
				long num3 = checked((long)(DateTime.ParseExact(dictionary[key].ToString(), "o", CultureInfo.InvariantCulture, DateTimeStyles.None) - dateTime).TotalMilliseconds);
				dictionary.Add("SessionDurationMs", num3);
			}
		}
		if (list.Count > 0)
		{
			dictionary.Add("Errors", list);
		}
		if ((int)val != 0 && (int)val != 4)
		{
			dictionary.Add("ErrorClass", ((object)(*(QosErrorType*)(&val))/*cast due to .constrained prefix*/).ToString());
		}
		BWsaDatapoint bWsaDatapoint = bwsaData.wsaDatapoints.FirstOrDefault((BWsaDatapoint bSqmDatapoint) => bSqmDatapoint.Id == 9086);
		if (bWsaDatapoint != null)
		{
			dictionary.Add("PLT", bWsaDatapoint.Val);
		}
		dictionary = FixUpModeInLoggingData(dictionary, bwsaData, bSqmSessionDataExcelModeFixupIsEnabled, bSqmSessionDataWordModeFixupIsEnabled);
		string text2 = (dictionary.ContainsKey("Application") ? dictionary["Application"].ToString() : "");
		string text3 = (dictionary.ContainsKey("UserSessionApplicationMode") ? dictionary["UserSessionApplicationMode"].ToString() : "");
		SessionEnd.LogEvent((LogCategory)385, text, text2 + "-" + text3, text2, dictionary.ContainsKey("ApplicationLCID") ? dictionary["ApplicationLCID"].ToString() : "", dictionary.ContainsKey("ApplicationModeExtended") ? dictionary["ApplicationModeExtended"].ToString() : "", dictionary.ContainsKey("ApplicationVersion") ? dictionary["ApplicationVersion"].ToString() : "", dictionary.ContainsKey("ARRVersion") ? dictionary["ARRVersion"].ToString() : "", dictionary.ContainsKey("Browser") ? dictionary["Browser"].ToString() : "", dictionary.ContainsKey("BrowserMajorVersion") ? dictionary["BrowserMajorVersion"].ToString() : "", dictionary.ContainsKey("ErrorClass") ? dictionary["ErrorClass"].ToString() : "", dictionary.ContainsKey("FileExtension") ? dictionary["FileExtension"].ToString() : "", dictionary.ContainsKey("Host") ? dictionary["Host"].ToString() : "", dictionary.ContainsKey("IsCoauthSession") ? dictionary["IsCoauthSession"].ToString() : "", dictionary.ContainsKey("IsSynthetic") ? dictionary["IsSynthetic"].ToString() : "", dictionary.ContainsKey("Ring") ? dictionary["Ring"].ToString() : "", dictionary.ContainsKey("RoutedVia") ? dictionary["RoutedVia"].ToString() : "", text3, dictionary.ContainsKey("WACDatacenter") ? dictionary["WACDatacenter"].ToString() : "", ((int)val == 3 || (int)val == 2) ? ActivityResult.Failure : ActivityResult.Success, (string)null, SystemHealthDataSource.Passive, "");
		string traceMessage = DataMiningLoggingUtils.FormatValuesWithoutFriendlyText(dictionary);
		Log.TraceTag(17921045u, (LogCategory)904, Log.Level.Info, traceMessage);
	}

	private static string GetErrorPrefix(QosErrorType errorType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (errorType - 1) switch
		{
			2 => "CA_", 
			1 => "ACE_", 
			0 => "ICE_", 
			_ => "", 
		};
	}

	private static Dictionary<string, string> FormatJsonErrorObject(uint errorId, QosErrorType? errorType = null, string errorName = null)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		return new Dictionary<string, string>
		{
			{
				"ErrorId",
				errorId.ToString(CultureInfo.InvariantCulture)
			},
			{
				"ErrorName",
				string.IsNullOrEmpty(errorName) ? errorId.ToString(CultureInfo.InvariantCulture) : errorName
			},
			{
				"ErrorType",
				errorType.HasValue ? ((object)errorType.GetValueOrDefault()/*cast due to .constrained prefix*/).ToString() : ((object)(QosErrorType)4/*cast due to .constrained prefix*/).ToString()
			}
		};
	}

	internal static Dictionary<string, object> FixUpModeInLoggingData(Dictionary<string, object> loggingData, BWsaData bwsaData, bool bSqmSessionDataExcelModeFixupIsEnabled, bool bSqmSessionDataWordModeFixupIsEnabled)
	{
		if (loggingData == null || bwsaData?.wsaDatapoints == null || !(bSqmSessionDataExcelModeFixupIsEnabled || bSqmSessionDataWordModeFixupIsEnabled))
		{
			return loggingData;
		}
		BWsaDatapoint bWsaDatapoint = bwsaData.wsaDatapoints.FirstOrDefault((BWsaDatapoint bSqmDatapoint) => bSqmDatapoint.Id == 59);
		BWsaDatapoint bWsaDatapoint2 = bwsaData.wsaDatapoints.FirstOrDefault((BWsaDatapoint bSqmDatapoint) => bSqmDatapoint.Id == 8721);
		if (loggingData.ContainsKey("Application") && loggingData.ContainsKey("ApplicationModeExtended") && bWsaDatapoint != null && bWsaDatapoint2 != null)
		{
			if (bSqmSessionDataExcelModeFixupIsEnabled && (string)loggingData["Application"] == "Excel" && bWsaDatapoint.Val == 83)
			{
				FixUpModeForExcel(loggingData, bWsaDatapoint2);
			}
			else if (bSqmSessionDataWordModeFixupIsEnabled && (string)loggingData["Application"] == "Word" && bWsaDatapoint.Val == 82)
			{
				FixUpModeForWord(loggingData);
			}
		}
		return loggingData;
	}

	private static void FixUpModeForWord(Dictionary<string, object> loggingData)
	{
		string text = (string)loggingData["ApplicationModeExtended"];
		if (text.Equals("UNIFIED_EDIT", StringComparison.OrdinalIgnoreCase) || text.Equals("UNIFIED_NEW", StringComparison.OrdinalIgnoreCase) || text.Equals("UNIFIED_READ", StringComparison.OrdinalIgnoreCase) || text.Equals("UNIFIED_REVIEW", StringComparison.OrdinalIgnoreCase))
		{
			loggingData["UserSessionApplicationMode"] = "Unified";
		}
	}

	private static void FixUpModeForExcel(Dictionary<string, object> loggingData, BWsaDatapoint appModeDatapoint)
	{
		string text = (string)loggingData["ApplicationModeExtended"];
		if (appModeDatapoint.Val == 2 || appModeDatapoint.Val == 16)
		{
			if (text.Equals("VIEW", StringComparison.OrdinalIgnoreCase) || text.Equals("UNIFIED", StringComparison.OrdinalIgnoreCase))
			{
				loggingData["ApplicationModeExtended"] = "EDIT";
			}
			else if (!text.Equals("EDIT", StringComparison.OrdinalIgnoreCase))
			{
				Log.TraceTag(34451530u, (LogCategory)904, Log.Level.Info, "Excel unexpected app mode: {0}. AppModeDatapoint: {1}", text, appModeDatapoint.Val.ToString());
			}
		}
		else if (appModeDatapoint.Val == 1)
		{
			if (text.Equals("EDIT", StringComparison.OrdinalIgnoreCase) || text.Equals("UNIFIED", StringComparison.OrdinalIgnoreCase))
			{
				loggingData["ApplicationModeExtended"] = "VIEW";
			}
			else if (!text.Equals("VIEW", StringComparison.OrdinalIgnoreCase))
			{
				Log.TraceTag(34451531u, (LogCategory)904, Log.Level.Info, "Excel unexpected app mode: {0}. AppModeDatapoint: {1}", text, appModeDatapoint.Val.ToString());
			}
		}
		else
		{
			Log.TraceTag(34451532u, (LogCategory)904, Log.Level.Info, "Excel unexpected appModeDatapoint: {0}", appModeDatapoint.Val.ToString());
		}
	}
}
