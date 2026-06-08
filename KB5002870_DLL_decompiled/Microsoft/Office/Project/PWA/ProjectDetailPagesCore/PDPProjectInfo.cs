using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPProjectInfo
{
	public readonly string ProjectName;

	public readonly long Revision;

	public readonly DateTime LastSavedTime;

	public readonly Guid CheckedOutBy;

	public readonly string CheckedOutUserName;

	public readonly Guid CheckOutSession;

	public readonly DateTime CheckedOutTime;

	private TextConverter textConv;

	private ITextConvCultureProvider CultureProvider { get; set; }

	private TextConverter TextConverter
	{
		get
		{
			if (textConv == null)
			{
				textConv = new TextConverter(CultureProvider);
			}
			return textConv;
		}
	}

	public string CheckedOutTimeString => TextConverter.Date.ToString(CheckedOutTime, DateFormatType.ShortDateTime);

	internal static PDPProjectInfo GetInstance(ProjectDataSet.ProjectRow project, PJContext pjContext, ITextConvCultureProvider cultureProvider)
	{
		InitializeProjectName(project, out var projectName);
		InitializeSaveTimeAndRevision(project, out var revision, out var lastSaved);
		InitializeCheckOutInformation(project, pjContext, out var checkedOutBy, out var checkedOutUserName, out var checkOutSession, out var checkedOutTime);
		return new PDPProjectInfo(projectName, revision, lastSaved, checkedOutBy, checkedOutUserName, checkOutSession, checkedOutTime, cultureProvider);
	}

	internal static PDPProjectInfo GetEmptyInstance(ITextConvCultureProvider cultureProvider)
	{
		return GetInstance(null, null, cultureProvider);
	}

	protected PDPProjectInfo(string projName, long revision, DateTime saveTime, Guid checkoutUid, string checkoutName, Guid checkoutSession, DateTime checkoutTime, ITextConvCultureProvider cultureProvider)
	{
		ProjectName = projName;
		Revision = revision;
		LastSavedTime = saveTime;
		CheckedOutBy = checkoutUid;
		CheckedOutUserName = checkoutName;
		CheckOutSession = checkoutSession;
		CheckedOutTime = checkoutTime;
		CultureProvider = cultureProvider;
	}

	private static void InitializeProjectName(ProjectDataSet.ProjectRow project, out string projectName)
	{
		if (project == null)
		{
			projectName = string.Empty;
		}
		else
		{
			projectName = project.PROJ_NAME;
		}
	}

	private static void InitializeSaveTimeAndRevision(ProjectDataSet.ProjectRow project, out long revision, out DateTime lastSaved)
	{
		if (project == null || project.IsPROJ_LAST_SAVEDNull())
		{
			revision = 0L;
			lastSaved = DateTime.MaxValue;
		}
		else
		{
			revision = project.PROJ_LAST_SAVED.Ticks;
			lastSaved = project.PROJ_LAST_SAVED;
		}
	}

	private static void InitializeCheckOutInformation(ProjectDataSet.ProjectRow project, PJContext pjContext, out Guid checkedOutBy, out string checkedOutUserName, out Guid checkOutSession, out DateTime checkedOutTime)
	{
		if (project == null || project.IsPROJ_CHECKOUTBYNull())
		{
			checkedOutBy = Guid.Empty;
			checkedOutUserName = string.Empty;
			checkOutSession = Guid.Empty;
			checkedOutTime = DateTime.MaxValue;
		}
		else
		{
			checkedOutBy = project.PROJ_CHECKOUTBY;
			checkedOutUserName = GetCheckedOutUserName(pjContext, checkedOutBy);
			checkOutSession = project.PROJ_SESSION_UID;
			checkedOutTime = project.PROJ_CHECKOUTDATE;
		}
	}

	private static string GetCheckedOutUserName(PJContext pjContext, Guid checkedOutBy)
	{
		if (checkedOutBy == Admin.ProjectServerSystemAccountResUid)
		{
			return PJUtility.GetLocalizedString("PDP_BUTTON_USER_SYSTEMACCOUNT");
		}
		if (checkedOutBy == pjContext.UserGuid)
		{
			return pjContext.UserName;
		}
		ResourceDataSet resourceDataSet = pjContext.PSI.PWAWebService.ResourceUserGuidsToNames(new Guid[1] { checkedOutBy });
		if (resourceDataSet.Resources.Count > 0)
		{
			return resourceDataSet.Resources[0].RES_NAME;
		}
		return PJUtility.GetLocalizedString("PDP_BUTTON_USER_UNKNOWN");
	}
}
