using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public sealed class ActivityDataPoint
{
	internal class FieldLengths
	{
		public const int MaxLengthName = 128;

		public const int MaxLengthScenarioInstanceId = 64;

		public const int MaxLengthTargetID = 128;

		public const int Default = 1024;

		public const int NoLimit = int.MaxValue;
	}

	private static readonly DateTime MaxDateTimeUtc = DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc);

	private readonly Stopwatch _durationTimer;

	private const int SystemHealthTypeCurrentVersion = 4;

	private const int OldestSupportedDeserializableVersion = 4;

	private DateTime _startTime;

	private long _isStartTimeUpdated;

	public string Name { get; set; }

	public DateTime StartTime
	{
		get
		{
			return _startTime;
		}
		set
		{
			_startTime = value;
			Interlocked.Increment(ref _isStartTimeUpdated);
		}
	}

	public DateTime EndTime { get; set; }

	public TimeSpan Duration { get; private set; }

	public SystemHealthDataSource DataSourceKind { get; set; }

	public bool Success { get; set; }

	public int? ErrorCode { get; set; }

	public string Version { get; private set; }

	public string Diagnostics { get; set; }

	public Guid SessionId { get; set; }

	public string FlightId { get; set; }

	public string DataContext { get; set; }

	public string Exception { get; private set; }

	public string BaseException { get; private set; }

	public string TargetID { get; set; }

	public string ScenarioInstanceId { get; set; }

	public Guid ActivityInstanceId { get; private set; }

	public string Client { get; set; }

	public string EndPoint { get; set; }

	public SystemHealthType SystemHealthType { get; private set; }

	public Exception ThrownException { get; set; }

	internal bool HighResolutionDurationAvailable => !_durationTimer.IsRunning;

	public ActivityDataPoint(string name, string buildVersion)
		: this(name, buildVersion, SystemHealthType.Activity)
	{
	}

	internal ActivityDataPoint(string name, string buildVersion, SystemHealthType systemHealthType)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrWhiteSpace(buildVersion))
		{
			throw new ArgumentNullException("buildVersion");
		}
		InitializeDataPoint();
		Name = name;
		Version = buildVersion;
		SystemHealthType = systemHealthType;
		_durationTimer = Stopwatch.StartNew();
	}

	private void InitializeDataPoint()
	{
		Name = string.Empty;
		Client = string.Empty;
		EndPoint = string.Empty;
		StartTime = DateTime.UtcNow;
		_isStartTimeUpdated = 0L;
		EndTime = MaxDateTimeUtc;
		Duration = TimeSpan.MinValue;
		DataSourceKind = SystemHealthDataSource.Passive;
		Success = false;
		ErrorCode = null;
		Version = string.Empty;
		Diagnostics = string.Empty;
		SessionId = Guid.Empty;
		FlightId = string.Empty;
		DataContext = string.Empty;
		Exception = string.Empty;
		BaseException = string.Empty;
		TargetID = string.Empty;
		ScenarioInstanceId = string.Empty;
		ActivityInstanceId = Guid.NewGuid();
		SystemHealthType = SystemHealthType.Reliability;
	}

	internal ActivityDataPoint(IDictionary<string, string> serializedDataPoint)
	{
		InitializeDataPoint();
		ActivityDataPointSerialization activityDataPointSerialization = ActivityDataPointSerialization.CreateForDeserializing(serializedDataPoint, 4);
		Name = activityDataPointSerialization.ReadField("Name", Name);
		Client = activityDataPointSerialization.ReadField("Client", Client);
		EndPoint = activityDataPointSerialization.ReadField("EP", EndPoint);
		StartTime = activityDataPointSerialization.ReadField("ST", StartTime);
		EndTime = activityDataPointSerialization.ReadField("ET", EndTime);
		Duration = activityDataPointSerialization.ReadField("DT", Duration);
		DataSourceKind = activityDataPointSerialization.ReadEnumField("DSK", DataSourceKind);
		Success = activityDataPointSerialization.ReadField("Success", Success);
		ErrorCode = activityDataPointSerialization.ReadField("EC", ErrorCode);
		Version = activityDataPointSerialization.ReadField("Ver", Version);
		Diagnostics = activityDataPointSerialization.ReadField("Diag", Diagnostics);
		SessionId = activityDataPointSerialization.ReadField("SID", SessionId);
		FlightId = activityDataPointSerialization.ReadField("FlightId", FlightId);
		DataContext = activityDataPointSerialization.ReadField("DC", DataContext);
		Exception = activityDataPointSerialization.ReadField("EX", Exception);
		BaseException = activityDataPointSerialization.ReadField("BEX", BaseException);
		TargetID = activityDataPointSerialization.ReadField("TID", TargetID);
		ScenarioInstanceId = activityDataPointSerialization.ReadField("SIID", ScenarioInstanceId);
		ActivityInstanceId = activityDataPointSerialization.ReadField("AIID", ActivityInstanceId);
		SystemHealthType = activityDataPointSerialization.ReadEnumField("SHT", SystemHealthType);
	}

	internal Dictionary<string, string> Serialize()
	{
		OnBeforeSerialize();
		ActivityDataPointSerialization activityDataPointSerialization = ActivityDataPointSerialization.CreateForSerializing(4, 1024);
		activityDataPointSerialization.SetField("Name", Name, 128);
		activityDataPointSerialization.SetField("Client", Client);
		activityDataPointSerialization.SetField("EP", EndPoint);
		activityDataPointSerialization.SetField("ST", StartTime);
		activityDataPointSerialization.SetField("ET", EndTime);
		activityDataPointSerialization.SetField("DT", Duration);
		activityDataPointSerialization.SetField("DSK", DataSourceKind);
		activityDataPointSerialization.SetField("Success", Success);
		activityDataPointSerialization.SetField("EC", ErrorCode);
		activityDataPointSerialization.SetField("Ver", Version);
		activityDataPointSerialization.SetField("Diag", Diagnostics, int.MaxValue);
		activityDataPointSerialization.SetField("SID", SessionId);
		activityDataPointSerialization.SetField("FlightId", FlightId);
		activityDataPointSerialization.SetField("DC", DataContext, int.MaxValue);
		activityDataPointSerialization.SetField("EX", Exception);
		activityDataPointSerialization.SetField("BEX", BaseException);
		activityDataPointSerialization.SetField("TID", TargetID, 128);
		activityDataPointSerialization.SetField("SIID", ScenarioInstanceId, 64);
		activityDataPointSerialization.SetField("AIID", ActivityInstanceId);
		activityDataPointSerialization.SetField("SHT", SystemHealthType);
		return activityDataPointSerialization.ExportData();
	}

	private void OnBeforeSerialize()
	{
		if (EndTime == MaxDateTimeUtc)
		{
			EndTime = DateTime.UtcNow;
		}
		if (Interlocked.Read(ref _isStartTimeUpdated) > 0)
		{
			if (StartTime > EndTime)
			{
				Log.TraceTag(20023244u, (LogCategory)392, Log.Level.Warning, "Activity StartTime ({0}) is after EndTime ({0}).  Setting StartTime to EndTime and Duration to 0.", StartTime, EndTime);
				StartTime = EndTime;
			}
			Duration = EndTime - StartTime;
		}
		else if (_durationTimer != null)
		{
			_durationTimer.Stop();
			Duration = _durationTimer.Elapsed;
		}
		RecordExceptionDetails();
	}

	private void RecordExceptionDetails()
	{
		if (ThrownException != null)
		{
			if (string.IsNullOrWhiteSpace(Diagnostics))
			{
				Diagnostics = ThrownException.Message;
			}
			Exception = ThrownException.GetType().Name;
			Exception baseException = ThrownException.GetBaseException();
			if (baseException != null)
			{
				BaseException = baseException.GetType().Name;
			}
			if (!ErrorCode.HasValue)
			{
				ErrorCode = ErrorCodeHandler.ExtractErrorCode(ThrownException);
			}
		}
	}
}
