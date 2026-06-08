using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.SqmDataTypes;

namespace Microsoft.SharePoint.ApplicationPages;

public class BSqmDataHandler : IHttpHandler
{
	private enum SectionTypes
	{
		DatapointSection = 0,
		StreamSection = 1,
		GuidSection = 10000,
		FlightIdSection = 11000
	}

	private enum HresultErrorCode
	{
		S_OK = 0,
		S_FALSE = 1,
		E_FAIL = -2147467259,
		E_INVALIDDATA = -2147024883,
		E_UNEXPECTED = -2147418113
	}

	private static uint _appVersionHigh;

	private static uint _appVersionLow;

	private static uint _buildVersionHigh;

	private static bool _fUlsInitialized;

	internal static DataContractJsonSerializer requestSerializer;

	public bool IsReusable => true;

	public bool SavingSqmDataFileEnabled => true;

	static BSqmDataHandler()
	{
		requestSerializer = new DataContractJsonSerializer(typeof(BWsaData));
		string fileVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
		char[] separator = new char[1] { '.' };
		string[] array = fileVersion.Split(separator);
		if (!uint.TryParse(array[0], out _appVersionHigh))
		{
			_appVersionHigh = 0u;
		}
		if (!uint.TryParse(array[1], out _appVersionLow))
		{
			_appVersionLow = 0u;
		}
		if (!uint.TryParse(array[2], out _buildVersionHigh))
		{
			_buildVersionHigh = 0u;
		}
	}

	private void WriteStartupLogEvent()
	{
		ULSEvent.eventBSqmDispatcherStarted.Send();
	}

	private bool UlsInit()
	{
		WriteStartupLogEvent();
		_fUlsInitialized = true;
		return _fUlsInitialized;
	}

	private void PerfCounterEvent(PCID pcidCount, PCID pcidRate)
	{
		TraceVerboseTag(1681159270u, string.Concat("BSQM: PerfCounterEvent(", pcidCount, ", ", pcidRate, ")"));
		ULS.PerfmonIncrement((PCIDBase)(object)pcidCount, 1L);
		ULS.PerfmonIncrement((PCIDBase)(object)pcidRate, 1L);
	}

	public void ProcessRequest(HttpContext context)
	{
		if (context == null)
		{
			return;
		}
		HttpRequest request = context.Request;
		HttpResponse response = context.Response;
		TraceVerboseTag(1681159271u, "BSQM: Processing JSON Request");
		try
		{
			response.ContentType = "text/plain";
			if (!_fUlsInitialized)
			{
				UlsInit();
				TraceVerboseTag(1681159272u, "BSQM: ULS initialized");
			}
		}
		catch (Exception)
		{
			response.StatusCode = 400;
			response.Write(response.StatusDescription);
			return;
		}
		PerfCounterEvent(PCID.BSqmDatafilesReceived, PCID.BSqmDatafilesReceivedRate);
		if (!IsSqmEnabled())
		{
			TraceVerboseTag(1681159273u, "BSQM: Discarding data as this call is not expected. SQM is disabled.");
			PerfCounterEvent(PCID.BSqmDatafilesDiscarded, PCID.BSqmDatafilesDiscardedRate);
			response.StatusCode = 403;
			response.Write(response.StatusDescription);
			return;
		}
		int num = Convert.ToInt32(request.ContentLength);
		if ((long)num > 262144L)
		{
			TraceMediumTag(1681159274u, string.Format(CultureInfo.InvariantCulture, "BSQM: Rejecting oversized content [Length: {0}]", new object[1] { num }));
			PerfCounterEvent(PCID.BSqmDatafilesDiscarded, PCID.BSqmDatafilesDiscardedRate);
			response.StatusCode = 413;
			response.Write(response.StatusDescription);
			return;
		}
		if ((long)num < 120L)
		{
			TraceMediumTag(1681159275u, "BSQM: Rejecting undersized content " + num.ToString(CultureInfo.InvariantCulture));
			PerfCounterEvent(PCID.BSqmDatafilesDiscarded, PCID.BSqmDatafilesDiscardedRate);
			response.StatusCode = 400;
			response.Write(response.StatusDescription);
			return;
		}
		HttpStatusCode httpStatusCode = HttpStatusCode.OK;
		try
		{
			TraceVerboseTag(1702325300u, "BSQM: De-serializing JSON data");
			BWsaData bWsaData = (BWsaData)requestSerializer.ReadObject(request.InputStream);
			request.InputStream.Close();
			GetServerSideDataPoints(context, bWsaData);
			Dictionary<uint, Dictionary<uint, object>> streamInfo = SPRUMLogger.GetStreamInfo(bWsaData);
			if (streamInfo != null && streamInfo.Count > 0 && streamInfo.ContainsKey(0u))
			{
				WsaStreamRow wsaStreamRow = new WsaStreamRow();
				wsaStreamRow.Tic = 12u;
				wsaStreamRow.Vals = new object[3];
				wsaStreamRow.Vals[0] = "V2";
				wsaStreamRow.Vals[1] = "ClientPerf";
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{");
				bool flag = true;
				foreach (KeyValuePair<uint, object> item in streamInfo[0u])
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("\"" + item.Key + "\":" + item.Value);
				}
				stringBuilder.Append("}");
				wsaStreamRow.Vals[2] = stringBuilder.ToString();
				bool flag2 = false;
				for (int i = 0; i < bWsaData.wsaStreams.Length; i++)
				{
					BWsaStreamEntry bWsaStreamEntry = bWsaData.wsaStreams[i];
					if (bWsaStreamEntry.Id == 1234)
					{
						WsaStreamRow[] array = new WsaStreamRow[bWsaStreamEntry.Rows.Length + 1];
						for (int j = 0; j < bWsaStreamEntry.Rows.Length; j++)
						{
							array[j] = bWsaStreamEntry.Rows[j];
						}
						array[array.Length - 1] = wsaStreamRow;
						bWsaStreamEntry.Rows = array;
						flag2 = true;
						TraceMediumTag(7694168u, "WSAUpload:  RUM data added to existing Client SLAPI stream");
					}
				}
				if (!flag2)
				{
					BWsaStreamEntry bWsaStreamEntry2 = new BWsaStreamEntry();
					bWsaStreamEntry2.Id = 1234u;
					bWsaStreamEntry2.Width = 1u;
					bWsaStreamEntry2.Rows = new WsaStreamRow[1] { wsaStreamRow };
					BWsaStreamEntry[] wsaStreams = bWsaData.wsaStreams;
					BWsaStreamEntry[] array2 = new BWsaStreamEntry[wsaStreams.Length + 1];
					for (int k = 0; k < wsaStreams.Length; k++)
					{
						array2[k] = wsaStreams[k];
					}
					array2[array2.Length - 1] = bWsaStreamEntry2;
					bWsaData.wsaStreams = array2;
					TraceMediumTag(7694169u, "WSAUpload: New Client SLAPI stream added with RUM data");
				}
			}
			SPRUMLogger sPRUMLogger = new SPRUMLogger(bWsaData);
			sPRUMLogger.CollectStream();
			BSQMDataProcessor bSQMDataProcessor = new BSQMDataProcessor(bWsaData, new ServerSimpleLogging());
			bSQMDataProcessor.ProcessData();
		}
		catch (InvalidDataContractException ex2)
		{
			TraceMediumTag(1681159276u, "BSQM: Bad data received. InvalidDataContractException." + ex2.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (SerializationException ex3)
		{
			TraceMediumTag(1681159277u, "BSQM: Bad data received. SerializationException." + ex3.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (FormatException ex4)
		{
			TraceMediumTag(1681159278u, "BSQM: Bad data received. FormatException." + ex4.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (ArgumentException ex5)
		{
			TraceMediumTag(3539597u, "BSQM: SharePoint BSQMDataProcessor Failed because bad SimpleLogging data received. ArgumentException." + ex5.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
			response.Write(ex5.Message);
		}
		catch (IOException ex6)
		{
			TraceMediumTag(1684944741u, "BSQM: WriteFile Failed. IOException." + ex6.Message);
			httpStatusCode = HttpStatusCode.InternalServerError;
		}
		catch (Exception ex7)
		{
			httpStatusCode = HttpStatusCode.InternalServerError;
			TraceMediumTag(1681159279u, "BSQM: Unknown error." + ex7.Message);
		}
		if (httpStatusCode != HttpStatusCode.OK)
		{
			PerfCounterEvent(PCID.BSqmDatafilesDiscarded, PCID.BSqmDatafilesDiscardedRate);
		}
		response.StatusCode = (int)httpStatusCode;
		response.Write(response.StatusDescription);
	}

	private void GetServerSideDataPoints(HttpContext context, BWsaData sqmData)
	{
		TraceVerboseTag(1702325301u, "BSQM: Filling in server side Datapoints");
		sqmData.serverDatapoints = new Dictionary<uint, uint>();
		sqmData.userGuid = Guid.Empty;
		GetServerSideBSqmDataPoints(context, sqmData);
		sqmData.serverDatapoints.Add(8472u, (_buildVersionHigh << 16) + _appVersionHigh);
		uint studyId = GetStudyId();
		if (studyId != 0)
		{
			sqmData.serverDatapoints.Add(681u, studyId);
		}
		sqmData.serverDatapoints.Add(8471u, GetInstalledAppBitfield());
		sqmData.serverDatapoints.Add(8050u, 0u);
	}

	private void SaveSqmDataFile(BWsaData sqmData)
	{
		TraceVerboseTag(1681159280u, "BSQM: SaveSqmDataFile");
		if (!SavingSqmDataFileEnabled)
		{
			TraceVerboseTag(19769038u, "BSQM: Saving to SqmDataFile not enabled");
			return;
		}
		uint num = (uint)(sqmData.wsaDatapoints.Length + sqmData.serverDatapoints.Count);
		uint num2 = (uint)sqmData.wsaStreams.Length;
		sqmData.cbStreams = 12 * num2;
		BWsaStreamEntry[] wsaStreams = sqmData.wsaStreams;
		foreach (BWsaStreamEntry bWsaStreamEntry in wsaStreams)
		{
			if (bWsaStreamEntry.Width == 0 || bWsaStreamEntry.Width > 9)
			{
				throw new FormatException("Bad stream width detected.");
			}
			sqmData.cbStreams += (uint)((int)((bWsaStreamEntry.Width + 1) * 4) * bWsaStreamEntry.Rows.Length);
		}
		sqmData.cbDataSize = 0u;
		if (num != 0)
		{
			sqmData.cbDataSize = 8 + num * 12;
		}
		if (sqmData.cbStreams != 0)
		{
			sqmData.cbDataSize = sqmData.cbDataSize + sqmData.cbStreams + 8 * num2;
		}
		if (sqmData.cbDataSize == 0)
		{
			throw new FormatException("No Datapoint or Stream entries found. discarding data");
		}
		sqmData.cbDataSize += 8u;
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binWriter = new BinaryWriter(memoryStream);
		WriteHeader(binWriter, sqmData);
		if (sqmData.wsaDatapoints.Length > 0)
		{
			WriteDatapoints(binWriter, sqmData);
		}
		if (num2 != 0)
		{
			WriteStreams(binWriter, sqmData);
		}
		WriteAddedDatapoints(binWriter, sqmData);
		if ((sqmData.Flags & 0x20) != 0)
		{
			WriteGuidSection(binWriter, sqmData);
		}
		if (!string.IsNullOrEmpty(sqmData.FlightId))
		{
			WriteFlightIdSection(binWriter, sqmData);
		}
		int num3 = SqmWriteDatafile(memoryStream);
		switch (num3)
		{
		case 0:
			TraceVerboseTag(1681159281u, "BSQM: SqmWriteDatafile() succeeded");
			break;
		case 1:
			TraceVerboseTag(1684944742u, "BSQM: SqmWriteDatafile() succeeded but overwrote existing file");
			PerfCounterEvent(PCID.BSqmDatafilesOverwritten, PCID.BSqmDatafilesOverwrittenRate);
			break;
		case -2147024883:
			throw new FormatException("SqmWriteDatafileFromBuffer Invalid data error");
		case -2147467259:
			throw new IOException("SqmWriteDatafileFromBuffer failed to write to a file");
		default:
			throw new HttpException("SqmWriteDatafileFromBuffer returned error 0x" + Convert.ToString(num3, 16), num3);
		}
	}

	private void WriteHeader(BinaryWriter binWriter, BWsaData sqmData)
	{
		SQM_HEADER sQM_HEADER = default(SQM_HEADER);
		sQM_HEADER.dwSignature = 1297175373u;
		sQM_HEADER.cbHeader = 120u;
		sQM_HEADER.dwFlags = 0u;
		sQM_HEADER.dwChecksum = 0u;
		sQM_HEADER.cSections = 1u;
		sQM_HEADER.cbData = sqmData.cbDataSize;
		sQM_HEADER.dwAppId = 0u;
		sQM_HEADER.dwAppVersionHigh = (_appVersionHigh << 16) | _appVersionLow;
		sQM_HEADER.dwAppVersionLow = _buildVersionHigh;
		sQM_HEADER.ftClientUploadUTC = 0L;
		sQM_HEADER.ftServerUploadUTC = 0L;
		sQM_HEADER.guidMachine = Guid.Empty;
		sQM_HEADER.guidUser = sqmData.userGuid;
		sQM_HEADER.dwStudyId = 0u;
		sQM_HEADER.dwInternalFlags = sqmData.Flags;
		sQM_HEADER.dwManifestVersion = 0u;
		sQM_HEADER.cbRawData = 0u;
		sQM_HEADER.dwRawChecksum = 0u;
		sQM_HEADER.ftClientSessionStartUTC = sqmData.StartTime;
		sQM_HEADER.ftClientSessionEndUTC = sqmData.EndTime;
		BWsaDatapoint[] wsaDatapoints = sqmData.wsaDatapoints;
		foreach (BWsaDatapoint bWsaDatapoint in wsaDatapoints)
		{
			if (bWsaDatapoint.Id == 59)
			{
				sQM_HEADER.dwAppId = bWsaDatapoint.Val;
				break;
			}
		}
		if (sqmData.wsaDatapoints.Length > 0)
		{
			sQM_HEADER.cSections++;
		}
		if (sqmData.cbStreams != 0)
		{
			sQM_HEADER.cSections += (uint)sqmData.wsaStreams.Length;
		}
		binWriter.Write(sQM_HEADER.dwSignature);
		binWriter.Write(sQM_HEADER.cbHeader);
		binWriter.Write(sQM_HEADER.dwFlags);
		binWriter.Write(sQM_HEADER.dwChecksum);
		binWriter.Write(sQM_HEADER.cSections);
		binWriter.Write(sQM_HEADER.cbData);
		binWriter.Write(sQM_HEADER.dwAppId);
		binWriter.Write(sQM_HEADER.dwAppVersionHigh);
		binWriter.Write(sQM_HEADER.dwAppVersionLow);
		binWriter.Write(sQM_HEADER.dwManifestVersion);
		binWriter.Write(sQM_HEADER.ftClientUploadUTC);
		binWriter.Write(sQM_HEADER.ftServerUploadUTC);
		binWriter.Write(sQM_HEADER.ftClientSessionStartUTC);
		binWriter.Write(sQM_HEADER.ftClientSessionEndUTC);
		binWriter.Write(sQM_HEADER.guidMachine.ToByteArray());
		binWriter.Write(sQM_HEADER.guidUser.ToByteArray());
		binWriter.Write(sQM_HEADER.dwStudyId);
		binWriter.Write(sQM_HEADER.dwInternalFlags);
		binWriter.Write(sQM_HEADER.cbRawData);
		binWriter.Write(sQM_HEADER.dwRawChecksum);
	}

	private void WriteDatapoints(BinaryWriter binWriter, BWsaData sqmData)
	{
		SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
		{
			dwSectionType = 0u,
			cbSection = (uint)(sqmData.wsaDatapoints.Length * 12)
		};
		binWriter.Write(sQM_SECTION_HEADER.dwSectionType);
		binWriter.Write(sQM_SECTION_HEADER.cbSection);
		BWsaDatapoint[] wsaDatapoints = sqmData.wsaDatapoints;
		foreach (BWsaDatapoint datapoint in wsaDatapoints)
		{
			WriteDataPointEntry(binWriter, datapoint);
		}
	}

	private void WriteAddedDatapoints(BinaryWriter binWriter, BWsaData sqmData)
	{
		sqmData.serverDatapoints[8050u] = sqmData.cbDataSize + 120;
		SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
		{
			dwSectionType = 0u,
			cbSection = (uint)((ulong)sqmData.serverDatapoints.Count * 12uL)
		};
		binWriter.Write(sQM_SECTION_HEADER.dwSectionType);
		binWriter.Write(sQM_SECTION_HEADER.cbSection);
		foreach (KeyValuePair<uint, uint> serverDatapoint in sqmData.serverDatapoints)
		{
			BWsaDatapoint bWsaDatapoint = new BWsaDatapoint();
			bWsaDatapoint.Id = serverDatapoint.Key;
			bWsaDatapoint.Val = serverDatapoint.Value;
			bWsaDatapoint.Tic = 2u;
			WriteDataPointEntry(binWriter, bWsaDatapoint);
		}
	}

	private void WriteDataPointEntry(BinaryWriter binWriter, BWsaDatapoint datapoint)
	{
		binWriter.Write(datapoint.Id);
		binWriter.Write(datapoint.Val);
		binWriter.Write(datapoint.Tic);
	}

	private void WriteStreams(BinaryWriter binWriter, BWsaData sqmData)
	{
		SQM_SECTION_HEADER sQM_SECTION_HEADER = default(SQM_SECTION_HEADER);
		SQM_STREAM_HEADER sQM_STREAM_HEADER = default(SQM_STREAM_HEADER);
		sQM_SECTION_HEADER.dwSectionType = 1u;
		sQM_SECTION_HEADER.cbSection = sqmData.cbStreams;
		BWsaStreamEntry[] wsaStreams = sqmData.wsaStreams;
		foreach (BWsaStreamEntry bWsaStreamEntry in wsaStreams)
		{
			sQM_STREAM_HEADER.dwId = bWsaStreamEntry.Id;
			uint width = bWsaStreamEntry.Width;
			sQM_STREAM_HEADER.cStreamEntries = (uint)bWsaStreamEntry.Rows.Length;
			sQM_STREAM_HEADER.cbStreamEntry = 4 + width * 4;
			sQM_SECTION_HEADER.cbSection = 12 + sQM_STREAM_HEADER.cbStreamEntry * sQM_STREAM_HEADER.cStreamEntries;
			binWriter.Write(sQM_SECTION_HEADER.dwSectionType);
			binWriter.Write(sQM_SECTION_HEADER.cbSection);
			binWriter.Write(sQM_STREAM_HEADER.dwId);
			binWriter.Write(sQM_STREAM_HEADER.cbStreamEntry);
			binWriter.Write(sQM_STREAM_HEADER.cStreamEntries);
			WsaStreamRow[] rows = bWsaStreamEntry.Rows;
			foreach (WsaStreamRow wsaStreamRow in rows)
			{
				binWriter.Write(wsaStreamRow.Tic);
				if (width != wsaStreamRow.Vals.Length)
				{
					throw new FormatException("Width property in BWsaStreamEntry does not match the actual values");
				}
				object[] vals = wsaStreamRow.Vals;
				foreach (object obj in vals)
				{
					binWriter.Write(obj.ToString());
				}
			}
		}
	}

	private void WriteGuidSection(BinaryWriter binWriter, BWsaData sqmData)
	{
		SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
		{
			dwSectionType = 10000u,
			cbSection = 20u
		};
		binWriter.Write(sQM_SECTION_HEADER.dwSectionType);
		binWriter.Write(sQM_SECTION_HEADER.cbSection);
		binWriter.Write(20002u);
		binWriter.Write(GetCorrelationId(sqmData).ToByteArray());
	}

	private void WriteFlightIdSection(BinaryWriter binWriter, BWsaData sqmData)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(sqmData.FlightId);
		uint cbSection = (uint)(bytes.Length + 4);
		SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
		{
			dwSectionType = 11000u,
			cbSection = cbSection
		};
		binWriter.Write(sQM_SECTION_HEADER.dwSectionType);
		binWriter.Write(sQM_SECTION_HEADER.cbSection);
		binWriter.Write(21001u);
		binWriter.Write(bytes);
	}

	private void TraceVerboseTag(uint tag, string text)
	{
		ULS.SendTraceTag(tag, (ULSCatBase)(object)ULSCat.msoulscat_ULS_BSQM, (ULSTraceLevel)100, text);
	}

	private void TraceMediumTag(uint tag, string text)
	{
		ULS.SendTraceTag(tag, (ULSCatBase)(object)ULSCat.msoulscat_ULS_BSQM, (ULSTraceLevel)50, text);
	}

	private bool IsSqmEnabled()
	{
		return SQM.IsSqmEnabled();
	}

	private Guid GetCorrelationId(BWsaData sqmData)
	{
		if (sqmData.CorrelationId != null)
		{
			return new Guid(sqmData.CorrelationId);
		}
		return Guid.Empty;
	}

	private int SqmWriteDatafile(MemoryStream sqmDataStream)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		int rcSqmWriteDatafile = 0;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			rcSqmWriteDatafile = SQM.SqmWriteDatafileFromBuffer(sqmDataStream.GetBuffer(), (uint)sqmDataStream.Length);
		});
		return rcSqmWriteDatafile;
	}

	private uint GetStudyId()
	{
		return SQM.GetStudyId();
	}

	private uint GetInstalledAppBitfield()
	{
		return SQM.GetInstalledAppBitfield();
	}

	private void GetServerSideBSqmDataPoints(HttpContext context, BWsaData sqmData)
	{
	}

	private void LogToUls(BWsaData bwsaData)
	{
	}
}
