using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class WordBreakerInfo : IComResource<WordBreaker>
{
	internal class Logger
	{
		private static readonly string ComponentName = "WordBreakerInfo";

		internal void Log(string message)
		{
			ULS.SendTraceTag(2220126u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + message);
		}
	}

	internal const string Wb1Iid = "D53552C8-77E3-101A-B552-08002B33B0E6";

	internal const string Wb2Iid = "7397F3D9-582A-4b33-8EB5-57DCE2F4BB38";

	private readonly string iid;

	private readonly string dllFileName;

	private readonly string name;

	private readonly string shortId;

	private string fullPath;

	internal bool IsWb2;

	public string Iid => iid;

	public string DllFileName => dllFileName;

	public string ClassId => ClsId.ToString();

	internal Guid ClsId { get; private set; }

	internal string FullPath
	{
		get
		{
			if (fullPath == null)
			{
				fullPath = Path.Combine(WordBreakerService.WordBreakerPath, DllFileName);
			}
			return fullPath;
		}
	}

	public string InterfaceName => name;

	public string Language { get; private set; }

	public string CustomizationInfo { get; private set; }

	public bool QueryWordbreaker { get; private set; }

	public virtual WordBreaker Load(string path)
	{
		return new WordBreaker(this, path, new Logger());
	}

	public void Init(WordBreaker instance)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		instance.Init(QueryWordbreaker, 1000u, 0u, out var _);
	}

	internal WordBreakerInfo(string fullDllPath, Guid clsid, string language, bool query)
	{
		IsWb2 = false;
		iid = "D53552C8-77E3-101A-B552-08002B33B0E6";
		ClsId = clsid;
		QueryWordbreaker = query;
		if (!Path.IsPathRooted(fullDllPath))
		{
			throw new ArgumentException("DLL filename has to be an absolute path.", fullDllPath);
		}
		dllFileName = Path.GetFileName(fullDllPath);
		fullPath = Path.GetFullPath(fullDllPath);
		shortId = language;
		name = string.Format(CultureInfo.InvariantCulture, "Custom iwb {0}", new object[1] { shortId });
		Language = language;
		CustomizationInfo = "(custom)";
	}

	internal WordBreakerInfo(string dllFilename, Guid clsid, string id, string language)
	{
		IsWb2 = true;
		iid = "7397F3D9-582A-4b33-8EB5-57DCE2F4BB38";
		QueryWordbreaker = false;
		ClsId = clsid;
		Language = language;
		dllFileName = dllFilename;
		fullPath = null;
		shortId = id;
		name = string.Format(CultureInfo.InvariantCulture, "OOB iwb2 {0}", new object[1] { id });
		CustomizationInfo = "(std)";
	}

	internal WordBreakerInfo(WordBreakerInfo oobConfig, string language)
		: this(oobConfig.FullPath, oobConfig.ClsId, oobConfig.shortId, language)
	{
		QueryWordbreaker = false;
		CustomizationInfo = "(map " + oobConfig.Language + ")";
	}
}
