using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.Dar;

public abstract class DarServiceProvider
{
	private DarTaskQueue darTaskQueue;

	private DarWorkloadHost darWorkloadHost;

	private DarTaskAggregateProvider darTaskAggregateProvider;

	private DarTaskFactory darTaskFactory;

	private ExecutionLog executionLog;

	private PerfCounterProvider performanceCounter;

	private IMonitoringNotification alertProvider;

	public DarTaskQueue DarTaskQueue => darTaskQueue ?? (darTaskQueue = CreateDarTaskQueue());

	public DarWorkloadHost DarWorkloadHost => darWorkloadHost ?? (darWorkloadHost = CreateDarWorkloadHost());

	public DarTaskAggregateProvider DarTaskAggregateProvider => darTaskAggregateProvider ?? (darTaskAggregateProvider = CreateDarTaskAggregateProvider());

	public DarTaskFactory DarTaskFactory => darTaskFactory ?? (darTaskFactory = CreateDarTaskFactory());

	public ExecutionLog ExecutionLog => executionLog ?? (executionLog = CreateExecutionLog());

	public PerfCounterProvider PerformanceCounter => performanceCounter ?? (performanceCounter = CreatePerformanceCounter());

	public IMonitoringNotification AlertProvider => alertProvider ?? (alertProvider = CreateAlertProvider());

	protected internal abstract IPolicySyncWebserviceClient TryGetSyncSvcClient(TenantContext tenantContext);

	protected internal abstract string GetPartnerName();

	protected abstract DarTaskQueue CreateDarTaskQueue();

	protected abstract DarWorkloadHost CreateDarWorkloadHost();

	protected abstract DarTaskAggregateProvider CreateDarTaskAggregateProvider();

	protected abstract DarTaskFactory CreateDarTaskFactory();

	protected abstract ExecutionLog CreateExecutionLog();

	protected abstract PerfCounterProvider CreatePerformanceCounter();

	protected abstract IMonitoringNotification CreateAlertProvider();
}
