using System.Threading.Tasks;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IHealthReportingAdapter2 : IHealthReportingAdapter
{
	Task<bool> RecordNoteAsync(string message);
}
