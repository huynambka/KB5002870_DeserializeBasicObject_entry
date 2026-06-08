using System;
using System.Collections;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ManageWSSCallBack : PJServerCallBack
{
	protected override void ProcessRequest()
	{
		base.Error = 0;
		base.Message = "Success";
		string inputAsString = GetInputAsString("idInformational");
		string inputAsString2 = GetInputAsString("idOperation");
		try
		{
			switch (inputAsString2)
			{
			case "CreateWeb":
				CreateWeb();
				break;
			case "DeleteWeb":
				DeleteWeb();
				break;
			case "EditWeb":
				EditWeb();
				break;
			case "SyncUsers":
				SyncUsers();
				break;
			case "ChangeMode":
				ChangeMode();
				break;
			}
			SetData("UserInformation", inputAsString);
		}
		catch (SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			if (!pSClientError.HasGeneralErrors)
			{
				return;
			}
			PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
			for (int i = 0; i < allGeneralErrors.Length; i++)
			{
				base.Error = (int)allGeneralErrors[i].ErrId;
				switch (allGeneralErrors[i].ErrId)
				{
				case PSErrorID.WSSInvalidPermissionsToWssList:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_INVALID_PERMISSIONS_TO_WSS_LIST_ERROR");
					break;
				case PSErrorID.WSSCannotCreateWebWithBlankName:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_CANNOT_CREATE_WEB_WITH_BLANK_NAME_ERROR");
					break;
				case PSErrorID.WSSCreateSiteFailure:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_CREATE_WEB_FAILED_ERROR");
					break;
				case PSErrorID.WSSWebAlreadyExists:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_SITE_ALREADY_EXISTS_ERROR");
					break;
				case PSErrorID.WSSInvalidProjectUID:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_INVALID_PROJECT_UID_ERROR");
					break;
				case PSErrorID.WSSProjectAlreadyHasSpWeb:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_PROJECT_ALREADY_HAS_SITE_ERROR");
					break;
				case PSErrorID.WSSWebDoesNotExist:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WORKSPACE_DOES_NOT_EXIST_FOR_EDIT");
					break;
				case PSErrorID.WSSSpWebAlreadyLinkedToProject:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WEB_ALREADY_LINKED_TO_PROJECT_ERROR");
					break;
				case PSErrorID.WSSWebHierarchyDoesNotExist:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WEB_HIERARCHY_DOES_NOT_EXIST");
					break;
				case PSErrorID.WSSWebIsNotProjectWorkspace:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_NOT_PROJECT_WORKSPACE_TEMPLATE");
					break;
				case PSErrorID.WSSSPWebHasChildren:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WORKSPACE_HAS_SUBSITES_ALERT");
					break;
				case PSErrorID.WSSWorkspaceUrlPathTooLong:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WORKSPACE_URL_TOO_LONG");
					break;
				case PSErrorID.WSSInvalidWssServerUid:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_INVALID_WSS_SERVER_UID");
					break;
				case PSErrorID.WSSCannotDeleteSiteCollection:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_CANNOT_DELETE_SITE_COLLECTION");
					break;
				case PSErrorID.GeneralActionCanceledByEventHandler:
					base.Message = PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR");
					break;
				case PSErrorID.GeneralSecurityAccessDenied:
					base.Message = PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED");
					break;
				case PSErrorID.WSSSyncReportingDataFailed:
				case PSErrorID.ReportingGetSPWebFailed:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_SYNCH_REPORTING_DATA_FAILED_ALERT");
					break;
				case PSErrorID.WSSWebIsNotUnderDefaultCollection:
					base.Message = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_URL_IS_NOT_UNDER_DEFAULT_SITE_COLLECTION_ALERT");
					break;
				default:
					base.Message = HttpUtility.HtmlEncode("\n" + allGeneralErrors[i].ErrId.ToString() + "\n");
					break;
				}
			}
		}
	}

	public void CreateWeb()
	{
		base.PjContext.PSI.WssInteropWebService.CreateWssSite(GetInputAsGuid("idProjectUID"), GetInputAsGuid("idWSSServerUID"), GetInputAsString("idWSSWebFullURL"), 0, string.Empty);
	}

	public void DeleteWeb()
	{
		base.PjContext.PSI.WssInteropWebService.DeleteWSSSite(GetInputAsGuid("idProjectUID"));
	}

	public void EditWeb()
	{
		string inputAsString = GetInputAsString("idProjectName");
		inputAsString = HttpUtility.UrlDecode(inputAsString);
		base.PjContext.PSI.WssInteropWebService.UpdateProjectWorkspaceAddress(GetInputAsGuid("idProjectUID"), inputAsString, GetInputAsGuid("idWSSServerUID"));
	}

	public void SyncUsers()
	{
		char[] separator = new char[1] { ',' };
		string[] array = GetInputAsString("idProjectUID").Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			string[] array2 = array;
			foreach (string g in array2)
			{
				arrayList.Add(new Guid(g));
			}
			Guid[] array3 = new Guid[arrayList.Count];
			array3 = (Guid[])arrayList.ToArray(typeof(Guid));
			base.PjContext.PSI.PWAWebService.AdminSynchronizeMembershipForWssSites(array3);
		}
	}

	public void ChangeMode()
	{
		try
		{
			bool newModeIsManaged = !GetInputAsBoolean("idNewMode");
			SwitchProjectMode(newModeIsManaged);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1414336u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex);
			base.Error = -1;
			base.Message = PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR");
		}
	}

	public void SwitchProjectMode(bool newModeIsManaged)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		CodeToRunElevated val = null;
		Guid inputAsGuid = GetInputAsGuid("idProjectUID");
		ProjectWSSInfoDataSet projectWSSInfoDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssData(inputAsGuid);
		if (string.IsNullOrWhiteSpace(projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_VSERVER_URL) || string.IsNullOrWhiteSpace(projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_NAME))
		{
			ULS.SendTraceTag(926664u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Workspace not present for project {0}", inputAsGuid);
			return;
		}
		string wssFullURL = projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_VSERVER_URL + "/" + projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_NAME;
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val3 = new SPSite(wssFullURL);
					try
					{
						SPWeb val4 = val3.OpenWeb();
						try
						{
							HttpContext.Current.Items["MANAGEWSS_CALL"] = true;
							if (!VisibilityModeHelper.ValidateSwitchingAllowed(val4, newModeIsManaged, out var message))
							{
								base.Message = message;
								base.Error = -1;
							}
							else
							{
								Guid guid = (newModeIsManaged ? WSS.PWSVisibilityFeatureUid : WSS.PWSManagedFeatureUid);
								if (val4.Features[guid] != null)
								{
									val4.Features.Remove(guid);
								}
								Guid guid2 = (newModeIsManaged ? WSS.PWSManagedFeatureUid : WSS.PWSVisibilityFeatureUid);
								if (val4.Features[guid2] == null)
								{
									val4.Features.Add(guid2);
								}
							}
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
