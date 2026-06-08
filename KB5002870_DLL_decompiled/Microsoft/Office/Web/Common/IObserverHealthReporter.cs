using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface IObserverHealthReporter
{
	Task<bool> ReportObserverDataAsync(ObserverHealthReport observerData);
}
