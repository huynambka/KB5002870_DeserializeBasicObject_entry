using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Administration;

[Guid("71116D72-7753-4023-8D9F-3E497B1032BF")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DiagnosticsService : SPDiagnosticsServiceBase, IDiagnosticsManager
{
	private class DiagnosticsLevel : SPAutoSerializingObject
	{
	}

	[Guid("391B3E9F-A970-49e1-B605-3970A748D9A5")]
	private class DiagnosticsServiceTimerJobDefinition : SPJobDefinition
	{
		public override string Description => SPResource.GetString("DiagnosticsServiceJobDescription", new object[0]);

		public override string DisplayName => SPResource.GetString("DiagnosticsServiceJobTitle", new object[0]);

		public DiagnosticsServiceTimerJobDefinition()
		{
		}

		public DiagnosticsServiceTimerJobDefinition(string name, SPService service)
			: base(name, service, (SPServer)null, (SPJobLockType)0)
		{
		}

		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(1664186166u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Executing {0} timer job", ((object)this).GetType());
			DiagnosticsService local = Local;
			PushToRegistry(local, skipLogLocation: false);
		}
	}

	private const string s_RegDaysToKeepLogs = "DaysToKeepLogs";

	private const string s_RegLogMaxDiskSpaceUsageEnabled = "LogMaxDiskSpaceUsageEnabled";

	private const string s_RegLogDiskSpaceUsageGB = "LogDiskSpaceUsageGB";

	private const string s_RegLogCutInterval = "LogCutInterval";

	private const string s_RegFloodProtectionEnabled = "FloodProtectionEnabled";

	private const string s_RegFloodProtectionThreshold = "FloodProtectionThreshold";

	private const string s_RegFloodProtectionTriggerPeriod = "FloodProtectionTriggerPeriod";

	private const string s_RegFloodProtectionQuietPeriod = "FloodProtectionQuietPeriod";

	private const string s_RegFloodProtectionNotifyInterval = "FloodProtectionNotifyInterval";

	private const string s_RegWatsonEnabled = "WatsonEnabled";

	private const string s_RegWatsonRCDownloadEnabled = "DownloadErrorReportingUpdates";

	private const string s_RegEventThresholds = "EventThreshold";

	private const string s_RegTraceThresholds = "TraceThreshold";

	private const string s_RegAllowLegacyTraceProviders = "AllowLegacyTraceProviders";

	private const string s_RegSqmEnabled = "QMEnable";

	private const string s_RegSqmUID = "UID";

	private const string s_DiagnosticsSubkey = "Diagnostics";

	private const string s_WerReportingQueuePath = "Microsoft\\Windows\\Wer\\ReportQueue";

	private const string s_WerReportingArchivePath = "Microsoft\\Windows\\Wer\\ReportArchive";

	private const string s_WorkerProcessGroup = "WSS_WPG";

	private const string s_WSSAdminGroup = "WSS_ADMIN_WPG";

	private const string s_WSSRestrictedGroup = "WSS_RESTRICTED_WPG_V4";

	private const string s_RegWinEvtKey = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}";

	private const string s_RegWinEvtValue = "MessageFileName";

	private const string s_RegKeyRoot = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string s_RegLogfileLocation = "LogPath";

	private static int MAX_THROTTLLING_CONFIG_SIZE = 8192;

	private static object s_lock = new object();

	private static readonly Guid s_EventPublisher = new Guid("c33b4f2a-64e9-4b39-bd72-f0c2f27a619a");

	public static string UlsCapSid => "S-1-15-3-3360988622-3069885210";

	protected override string ResourceDll => GetResourceDllFromProviderGuid(s_EventPublisher);

	public override bool Hidden => true;

	public static DiagnosticsService Local => SPDiagnosticsServiceBase.GetLocal<DiagnosticsService>();

	public override string TypeName => StringResourceManager.GetString("DiagnosticsServiceTypeName");

	public override string Description => StringResourceManager.GetString("DiagnosticsServiceDescription");

	protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
	{
		yield return new SPDiagnosticsArea("Access Services", 1125187584u, 1125187584u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220359u, 87101447u, false, false),
			new SPDiagnosticsCategory("Application Design", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220363u, 87101451u, false, false),
			new SPDiagnosticsCategory("Application Publishing", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220355u, 87101443u, false, false),
			new SPDiagnosticsCategory("Data Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220354u, 87101442u, false, false),
			new SPDiagnosticsCategory("Data Pipeline", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220367u, 87101455u, false, false),
			new SPDiagnosticsCategory("Database Connection Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220364u, 87101452u, false, false),
			new SPDiagnosticsCategory("Expression Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220362u, 87101450u, false, false),
			new SPDiagnosticsCategory("External Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220366u, 87101454u, false, false),
			new SPDiagnosticsCategory("Host Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220365u, 87101453u, false, false),
			new SPDiagnosticsCategory("Macro Processor", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220356u, 87101444u, false, false),
			new SPDiagnosticsCategory("Query Processor", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220357u, 87101445u, false, false),
			new SPDiagnosticsCategory("Test Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220353u, 87101441u, false, false),
			new SPDiagnosticsCategory("Unknown", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220360u, 87101448u, false, false),
			new SPDiagnosticsCategory("User Interface", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220358u, 87101446u, false, false),
			new SPDiagnosticsCategory("Web Front End", (string)null, (TraceSeverity)50, (EventSeverity)80, 1125220361u, 87101449u, false, false)
		});
		yield return new SPDiagnosticsArea("Access Services 2010", 1286602752u, 1286602752u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635527u, 80412679u, false, false),
			new SPDiagnosticsCategory("Application Design", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635531u, 80412683u, false, false),
			new SPDiagnosticsCategory("Application Publishing", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635523u, 80412675u, false, false),
			new SPDiagnosticsCategory("Data Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635522u, 80412674u, false, false),
			new SPDiagnosticsCategory("Database Connection Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635532u, 80412684u, false, false),
			new SPDiagnosticsCategory("Expression Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635530u, 80412682u, false, false),
			new SPDiagnosticsCategory("Macro Processor", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635524u, 80412676u, false, false),
			new SPDiagnosticsCategory("Query Processor", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635525u, 80412677u, false, false),
			new SPDiagnosticsCategory("Unknown", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635528u, 80412680u, false, false),
			new SPDiagnosticsCategory("User Interface", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635526u, 80412678u, false, false),
			new SPDiagnosticsCategory("Web Front End", (string)null, (TraceSeverity)50, (EventSeverity)80, 1286635529u, 80412681u, false, false)
		});
		yield return new SPDiagnosticsArea("Conversion Service", 2301231104u, 2301231104u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Conversion Service Document Conversion", (string)null, (TraceSeverity)50, (EventSeverity)80, 2301263874u, 143826946u, false, false),
			new SPDiagnosticsCategory("Conversion Service General", (string)null, (TraceSeverity)50, (EventSeverity)80, 2301263873u, 143826945u, false, false)
		});
		yield return new SPDiagnosticsArea("Document Conversions", 1873870848u, 1873870848u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Launcher Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 1873903618u, 117116930u, false, false),
			new SPDiagnosticsCategory("Load Balancer Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 1873903619u, 117116931u, false, false),
			new SPDiagnosticsCategory("SharePoint Foundation", (string)null, (TraceSeverity)50, (EventSeverity)80, 1873903620u, 117116932u, false, false)
		});
		yield return new SPDiagnosticsArea("Document Management Server", 3884777472u, 3884777472u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Content Organizer", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810247u, 259575815u, false, false),
			new SPDiagnosticsCategory("Discovery", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810250u, 259575818u, false, false),
			new SPDiagnosticsCategory("Document Conversions", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810248u, 259575816u, false, false),
			new SPDiagnosticsCategory("Document Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810241u, 259575809u, false, false),
			new SPDiagnosticsCategory("Document Sets", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810246u, 259575814u, false, false),
			new SPDiagnosticsCategory("Holds", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810249u, 259575817u, false, false),
			new SPDiagnosticsCategory("Information Policy Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810243u, 259575811u, false, false),
			new SPDiagnosticsCategory("Information Rights Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810251u, 259575819u, false, false),
			new SPDiagnosticsCategory("IPAED Error Optics", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810254u, 259575822u, false, false),
			new SPDiagnosticsCategory("IPAED Perf Optics", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810253u, 259575821u, false, false),
			new SPDiagnosticsCategory("IPAED Usage Optics", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810252u, 259575820u, false, false),
			new SPDiagnosticsCategory("Records Center", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810242u, 259575810u, false, false),
			new SPDiagnosticsCategory("Reporting", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810245u, 259575813u, false, false),
			new SPDiagnosticsCategory("Task Generator", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810257u, 259575825u, false, false),
			new SPDiagnosticsCategory("Unified Dlp Policy Application", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810256u, 259575824u, false, false),
			new SPDiagnosticsCategory("Unified Policy", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810255u, 259575823u, false, false),
			new SPDiagnosticsCategory("Workflow Features", (string)null, (TraceSeverity)50, (EventSeverity)80, 3884810244u, 259575812u, false, false)
		});
		yield return new SPDiagnosticsArea("eApproval", 3773169664u, 3773169664u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Enhanced Group Management Pages", (string)null, (TraceSeverity)50, (EventSeverity)80, 3773202434u, 235823106u, false, false),
			new SPDiagnosticsCategory("Library", (string)null, (TraceSeverity)50, (EventSeverity)80, 3773202435u, 235823107u, false, false),
			new SPDiagnosticsCategory("Schedules", (string)null, (TraceSeverity)50, (EventSeverity)80, 3773202437u, 235823109u, false, false),
			new SPDiagnosticsCategory("SOAP", (string)null, (TraceSeverity)50, (EventSeverity)80, 3773202438u, 235823110u, false, false)
		});
		yield return new SPDiagnosticsArea("Education", 2840133632u, 2840133632u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Academic Library", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166409u, 194285577u, false, false),
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166411u, 194285579u, false, false),
			new SPDiagnosticsCategory("Change Puller", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166413u, 194285581u, false, false),
			new SPDiagnosticsCategory("Data Access Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166401u, 194285569u, false, false),
			new SPDiagnosticsCategory("Data Aggregation", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166402u, 194285570u, false, false),
			new SPDiagnosticsCategory("Exchange Integration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166405u, 194285573u, false, false),
			new SPDiagnosticsCategory("Lync Integration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166404u, 194285572u, false, false),
			new SPDiagnosticsCategory("Notifications", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166406u, 194285574u, false, false),
			new SPDiagnosticsCategory("Presentation Layer", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166412u, 194285580u, false, false),
			new SPDiagnosticsCategory("Provisioning", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166407u, 194285575u, false, false),
			new SPDiagnosticsCategory("Quiz", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166410u, 194285578u, false, false),
			new SPDiagnosticsCategory("Unified Data Warehouse", (string)null, (TraceSeverity)50, (EventSeverity)80, 2840166408u, 194285576u, false, false)
		});
		yield return new SPDiagnosticsArea("Excel Services Application", 663617536u, 663617536u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650311u, 41476103u, false, false),
			new SPDiagnosticsCategory("Browser", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650310u, 41476102u, false, false),
			new SPDiagnosticsCategory("Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650308u, 41476100u, false, false),
			new SPDiagnosticsCategory("Chart Layout", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650316u, 41476108u, false, false),
			new SPDiagnosticsCategory("Data Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650314u, 41476106u, false, false),
			new SPDiagnosticsCategory("ECS Cobalt", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650330u, 41476122u, false, false),
			new SPDiagnosticsCategory("EWAJS", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650317u, 41476109u, false, false),
			new SPDiagnosticsCategory("EWAJS BIExplore", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650324u, 41476116u, false, false),
			new SPDiagnosticsCategory("EWAJS Chart", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650323u, 41476115u, false, false),
			new SPDiagnosticsCategory("EWAJS Comments", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650328u, 41476120u, false, false),
			new SPDiagnosticsCategory("EWAJS ExcelEverywhere", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650326u, 41476118u, false, false),
			new SPDiagnosticsCategory("EWAJS FloatingObjects", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650322u, 41476114u, false, false),
			new SPDiagnosticsCategory("EWAJS Grid", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650318u, 41476110u, false, false),
			new SPDiagnosticsCategory("EWAJS HeaderResize", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650319u, 41476111u, false, false),
			new SPDiagnosticsCategory("EWAJS Keyboard", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650320u, 41476112u, false, false),
			new SPDiagnosticsCategory("EWAJS Nov", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650325u, 41476117u, false, false),
			new SPDiagnosticsCategory("EWAJS Test", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650321u, 41476113u, false, false),
			new SPDiagnosticsCategory("EWAJS Tp", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650327u, 41476119u, false, false),
			new SPDiagnosticsCategory("Excel Calculation Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650306u, 41476098u, false, false),
			new SPDiagnosticsCategory("Excel Mobile Viewer", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650313u, 41476105u, false, false),
			new SPDiagnosticsCategory("Excel Web Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650305u, 41476097u, false, false),
			new SPDiagnosticsCategory("External Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650307u, 41476099u, false, false),
			new SPDiagnosticsCategory("OCS Integration", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650329u, 41476121u, false, false),
			new SPDiagnosticsCategory("Revision Infrastructure", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650315u, 41476107u, false, false),
			new SPDiagnosticsCategory("Session", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650309u, 41476101u, false, false),
			new SPDiagnosticsCategory("Web Front End", (string)null, (TraceSeverity)50, (EventSeverity)80, 663650312u, 41476104u, false, false)
		});
		yield return new SPDiagnosticsArea("InfoPath Forms Services", 2739470336u, 2739470336u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503105u, 171216897u, false, false),
			new SPDiagnosticsCategory("Conversion and Deployment", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503106u, 171216898u, false, false),
			new SPDiagnosticsCategory("Maintenance", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503119u, 171216911u, false, false),
			new SPDiagnosticsCategory("Runtime", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503107u, 171216899u, false, false),
			new SPDiagnosticsCategory("Runtime - Business Logic", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503108u, 171216900u, false, false),
			new SPDiagnosticsCategory("Runtime - Data Connections", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503109u, 171216901u, false, false),
			new SPDiagnosticsCategory("Runtime - State Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 2739503110u, 171216902u, false, false)
		});
		yield return new SPDiagnosticsArea("Office Automation Services", 58523648u, 58523648u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Broadcast", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556475u, 20435003u, false, false),
			new SPDiagnosticsCategory("Broadcast Backend", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556477u, 20435005u, false, false),
			new SPDiagnosticsCategory("Broadcast Health Monitoring", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556480u, 20435008u, false, false),
			new SPDiagnosticsCategory("Broadcast Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556479u, 20435007u, false, false),
			new SPDiagnosticsCategory("Broadcast UI", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556478u, 20435006u, false, false),
			new SPDiagnosticsCategory("Broadcast Web Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556476u, 20435004u, false, false),
			new SPDiagnosticsCategory("Browser SQM", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556463u, 20434991u, false, false),
			new SPDiagnosticsCategory("Cell Storage Library", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556466u, 20434994u, false, false),
			new SPDiagnosticsCategory("Cell Storage Log File Output", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556468u, 20434996u, false, false),
			new SPDiagnosticsCategory("Cell Storage Technical Details", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556467u, 20434995u, false, false),
			new SPDiagnosticsCategory("Clip Web Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556472u, 20435000u, false, false),
			new SPDiagnosticsCategory("Collab Inner Loop", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556419u, 20434947u, false, false),
			new SPDiagnosticsCategory("Collab Outer Loop", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556420u, 20434948u, false, false),
			new SPDiagnosticsCategory("Collab Outer Loop Worker", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556421u, 20434949u, false, false),
			new SPDiagnosticsCategory("End-to-end Office Performance", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556471u, 20434999u, false, false),
			new SPDiagnosticsCategory("Igx Commands", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556492u, 20435020u, false, false),
			new SPDiagnosticsCategory("Load Balancer", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556428u, 20434956u, false, false),
			new SPDiagnosticsCategory("mmcfcore library", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556494u, 20435022u, false, false),
			new SPDiagnosticsCategory("mmcfcore parts", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556493u, 20435021u, false, false),
			new SPDiagnosticsCategory("mmcfcore relationships", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556495u, 20435023u, false, false),
			new SPDiagnosticsCategory("Mobile Redirection", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556491u, 20435019u, false, false),
			new SPDiagnosticsCategory("Mobile WAC infrastructure", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556470u, 20434998u, false, false),
			new SPDiagnosticsCategory("OART Commands", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556496u, 20435024u, false, false),
			new SPDiagnosticsCategory("OART Text", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556497u, 20435025u, false, false),
			new SPDiagnosticsCategory("Office Foundation Classes", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556481u, 20435009u, false, false),
			new SPDiagnosticsCategory("Office Online Cell Storage", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556461u, 20434989u, false, false),
			new SPDiagnosticsCategory("Office Online common", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556425u, 20434953u, false, false),
			new SPDiagnosticsCategory("Office Online Editors Table", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556484u, 20435012u, false, false),
			new SPDiagnosticsCategory("Office Online Exceptions", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556438u, 20434966u, false, false),
			new SPDiagnosticsCategory("Office Online Shared", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556437u, 20434965u, false, false),
			new SPDiagnosticsCategory("Office Viewing Architecture", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556424u, 20434952u, false, false),
			new SPDiagnosticsCategory("OneNote Online Merge Module", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556430u, 20434958u, false, false),
			new SPDiagnosticsCategory("OneNote Online ModernSync", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556435u, 20434963u, false, false),
			new SPDiagnosticsCategory("OneNote Online S2S", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556431u, 20434959u, false, false),
			new SPDiagnosticsCategory("OneNote Online Search", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556432u, 20434960u, false, false),
			new SPDiagnosticsCategory("OneNote Online SectionGroup", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556433u, 20434961u, false, false),
			new SPDiagnosticsCategory("OneNote Online Storage", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556434u, 20434962u, false, false),
			new SPDiagnosticsCategory("Page Statistics", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556482u, 20435010u, false, false),
			new SPDiagnosticsCategory("PowerPoint", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556446u, 20434974u, false, false),
			new SPDiagnosticsCategory("PowerPoint administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556457u, 20434985u, false, false),
			new SPDiagnosticsCategory("PowerPoint Client Merge Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556445u, 20434973u, false, false),
			new SPDiagnosticsCategory("PowerPoint Commands", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556498u, 20435026u, false, false),
			new SPDiagnosticsCategory("PowerPoint document", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556450u, 20434978u, false, false),
			new SPDiagnosticsCategory("PowerPoint Document Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556499u, 20435027u, false, false),
			new SPDiagnosticsCategory("PowerPoint editing", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556454u, 20434982u, false, false),
			new SPDiagnosticsCategory("PowerPoint file manager", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556453u, 20434981u, false, false),
			new SPDiagnosticsCategory("PowerPoint Front End", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556447u, 20434975u, false, false),
			new SPDiagnosticsCategory("PowerPoint initialization", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556449u, 20434977u, false, false),
			new SPDiagnosticsCategory("PowerPoint Mobile Viewer", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556458u, 20434986u, false, false),
			new SPDiagnosticsCategory("PowerPoint render", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556452u, 20434980u, false, false),
			new SPDiagnosticsCategory("PowerPoint slide load", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556451u, 20434979u, false, false),
			new SPDiagnosticsCategory("PowerPoint static", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556456u, 20434984u, false, false),
			new SPDiagnosticsCategory("PowerPoint Telemetry", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556500u, 20435028u, false, false),
			new SPDiagnosticsCategory("PowerPoint viewer", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556455u, 20434983u, false, false),
			new SPDiagnosticsCategory("PowerPoint Web Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556448u, 20434976u, false, false),
			new SPDiagnosticsCategory("Proofing", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556444u, 20434972u, false, false),
			new SPDiagnosticsCategory("Sample Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556426u, 20434954u, false, false),
			new SPDiagnosticsCategory("Sample Watchdog", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556427u, 20434955u, false, false),
			new SPDiagnosticsCategory("Sandbox Host", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556462u, 20434990u, false, false),
			new SPDiagnosticsCategory("Security Context", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556483u, 20435011u, false, false),
			new SPDiagnosticsCategory("Service Test Host Web", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556464u, 20434992u, false, false),
			new SPDiagnosticsCategory("Service Test Host Wshi", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556465u, 20434993u, false, false),
			new SPDiagnosticsCategory("SQM QoS Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556473u, 20435001u, false, false),
			new SPDiagnosticsCategory("SQM QoS Service Watchdog", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556474u, 20435002u, false, false),
			new SPDiagnosticsCategory("WAC Hosting Interaction", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556417u, 20434945u, false, false),
			new SPDiagnosticsCategory("WAC OCS Proxy", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556422u, 20434950u, false, false),
			new SPDiagnosticsCategory("WAC Persisted Cache Storage", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556418u, 20434946u, false, false),
			new SPDiagnosticsCategory("WAC Server Side Render", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556429u, 20434957u, false, false),
			new SPDiagnosticsCategory("Web Service throttling", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556460u, 20434988u, false, false),
			new SPDiagnosticsCategory("Word Mobile Viewer", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556459u, 20434987u, false, false),
			new SPDiagnosticsCategory("Word Online Coauthoring", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556486u, 20435014u, false, false),
			new SPDiagnosticsCategory("Word Online Commenting", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556469u, 20434997u, false, false),
			new SPDiagnosticsCategory("Word Online Common", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556488u, 20435016u, false, false),
			new SPDiagnosticsCategory("Word Online Exiting", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556487u, 20435015u, false, false),
			new SPDiagnosticsCategory("Word Online File Conversion", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556443u, 20434971u, false, false),
			new SPDiagnosticsCategory("Word Online File Locking", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556485u, 20435013u, false, false),
			new SPDiagnosticsCategory("Word Online File Open", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556439u, 20434967u, false, false),
			new SPDiagnosticsCategory("Word Online File Save", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556440u, 20434968u, false, false),
			new SPDiagnosticsCategory("Word Online Initialization", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556441u, 20434969u, false, false),
			new SPDiagnosticsCategory("Word Online Merge", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556489u, 20435017u, false, false),
			new SPDiagnosticsCategory("Word Online OCS", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556423u, 20434951u, false, false),
			new SPDiagnosticsCategory("Word Online Presence", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556490u, 20435018u, false, false),
			new SPDiagnosticsCategory("Word Online Rendering", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556442u, 20434970u, false, false),
			new SPDiagnosticsCategory("Word Online Viewer", (string)null, (TraceSeverity)50, (EventSeverity)80, 58556436u, 20434964u, false, false)
		});
		yield return new SPDiagnosticsArea("Office Services Infrastructure", 1328742400u, 1328742400u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Browser Uls Logs", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775169u, 83046401u, false, false),
			new SPDiagnosticsCategory("bUls Beacon", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775170u, 83046402u, false, false),
			new SPDiagnosticsCategory("bUls Caching Host", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775172u, 83046404u, false, false),
			new SPDiagnosticsCategory("bUls Client Core", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775173u, 83046405u, false, false),
			new SPDiagnosticsCategory("bUls Upload Listener", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775174u, 83046406u, false, false),
			new SPDiagnosticsCategory("bUls Uploader", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775171u, 83046403u, false, false),
			new SPDiagnosticsCategory("Configuration", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775179u, 83046411u, false, false),
			new SPDiagnosticsCategory("Globalization", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775183u, 83046415u, false, false),
			new SPDiagnosticsCategory("Identity", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775185u, 83046417u, false, false),
			new SPDiagnosticsCategory("Office Log Sanitizer", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775176u, 83046408u, false, false),
			new SPDiagnosticsCategory("Office Performance Tracing", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775182u, 83046414u, false, false),
			new SPDiagnosticsCategory("Office Service Finder", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775180u, 83046412u, false, false),
			new SPDiagnosticsCategory("Services Infrastructure Assert", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775178u, 83046410u, false, false),
			new SPDiagnosticsCategory("Services Infrastructure Br Err", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775177u, 83046409u, false, false),
			new SPDiagnosticsCategory("Services Infrastructure Health", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775181u, 83046413u, false, false),
			new SPDiagnosticsCategory("Services Infrastructure Logging", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775175u, 83046407u, false, false),
			new SPDiagnosticsCategory("Unrepresented Portable Log Cats", (string)null, (TraceSeverity)50, (EventSeverity)80, 1328775184u, 83046416u, false, false)
		});
		yield return new SPDiagnosticsArea("PerformancePoint Service", 2815229952u, 2815229952u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("PerformancePoint Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 2815262721u, 175951873u, false, false)
		});
		yield return new SPDiagnosticsArea("Secure Store Service", 1666449408u, 1666449408u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Secure Store", (string)null, (TraceSeverity)50, (EventSeverity)80, 1666482177u, 120930305u, false, false)
		});
		yield return new SPDiagnosticsArea("SharePoint Express", 3247505408u, 3247505408u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Generic", (string)null, (TraceSeverity)50, (EventSeverity)40, 3247538177u, 219746305u, false, false),
			new SPDiagnosticsCategory("Site Library", (string)null, (TraceSeverity)50, (EventSeverity)40, 3247538178u, 219746306u, false, false)
		});
		yield return new SPDiagnosticsArea("SharePoint Portal Server", 2336030720u, 2336030720u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Abstract Entity Instance", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063499u, 146001931u, false, false),
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063489u, 146001921u, false, false),
			new SPDiagnosticsCategory("Announcement Tiles", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063568u, 146002000u, false, false),
			new SPDiagnosticsCategory("Application Registry", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063501u, 146001933u, false, false),
			new SPDiagnosticsCategory("Backward Compatible Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063490u, 146001922u, false, false),
			new SPDiagnosticsCategory("Backward Compatible Site Object Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063491u, 146001923u, false, false),
			new SPDiagnosticsCategory("Business Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063492u, 146001924u, false, false),
			new SPDiagnosticsCategory("Business Data Field", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063517u, 146001949u, false, false),
			new SPDiagnosticsCategory("Business Data Field Control", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063518u, 146001950u, false, false),
			new SPDiagnosticsCategory("Business Data Synchronizer Job", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063519u, 146001951u, false, false),
			new SPDiagnosticsCategory("Cacheable Webpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063529u, 146001961u, false, false),
			new SPDiagnosticsCategory("Category Detail", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063521u, 146001953u, false, false),
			new SPDiagnosticsCategory("Category Webpart Toolbar", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063537u, 146001969u, false, false),
			new SPDiagnosticsCategory("Claims Authentication", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063551u, 146001983u, false, false),
			new SPDiagnosticsCategory("Communities", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063553u, 146001985u, false, false),
			new SPDiagnosticsCategory("Content Following", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063563u, 146001995u, false, false),
			new SPDiagnosticsCategory("Excel Profile Page", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063522u, 146001954u, false, false),
			new SPDiagnosticsCategory("Exchange Task Synchronization", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063564u, 146001996u, false, false),
			new SPDiagnosticsCategory("Feed Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063561u, 146001993u, false, false),
			new SPDiagnosticsCategory("Group", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063569u, 146002001u, false, false),
			new SPDiagnosticsCategory("Group Detail Webpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063526u, 146001958u, false, false),
			new SPDiagnosticsCategory("Item Picker", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063545u, 146001977u, false, false),
			new SPDiagnosticsCategory("Links Checker Job Command Line", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063502u, 146001934u, false, false),
			new SPDiagnosticsCategory("Long Running Operation", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063510u, 146001942u, false, false),
			new SPDiagnosticsCategory("Members Webpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063527u, 146001959u, false, false),
			new SPDiagnosticsCategory("Microfeeds", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063557u, 146001989u, false, false),
			new SPDiagnosticsCategory("My Personal Space", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063531u, 146001963u, false, false),
			new SPDiagnosticsCategory("My Projects", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063570u, 146002002u, false, false),
			new SPDiagnosticsCategory("My Site Document Library", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063558u, 146001990u, false, false),
			new SPDiagnosticsCategory("My Tasks Dashboard", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063567u, 146001999u, false, false),
			new SPDiagnosticsCategory("Personal Pages", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063538u, 146001970u, false, false),
			new SPDiagnosticsCategory("Personal Site Instantiation", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063560u, 146001992u, false, false),
			new SPDiagnosticsCategory("Personal Site Upgrade", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063562u, 146001994u, false, false),
			new SPDiagnosticsCategory("Personal Sites", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063516u, 146001948u, false, false),
			new SPDiagnosticsCategory("PersonalCache", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063573u, 146002005u, false, false),
			new SPDiagnosticsCategory("PointPublishing", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063571u, 146002003u, false, false),
			new SPDiagnosticsCategory("Portal API", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063533u, 146001965u, false, false),
			new SPDiagnosticsCategory("Profile Image Picker", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063542u, 146001974u, false, false),
			new SPDiagnosticsCategory("Profile Property Loader", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063543u, 146001975u, false, false),
			new SPDiagnosticsCategory("Project Discovery", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063555u, 146001987u, false, false),
			new SPDiagnosticsCategory("PublicCdn", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063572u, 146002004u, false, false),
			new SPDiagnosticsCategory("Quick Links", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063534u, 146001966u, false, false),
			new SPDiagnosticsCategory("Related Groups Webpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063528u, 146001960u, false, false),
			new SPDiagnosticsCategory("Runtime", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063493u, 146001925u, false, false),
			new SPDiagnosticsCategory("Safe Event Log", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063509u, 146001941u, false, false),
			new SPDiagnosticsCategory("Scorecard Filter Toolpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063524u, 146001956u, false, false),
			new SPDiagnosticsCategory("Search Boxes", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063536u, 146001968u, false, false),
			new SPDiagnosticsCategory("Site Directory", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063495u, 146001927u, false, false),
			new SPDiagnosticsCategory("Site Directory Util", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063530u, 146001962u, false, false),
			new SPDiagnosticsCategory("Site Mailbox", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063556u, 146001988u, false, false),
			new SPDiagnosticsCategory("Site Upgrade Utils", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063544u, 146001976u, false, false),
			new SPDiagnosticsCategory("Soap Server Exception", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063546u, 146001978u, false, false),
			new SPDiagnosticsCategory("SPS Crawl", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063547u, 146001979u, false, false),
			new SPDiagnosticsCategory("SPS Exchange Notifications", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063552u, 146001984u, false, false),
			new SPDiagnosticsCategory("SPS People", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063549u, 146001981u, false, false),
			new SPDiagnosticsCategory("Tasks and Tools", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063541u, 146001973u, false, false),
			new SPDiagnosticsCategory("Toolbar", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063548u, 146001980u, false, false),
			new SPDiagnosticsCategory("User Context Filter Toolpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063525u, 146001957u, false, false),
			new SPDiagnosticsCategory("User Profiles", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063496u, 146001928u, false, false),
			new SPDiagnosticsCategory("Web Parts", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063497u, 146001929u, false, false),
			new SPDiagnosticsCategory("Webpart", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063535u, 146001967u, false, false),
			new SPDiagnosticsCategory("Webpart Page", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063540u, 146001972u, false, false),
			new SPDiagnosticsCategory("Work Management Data Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063566u, 146001998u, false, false),
			new SPDiagnosticsCategory("Work Management Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 2336063565u, 146001997u, false, false)
		});
		yield return new SPDiagnosticsArea("SharePoint Server", 3275423744u, 3275423744u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Unknown", (string)null, (TraceSeverity)50, (EventSeverity)40, 0u, uint.MaxValue, true, true),
			new SPDiagnosticsCategory("Audit", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456522u, 204713994u, false, false),
			new SPDiagnosticsCategory("Comand Base Validators", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456524u, 204713996u, false, false),
			new SPDiagnosticsCategory("Command Base", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456523u, 204713995u, false, false),
			new SPDiagnosticsCategory("Database", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456538u, 204714010u, false, false),
			new SPDiagnosticsCategory("Distributed Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456544u, 204714016u, false, false),
			new SPDiagnosticsCategory("Event Throttle", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456526u, 204713998u, false, false),
			new SPDiagnosticsCategory("Feature Push Down Manager", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456518u, 204713990u, false, false),
			new SPDiagnosticsCategory("Federated Directory Adapter", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456546u, 204714018u, false, false),
			new SPDiagnosticsCategory("Federated Directory Core", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456545u, 204714017u, false, false),
			new SPDiagnosticsCategory("General", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456513u, 204713985u, false, false),
			new SPDiagnosticsCategory("Http Encoding Utility", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456527u, 204713999u, false, false),
			new SPDiagnosticsCategory("Logging Correlation Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456551u, 71729154u, false, true),
			new SPDiagnosticsCategory("Micro Trace", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456553u, 71729156u, false, true),
			new SPDiagnosticsCategory("My Site Provisioning", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456547u, 204714019u, false, false),
			new SPDiagnosticsCategory("OpenXml", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456517u, 204713989u, false, false),
			new SPDiagnosticsCategory("Prepare to Move", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456531u, 204714003u, false, false),
			new SPDiagnosticsCategory("Service Timer Job Handler", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456519u, 204713991u, false, false),
			new SPDiagnosticsCategory("Session State Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456536u, 204714008u, false, false),
			new SPDiagnosticsCategory("Setup and Upgrade", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456514u, 204713986u, false, false),
			new SPDiagnosticsCategory("Setup Licensing", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456520u, 204713992u, false, false),
			new SPDiagnosticsCategory("Shared Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456515u, 204713987u, false, false),
			new SPDiagnosticsCategory("Site Provisioning", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456548u, 204714020u, false, false),
			new SPDiagnosticsCategory("Social Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456537u, 204714009u, false, false),
			new SPDiagnosticsCategory("SP Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456541u, 204714013u, false, false),
			new SPDiagnosticsCategory("SP Cache Config", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456542u, 204714014u, false, false),
			new SPDiagnosticsCategory("SQM", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456552u, 71729155u, false, true),
			new SPDiagnosticsCategory("State Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456540u, 204714012u, false, false),
			new SPDiagnosticsCategory("Sync Commands", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456532u, 204714004u, false, false),
			new SPDiagnosticsCategory("Taxonomy", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456516u, 204713988u, false, false),
			new SPDiagnosticsCategory("Topology", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456539u, 204714011u, false, false),
			new SPDiagnosticsCategory("Unified Logging Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456550u, 71729153u, false, true),
			new SPDiagnosticsCategory("User Profile", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456534u, 204714006u, false, false),
			new SPDiagnosticsCategory("User Profile Manager", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456535u, 204714007u, false, false),
			new SPDiagnosticsCategory("User Profile Monitor", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456549u, 204714021u, false, false),
			new SPDiagnosticsCategory("Workflow Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 3275456543u, 204714015u, false, false)
		});
		yield return new SPDiagnosticsArea("SharePoint Server Search", 3357933568u, 3357933568u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Admin Audit", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966470u, 29626566u, false, false),
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966350u, 29626369u, false, false),
			new SPDiagnosticsCategory("Advanced Tracing", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966394u, 29626473u, false, false),
			new SPDiagnosticsCategory("Analytics", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966472u, 29626568u, false, false),
			new SPDiagnosticsCategory("App Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966479u, 29626576u, false, false),
			new SPDiagnosticsCategory("Backup", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966351u, 29626372u, true, false),
			new SPDiagnosticsCategory("CB Common", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966352u, 29626373u, true, false),
			new SPDiagnosticsCategory("Connectors:Exchange", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966347u, 29627673u, false, false),
			new SPDiagnosticsCategory("Connectors:File", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966343u, 29627669u, false, false),
			new SPDiagnosticsCategory("Connectors:Framework", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966349u, 29627675u, false, false),
			new SPDiagnosticsCategory("Connectors:HTTP", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966344u, 29627670u, false, false),
			new SPDiagnosticsCategory("Connectors:Notes", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966346u, 29627672u, false, false),
			new SPDiagnosticsCategory("Connectors:People", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966345u, 29627671u, false, false),
			new SPDiagnosticsCategory("Connectors:SharePoint", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966348u, 29627674u, false, false),
			new SPDiagnosticsCategory("Content Index Server", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966452u, 29626543u, true, false),
			new SPDiagnosticsCategory("Crawler:Azure Plugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966342u, 29627574u, false, false),
			new SPDiagnosticsCategory("Crawler:Common", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966337u, 29627569u, false, false),
			new SPDiagnosticsCategory("Crawler:Content Plugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966340u, 29627572u, false, false),
			new SPDiagnosticsCategory("Crawler:FilterDaemon", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966341u, 29627573u, false, false),
			new SPDiagnosticsCategory("Crawler:Gatherer Plugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966338u, 29627570u, false, false),
			new SPDiagnosticsCategory("Crawler:Gatherer Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966339u, 29627571u, false, false),
			new SPDiagnosticsCategory("Discovery", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966489u, 29626587u, false, false),
			new SPDiagnosticsCategory("DSSLogin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966353u, 29626395u, true, false),
			new SPDiagnosticsCategory("EventLog", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966354u, 29626399u, true, false),
			new SPDiagnosticsCategory("Exceptions", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966374u, 29626447u, true, false),
			new SPDiagnosticsCategory("Exchange Integration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966488u, 29626586u, false, false),
			new SPDiagnosticsCategory("FaultInjection", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966369u, 29626439u, true, false),
			new SPDiagnosticsCategory("FDComponentSelection", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966373u, 29626446u, true, false),
			new SPDiagnosticsCategory("FDFilter", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966376u, 29626449u, true, false),
			new SPDiagnosticsCategory("FDNoiseWords", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966378u, 29626451u, true, false),
			new SPDiagnosticsCategory("FDProtocolHandlerInternal", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966379u, 29626452u, true, false),
			new SPDiagnosticsCategory("FDProtocolHandlerOutput", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966380u, 29626453u, true, false),
			new SPDiagnosticsCategory("FDWordSink", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966389u, 29626462u, true, false),
			new SPDiagnosticsCategory("FeatureExtractorPlugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966355u, 29626400u, true, false),
			new SPDiagnosticsCategory("FTE", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966357u, 29626403u, true, false),
			new SPDiagnosticsCategory("FTEAdmin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966372u, 29626445u, true, false),
			new SPDiagnosticsCategory("FTEFiles", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966375u, 29626448u, true, false),
			new SPDiagnosticsCategory("FTEIndexingMaps", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966377u, 29626450u, true, false),
			new SPDiagnosticsCategory("FTEQuery", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966381u, 29626454u, true, false),
			new SPDiagnosticsCategory("HealthRule", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966469u, 29626565u, false, false),
			new SPDiagnosticsCategory("IDXPIChunkBuffer", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966358u, 29626418u, true, false),
			new SPDiagnosticsCategory("IDXPIDestruction", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966359u, 29626419u, true, false),
			new SPDiagnosticsCategory("IDXPIEventLog", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966360u, 29626420u, true, false),
			new SPDiagnosticsCategory("IDXPIFTECursor", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966361u, 29626421u, true, false),
			new SPDiagnosticsCategory("IDXPIGlobalObjectManager", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966362u, 29626422u, true, false),
			new SPDiagnosticsCategory("IDXPIPerfCntr", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966363u, 29626423u, true, false),
			new SPDiagnosticsCategory("IDXPIPlugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966364u, 29626424u, true, false),
			new SPDiagnosticsCategory("IDXPIPropMapper", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966365u, 29626425u, true, false),
			new SPDiagnosticsCategory("IDXPIUpgrade", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966366u, 29626426u, true, false),
			new SPDiagnosticsCategory("IDXPIWords", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966367u, 29626427u, true, false),
			new SPDiagnosticsCategory("IndexerTimeTraces", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966458u, 29626554u, true, false),
			new SPDiagnosticsCategory("PerfCounter Common", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966368u, 29626438u, true, false),
			new SPDiagnosticsCategory("Query", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966370u, 29626443u, false, false),
			new SPDiagnosticsCategory("Query Processor", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966384u, 29626457u, false, false),
			new SPDiagnosticsCategory("Query Processor (advanced)", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966371u, 29626444u, true, false),
			new SPDiagnosticsCategory("Query Processor Events", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966453u, 29626546u, true, false),
			new SPDiagnosticsCategory("Query Throttling", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966486u, 29626584u, false, false),
			new SPDiagnosticsCategory("QueryCache", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966482u, 29626580u, false, false),
			new SPDiagnosticsCategory("QueryComponentSelection", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966382u, 29626455u, true, false),
			new SPDiagnosticsCategory("QueryNoise", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966383u, 29626456u, true, false),
			new SPDiagnosticsCategory("QueryRange", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966385u, 29626458u, true, false),
			new SPDiagnosticsCategory("QueryRank", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966386u, 29626459u, true, false),
			new SPDiagnosticsCategory("QueryThesaurus", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966387u, 29626460u, true, false),
			new SPDiagnosticsCategory("QueryWords", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966388u, 29626461u, true, false),
			new SPDiagnosticsCategory("RichErrorReporting", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966390u, 29626463u, true, false),
			new SPDiagnosticsCategory("ScopesCompilation", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966391u, 29626466u, true, false),
			new SPDiagnosticsCategory("ScopesPlugin", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966392u, 29626467u, true, false),
			new SPDiagnosticsCategory("ScopesQuery", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966393u, 29626468u, true, false),
			new SPDiagnosticsCategory("Search Featurization", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966356u, 29626401u, true, false),
			new SPDiagnosticsCategory("Search foundation common task", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966475u, 29626571u, false, false),
			new SPDiagnosticsCategory("Search service events", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966451u, 29626541u, true, false),
			new SPDiagnosticsCategory("Tenant Graph Api", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966490u, 29626588u, false, false),
			new SPDiagnosticsCategory("Tripoli BigTable", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966395u, 29626475u, true, false),
			new SPDiagnosticsCategory("Tripoli BitStm", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966396u, 29626476u, true, false),
			new SPDiagnosticsCategory("Tripoli Cat", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966397u, 29626477u, true, false),
			new SPDiagnosticsCategory("Tripoli Content Index", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966398u, 29626478u, true, false),
			new SPDiagnosticsCategory("Tripoli CU", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966399u, 29626479u, true, false),
			new SPDiagnosticsCategory("Tripoli Cursor", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966400u, 29626480u, true, false),
			new SPDiagnosticsCategory("Tripoli DocSum", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966401u, 29626481u, true, false),
			new SPDiagnosticsCategory("Tripoli Exceptions", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966402u, 29626482u, true, false),
			new SPDiagnosticsCategory("Tripoli Falloc", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966403u, 29626483u, true, false),
			new SPDiagnosticsCategory("Tripoli Filter", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966404u, 29626484u, true, false),
			new SPDiagnosticsCategory("Tripoli Filter Registration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966405u, 29626485u, true, false),
			new SPDiagnosticsCategory("Tripoli FilterWids", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966406u, 29626486u, true, false),
			new SPDiagnosticsCategory("Tripoli FindFirst", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966407u, 29626487u, true, false),
			new SPDiagnosticsCategory("Tripoli Fresh List", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966408u, 29626489u, true, false),
			new SPDiagnosticsCategory("Tripoli FSNotify", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966409u, 29626490u, true, false),
			new SPDiagnosticsCategory("Tripoli Heap", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966410u, 29626491u, true, false),
			new SPDiagnosticsCategory("Tripoli Key Maker", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966411u, 29626493u, true, false),
			new SPDiagnosticsCategory("Tripoli KeyList", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966412u, 29626494u, true, false),
			new SPDiagnosticsCategory("Tripoli MergeLog", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966413u, 29626495u, true, false),
			new SPDiagnosticsCategory("Tripoli Noise", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966414u, 29626496u, true, false),
			new SPDiagnosticsCategory("Tripoli Normalize", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966415u, 29626497u, true, false),
			new SPDiagnosticsCategory("Tripoli Parse", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966416u, 29626498u, true, false),
			new SPDiagnosticsCategory("Tripoli PComp", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966417u, 29626499u, true, false),
			new SPDiagnosticsCategory("Tripoli PDir", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966418u, 29626500u, true, false),
			new SPDiagnosticsCategory("Tripoli Pending", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966419u, 29626501u, true, false),
			new SPDiagnosticsCategory("Tripoli Perf", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966420u, 29626502u, true, false),
			new SPDiagnosticsCategory("Tripoli PidTable", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966421u, 29626503u, true, false),
			new SPDiagnosticsCategory("Tripoli PropStore", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966422u, 29626504u, true, false),
			new SPDiagnosticsCategory("Tripoli PropTime", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966423u, 29626505u, true, false),
			new SPDiagnosticsCategory("Tripoli Proxy", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966424u, 29626506u, true, false),
			new SPDiagnosticsCategory("Tripoli Query", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966425u, 29626507u, true, false),
			new SPDiagnosticsCategory("Tripoli QUtil", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966426u, 29626508u, true, false),
			new SPDiagnosticsCategory("Tripoli Range Query", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966427u, 29626509u, true, false),
			new SPDiagnosticsCategory("Tripoli Regex", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966428u, 29626510u, true, false),
			new SPDiagnosticsCategory("Tripoli Results", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966429u, 29626511u, true, false),
			new SPDiagnosticsCategory("Tripoli RowTime", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966430u, 29626512u, true, false),
			new SPDiagnosticsCategory("Tripoli SecStore", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966431u, 29626513u, true, false),
			new SPDiagnosticsCategory("Tripoli Srch", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966432u, 29626514u, true, false),
			new SPDiagnosticsCategory("Tripoli Thesaurus", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966433u, 29626515u, true, false),
			new SPDiagnosticsCategory("Tripoli VA", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966434u, 29626517u, true, false),
			new SPDiagnosticsCategory("Tripoli WidList", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966435u, 29626518u, true, false),
			new SPDiagnosticsCategory("Tripoli Words", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966436u, 29626519u, true, false),
			new SPDiagnosticsCategory("Tripoli Workids", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966437u, 29626520u, true, false),
			new SPDiagnosticsCategory("Tripoli YACC", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966438u, 29626521u, true, false),
			new SPDiagnosticsCategory("TripoliBufferCache", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966439u, 29626522u, true, false),
			new SPDiagnosticsCategory("Used Component", (string)null, (TraceSeverity)50, (EventSeverity)80, 3357966440u, 29626523u, true, false)
		});
		yield return new SPDiagnosticsArea("SharePoint Translation Services", 3366518784u, 3366518784u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551561u, 210407433u, false, false),
			new SPDiagnosticsCategory("Backup and Restore", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551559u, 210407431u, false, false),
			new SPDiagnosticsCategory("Configuration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551557u, 210407429u, false, false),
			new SPDiagnosticsCategory("Database", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551558u, 210407430u, false, false),
			new SPDiagnosticsCategory("Document Parsing", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551562u, 210407434u, false, false),
			new SPDiagnosticsCategory("General", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551553u, 210407425u, false, false),
			new SPDiagnosticsCategory("Machine Translation", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551563u, 210407435u, false, false),
			new SPDiagnosticsCategory("Object Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551555u, 210407427u, false, false),
			new SPDiagnosticsCategory("PowerShell", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551560u, 210407432u, false, false),
			new SPDiagnosticsCategory("Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551556u, 210407428u, false, false),
			new SPDiagnosticsCategory("Synchronous Job", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551564u, 210407436u, false, false),
			new SPDiagnosticsCategory("Timer Job", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551554u, 210407426u, false, false),
			new SPDiagnosticsCategory("Translation", (string)null, (TraceSeverity)50, (EventSeverity)80, 3366551565u, 210407437u, false, false)
		});
		yield return new SPDiagnosticsArea("Visio Graphics Service", 683343872u, 683343872u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376641u, 59486209u, false, false),
			new SPDiagnosticsCategory("Data Connection", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376642u, 59486210u, false, false),
			new SPDiagnosticsCategory("File Handler", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376643u, 59486211u, false, false),
			new SPDiagnosticsCategory("Graphics Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376647u, 59486215u, false, false),
			new SPDiagnosticsCategory("Parser", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376652u, 59486220u, false, false),
			new SPDiagnosticsCategory("Recalculation", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376651u, 59486219u, false, false),
			new SPDiagnosticsCategory("Refresh", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376645u, 59486213u, false, false),
			new SPDiagnosticsCategory("Rendering diagram model", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376649u, 59486217u, false, false),
			new SPDiagnosticsCategory("Server object model", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376650u, 59486218u, false, false),
			new SPDiagnosticsCategory("Web Access", (string)null, (TraceSeverity)50, (EventSeverity)80, 683376648u, 59486216u, false, false)
		});
		yield return new SPDiagnosticsArea("Web Content Management", 18415616u, 18415616u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Asset Library", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448391u, 1150983u, false, false),
			new SPDiagnosticsCategory("CMIS Connectors", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448392u, 1150984u, false, false),
			new SPDiagnosticsCategory("Content Deployment", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448386u, 1150978u, false, false),
			new SPDiagnosticsCategory("Microsoft Content Management Server 2002 Migration", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448387u, 1150979u, false, false),
			new SPDiagnosticsCategory("Publishing", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448389u, 1150981u, false, false),
			new SPDiagnosticsCategory("Publishing Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448385u, 1150977u, false, false),
			new SPDiagnosticsCategory("Publishing Provisioning", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448388u, 1150980u, false, false),
			new SPDiagnosticsCategory("Site Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 18448390u, 1150982u, false, false)
		});
		yield return new SPDiagnosticsArea("Word Automation Services", 3309568000u, 3309568000u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600777u, 206848009u, false, false),
			new SPDiagnosticsCategory("Backup and Restore", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600775u, 206848007u, false, false),
			new SPDiagnosticsCategory("Configuration", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600773u, 206848005u, false, false),
			new SPDiagnosticsCategory("Database", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600774u, 206848006u, false, false),
			new SPDiagnosticsCategory("General", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600769u, 206848001u, false, false),
			new SPDiagnosticsCategory("Object Model", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600771u, 206848003u, false, false),
			new SPDiagnosticsCategory("PowerShell", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600776u, 206848008u, false, false),
			new SPDiagnosticsCategory("Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600772u, 206848004u, false, false),
			new SPDiagnosticsCategory("Synchronous Conversion", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600778u, 206848010u, false, false),
			new SPDiagnosticsCategory("Timer Job", (string)null, (TraceSeverity)50, (EventSeverity)80, 3309600770u, 206848002u, false, false)
		});
	}

	public DiagnosticsService()
	{
	}

	public DiagnosticsService(string name, SPFarm parent)
		: base(name, parent)
	{
		((SPService)this).AutoProvision = true;
	}

	private static string GetResourceDllFromProviderGuid(Guid eventPublisher)
	{
		string keyName = string.Format(CultureInfo.InvariantCulture, "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}", new object[1] { eventPublisher });
		return Registry.GetValue(keyName, "MessageFileName", null) as string;
	}

	public static DiagnosticsService LocalToFarm(SPFarm farm)
	{
		return SPDiagnosticsServiceBase.GetLocalToFarm<DiagnosticsService>(farm);
	}

	public override void Update()
	{
		ULS.SendTraceTag(1664185977u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "In {0}.Update", ((object)this).GetType());
		((SPDiagnosticsServiceBase)this).Update();
		PushToRegistry(this, skipLogLocation: true);
		if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObject)this).Farm.TimerService).Instances).Count > 1)
		{
			CreateTimerJob();
		}
		GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
		ULS.SendTraceTag(1664185978u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Leaving {0}.Update", ((object)this).GetType());
	}

	private void ConstructEventTraceConfig(byte[] traceConfig, byte[] eventConfig, IList<SPDiagnosticsServiceBase> diagnosticsServices)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>> dictionary = new Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>>();
		Dictionary<ushort, ushort> dictionary2 = new Dictionary<ushort, ushort>();
		bool flag = false;
		checked
		{
			foreach (SPDiagnosticsServiceBase diagnosticsService in diagnosticsServices)
			{
				foreach (SPDiagnosticsArea area in diagnosticsService.Areas)
				{
					foreach (SPDiagnosticsCategory category in area.Categories)
					{
						ULS.SendTraceTag(4577363u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Setting area '{0}', category '{1}' for service '{2}'({3}) trace level to '{4}'.", ((SPDiagnosticsItem)area).Name, ((SPDiagnosticsItem)category).Name, ((SPPersistedObject)diagnosticsService).TypeName, ((object)diagnosticsService).GetType().ToString(), ((object)category.TraceSeverity).ToString());
						if (((SPDiagnosticsItem)category).Id == uint.MaxValue && string.Compare(((SPDiagnosticsItem)category).Name, "Unknown", StringComparison.OrdinalIgnoreCase) == 0)
						{
							traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity(category.TraceSeverity);
							eventConfig[0] = (byte)EventSeverityToULSEventSeverity(category.EventSeverity);
							flag = true;
							continue;
						}
						uint id = ((SPDiagnosticsItem)category).Id;
						ushort key = (ushort)((id & 0xFFFF000) >> 12);
						ushort num = (ushort)(id & 0xFFF);
						if (!dictionary.ContainsKey(key))
						{
							dictionary[key] = new Dictionary<ushort, SPDiagnosticsCategory>();
							dictionary2[key] = num;
						}
						if (num > dictionary2[key])
						{
							dictionary2[key] = num;
						}
						dictionary[key].Add(num, category);
					}
				}
			}
			if (!flag)
			{
				traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity((TraceSeverity)100);
				eventConfig[0] = (byte)EventSeverityToULSEventSeverity((EventSeverity)100);
			}
			int num2 = 1;
			foreach (ushort key2 in dictionary.Keys)
			{
				if (num2 >= MAX_THROTTLLING_CONFIG_SIZE - 4)
				{
					ULS.SendTraceTag(1664186160u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
					break;
				}
				traceConfig[num2] = (byte)(key2 & 0xFF);
				eventConfig[num2] = traceConfig[num2];
				num2++;
				traceConfig[num2] = (byte)((key2 & 0xFF00) >> 8);
				eventConfig[num2] = traceConfig[num2];
				num2++;
				ushort num3 = (ushort)(dictionary2[key2] + 1);
				traceConfig[num2] = (byte)(num3 & 0xFF);
				eventConfig[num2] = traceConfig[num2];
				num2++;
				traceConfig[num2] = (byte)((num3 & 0xFF00) >> 8);
				eventConfig[num2] = traceConfig[num2];
				num2++;
				if (num2 >= MAX_THROTTLLING_CONFIG_SIZE - num3)
				{
					ULS.SendTraceTag(1664186161u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
					break;
				}
				IDictionary<ushort, SPDiagnosticsCategory> dictionary3 = dictionary[key2];
				for (ushort num4 = 0; num4 < num3; num4 = (ushort)unchecked((int)checked(unchecked((uint)num4) + 1u)))
				{
					if (dictionary3.ContainsKey(num4))
					{
						SPDiagnosticsCategory val = dictionary3[num4];
						traceConfig[num2] = (byte)TraceSeverityToULSTraceSeverity(val.TraceSeverity);
						eventConfig[num2] = (byte)EventSeverityToULSEventSeverity(val.EventSeverity);
					}
					else
					{
						traceConfig[num2] = 0;
						eventConfig[num2] = 0;
					}
					num2++;
				}
			}
		}
	}

	private static ULSEventSeverity EventSeverityToULSEventSeverity(EventSeverity sev)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if ((int)sev <= 40)
		{
			if ((int)sev <= 10)
			{
				if ((int)sev == 0)
				{
					return (ULSEventSeverity)0;
				}
				if ((int)sev == 10)
				{
					goto IL_0051;
				}
			}
			else
			{
				if ((int)sev == 20 || (int)sev == 30)
				{
					goto IL_0051;
				}
				if ((int)sev == 40)
				{
					return ULSEventSeverity.Error;
				}
			}
		}
		else if ((int)sev <= 70)
		{
			if ((int)sev == 50 || (int)sev == 60)
			{
				return ULSEventSeverity.Warning;
			}
			if ((int)sev == 70)
			{
				goto IL_005a;
			}
		}
		else
		{
			if ((int)sev == 80)
			{
				goto IL_005a;
			}
			if ((int)sev != 90 && (int)sev == 100)
			{
			}
		}
		return ULSEventSeverity.Verbose;
		IL_005a:
		return ULSEventSeverity.Informational;
		IL_0051:
		return ULSEventSeverity.Critical;
	}

	internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)traceSeverity <= 15)
		{
			if ((int)traceSeverity == 0)
			{
				return (ULSTraceLevel)0;
			}
			if ((int)traceSeverity == 10)
			{
				return ULSTraceLevel.Unexpected;
			}
			if ((int)traceSeverity == 15)
			{
				return ULSTraceLevel.Monitorable;
			}
		}
		else if ((int)traceSeverity <= 50)
		{
			if ((int)traceSeverity == 20)
			{
				return ULSTraceLevel.High;
			}
			if ((int)traceSeverity == 50)
			{
				return ULSTraceLevel.Medium;
			}
		}
		else
		{
			if ((int)traceSeverity == 100)
			{
				return ULSTraceLevel.Verbose;
			}
			if ((int)traceSeverity == 200)
			{
				return ULSTraceLevel.VerboseEx;
			}
		}
		return ULSTraceLevel.Verbose;
	}

	public void CreateTimerJob()
	{
		//IL_007c: Expected O, but got Unknown
		//IL_00ab: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			lock (s_lock)
			{
				bool flag = false;
				int num = 0;
				while (!flag)
				{
					try
					{
						DiagnosticsServiceTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)((SPPersistedObject)this).Farm.TimerService).JobDefinitions).GetValue<DiagnosticsServiceTimerJobDefinition>("DiagnosticsServiceTimerJobDefinition");
						if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
						{
							((SPPersistedObject)value).Delete();
						}
					}
					catch (ArgumentException)
					{
					}
					try
					{
						DiagnosticsServiceTimerJobDefinition diagnosticsServiceTimerJobDefinition = new DiagnosticsServiceTimerJobDefinition("DiagnosticsServiceTimerJobDefinition", (SPService)(object)((SPPersistedObject)this).Farm.TimerService);
						((SPJobDefinition)diagnosticsServiceTimerJobDefinition).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
						((SPPersistedObject)diagnosticsServiceTimerJobDefinition).Update();
						flag = true;
					}
					catch (SPDuplicateObjectException ex2)
					{
						SPDuplicateObjectException ex3 = ex2;
						ULS.SendTraceTag(2174991u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ((object)ex3).ToString());
					}
					catch (SPDeletedConcurrencyException ex4)
					{
						SPDeletedConcurrencyException ex5 = ex4;
						ULS.SendTraceTag(2174992u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ((object)ex5).ToString());
					}
					if (!flag)
					{
						if (++num > 50)
						{
							ULS.SendTraceTag(2174993u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retry count for scheduling DiagnosticsService Timer Job hit maximum count {0}. Retrying stopped and throwing an SPException.", 50.ToString(CultureInfo.CurrentCulture));
							throw new SPException(SPResource.GetString("FailedToScheduleDiagnosticsServiceTimerJob", new object[0]));
						}
						Thread.Sleep(500 * num);
						ULS.SendTraceTag(2174994u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retrying (attempt {0}) scheduling DiagnosticsService Timer Job", num.ToString(CultureInfo.CurrentCulture));
					}
				}
				ULS.SendTraceTag(1664186162u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled DiagnosticsService Timer Job");
			}
		}
	}

	private static void PushToRegistry(DiagnosticsService diagnosticsConfig, bool skipLogLocation)
	{
		ULS.SendTraceTag(4577364u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Pushing config to registry");
		if ((SPPersistedObject)(object)diagnosticsConfig == (SPPersistedObject)null)
		{
			return;
		}
		string subkey = "SOFTWARE\\Microsoft\\Office Server\\16.0";
		try
		{
			byte[] array = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			byte[] array2 = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			List<SPDiagnosticsServiceBase> list = new List<SPDiagnosticsServiceBase>();
			list.Add((SPDiagnosticsServiceBase)(object)diagnosticsConfig);
			diagnosticsConfig.ConstructEventTraceConfig(array2, array, list);
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subkey);
			if (registryKey == null)
			{
				return;
			}
			registryKey.SetValue("EventThreshold", array, RegistryValueKind.Binary);
			registryKey.SetValue("TraceThreshold", array2, RegistryValueKind.Binary);
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				registryKey.SetValue("FloodProtectionEnabled", local.EventLogFloodProtectionEnabled, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionThreshold", local.EventLogFloodProtectionThreshold, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionTriggerPeriod", local.EventLogFloodProtectionTriggerPeriod, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionQuietPeriod", local.EventLogFloodProtectionQuietPeriod, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionNotifyInterval", local.EventLogFloodProtectionNotifyInterval, RegistryValueKind.DWord);
				registryKey.SetValue("WatsonEnabled", local.ErrorReportingEnabled, RegistryValueKind.DWord);
				registryKey.SetValue("DownloadErrorReportingUpdates", local.DownloadErrorReportingUpdates, RegistryValueKind.DWord);
				using RegistryKey registryKey2 = registryKey.CreateSubKey("Diagnostics");
				if (registryKey2 != null)
				{
					registryKey2.SetValue("QMEnable", local.CEIPEnabled, RegistryValueKind.DWord);
					SPFarm farm = ((SPPersistedObject)diagnosticsConfig).Farm;
					if ((SPPersistedObject)(object)farm != (SPPersistedObject)null)
					{
						registryKey2.SetValue("UID", ((SPPersistedObject)farm).Id.ToByteArray(), RegistryValueKind.Binary);
					}
				}
			}
			ULS.SendTraceTag(1664186163u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully saved {0} config.", ((object)diagnosticsConfig).GetType());
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(4577365u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "SecurityException trying to save {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex.ToString());
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1664186164u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unable to access registry to save {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4577366u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unexpected exception saving {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex3.ToString());
			throw;
		}
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IEnumerable<IDiagnosticsLevel> GetItems()
	{
		foreach (SPDiagnosticsArea area in ((SPDiagnosticsServiceBase)this).Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				yield return (IDiagnosticsLevel)(object)category;
			}
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void SetItem(int key, TraceSeverity traceSeverity, EventSeverity eventSeverity)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SPDiagnosticsCategory val = null;
		foreach (SPDiagnosticsArea area in ((SPDiagnosticsServiceBase)this).Areas)
		{
			val = area.Categories[checked((uint)key)];
			if (val != null)
			{
				break;
			}
		}
		if (val != null)
		{
			val.TraceSeverity = traceSeverity;
			val.EventSeverity = eventSeverity;
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void SetItem(IDiagnosticsLevel item, TraceSeverity traceSeverity, EventSeverity eventSeverity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (item != null)
		{
			IDiagnosticsLevel item2 = GetItem(item.Id);
			if (item2 != null)
			{
				item2.TraceSeverity = traceSeverity;
				item2.EventSeverity = eventSeverity;
			}
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void ResetItem(IDiagnosticsLevel item)
	{
		if (item != null)
		{
			IDiagnosticsLevel item2 = GetItem(item.Id);
			SPDiagnosticsCategory val = (SPDiagnosticsCategory)(object)((item2 is SPDiagnosticsCategory) ? item2 : null);
			if (val != null)
			{
				val.ResetToDefaults();
			}
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void ResetItem(int key)
	{
		IDiagnosticsLevel item = GetItem(key);
		SPDiagnosticsCategory val = (SPDiagnosticsCategory)(object)((item is SPDiagnosticsCategory) ? item : null);
		if (val != null)
		{
			val.ResetToDefaults();
		}
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IDiagnosticsLevel GetItem(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		foreach (SPDiagnosticsArea area in ((SPDiagnosticsServiceBase)this).Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				if (string.Compare(name, ((SPDiagnosticsItem)category).Name, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, ((SPDiagnosticsItem)category).LocalizedName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return (IDiagnosticsLevel)(object)category;
				}
			}
		}
		return null;
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IDiagnosticsLevel GetItem(int key)
	{
		foreach (SPDiagnosticsArea area in ((SPDiagnosticsServiceBase)this).Areas)
		{
			SPDiagnosticsCategory val = area.Categories[checked((uint)key)];
			if (val != null)
			{
				return (IDiagnosticsLevel)(object)val;
			}
		}
		return null;
	}

	public override void Provision()
	{
		string text = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "LogPath", null) as string;
		if (text != null)
		{
			try
			{
				text = Environment.ExpandEnvironmentVariables(text);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				DirectorySecurity accessControl = directoryInfo.GetAccessControl();
				if (!accessControl.AreAccessRulesCanonical)
				{
					CanonicalizeAcl(accessControl);
				}
				accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_ADMIN_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_RESTRICTED_WPG_V4", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directoryInfo.SetAccessControl(accessControl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.ShipAssertTag(1664186165u, ULSCat.msoulscat_ULS, false, "Cannot edit the ACL for current directory {0}", text);
			}
		}
		PushToRegistry(this, skipLogLocation: false);
		((SPPersistedObject)this).Provision();
	}

	private static void CanonicalizeAcl<T>(T passedAcl) where T : FileSystemSecurity, new()
	{
		T val = new T();
		Type typeFromHandle = typeof(SecurityIdentifier);
		foreach (FileSystemAccessRule accessRule in passedAcl.GetAccessRules(includeExplicit: true, includeInherited: true, typeFromHandle))
		{
			val.AddAccessRule(accessRule);
		}
		string securityDescriptorSddlForm = val.GetSecurityDescriptorSddlForm(AccessControlSections.Access);
		passedAcl.SetSecurityDescriptorSddlForm(securityDescriptorSddlForm, AccessControlSections.Access);
	}
}
