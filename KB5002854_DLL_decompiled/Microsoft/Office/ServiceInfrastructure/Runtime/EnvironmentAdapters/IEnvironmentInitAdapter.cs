namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IEnvironmentInitAdapter
{
	void Init();

	void CheckTimeBomb();
}
