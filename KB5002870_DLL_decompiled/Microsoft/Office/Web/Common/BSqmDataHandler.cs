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
using Microsoft.Office.Common.SqmDataTypes;

namespace Microsoft.Office.Web.Common;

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

	public bool SavingSqmDataFileEnabled => !WacSqmControl.BSqmLogsDirectlyToUls;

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
		Log.WriteEventTag(1681159269u, EventId.BrowserSqmStarted, null);
	}

	private bool UlsInit()
	{
		WriteStartupLogEvent();
		_fUlsInitialized = true;
		return _fUlsInitialized;
	}

	private void PerfCounterEvent(PerfCounterId pcidCount, PerfCounterId pcidRate)
	{
		TraceVerboseTag(1681159270u, string.Concat("BSQM: PerfCounterEvent(", pcidCount, ", ", pcidRate, ")"));
		PerfCounter.Increment(pcidCount);
		PerfCounter.Increment(pcidRate);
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
		if (Config.GetValue("AllowCrossDomainUlsUpload", defaultValue: false) && request.Headers["Origin"] != null)
		{
			response.AddHeader("Access-Control-Allow-Origin", request.Headers["Origin"]);
		}
		if (request.HttpMethod.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
		{
			response.AddHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
			response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Origin, X-UserSessionID");
			return;
		}
		if (!_fUlsInitialized)
		{
			WriteStartupLogEvent();
			_fUlsInitialized = true;
		}
		PerfCounterEvent(WacPerfCounters.BSqmDatafilesReceived, WacPerfCounters.BSqmDatafilesReceivedRate);
		if (!IsSqmEnabled())
		{
			TraceVerboseTag(1681159273u, "BSQM: Discarding data as this call is not expected. SQM is disabled.");
			PerfCounterEvent(WacPerfCounters.BSqmDatafilesDiscarded, WacPerfCounters.BSqmDatafilesDiscardedRate);
			response.StatusCode = 403;
			response.Write(response.StatusDescription);
			return;
		}
		int num = Convert.ToInt32(request.ContentLength);
		if ((long)num > 262144L)
		{
			TraceMediumTag(1681159274u, string.Format(CultureInfo.InvariantCulture, "BSQM: Rejecting oversized content [Length: {0}]", new object[1] { num }));
			PerfCounterEvent(WacPerfCounters.BSqmDatafilesDiscarded, WacPerfCounters.BSqmDatafilesDiscardedRate);
			response.StatusCode = 413;
			response.Write(response.StatusDescription);
			return;
		}
		if ((long)num < 120L)
		{
			TraceMediumTag(1681159275u, "BSQM: Rejecting undersized content " + num.ToString(CultureInfo.InvariantCulture));
			PerfCounterEvent(WacPerfCounters.BSqmDatafilesDiscarded, WacPerfCounters.BSqmDatafilesDiscardedRate);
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
			WacSqmControl.LogSessionDataForWarmSignalsPipeline(new HttpContextWrapper(context), bWsaData);
			LogToUls(bWsaData);
			SaveSqmDataFile(bWsaData);
		}
		catch (InvalidDataContractException ex)
		{
			TraceMediumTag(1681159276u, "BSQM: Bad data received. InvalidDataContractException." + ex.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (SerializationException ex2)
		{
			TraceMediumTag(1681159277u, "BSQM: Bad data received. SerializationException." + ex2.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (FormatException ex3)
		{
			TraceMediumTag(1681159278u, "BSQM: Bad data received. FormatException." + ex3.Message);
			httpStatusCode = HttpStatusCode.BadRequest;
		}
		catch (IOException ex4)
		{
			TraceMediumTag(1684944741u, "BSQM: WriteFile Failed. IOException." + ex4.Message);
			httpStatusCode = HttpStatusCode.InternalServerError;
		}
		catch (Exception ex5)
		{
			httpStatusCode = HttpStatusCode.InternalServerError;
			TraceMediumTag(1681159279u, "BSQM: Unknown error." + ex5.Message);
		}
		if (httpStatusCode != HttpStatusCode.OK)
		{
			PerfCounterEvent(WacPerfCounters.BSqmDatafilesDiscarded, WacPerfCounters.BSqmDatafilesDiscardedRate);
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
		sqmData.serverDatapoints.Add(8472u, checked((_buildVersionHigh << 16) + _appVersionHigh));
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
		checked
		{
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
				sqmData.cbStreams += (bWsaStreamEntry.Width + 1) * 4 * (uint)bWsaStreamEntry.Rows.Length;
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
			if (sqmData.wsaDatapoints.Length != 0)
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
				PerfCounterEvent(WacPerfCounters.BSqmDatafilesOverwritten, WacPerfCounters.BSqmDatafilesOverwrittenRate);
				break;
			case -2147024883:
				throw new FormatException("SqmWriteDatafileFromBuffer Invalid data error");
			case -2147467259:
				throw new IOException("SqmWriteDatafileFromBuffer failed to write to a file");
			default:
				throw new HttpException("SqmWriteDatafileFromBuffer returned error 0x" + Convert.ToString(num3, 16), num3);
			}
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
		checked
		{
			if (sqmData.wsaDatapoints.Length != 0)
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
	}

	private void WriteDatapoints(BinaryWriter binWriter, BWsaData sqmData)
	{
		SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
		{
			dwSectionType = 0u,
			cbSection = checked((uint)sqmData.wsaDatapoints.Length * 12)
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
		checked
		{
			sqmData.serverDatapoints[8050u] = sqmData.cbDataSize + 120;
			SQM_SECTION_HEADER sQM_SECTION_HEADER = new SQM_SECTION_HEADER
			{
				dwSectionType = 0u,
				cbSection = (uint)(unchecked((long)sqmData.serverDatapoints.Count) * 12L)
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
		checked
		{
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
					uint[] vals = wsaStreamRow.Vals;
					foreach (uint value in vals)
					{
						binWriter.Write(value);
					}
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
		binWriter.Write(20001u);
		binWriter.Write(GetSessionId().ToByteArray());
	}

	private void WriteFlightIdSection(BinaryWriter binWriter, BWsaData sqmData)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(sqmData.FlightId);
		uint cbSection = checked((uint)bytes.Length + 4);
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
		Log.TraceTag(tag, (LogCategory)760, Log.Level.Verbose, text);
	}

	private void TraceMediumTag(uint tag, string text)
	{
		Log.TraceTag(tag, (LogCategory)760, Log.Level.Warning, text);
	}

	private bool IsSqmEnabled()
	{
		return SqmControl.IsSqmEnabled();
	}

	private Guid GetSessionId()
	{
		return WacSqmControl.GetSessionId();
	}

	private int SqmWriteDatafile(MemoryStream sqmDataStream)
	{
		return Sqm.SqmWriteDatafileFromBuffer(sqmDataStream.GetBuffer(), checked((uint)sqmDataStream.Length));
	}

	private uint GetStudyId()
	{
		return SqmControl.GetStudyId();
	}

	private uint GetInstalledAppBitfield()
	{
		return SqmControl.GetInstalledAppBitfield();
	}

	private void GetServerSideBSqmDataPoints(HttpContext context, BWsaData sqmData)
	{
		WacSqmControl.GetServerSideBSqmDataPoints(context, sqmData);
	}

	private void LogToUls(BWsaData bwsaData)
	{
		WacSqmControl.LogToUls(bwsaData);
	}
}
