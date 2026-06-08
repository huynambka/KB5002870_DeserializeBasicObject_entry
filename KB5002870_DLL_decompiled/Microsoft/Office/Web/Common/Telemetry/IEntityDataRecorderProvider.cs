namespace Microsoft.Office.Web.Common.Telemetry;

public interface IEntityDataRecorderProvider
{
	IEntityDataRecorder AvailabilityEntityDataRecorder { get; }

	IEntityDataRecorder EntityDataRecorder { get; }
}
