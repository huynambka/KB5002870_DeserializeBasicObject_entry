using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EnterpriseProjectTypesPage : PJWebPage
{
	private class EPTPropertyGroup : JSGridPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public string SortBy { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int SortByOrder { get; set; }

		public EPTPropertyGroup()
		{
			SortBy = "ORDER";
			SortByOrder = 0;
		}
	}

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idProjectTypeUID;

	protected HtmlInputHidden idError;

	protected ToolbarButton btnNewType;

	protected ToolbarButton btnDeleteType;

	protected Toolbar idToolbar;

	protected PJJSGrid myJsGrid;

	internal override ClientApi? JsApiType => ClientApi.EnterpriseProjectTypes;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EnterpriseProjectTypes;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idToolbar.PjContext = base.PjContext;
		btnNewType.Toolbar = idToolbar;
		btnDeleteType.Toolbar = idToolbar;
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ENTERPRISEPROJECTTYPES");
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack && idOperation.Value == "DeleteEnterpriseProjectType" && DeleteEnterpriseProjectType())
		{
			base.PjContext.RedirectPWAPage("Admin/EnterpriseProjectTypes.aspx");
		}
		AddAccessKey();
		AddImages();
		LogUserEngagement("EnterpriseProjectTypes");
	}

	protected override void OnInit(EventArgs e)
	{
		((JSGrid)myJsGrid).JSControllerClassName = "PJ.EPTSatelliteImpl";
		PJJSGrid pJJSGrid = myJsGrid;
		string iD = (myJsGrid.ControlId = "EPTJSGridControl");
		((Control)(object)pJJSGrid).ID = iD;
		myJsGrid.PropertyGroup = new EPTPropertyGroup();
		myJsGrid.PropertyGroup.WebServiceName = "PWA.ASMX";
		myJsGrid.PropertyGroup.PWASitePath = string.Empty;
		myJsGrid.RibbonComponentInstanceName = null;
		myJsGrid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		myJsGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.admin.js");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "EnterpriseProjectTypes" }), false);
		base.OnPreRender(e);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idOperation);
		AddClientIDReference(idProjectTypeUID);
		AddClientIDReference(idError);
		AddClientIDReference((Control)(object)myJsGrid);
	}

	public void AddAccessKey()
	{
		btnNewType.AccessKey = "M";
		btnDeleteType.AccessKey = "D";
	}

	public void AddImages()
	{
		btnNewType.Image = PJUtility.PWAImagePath("newitem.gif");
		btnDeleteType.Image = PJUtility.PWAImagePath("delete.gif");
	}

	protected bool DeleteEnterpriseProjectType()
	{
		bool toReturn = false;
		base.PjContext.TryPSITag(914520u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			string[] array = idProjectTypeUID.Value.Split(',');
			Guid[] array2 = new Guid[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array2[i];
				reference = new Guid(array[i]);
			}
			psi.WorkflowWebService.DeleteEnterpriseProjectTypes(array2);
			toReturn = true;
		}, delegate(PSI psi, PSClientError errors)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPES_ERROR_TITLE"));
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					PJUtility.SendTraceTag(880308852u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[i].ErrId.ToString());
					switch (allErrors[i].ErrId)
					{
					case PSErrorID.GeneralItemDoesNotExist:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPES_ERROR_DOES_NOT_EXIST"));
						break;
					case PSErrorID.EnterpriseProjectTypeCannotDeleteEnterpriseProjectType:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPES_ERROR_CANNOT_DELETE"));
						break;
					case PSErrorID.EnterpriseProjectTypeCannotDeleteDefault:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPES_ERROR_CANNOT_DELETE_DEFAULT"), new object[1] { allErrors[i].ErrorAttributes[0] }));
						break;
					case PSErrorID.EnterpriseProjectTypeHasProjectsCannotDelete:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPES_ERROR_CANNOT_DELETE_HAS_PROJECTS"), new object[1] { allErrors[i].ErrorAttributes[0] }));
						break;
					default:
						AddPageError(PJUtility.GetLocalizedString("SHARED_UNKNOWN_ERROR"));
						break;
					}
				}
			}
		}, () => false);
		return toReturn;
	}
}
