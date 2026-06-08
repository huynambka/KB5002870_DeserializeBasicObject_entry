using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class SerializableProjectSaveData
{
	private Guid projGuid;

	private string projName;

	private bool isNewProj;

	private Guid jobGuid;

	private Guid sessionGuid;

	private Guid checkOutByResUid;

	private bool isFirstPacket;

	private bool isLastPacket;

	private short dataFormatVersion;

	private bool isDataCompressed;

	private byte[] projectData;

	private string winprojBuildNumber;

	private bool isPcs;

	private DateTime modDate;

	private int projRevRank;

	private int projRevCounter;

	private string sessionDescription;

	private Guid projectOwner;

	private string existingProjectName;

	private int projType;

	private Guid callerResId;

	public Guid ProjGuid => projGuid;

	public string ProjName => projName;

	public bool IsNewProj => isNewProj;

	public Guid JobGuid => jobGuid;

	public Guid SessionGuid => sessionGuid;

	public Guid CheckOutByResUid => checkOutByResUid;

	public bool IsFirstPacket => isFirstPacket;

	public bool IsLastPacket => isLastPacket;

	public short DataFormatVersion => dataFormatVersion;

	public bool IsDataCompressed => isDataCompressed;

	public byte[] ProjectData
	{
		get
		{
			return projectData;
		}
		set
		{
			projectData = value;
		}
	}

	public string WinprojBuildNumber => winprojBuildNumber;

	public bool IsPcs => isPcs;

	public DateTime ModDate => modDate;

	public int ProjRevRank => projRevRank;

	public int ProjRevCounter => projRevCounter;

	public string SessionDescription => sessionDescription;

	public Guid ProjectOwner => projectOwner;

	public string ExistingProjectName => existingProjectName;

	public int ProjType => projType;

	public Guid CallerResId => callerResId;

	public SerializableProjectSaveData(Guid projGuid, string projName, bool isNewProj, Guid jobGuid, Guid sessionGuid, Guid checkOutByResUid, bool isFirstPacket, bool isLastPacket, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber, bool isPcs, DateTime modDate, int projRevRank, int projRevCounter, string sessionDescription, Guid projectOwner, string existingProjectName, int projType, Guid callerResId)
	{
		ULS.ShipAssertTag(6911380u, ULSCat.msoulscat_PS_ProjectServerGeneral, projectData != null, "projectData must not be null");
		ULS.ShipAssertTag(6911381u, ULSCat.msoulscat_PS_ProjectServerGeneral, winprojBuildNumber != null, "winprojBuildNumber must not be null");
		this.projGuid = projGuid;
		this.projName = projName;
		this.isNewProj = isNewProj;
		this.jobGuid = jobGuid;
		this.sessionGuid = sessionGuid;
		this.checkOutByResUid = checkOutByResUid;
		this.isFirstPacket = isFirstPacket;
		this.isLastPacket = isLastPacket;
		this.dataFormatVersion = dataFormatVersion;
		this.isDataCompressed = isDataCompressed;
		this.projectData = projectData;
		this.winprojBuildNumber = winprojBuildNumber;
		this.isPcs = isPcs;
		this.modDate = modDate;
		this.projRevRank = projRevRank;
		this.projRevCounter = projRevCounter;
		this.sessionDescription = sessionDescription;
		this.projectOwner = projectOwner;
		this.existingProjectName = existingProjectName;
		this.projType = projType;
		this.callerResId = callerResId;
	}
}
