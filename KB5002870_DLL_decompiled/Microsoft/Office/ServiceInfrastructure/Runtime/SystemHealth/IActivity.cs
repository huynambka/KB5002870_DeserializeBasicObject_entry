namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public interface IActivity
{
	ActivityDataPoint DataPoint { get; }

	void Complete();

	void Cancel();
}
