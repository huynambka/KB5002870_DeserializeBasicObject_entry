using System;
using System.ServiceModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class ManageBDCPermissions : BDCBasePage
{
	private enum BdcObjectType
	{
		Model = 1,
		LobSystem,
		Entity,
		Admin
	}

	protected AclEditor BdcAclEditor;

	protected Label LabelErrorMessage;

	protected CheckBox chkPropagateToAllChildren;

	protected EncodedLiteral PageTitle;

	protected EncodedLiteral PageDescription;

	protected Button OkButton;

	private IndividuallySecurableMetadataObject currentMetadataObject;

	protected bool IsEntity => CurrentMetadataObjectType == BdcObjectType.Entity;

	private IndividuallySecurableMetadataObject CurrentMetadataObject
	{
		get
		{
			if (currentMetadataObject == null)
			{
				if (base.AdminCatalog == null)
				{
					ULS.SendTraceTag(964321912u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "AdminCatalog is null.");
					throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
				}
				if (CurrentMetadataObjectType == BdcObjectType.Model)
				{
					currentMetadataObject = (IndividuallySecurableMetadataObject)(object)base.AdminCatalog.GetModel(base.ModelName);
				}
				else if (CurrentMetadataObjectType == BdcObjectType.Entity)
				{
					currentMetadataObject = (IndividuallySecurableMetadataObject)(object)base.AdminCatalog.GetEntity(base.EntityNamespace, base.EntityName);
					chkPropagateToAllChildren.Checked = true;
				}
				else if (CurrentMetadataObjectType == BdcObjectType.LobSystem)
				{
					currentMetadataObject = (IndividuallySecurableMetadataObject)(object)base.AdminCatalog.GetLobSystem(base.LobName);
				}
				else if (CurrentMetadataObjectType == BdcObjectType.Admin)
				{
					currentMetadataObject = (IndividuallySecurableMetadataObject)(object)base.AdminCatalog;
				}
			}
			return currentMetadataObject;
		}
	}

	private BdcObjectType CurrentMetadataObjectType
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ObjectType");
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(964321913u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "No Bdc MetadataObject type found");
				throw new SPException(SPResource.GetString("BDC_NoMetadataObjectTypeQueryString", new object[0]));
			}
			if (value.Equals(BdcObjectType.Model.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return BdcObjectType.Model;
			}
			if (value.Equals(BdcObjectType.Entity.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return BdcObjectType.Entity;
			}
			if (value.Equals(BdcObjectType.LobSystem.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return BdcObjectType.LobSystem;
			}
			if (value.Equals(BdcObjectType.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				return BdcObjectType.Admin;
			}
			ULS.SendTraceTag(964321914u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Unexpected Bdc metadata object type.");
			throw new SPException(SPResource.GetString("BDC_InvalidMetadataObjectType", new object[0]));
		}
	}

	private bool EnableSystemAccess
	{
		get
		{
			if (((Control)(object)this).ViewState["EnableSystemAccess"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["EnableSystemAccess"];
		}
		set
		{
			((Control)(object)this).ViewState["EnableSystemAccess"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (SPUtility.ContextCompatibilityLevel == 14)
		{
			DialogMaster val = (DialogMaster)((Control)(object)this).Page.Master;
			val.OkButton.Click += OkButton_Click;
			val.OkButton.Enabled = true;
			val.StrictMode = true;
		}
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_02c2: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		try
		{
			if (CurrentMetadataObject != null)
			{
				if (((AccessControlledMetadataObject)CurrentMetadataObject).GetAccessControlList().AccessCheck((BdcRights)4))
				{
					SPAcl<BdcRightsInternal> val = new SPAcl<BdcRightsInternal>();
					IAccessControlList accessControlList = ((AccessControlledMetadataObject)CurrentMetadataObject).GetAccessControlList();
					BdcAccessControlList val2 = (BdcAccessControlList)(object)((accessControlList is BdcAccessControlList) ? accessControlList : null);
					EnableSystemAccess = val2.EnableSystemAccess;
					foreach (IAccessControlEntry item in val2)
					{
						val.Add(item.IdentityName, (BdcRightsInternal)item.Rights, (BdcRightsInternal)0);
					}
					SPAclSecurity<BdcRightsInternal> objectSecurity = new SPAclSecurity<BdcRightsInternal>(new SPNamedAclRights<BdcRightsInternal>[4]
					{
						new SPNamedAclRights<BdcRightsInternal>(SPResource.GetString("BDC_Rights_Edit", new object[0]), (BdcRightsInternal)2),
						new SPNamedAclRights<BdcRightsInternal>(SPResource.GetString("BDC_Rights_Execute", new object[0]), (BdcRightsInternal)1),
						new SPNamedAclRights<BdcRightsInternal>(SPResource.GetString("BDC_Rights_SelectableInClients", new object[0]), (BdcRightsInternal)16),
						new SPNamedAclRights<BdcRightsInternal>(SPResource.GetString("BDC_Rights_SetPermissions", new object[0]), (BdcRightsInternal)4)
					}, val);
					BdcAclEditor.ObjectSecurity = (SPObjectSecurity)(object)objectSecurity;
					BdcAclEditor.PeoplePicker.ForceClaims = true;
					BdcAclEditor.PeoplePicker.SelectionSet = "User,SecGroup";
					((EntityEditor)BdcAclEditor.PeoplePicker).SetFocus();
					if (((Control)(object)this).Page.IsPostBack)
					{
						return;
					}
					if (CurrentMetadataObjectType == BdcObjectType.Model)
					{
						chkPropagateToAllChildren.Visible = false;
					}
					else if (CurrentMetadataObjectType == BdcObjectType.LobSystem)
					{
						chkPropagateToAllChildren.Text = SPResource.GetString("BDC_PropagatePermissionsToChildrenOfLobSystem", new object[0]);
					}
					else if (CurrentMetadataObjectType == BdcObjectType.Admin)
					{
						chkPropagateToAllChildren.Text = SPResource.GetString("BDC_PropagatePermissionsToChildrenOfCatalog", new object[0]);
						((Literal)(object)PageTitle).Text = SPResource.GetString("BDC_ManageCatalogPermissionPageTitle", new object[0]);
						if (PageDescription != null)
						{
							((Literal)(object)PageDescription).Text = SPResource.GetString("BDC_ManageCatalogPermissionPageDescription", new object[0]);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(964322096u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "Current user does not have right to set permissions on the BDC metadata object.");
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
			else
			{
				ULS.SendTraceTag(964322097u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "No metadata object was found with the provided identifier.");
				RedirectToErrorPage(SPResource.GetString("BDC_NoMetadataObjectFound", new object[0]));
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1418519u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, ex.Message);
			LabelErrorMessage.Text = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
			}
			else
			{
				OkButton.Enabled = false;
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(964322098u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, ((Exception)(object)ex3).Message);
			LabelErrorMessage.Text = ((Exception)(object)ex3).Message;
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
			}
			else
			{
				OkButton.Enabled = false;
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		try
		{
			if (!BDCBasePage.ValidateFormDigest())
			{
				return;
			}
			BdcAclEditor.Update();
			SPAclSecurity<BdcRightsInternal> val = (SPAclSecurity<BdcRightsInternal>)(object)BdcAclEditor.ObjectSecurity;
			if (val != null)
			{
				SPAcl<BdcRightsInternal> val2 = val.ToAcl();
				BdcAccessControlList val3 = new BdcAccessControlList();
				val3.EnableSystemAccess = EnableSystemAccess;
				foreach (SPAce<BdcRightsInternal> item in val2)
				{
					val3.Add((IAccessControlEntry)new IndividualAccessControlEntry(item.PrincipalName, (BdcRights)item.GrantRightsMask));
				}
				CurrentMetadataObject.SetAccessControlList((IAccessControlList)(object)val3);
				if (CurrentMetadataObjectType != BdcObjectType.Model && chkPropagateToAllChildren.Checked)
				{
					CurrentMetadataObject.CopyAclAcrossChildren();
				}
			}
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Control)(object)this).Page.Response.End();
		}
		catch (CommunicationException)
		{
			LabelErrorMessage.Text = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
		}
		catch (InvalidOperationException ex2)
		{
			LabelErrorMessage.Text = ex2.Message;
		}
	}
}
