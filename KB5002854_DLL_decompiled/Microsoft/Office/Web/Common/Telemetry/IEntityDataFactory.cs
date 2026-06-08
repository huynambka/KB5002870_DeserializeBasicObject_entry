namespace Microsoft.Office.Web.Common.Telemetry;

public interface IEntityDataFactory
{
	IEntityData CreateInstance(string entityId, string entityName, IDimensionCollection dimensions, string[] entityDimensions = null);
}
