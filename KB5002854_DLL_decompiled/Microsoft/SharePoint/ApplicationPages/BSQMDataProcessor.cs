using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal class BSQMDataProcessor
{
	internal class ClientInfo
	{
		public string Browser { get; set; }

		public string OperatingSystem { get; set; }

		public string ScreenResolution { get; set; }

		public string MobileDevice { get; set; }

		public string IP { get; set; }

		public override string ToString()
		{
			return Browser + ";" + OperatingSystem + ";" + ScreenResolution + ";" + MobileDevice + ";" + IP;
		}
	}

	private readonly BWsaData m_sqmData;

	private IServerSimpleLogging m_logger;

	private bool m_hasError;

	private string m_errorMessages = string.Empty;

	private bool m_isClientPerf;

	private static Dictionary<int, string> BrowserIdMapping = new Dictionary<int, string>
	{
		{ 6, "Chrome" },
		{ 5, "Opera" },
		{ 4, "Safari" },
		{ 3, "Firefox" },
		{ 2, "IE" },
		{ 1, "Any Other" },
		{ 0, "Unknown" }
	};

	private static Dictionary<int, string> OperatingSystemMapping = new Dictionary<int, string>
	{
		{ 7, "AppleiOS" },
		{ 6, "Linux" },
		{ 5, "Leopard" },
		{ 4, "MAC" },
		{ 3, "Windows Mobile" },
		{ 2, "Windows" },
		{ 1, "Any Other" },
		{ 0, "Unknown" }
	};

	private static Dictionary<int, string> mobileDeviceMapping = new Dictionary<int, string>
	{
		{ 3, "IpodTouch" },
		{ 2, "Ipad" },
		{ 1, "IPhone" },
		{ 0, "Unknown" }
	};

	private static readonly Guid s_addPUIDToRUMOneKillSwitchId = new Guid("5DF14E29-2BBE-4CFD-84CC-28F434AAE8EA");

	internal BSQMDataProcessor(BWsaData sqmData, IServerSimpleLogging logger)
	{
		if (sqmData == null)
		{
			throw new ArgumentNullException("sqmData");
		}
		if (logger == null)
		{
			throw new ArgumentNullException("logger");
		}
		m_sqmData = sqmData;
		m_logger = logger;
	}

	internal BSQMDataProcessor(BWsaData sqmData)
		: this(sqmData, new ServerSimpleLogging())
	{
	}

	private static string GetMapping(Dictionary<int, string> mapping, int value)
	{
		if (!mapping.ContainsKey(value))
		{
			return string.Empty;
		}
		return mapping[value];
	}

	internal ClientInfo GetClientInfo()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected I4, but got Unknown
		ClientInfo clientInfo = new ClientInfo();
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			clientInfo.IP = HttpContext.Current.Request.UserHostAddress;
		}
		BWsaDatapoint[] wsaDatapoints = m_sqmData.wsaDatapoints;
		foreach (BWsaDatapoint bWsaDatapoint in wsaDatapoints)
		{
			SQMDP val = (SQMDP)bWsaDatapoint.Id;
			uint val2 = bWsaDatapoint.Val;
			SQMDP val3 = val;
			if ((int)val3 != 7982)
			{
				if ((int)val3 != 8049)
				{
					switch (val3 - 9411)
					{
					case 0:
					{
						ushort num = (ushort)(val2 & 0xFFFF);
						ushort num2 = (ushort)((val2 >> 16) & 0xFFFF);
						string screenResolution = num + "x" + num2;
						clientInfo.ScreenResolution = screenResolution;
						break;
					}
					case 1:
					{
						string mapping = GetMapping(mobileDeviceMapping, (int)val2);
						clientInfo.MobileDevice = mapping;
						break;
					}
					}
				}
				else
				{
					ushort value = (ushort)((val2 >> 24) & 0x1F);
					string mapping2 = GetMapping(OperatingSystemMapping, value);
					clientInfo.OperatingSystem = mapping2;
				}
			}
			else
			{
				ushort value2 = (ushort)((val2 >> 24) & 0xF);
				ushort num3 = (ushort)((val2 >> 16) & 0xFF);
				string mapping3 = GetMapping(BrowserIdMapping, value2);
				clientInfo.Browser = mapping3 + num3;
			}
		}
		return clientInfo;
	}

	private Guid GetGuid(string correlationId)
	{
		if (!Guid.TryParse(correlationId, out var result))
		{
			return Guid.Empty;
		}
		return result;
	}

	private BWsaStreamEntry GetSimpleLoggingStream()
	{
		if (m_sqmData.wsaStreams != null)
		{
			BWsaStreamEntry[] wsaStreams = m_sqmData.wsaStreams;
			foreach (BWsaStreamEntry bWsaStreamEntry in wsaStreams)
			{
				if (bWsaStreamEntry.Id == 1234)
				{
					return bWsaStreamEntry;
				}
			}
		}
		return null;
	}

	internal void ProcessData()
	{
		Guid guid = GetGuid(m_sqmData.CorrelationId);
		BWsaStreamEntry simpleLoggingStream = GetSimpleLoggingStream();
		if (simpleLoggingStream != null && simpleLoggingStream.Rows != null)
		{
			WsaStreamRow[] rows = simpleLoggingStream.Rows;
			foreach (WsaStreamRow streamRow in rows)
			{
				try
				{
					m_isClientPerf = false;
					ProcessStreamRow(streamRow, guid);
				}
				catch (ArgumentException ex)
				{
					m_hasError = true;
					m_errorMessages += ex.ToString();
					if (m_isClientPerf)
					{
						ULS.SendTraceTag(7694170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Error in processing ClientPerf RUM data to UserEngagement: " + m_errorMessages);
					}
				}
			}
		}
		if (m_hasError)
		{
			throw new ArgumentException(m_errorMessages);
		}
	}

	private void ProcessStreamRow(WsaStreamRow streamRow, Guid correlationID)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("BSQMDataProcessor.ProcessStreamRow");
		try
		{
			if (streamRow == null)
			{
				m_hasError = true;
				m_errorMessages += "Null stream row. Incomplete data.";
				return;
			}
			object[] vals = streamRow.Vals;
			if (vals == null)
			{
				m_hasError = true;
				m_errorMessages += "Simple Logging Stream Row Vals is null. Incomplete data.";
				return;
			}
			if ((long)vals.Length < 2L)
			{
				m_hasError = true;
				m_errorMessages += "Simple logging stream row incomplete.";
				return;
			}
			string text = (string)vals[0];
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text2 = (string)vals[1];
			if (string.Equals(text2, "ClientPerf", StringComparison.OrdinalIgnoreCase))
			{
				m_isClientPerf = true;
			}
			if (text == "V1")
			{
				if (((long)vals.Length - 2L) % 2 != 0)
				{
					m_hasError = true;
					m_errorMessages += "Simple Logging Stream Row key-value pair incomplete";
					return;
				}
				uint num;
				for (num = 2u; num < vals.Length; num++)
				{
					string text3 = (string)vals[num];
					if (string.IsNullOrEmpty(text3))
					{
						break;
					}
					num++;
					object value = vals[num];
					dictionary.Add(text3, value);
				}
				AddCustomPropertiesForSchema(text2, dictionary);
				WriteLog(text2, dictionary, correlationID);
				return;
			}
			for (int i = 2; i < vals.Length; i++)
			{
				string text4 = (string)vals[i];
				dictionary = new Dictionary<string, object>();
				text4 = text4.Replace("\\", "");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				try
				{
					dictionary = (Dictionary<string, object>)javaScriptSerializer.DeserializeObject(text4);
					AddCustomPropertiesForSchema(text2, dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4334465u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Error in ProcessStreamRow: " + ex.Message);
					continue;
				}
				WriteLog(text2, dictionary, correlationID);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddCustomPropertiesForSchema(string eventName, Dictionary<string, object> customProperties)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected I4, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		switch (eventName)
		{
		case "UserEngagement":
			SetOOBUserEngagementProperties(customProperties);
			if (!customProperties.ContainsKey("Source"))
			{
				customProperties.Add("Source", "Client");
			}
			if (customProperties.ContainsKey("ClientTime"))
			{
				try
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					Dictionary<string, object> dictionary = ((!customProperties.ContainsKey("Properties") || string.IsNullOrWhiteSpace((string)customProperties["Properties"])) ? new Dictionary<string, object>() : ((Dictionary<string, object>)javaScriptSerializer.DeserializeObject((string)customProperties["Properties"])));
					dictionary["ClientTime"] = GetClientTime(customProperties["ClientTime"]).ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
					customProperties["Properties"] = javaScriptSerializer.Serialize(dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6149984u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, string.Concat("Error in Serliazing JSON Property bag: ", customProperties["Properties"], " with error: ", ex.Message));
				}
			}
			if (customProperties.ContainsKey("LogType") && customProperties["LogType"] is int)
			{
				SPLogType val = (SPLogType)customProperties["LogType"];
				SPLogType val2 = val;
				switch ((int)val2)
				{
				case 0:
				case 1:
					customProperties["LogType"] = ((object)val).ToString();
					break;
				}
			}
			break;
		case "ReliabilityLog":
			if (customProperties.ContainsKey("ClientTime"))
			{
				customProperties["ClientTime"] = GetClientTime(customProperties["ClientTime"]);
			}
			if (!customProperties.ContainsKey("UserAgent"))
			{
				customProperties.Add("UserAgent", SPUserEngagement.GetUserAgent());
			}
			break;
		case "RUMOne":
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RUMOne))
			{
				if (HttpContext.Current == null || HttpContext.Current.Request == null)
				{
					break;
				}
				HttpRequest request = HttpContext.Current.Request;
				if (!customProperties.ContainsKey("Browser") || customProperties["Browser"] == null)
				{
					string value = null;
					if (request.Browser != null)
					{
						value = ((string.Compare(request.Browser.Type, "Desktop", ignoreCase: true, CultureInfo.InvariantCulture) != 0) ? request.Browser.Type : "Safari");
					}
					if (!string.IsNullOrEmpty(value))
					{
						customProperties["Browser"] = value;
					}
				}
				if (!customProperties.ContainsKey("ClientIP") || customProperties["ClientIP"] == null)
				{
					string value2 = (string.IsNullOrEmpty(request.Headers["X-FD-ClientIP"]) ? request.Headers["x-forwarded-for"] : request.Headers["X-FD-ClientIP"]);
					if (!string.IsNullOrEmpty(value2))
					{
						customProperties["ClientIP"] = value2;
					}
				}
				if (!customProperties.ContainsKey("FromEdge") || customProperties["FromEdge"] == null)
				{
					bool flag = !string.IsNullOrEmpty(request.Headers["x-fd-eventid"]);
					customProperties["FromEdge"] = flag;
				}
				if (!customProperties.ContainsKey("UserAgent") || customProperties["UserAgent"] == null)
				{
					string userAgent = request.UserAgent;
					if (!string.IsNullOrEmpty(userAgent))
					{
						customProperties["UserAgent"] = userAgent;
					}
				}
				if (SPKillSwitch.IsActivated(s_addPUIDToRUMOneKillSwitchId, "3/13/2018", "add puid and user login"))
				{
					break;
				}
				IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(false);
				if (currentIdentityLoggingInfo == null)
				{
					break;
				}
				if (!string.IsNullOrEmpty(currentIdentityLoggingInfo.Name) && (!customProperties.ContainsKey("UserLoginName") || customProperties["UserLoginName"] == null))
				{
					customProperties["UserLoginName"] = currentIdentityLoggingInfo.Name;
				}
				if (!customProperties.ContainsKey("PUID") || customProperties["PUID"] == null)
				{
					string pUIDFromIdentity = GetPUIDFromIdentity(currentIdentityLoggingInfo);
					if (!string.IsNullOrEmpty(pUIDFromIdentity))
					{
						customProperties["PUID"] = pUIDFromIdentity;
					}
				}
				break;
			}
			goto default;
		default:
		{
			if (!(eventName == "ClientPerf"))
			{
				break;
			}
			List<RUMColl> list = SPRUMConstants.TsNames[0u];
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			List<string> list2 = new List<string>();
			for (uint num = 0u; num < list.Count; num++)
			{
				string name = list[(int)num].name;
				string text = num.ToString(CultureInfo.InvariantCulture);
				if (customProperties.ContainsKey(text))
				{
					dictionary2.Add(name, customProperties[text]);
					list2.Add(text);
				}
				else
				{
					dictionary2.Add(name, 0);
				}
			}
			foreach (string item in list2)
			{
				customProperties.Remove(item);
			}
			customProperties.Add("Properties", null);
			try
			{
				JavaScriptSerializer javaScriptSerializer2 = new JavaScriptSerializer();
				new Dictionary<string, object>();
				customProperties["Properties"] = javaScriptSerializer2.Serialize(dictionary2);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7442973u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, string.Concat("Error in Serliazing JSON Property bag: ", customProperties["Properties"], " with error: ", ex2.Message));
			}
			customProperties.Add("EngagementName", "W3CPageLoadTimings");
			SetOOBUserEngagementProperties(customProperties);
			customProperties.Add("Source", "ClientPerf");
			customProperties.Add("LogType", ((object)(SPLogType)1).ToString());
			ULS.SendTraceTag(7694171u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Custom properties added for UE RUM entries");
			break;
		}
		}
	}

	internal static string GetPUIDFromIdentity(IdentityLoggingInfo identity)
	{
		string result = string.Empty;
		if (identity != null && !string.IsNullOrEmpty(identity.UserKey))
		{
			result = identity.UserKey.Replace("i:0h.f|membership|", string.Empty).Replace("@live.com", string.Empty);
		}
		return result;
	}

	private void SetOOBUserEngagementProperties(Dictionary<string, object> customProperties)
	{
		if (!customProperties.ContainsKey("UserAgent"))
		{
			customProperties.Add("UserAgent", SPUserEngagement.GetUserAgent());
		}
		if (!customProperties.ContainsKey("EngagementId"))
		{
			customProperties.Add("EngagementId", Guid.NewGuid().ToString());
		}
		if (!customProperties.ContainsKey("UserKey"))
		{
			customProperties.Add("UserKey", SPUserEngagement.GetUserKey());
		}
	}

	private void WriteLog(string eventName, Dictionary<string, object> customProperties, Guid correlationID)
	{
		if (eventName == "ClientPerf")
		{
			eventName = "UserEngagement";
			ULS.SendTraceTag(7694172u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Log written to UserEngagement");
		}
		m_logger.WriteLog(eventName, customProperties, correlationID);
	}

	private DateTime GetClientTime(object clientTime)
	{
		return new DateTime(1970, 1, 1).AddMilliseconds(Convert.ToDouble(clientTime, CultureInfo.InvariantCulture));
	}
}
