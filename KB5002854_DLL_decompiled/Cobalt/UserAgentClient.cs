using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt;

public class UserAgentClient
{
	[Flags]
	public enum ClientInfo
	{
		None = 0,
		MicrosoftClient = 1,
		TestClient = 2,
		GenericFdaOnly = 4
	}

	public static class Known
	{
		public enum Id : uint
		{
			Unknown,
			NotSpecified,
			Office14Rtm,
			Office14Sp,
			Word,
			Excel,
			PowerPoint,
			OneNote,
			UniversalWord,
			UniversalExcel,
			UniversalPowerPoint,
			UniversalOneNote,
			Wac14,
			MsoSync,
			UnitTest,
			Visio,
			Publisher,
			SharePointWorkspace,
			Outlook,
			Access,
			Project,
			InfoPath,
			SharePointDesigner,
			ClView,
			Lync,
			CobaltDebugger,
			OneNoteService,
			CobaltToolkit,
			CobaltClientEmulator,
			CobaltPerfTool,
			CobaltDraw,
			MediaAnalysisAndTransformService,
			SyncClient,
			OneNoteModernSync
		}

		public static readonly UserAgentClient NotSpecified = new UserAgentClient("notspecified", "Not Specified", ClientInfo.None, Id.NotSpecified);

		public static readonly UserAgentClient Office14Rtm = new UserAgentClient("mso14rtm", "Office 14 RTM", ClientInfo.MicrosoftClient, Id.Office14Rtm);

		public static readonly UserAgentClient Office14Sp = new UserAgentClient("mso14sp", "Office 14 SP", ClientInfo.MicrosoftClient, Id.Office14Sp);

		public static readonly UserAgentClient Word = new UserAgentClient("msword", "Word", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Word);

		public static readonly UserAgentClient Excel = new UserAgentClient("msexcl", "Excel", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Excel);

		public static readonly UserAgentClient PowerPoint = new UserAgentClient("msppt", "PowerPoint", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.PowerPoint);

		public static readonly UserAgentClient OneNote = new UserAgentClient("msone", "OneNote", ClientInfo.MicrosoftClient, Id.OneNote);

		public static readonly UserAgentClient UniversalWord = new UserAgentClient("msuword", "Universal Word", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.UniversalWord);

		public static readonly UserAgentClient UniversalExcel = new UserAgentClient("msuexcl", "Universal Excel", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.UniversalExcel);

		public static readonly UserAgentClient UniversalPowerPoint = new UserAgentClient("msuppt", "Universal PowerPoint", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.UniversalPowerPoint);

		public static readonly UserAgentClient UniversalOneNote = new UserAgentClient("msuone", "Universal OneNote", ClientInfo.MicrosoftClient, Id.UniversalOneNote);

		public static readonly UserAgentClient Wac14 = new UserAgentClient("mswac", "WAC", ClientInfo.MicrosoftClient, Id.Wac14);

		public static readonly UserAgentClient MsoSync = new UserAgentClient("msosync", "MsoSync", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.MsoSync);

		public static readonly UserAgentClient UnitTest = new UserAgentClient("msunittest", "Unit Test", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.UnitTest);

		public static readonly UserAgentClient Visio = new UserAgentClient("msvisio", "Visio", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Visio);

		public static readonly UserAgentClient Publisher = new UserAgentClient("mspub", "Publisher", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Publisher);

		public static readonly UserAgentClient SharePointWorkspace = new UserAgentClient("msspwxp", "SharePoint Workspace", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.SharePointWorkspace);

		public static readonly UserAgentClient Outlook = new UserAgentClient("msoutlook", "Outlook", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Outlook);

		public static readonly UserAgentClient Access = new UserAgentClient("msaccess", "Access", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Access);

		public static readonly UserAgentClient Project = new UserAgentClient("msproject", "Project", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Project);

		public static readonly UserAgentClient InfoPath = new UserAgentClient("msinfopath", "InfoPath", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.InfoPath);

		public static readonly UserAgentClient SharePointDesigner = new UserAgentClient("msspdx", "SharePoint Designer", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.SharePointDesigner);

		public static readonly UserAgentClient ClView = new UserAgentClient("msclview", "CLView", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.ClView);

		public static readonly UserAgentClient Lync = new UserAgentClient("mslync", "Lync", ClientInfo.MicrosoftClient | ClientInfo.GenericFdaOnly, Id.Lync);

		public static readonly UserAgentClient CobaltDebugger = new UserAgentClient("mscobaltdbg", "Cobalt Debugger", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.CobaltDebugger);

		public static readonly UserAgentClient OneNoteService = new UserAgentClient("msoneservice", "OneNoteService", ClientInfo.MicrosoftClient, Id.OneNoteService);

		public static readonly UserAgentClient CobaltToolkit = new UserAgentClient("mscobalttkt", "Cobalt Toolkit", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.CobaltToolkit);

		public static readonly UserAgentClient CobaltClientEmulator = new UserAgentClient("mscobaltce", "Cobalt Client Emulator", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.CobaltClientEmulator);

		public static readonly UserAgentClient CobaltPerfTool = new UserAgentClient("mscobaltperf", "Cobalt Performance Tool", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.CobaltPerfTool);

		public static readonly UserAgentClient CobaltDraw = new UserAgentClient("mscdraw", "Cobalt Draw", ClientInfo.MicrosoftClient | ClientInfo.TestClient, Id.CobaltDraw);

		public static readonly UserAgentClient MediaAnalysisAndXFormService = new UserAgentClient("mediaxform", "Media Analysis and Transformation Service", ClientInfo.MicrosoftClient, Id.MediaAnalysisAndTransformService);

		public static readonly UserAgentClient SyncClient = new UserAgentClient("onedrivesync", "OneDrive Sync Client", ClientInfo.MicrosoftClient, Id.SyncClient);

		public static readonly UserAgentClient OneNoteModernSync = new UserAgentClient("onenotemodernsync", "OneNoteModernSync", ClientInfo.MicrosoftClient, Id.OneNoteModernSync);

		private static readonly Dictionary<string, UserAgentClient> StringIdToClient = new Dictionary<string, UserAgentClient>
		{
			{ NotSpecified.Id, NotSpecified },
			{ Office14Rtm.Id, Office14Rtm },
			{ Office14Sp.Id, Office14Sp },
			{ Word.Id, Word },
			{ Excel.Id, Excel },
			{ PowerPoint.Id, PowerPoint },
			{ OneNote.Id, OneNote },
			{ UniversalWord.Id, UniversalWord },
			{ UniversalExcel.Id, UniversalExcel },
			{ UniversalPowerPoint.Id, UniversalPowerPoint },
			{ UniversalOneNote.Id, UniversalOneNote },
			{ Wac14.Id, Wac14 },
			{ MsoSync.Id, MsoSync },
			{ UnitTest.Id, UnitTest },
			{ Visio.Id, Visio },
			{ Publisher.Id, Publisher },
			{ SharePointWorkspace.Id, SharePointWorkspace },
			{ Outlook.Id, Outlook },
			{ Access.Id, Access },
			{ Project.Id, Project },
			{ InfoPath.Id, InfoPath },
			{ SharePointDesigner.Id, SharePointDesigner },
			{ ClView.Id, ClView },
			{ Lync.Id, Lync },
			{ CobaltDebugger.Id, CobaltDebugger },
			{ OneNoteService.Id, OneNoteService },
			{ CobaltToolkit.Id, CobaltToolkit },
			{ CobaltClientEmulator.Id, CobaltClientEmulator },
			{ CobaltPerfTool.Id, CobaltPerfTool },
			{ CobaltDraw.Id, CobaltDraw },
			{ OneNoteModernSync.Id, OneNoteModernSync }
		};

		public static IEnumerable<UserAgentClient> All => StringIdToClient.Values.AsReadOnlyCollection();

		public static UserAgentClient Lookup(string id)
		{
			if (StringIdToClient.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}
	}

	private readonly string _id;

	private readonly string _description;

	private readonly ClientInfo _clientInfo;

	public string Id => _id;

	public Known.Id KnownId { get; private set; }

	public string Description => _description;

	public ClientInfo TheClientInfo => _clientInfo;

	public static UserAgentClient Get(string id)
	{
		return Known.Lookup(id) ?? new UserAgentClient(id, null, ClientInfo.None, Known.Id.Unknown);
	}

	public static UserAgentClient FromHttpUserAgent(string httpUserAgent, string appTitle = null)
	{
		httpUserAgent = httpUserAgent ?? string.Empty;
		appTitle = appTitle ?? string.Empty;
		if (appTitle.Equals("Media Analysis and Transformation Service", StringComparison.OrdinalIgnoreCase) || httpUserAgent.StartsWith("OneDriveMeTA", StringComparison.OrdinalIgnoreCase) || httpUserAgent.StartsWith("ODMTARead", StringComparison.OrdinalIgnoreCase) || httpUserAgent.StartsWith("OneDriveMpc", StringComparison.OrdinalIgnoreCase))
		{
			return Known.MediaAnalysisAndXFormService;
		}
		if (httpUserAgent.StartsWith("Microsoft SkyDriveSync", StringComparison.OrdinalIgnoreCase))
		{
			return Known.SyncClient;
		}
		return Known.NotSpecified;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((UserAgentClient)right);
	}

	public bool Equals(UserAgentClient other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Id == other.Id;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public static bool operator ==(UserAgentClient compare1, UserAgentClient compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(UserAgentClient compare1, UserAgentClient compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return _description ?? _id;
	}

	private UserAgentClient(string id, string description, ClientInfo clientInfo, Known.Id knownId)
	{
		_id = id ?? "notspecified";
		_description = description;
		_clientInfo = clientInfo;
		KnownId = knownId;
	}
}
