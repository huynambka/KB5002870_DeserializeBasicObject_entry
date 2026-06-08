using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.CommandsApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "commands", RequiredRight = ResourceRight.None, ServerTypeId = "A017F381-A6E1-420B-820E-0665475335AC", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class Commands
{
	private readonly Drive m_drive;

	private string m_defaultScope = string.Empty;

	private FileSystemItem m_fileSystemItem;

	private bool m_fileSystemCommand;

	private static readonly List<string> LinkTypes = new List<string> { "view", "edit" };

	private static readonly List<string> VideoExtensions = new List<string>
	{
		"mts", "m2ts", "ts", "3gp", "3g2", "3gp2", "3gpp", "asf", "wmv", "avi",
		"m4v", "mov", "mp4", "mp4v", "ogg", "webm", "movie"
	};

	private static readonly List<string> JpgExtensions = new List<string>
	{
		"m4a", "mp3", "wma", "bas", "bash", "bat", "c", "cbl", "cmd", "cpp",
		"cs", "css", "csv", "h", "java", "js", "json", "php", "pl", "ps1",
		"py", "rb", "sh", "sql", "vb", "xaml", "xml", "yaml", "yml", "epub",
		"heic", "heif", "sketch", "xd", "arw", "cr2", "crw", "erf", "mef", "mrw",
		"nef", "orf", "nrw", "pef", "raw", "rw2", "rw1", "sr2", "dng", "ai",
		"cur", "epi", "eps", "epsf", "epsi", "ico", "icon", "pict", "ps", "psb",
		"psd", "xbm", "xcf", "xpm", "pano", "fppx", "hcp", "bmp", "png", "jpeg",
		"jpg", "jfif", "tiff", "tif", "gif", "dcm", "dcm30", "dic", "dicm", "dicom",
		"3mf", "fbx", "obj", "ply", "stl", "cool", "glb", "doc", "docx", "ppt",
		"pptx", "pptm", "potx", "potm", "pot", "ppsx", "pps", "ppsxm", "odt", "odp",
		"rtf", "pdf", "eml", "msg", "txt", "log", "htm", "html", "markdown", "md",
		"mts", "m2ts", "ts", "3gp", "3g2", "3gp2", "3gpp", "asf", "wmv", "avi",
		"m4v", "mov", "mp4", "mp4v", "ogg", "webm", "movie", "dwg", "key", "numbers",
		"pages"
	};

	private static readonly List<string> PdfExtensions = new List<string>
	{
		"doc", "docx", "epub", "xlsx", "xlsm", "xls", "ppt", "pptx", "ppsx", "pps",
		"odt", "ods", "odp", "rtf", "htm", "html", "md", "markdown", "eml", "msg",
		"tif", "tiff"
	};

	[ClientCallableProperty(Name = "formats", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Command Formats
	{
		get
		{
			if (m_fileSystemCommand)
			{
				return null;
			}
			if (!SPEnvironment.IsMediaServiceSupported)
			{
				return null;
			}
			Command command = new Command();
			command.Dash = new Protocol
			{
				Extensions = VideoExtensions
			};
			command.Glb = new Protocol
			{
				Extensions = MediaTAUrlGenerator.GlbConvertableTypes
			};
			command.Hls = new Protocol
			{
				Extensions = VideoExtensions
			};
			command.Html = new Protocol
			{
				Extensions = MediaTAUrlGenerator.HtmlConvertableTypes
			};
			command.Jpg = new Protocol
			{
				Extensions = JpgExtensions
			};
			command.Pdf = new Protocol
			{
				Extensions = PdfExtensions
			};
			return command;
		}
	}

	[ClientCallableProperty(Name = "createLink", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Command CreateLink
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl) && m_fileSystemCommand)
			{
				return null;
			}
			List<string> list = new List<string>();
			if (FileServiceHelper.IsSharingEnabled(ScopeType.anonymous, m_drive.Site.ID, m_drive.Web.ID))
			{
				list.Add(ScopeType.anonymous.ToString());
			}
			if (FileServiceHelper.IsSharingEnabled(ScopeType.organization, m_drive.Site.ID, m_drive.Web.ID))
			{
				list.Add(ScopeType.organization.ToString());
			}
			Command command = new Command();
			command.DefaultScope = m_defaultScope;
			command.LinkTypes = LinkTypes;
			command.Scopes = list;
			return command;
		}
	}

	[ClientCallableProperty(Name = "invite", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Command Invite
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (m_fileSystemItem == null || !m_fileSystemCommand)
			{
				return null;
			}
			SPListItem item = m_fileSystemItem.Item;
			SharingInformationRequest val = new SharingInformationRequest();
			val.MaxPrincipalsToReturn = 0;
			SharingInformation sharingInformation = SPSecurableObjectExtensions.GetSharingInformation(item, val);
			SharingLinkSpecification defaultSharingLinkSpecification = PermissionHelper.GetDefaultSharingLinkSpecification(sharingInformation);
			string localizedLinkDescription = PermissionHelper.GetLocalizedLinkDescription(defaultSharingLinkSpecification.LinkScope, defaultSharingLinkSpecification.LinkType, m_drive.SiteWrapper.SiteSubscriptionName);
			string linkIconUrl = PermissionHelper.GetLinkIconUrl(defaultSharingLinkSpecification.LinkScope);
			Command command = new Command();
			command.DefaultScope = defaultSharingLinkSpecification.LinkScope.ToString();
			command.DefaultType = defaultSharingLinkSpecification.LinkType.ToString();
			command.DefaultLinkDescription = localizedLinkDescription;
			command.DefaultLinkIconUrl = linkIconUrl;
			return command;
		}
	}

	[ClientCallableProperty(Name = "subscriptions", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Command Subscriptions
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl) && m_fileSystemCommand)
			{
				return null;
			}
			List<Scenario> list = null;
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.PushNotificationSubscriptionInVROOM))
			{
				list = new List<Scenario>();
				Scenario item = new Scenario("sharedWithMe", new List<string> { "pushNotification" }, new List<string> { "openItem" });
				list.Add(item);
			}
			Command command = new Command();
			command.Scenarios = list;
			return command;
		}
	}

	[ClientCallableProperty(Name = "preAuthUrls", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Command PreAuthURL
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl))
			{
				if (!m_fileSystemCommand)
				{
					ULS.SendTraceTag(35393671u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "PreAuthURL:: This is not file system command, so there will be no PreAuthUrl.");
					return null;
				}
				try
				{
					Uri uri = m_drive.Web.Path.ToUri();
					Uri uri2 = new Uri(SPUrlUtility.CombineUrl(new string[3]
					{
						uri.AbsoluteUri,
						"_api/v2.0",
						m_fileSystemItem.UrlPath.ToString()
					}));
					ULS.SendTraceTag(35393672u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "PreAuthURL:: File URL {0}.", new object[1] { uri2.ToString() });
					string hashedProofToken = ProofTokenUtility.GetHashedProofToken(m_drive.Web, uri2, DateTime.UtcNow.AddHours(6.0), false, false, true);
					if (!string.IsNullOrEmpty(hashedProofToken))
					{
						Command command = new Command();
						command.preauthurl = $"{uri2.AbsoluteUri}?tempauth={hashedProofToken}";
						return command;
					}
					ULS.SendTraceTag(35393673u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "PreAuthURL:: Access token not generated, so there will be no PreAuthUrl.");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35393674u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "FileSystemItem.GetToken. Exception trying to get proof token: {0}", new object[1] { ex });
				}
			}
			return null;
		}
	}

	internal Commands(Drive drive)
		: this(drive, null)
	{
	}

	internal Commands(Drive drive, FileSystemItem fileSystemItem)
		: this(drive, fileSystemItem, fileSystemCommand: false)
	{
	}

	internal Commands(Drive drive, FileSystemItem fileSystemItem, bool fileSystemCommand)
	{
		m_drive = drive;
		m_fileSystemItem = fileSystemItem;
		m_fileSystemCommand = fileSystemCommand;
	}

	private string GetSharingLinkType(SPWeb web, SPSecurableObject secObject)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		string result = ScopeType.organization.ToString();
		SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(web, secObject);
		if ((int)defaultLinkKind == 4 || (int)defaultLinkKind == 5)
		{
			ULS.SendTraceTag(23966219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetSharingLinkType:: Default linktype set is anonymous links");
			result = ScopeType.anonymous.ToString();
		}
		else if ((int)defaultLinkKind == 3 || (int)defaultLinkKind == 2)
		{
			ULS.SendTraceTag(23966220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetSharingLinkType:: Default linktype set is Org links.");
			result = ScopeType.organization.ToString();
		}
		return result;
	}
}
