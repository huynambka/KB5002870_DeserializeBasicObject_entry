using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ProjectEditState
{
	internal static readonly string DateTag = "{PlaceHolderDate}";

	internal static readonly string CallbackHandler = "CancelEditingInRecoveryMode()";

	private PDPProjectInfo projectInfo;

	private EditState state;

	public virtual bool CheckedOutByCurrentUser => EditState.CheckedOutByCurrentUser == state;

	public virtual bool UserMayCheckout => EditState.CanBeChekedOutByCurrentUser == state;

	public virtual bool CheckedOut
	{
		get
		{
			if (EditState.CheckedOutByAnotherUser != state && EditState.CheckedOutByCurrentUser != state)
			{
				return EditState.CheckedOutInAnotherSession == state;
			}
			return true;
		}
	}

	internal static ProjectEditState GetInstance(PDPProjectInfo projectInfo, Guid currentUserGuid, Guid currentSessionGuid)
	{
		return new ProjectEditState(projectInfo, currentUserGuid, currentSessionGuid);
	}

	internal static ProjectEditState GetEmptyInstance()
	{
		return new ProjectEditState(null, Guid.Empty, Guid.Empty);
	}

	protected ProjectEditState(PDPProjectInfo projectInfo, Guid currentUserGuid, Guid currentSessionGuid)
	{
		this.projectInfo = projectInfo;
		state = DetermineEditState(currentUserGuid, currentSessionGuid);
	}

	private EditState DetermineEditState(Guid currentUserGuid, Guid currentSessionGuid)
	{
		if (projectInfo == null)
		{
			return EditState.Unknown;
		}
		Guid checkedOutBy = projectInfo.CheckedOutBy;
		if (checkedOutBy.Equals(Guid.Empty))
		{
			return EditState.CanBeChekedOutByCurrentUser;
		}
		if (checkedOutBy.Equals(currentUserGuid))
		{
			if (projectInfo.CheckOutSession.Equals(currentSessionGuid))
			{
				return EditState.CheckedOutByCurrentUser;
			}
			return EditState.CheckedOutInAnotherSession;
		}
		return EditState.CheckedOutByAnotherUser;
	}

	protected static string BuildEditStateScript(string editingBoolean, string canEditBoolean, string recoveryMessage, string message, DateTime checkedOutTime)
	{
		return BuildEditStateScript(editingBoolean, canEditBoolean, recoveryMessage, message, checkedOutTime, null);
	}

	public virtual string BuildEditStateScript()
	{
		return BuildEditStateScript(null);
	}

	public virtual string BuildEditStateScript(PJContext pjContext)
	{
		return BuildEditStateScript(PDPFeature.BooleanToJavaScript(CheckedOutByCurrentUser), PDPFeature.BooleanToJavaScript(UserMayCheckout), BuildEditRecoveryStatusMessageForScript(), BuildStatusMessageForScript(), BuildCheckOutTimeForScript(pjContext), pjContext);
	}

	protected static string BuildEditStateScript(string editingBoolean, string canEditBoolean, string recoveryMessage, string message, DateTime checkedOutTime, PJContext pjContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var EditState = { ");
		stringBuilder.AppendFormat("Editing:{0},", editingBoolean);
		stringBuilder.AppendFormat("CanEdit:{0},", canEditBoolean);
		if (!string.IsNullOrEmpty(message))
		{
			message = PJUtility.PJEscape(message);
		}
		if (!string.IsNullOrEmpty(recoveryMessage))
		{
			recoveryMessage = PJUtility.PJEscape(recoveryMessage);
		}
		long ticks = checkedOutTime.Ticks;
		string text = JsonUtility.DateTicksToJsTicks(ticks).ToString(CultureInfo.InvariantCulture);
		stringBuilder.AppendFormat("RecoveryModeStatus:function esRecoveryModeStatus() {{return unescape(\"{0}\");}},{1}", recoveryMessage, Environment.NewLine);
		stringBuilder.AppendFormat("Status:function esStatus() {{return unescape(\"{0}\").replace(\"{1}\", PDPInfrastructure.FormatDate({2}));}} }};{3}", message, DateTag, text, Environment.NewLine);
		return stringBuilder.ToString();
	}

	protected virtual string GetLocalizedString(string resourceId, params string[] stringParams)
	{
		return PJUtility.GetLocalizedString(resourceId, stringParams);
	}

	private DateTime BuildCheckOutTimeForScript(PJContext pjContext)
	{
		if (state != EditState.Unknown)
		{
			return projectInfo.CheckedOutTime;
		}
		return DateTime.UtcNow;
	}

	internal string BuildEditRecoveryStatusMessageForScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder = stringBuilder.Append(GetLocalizedString("PDP_PROJECT_RECOVERY_STATUS"));
		string value = string.Format("<input id=\"idBtnCloseRecoveryMode\" type=\"button\" onclick=\"{0}\" style=\"margin-top: 10px; margin-top: 4px; margin-bottom: 4px;\" value=\"{1}\" title=\"{2}\"></input>", CallbackHandler, GetLocalizedString("PDP_PROJECT_RECOVERY_BUTTON_TEXT"), GetLocalizedString("PDP_PROJECT_RECOVERY_BUTTON_TOOLTIP"));
		stringBuilder.Append(value);
		return stringBuilder.ToString();
	}

	private string BuildStatusMessageForScript()
	{
		string text = "";
		return state switch
		{
			EditState.CheckedOutByCurrentUser => GetLocalizedString("PDP_PROJECT_CHECKEDOUT_BY_CURRENTUSER", DateTag), 
			EditState.CanBeChekedOutByCurrentUser => GetLocalizedString("PDP_PROJECT_CHECKEDIN"), 
			EditState.CheckedOutByAnotherUser => GetLocalizedString("PDP_PROJECT_CHECKEDOUT_BY_OTHERUSER", HttpUtility.HtmlEncode(projectInfo.CheckedOutUserName), DateTag), 
			EditState.CheckedOutInAnotherSession => GetLocalizedString("PDP_PROJECT_CHECKEDOUT_IN_OTHER_SESSION", DateTag), 
			_ => string.Empty, 
		};
	}
}
