namespace Microsoft.Office.Web.Common.Telemetry;

public interface IEntityMetric
{
	string Type { get; }

	string Name { get; }

	object GetValueAndReset();
}
