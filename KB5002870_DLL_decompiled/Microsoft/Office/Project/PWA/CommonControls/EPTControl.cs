using System;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EPTControl : UserControl
{
	private class EPTTileInfo
	{
		public string Guid { get; set; }

		public string Name { get; set; }

		public string ImgSrc { get; set; }

		public string Description { get; set; }

		public string CreateUrl { get; set; }

		public bool IsSharePointTaskList { get; set; }

		public bool IsDefault { get; set; }
	}

	private const string NewProjectTileCustom = "NewProjectTileCustom.png";

	private const string NewProjectTileEnterprise = "NewProjectTileEnterprise.png";

	private const string NewProjectTileSharePoint = "NewProjectTileSharepoint.png";

	private static readonly Guid EnterpriseProjectTypeUid = new Guid("09fa52b4-059b-4527-926e-99f9be96437a");

	private static readonly Guid VisibilityProjectTypeUid = new Guid("f4066fec-bd67-4db9-8e6f-9cb3d3b297a6");

	private EPTTileInfo[] _tiles;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		try
		{
			string json = PJContext.Current.PSI.PWAWebService.WorkflowReadAvailableEnterpriseProjectTypesJsonString();
			PSUtility.DeserializeObjectFromJson<EptInfoCollection>(json, new Type[1] { typeof(EptInfo) }, out var createdObject);
			_tiles = createdObject.EptInfoList.Select((EptInfo dr) => new EPTTileInfo
			{
				Guid = dr.EptUid.ToString(),
				Name = dr.EptName,
				ImgSrc = GetImageFromEPT(dr.EptUid),
				CreateUrl = dr.CreatePdpUrl,
				Description = HttpUtility.JavaScriptStringEncode(dr.EptDescription),
				IsSharePointTaskList = !dr.IsManaged,
				IsDefault = dr.IsDefaultEpt
			}).ToArray();
		}
		catch (SoapException e2)
		{
			PSErrorInfo[] allErrors = new PSClientError(e2).GetAllErrors();
			PSErrorInfo[] array = allErrors;
			foreach (PSErrorInfo pSErrorInfo in array)
			{
				if (pSErrorInfo.ErrId == PSErrorID.GeneralSecurityAccessDenied)
				{
					ULS.SendTraceTag(19408279u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "EPTControl: User does not have permission to view this control, EPT control will not be loaded. {0}", pSErrorInfo.ErrName);
				}
				else
				{
					ULS.SendTraceTag(19408280u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "EPTControl: Unexpected error while reading available EPT types, EPT control will not be loaded {0}", pSErrorInfo.ErrName);
				}
			}
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Controls.Add(htmlGenericControl);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		ScriptManager.RegisterClientScriptBlock(this, Page.GetType(), "EPTControlScript", string.Format(CultureInfo.InvariantCulture, "window.eptTileControl = new ProjectServer.EptTilesControl('{0}', '{1}', '{2}', '{3}','{4}');", htmlGenericControl.ClientID, javaScriptSerializer.Serialize(_tiles), HttpUtility.JavaScriptStringEncode(PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_IMPORT_OPTION")), HttpUtility.JavaScriptStringEncode(PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_MORE_OPTION")), HttpUtility.JavaScriptStringEncode(PJUtility.GetLocalizedString("WIZARD_CREATEPROJECT_SUBTITLE"))), addScriptTags: true);
	}

	private static string GetImageFromEPT(Guid eptUid)
	{
		if (eptUid == EnterpriseProjectTypeUid)
		{
			return "NewProjectTileEnterprise.png";
		}
		if (eptUid == VisibilityProjectTypeUid)
		{
			return "NewProjectTileSharepoint.png";
		}
		return "NewProjectTileCustom.png";
	}
}
