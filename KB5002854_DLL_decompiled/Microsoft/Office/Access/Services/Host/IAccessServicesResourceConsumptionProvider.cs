namespace Microsoft.Office.Access.Services.Host;

public interface IAccessServicesResourceConsumptionProvider
{
	void WriteUsageData(string sessionId, string appId, string currentUser, double sessionDuration, double cpuTime, long currMemory, int currCpuUse);
}
