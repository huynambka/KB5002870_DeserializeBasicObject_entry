namespace Microsoft.Office.Web.Common.Telemetry;

public interface IEntityDataRecorder
{
	void Record(IEntityData data);
}
