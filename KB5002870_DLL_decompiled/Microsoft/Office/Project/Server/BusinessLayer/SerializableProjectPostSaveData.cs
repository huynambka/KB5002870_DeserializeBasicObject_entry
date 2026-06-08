using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class SerializableProjectPostSaveData
{
	private Guid projGuid;

	private string projName;

	private bool isNewProj;

	private Guid jobGuid;

	private Guid sessionGuid;

	private Guid checkOutByResUid;

	private int projFlags;

	private bool overwriteProject;

	private short dataFormatVersion;

	private string winprojBuildNumber;

	private bool keepWriteLock;

	private bool isEGlobal;

	private string sessionDescription;

	private DateTime modDate;

	private int projRevRank;

	private int projRevCounter;

	private bool isOverwrite;

	private int projType;

	private Guid callerResId;

	private string childrenProjGuidsCSV;

	private bool isPcs;

	private bool synchronous;

	public Guid ProjGuid => projGuid;

	public string ProjName => projName;

	public bool IsNewProj => isNewProj;

	public Guid JobGuid => jobGuid;

	public Guid SessionGuid => sessionGuid;

	public Guid CheckOutByResUid => checkOutByResUid;

	public int ProjFlags => projFlags;

	public bool OverwriteProject => overwriteProject;

	public short DataFormatVersion => dataFormatVersion;

	public string WinprojBuildNumber => winprojBuildNumber;

	public bool KeepWriteLock => keepWriteLock;

	public bool IsEGlobal => isEGlobal;

	public string SessionDescription => sessionDescription;

	public DateTime ModDate => modDate;

	public int ProjRevRank => projRevRank;

	public int ProjRevCounter => projRevCounter;

	public bool IsOverwrite => isOverwrite;

	public int ProjType => projType;

	public Guid CallerResId => callerResId;

	public string ChildrenProjGuidsCSV => childrenProjGuidsCSV;

	public bool IsPcs => isPcs;

	public bool Synchronous => synchronous;

	public SerializableProjectPostSaveData(Guid projGuid, string projName, bool isNewProj, Guid jobGuid, Guid sessionGuid, Guid checkOutByResUid, int projFlags, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber, bool keepWriteLock, bool isEGlobal, string sessionDescription, DateTime modDate, int projRevRank, int projRevCounter, bool isOverwrite, int projType, Guid callerResId, string childrenProjGuidsCSV, bool isPcs, bool synchronous)
	{
		this.projGuid = projGuid;
		this.projName = projName;
		this.isNewProj = isNewProj;
		this.jobGuid = jobGuid;
		this.sessionGuid = sessionGuid;
		this.checkOutByResUid = checkOutByResUid;
		this.projFlags = projFlags;
		this.overwriteProject = overwriteProject;
		this.dataFormatVersion = dataFormatVersion;
		this.winprojBuildNumber = winprojBuildNumber;
		this.keepWriteLock = keepWriteLock;
		this.isEGlobal = isEGlobal;
		this.sessionDescription = sessionDescription;
		this.modDate = modDate;
		this.projRevRank = projRevRank;
		this.projRevCounter = projRevCounter;
		this.isOverwrite = isOverwrite;
		this.projType = projType;
		this.callerResId = callerResId;
		this.childrenProjGuidsCSV = childrenProjGuidsCSV;
		this.isPcs = isPcs;
		this.synchronous = synchronous;
	}
}
