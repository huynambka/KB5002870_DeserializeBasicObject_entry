namespace Microsoft.Office.Project.Server.BusinessLayer.Perfmon;

internal interface ICountWindow
{
	int LastPeriodCount { get; }

	void Update(int itemCount);
}
