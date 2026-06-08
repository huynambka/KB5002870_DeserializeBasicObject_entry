namespace Microsoft.Office.Server.Search.Administration;

internal class Pid
{
	private int _pid;

	private string _Name;

	private float _weight;

	private float _b;

	private float _tf;

	private float _tfw;

	private float _dl;

	private float _avdl;

	private float _dlavdl;

	private float _dlnorm;

	private float _tfnorm;

	public int PID => _pid;

	public string Name => _Name;

	public float Weight => _weight;

	public float B => _b;

	public float TF => _tf;

	public float TFW => _tfw;

	public float DL => _dl;

	public float AVDL => _avdl;

	public float DLAvdl => _dlavdl;

	public float DLNorm => _dlnorm;

	public float TFNorm => _tfnorm;

	public string GroupId { get; private set; }

	public int Context { get; private set; }

	public Pid(string groupid, int iContext, int pid, float weight, float tf, float tfw, float dl, float avdl, float dlavdl, float dlnorm, float tfnorm, float b)
	{
		Context = iContext;
		GroupId = groupid;
		_pid = pid;
		GetNameFromPid(pid);
		_tf = tf;
		_weight = weight;
		_b = b;
		_tfw = tfw;
		_dl = dl;
		_avdl = avdl;
		_dlavdl = dlavdl;
		_dlnorm = dlnorm;
		_tfnorm = tfnorm;
	}

	public Pid(int pid)
	{
		_pid = pid;
		GetNameFromPid(pid);
	}

	public Pid(string name)
	{
		GetNameFromPid(GetPidFromPropertyName(name));
	}

	private static int GetPidFromPropertyName(string name)
	{
		return name switch
		{
			"Content" => 1, 
			"Title" => 2, 
			"Author" => 3, 
			"DetectedLanguageRanking" => 5, 
			"Url" => 7, 
			"AnchorText" => 10, 
			"DisplayName" => 56, 
			"AccountName" => 15, 
			"PreferredName" => 19, 
			"WorkEmail" => 21, 
			"JobTitle" => 24, 
			"Department" => 25, 
			"AboutMe" => 26, 
			"UserName" => 27, 
			"Memberships" => 35, 
			"Responsibilities" => 39, 
			"Skills" => 40, 
			"Interests" => 41, 
			"clickdistance" => 96, 
			"InternalFileType" => 98, 
			"ContentsHidden" => 175, 
			"RankingWeightName" => 177, 
			"RankingWeightHigh" => 178, 
			"RankingWeightLow" => 179, 
			"Pronunciations" => 180, 
			"SocialTag" => 264, 
			"LevelsToTop" => 267, 
			"WeightedMemberships" => 268, 
			"ExtractedTitle" => 302, 
			"UrlDepth" => 303, 
			"QLogClicks" => 306, 
			"QLogSkips" => 307, 
			"SipAddress" => 313, 
			"QLogLastClicks" => 341, 
			"OrgNames" => 389, 
			"CombinedName" => 391, 
			"OrgParentNames" => 396, 
			"IntersiteAnchorText" => 10111, 
			"ClickQueryTerms" => 100, 
			"AnchorTextCompleteMatch" => 501, 
			"QueryLogSiteClicks" => 651, 
			"QueryLogSiteSkips" => 652, 
			"QueryLogSiteLastClicks" => 653, 
			"EventRate" => 657, 
			_ => 0, 
		};
	}

	private void GetNameFromPid(int pid)
	{
		switch (pid)
		{
		case 1:
			_Name = "Content";
			break;
		case 2:
			_Name = "Title";
			break;
		case 3:
			_Name = "Author";
			break;
		case 5:
			_Name = "Language";
			break;
		case 7:
			_Name = "Url";
			break;
		case 10:
			_Name = "AnchorText";
			break;
		case 13:
		case 56:
			_Name = "DisplayName";
			break;
		case 15:
			_Name = "AccountName";
			break;
		case 19:
			_Name = "PreferredName";
			break;
		case 21:
			_Name = "WorkEmail";
			break;
		case 24:
			_Name = "JobTitle";
			break;
		case 25:
			_Name = "Department";
			break;
		case 26:
			_Name = "AboutMe";
			break;
		case 27:
			_Name = "UserName";
			break;
		case 35:
			_Name = "Memberships";
			break;
		case 39:
			_Name = "Responsibilities";
			break;
		case 40:
			_Name = "Skills";
			break;
		case 41:
			_Name = "Interests";
			break;
		case 70:
			_Name = "TAUC-Click";
			break;
		case 83:
			_Name = "TAUC-URL";
			break;
		case 96:
			_Name = "ClickDistance";
			break;
		case 98:
			_Name = "InternalFileType";
			break;
		case 175:
			_Name = "ContentsHidden";
			break;
		case 177:
			_Name = "RankingWeightName";
			break;
		case 178:
			_Name = "RankingWeightHigh";
			break;
		case 179:
			_Name = "RankingWeightLow";
			break;
		case 180:
			_Name = "Pronunciations";
			break;
		case 264:
			_Name = "SocialTag";
			break;
		case 267:
			_Name = "LevelsToTop";
			break;
		case 268:
			_Name = "WeightedMemberships";
			break;
		case 302:
			_Name = "ExtractedTitle";
			break;
		case 303:
			_Name = "UrlDepth";
			break;
		case 306:
			_Name = "QueryLogClicks";
			break;
		case 307:
			_Name = "QueryLogSkips";
			break;
		case 313:
			_Name = "SipAddress";
			break;
		case 341:
			_Name = "LastClicks";
			break;
		case 389:
			_Name = "OrgNames";
			break;
		case 391:
			_Name = "CombinedName";
			break;
		case 396:
			_Name = "OrgParentNames";
			break;
		case 10111:
			_Name = "IntersiteAnchorText";
			break;
		case 100:
		case 10112:
			_Name = "ClickQueryTerms";
			break;
		case 501:
			_Name = "AnchorTextCompleteMatch";
			break;
		case 651:
			_Name = "QueryLogSiteClicks";
			break;
		case 652:
			_Name = "QueryLogSiteSkips";
			break;
		case 653:
			_Name = "QueryLogSiteLastClicks";
			break;
		case 657:
			_Name = "EventRate";
			break;
		default:
			_Name = pid.ToString();
			break;
		}
	}
}
