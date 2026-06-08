using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class AddModifyDelegationPage : PJWebPage
{
	protected PageProperty idPageProperty;

	protected HtmlInputHidden idError;

	protected TextBox idFrom;

	protected TextBox idTo;

	protected TextBox idDelegateUid;

	protected TextBox idActingForUid;

	protected TextBox idDelegateName;

	protected TextBox idActingForName;

	protected RequiredFieldValidator FromDateRequiredValidator;

	protected RequiredFieldValidator ToDateRequiredValidator;

	protected RequiredFieldValidator DelegateRequiredValidator;

	protected RequiredFieldValidator ActingForRequiredValidator;

	protected CustomValidator NamesValidator;

	private TextConverter tc;

	protected bool _isManager;

	protected bool _isNew;

	protected bool _canManageOwnDelegations;

	private Guid _resUid;

	private Guid _delegateUid;

	private Guid _delegationUid;

	protected string _delegateName;

	protected string _actingForName;

	protected DateTime _from;

	protected DateTime _to;

	private UserDelegationDataSet ds;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyDelegations;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYDELEGATION");
		AddClientIDReferences();
		InitControls();
		FillControls();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("AddModifyDelegation");
	}

	public override bool CheckPagePermission()
	{
		if (!ProcessParameters())
		{
			return false;
		}
		if (!LoadData())
		{
			return false;
		}
		if (_isNew)
		{
			return true;
		}
		if (!_canManageOwnDelegations && !_isManager)
		{
			return false;
		}
		if (_canManageOwnDelegations && _resUid != base.PjContext.UserGuid && !_isManager)
		{
			return false;
		}
		if (!_canManageOwnDelegations && _isManager && !base.PjContext.Security.GetResourcePermissions(_resUid)[PSSecurityCategoryPermission.ManageResourceDelegations])
		{
			return false;
		}
		return true;
	}

	private bool ProcessParameters()
	{
		try
		{
			_isManager = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageMyResourceDelegations];
			_canManageOwnDelegations = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageMyDelegations];
			string qS = GetQS("delegationUid");
			if (string.IsNullOrEmpty(qS))
			{
				_isNew = true;
				_delegationUid = PSUtility.NewSequentialUid();
			}
			else
			{
				_isNew = false;
				_delegationUid = new Guid(qS);
			}
		}
		catch (FormatException)
		{
			return false;
		}
		return true;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idFrom);
		AddClientIDReference(idTo);
		AddClientIDReference(idDelegateUid);
		if (_isManager)
		{
			AddClientIDReference(idActingForUid);
		}
		AddClientIDReference(FromDateRequiredValidator);
		AddClientIDReference(ToDateRequiredValidator);
		AddClientIDReference(DelegateRequiredValidator);
		if (_isManager)
		{
			AddClientIDReference(ActingForRequiredValidator);
		}
		if (_isManager)
		{
			AddClientIDReference(NamesValidator);
		}
		AddClientIDReference(idDelegateName);
		AddClientIDReference(idActingForName);
	}

	private void InitControls()
	{
		idPageProperty.Title = (_isNew ? PJUtility.GetLocalizedString("MODIFY_DELEGATE_PAGE_TITLE_ADD") : PJUtility.GetLocalizedString("MODIFY_DELEGATE_PAGE_TITLE"));
		idPageProperty.Description = PJUtility.GetLocalizedString("MODIFY_DELEGATE_PAGE_DESCRIPTION");
		if (!_isManager)
		{
			ActingForRequiredValidator.Enabled = false;
			NamesValidator.Enabled = false;
		}
		tc = new TextConverter(base.PjContext);
	}

	private bool LoadData()
	{
		if (_isNew)
		{
			_delegateName = (_actingForName = string.Empty);
			_from = PJUtility.GetTodaysLocalDate();
			_to = _from.AddDays(6.0);
			_resUid = Guid.Empty;
			_delegateUid = Guid.Empty;
		}
		else
		{
			bool rethrow = true;
			base.PjContext.TryPSITag(1622464u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				ds = psi.ResourceWebService.ReadDelegation(_delegationUid);
			}, delegate(PSI psi, PSClientError errors)
			{
				rethrow = true;
				if (errors.HasErrors)
				{
					PSErrorInfo[] allErrors = errors.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						if (allErrors[i].ErrId == PSErrorID.GeneralItemDoesNotExist)
						{
							rethrow = false;
						}
					}
				}
			}, () => rethrow);
			if (ds.ResourceDelegations.Rows.Count == 0)
			{
				return false;
			}
			UserDelegationDataSet.ResourceDelegationsRow resourceDelegationsRow = ds.ResourceDelegations[0];
			_resUid = resourceDelegationsRow.RES_UID;
			_delegateUid = resourceDelegationsRow.DELEGATE_UID;
			_delegateName = resourceDelegationsRow.DELEGATE_NAME;
			_actingForName = resourceDelegationsRow.RES_NAME;
			_from = PJUtility.ConvertUtcToLocal(resourceDelegationsRow.DELEGATION_START);
			_to = PJUtility.ConvertUtcToLocal(resourceDelegationsRow.DELEGATION_FINISH);
		}
		return true;
	}

	private void FillControls()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idFrom.Text = tc.Date.ToString(_from, DateFormatType.ShortDate);
			idTo.Text = tc.Date.ToString(_to, DateFormatType.ShortDate);
			if (!_isNew)
			{
				idDelegateUid.Text = _delegateUid.ToString();
				idActingForUid.Text = _resUid.ToString();
				idDelegateName.Text = _delegateName;
				idActingForName.Text = _actingForName;
			}
			else
			{
				idDelegateUid.Text = string.Empty;
				idActingForUid.Text = string.Empty;
			}
		}
	}

	protected void SaveBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Save")
		{
			SaveDelegation();
		}
	}

	protected void NamesValidator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		if (args != null)
		{
			args.IsValid = !(idDelegateUid.Text == (_isManager ? idActingForUid.Text : base.PjContext.UserGuid.ToString()));
		}
	}

	private void SaveDelegation()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		base.PjContext.TryPSITag(1622465u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			UserDelegationDataSet.ResourceDelegationsRow resourceDelegationsRow;
			if (_isNew)
			{
				ds = new UserDelegationDataSet();
				resourceDelegationsRow = ds.ResourceDelegations.NewResourceDelegationsRow();
				resourceDelegationsRow.DELEGATION_UID = _delegationUid;
			}
			else
			{
				resourceDelegationsRow = ds.ResourceDelegations[0];
			}
			resourceDelegationsRow.DELEGATE_UID = new Guid(idDelegateUid.Text);
			if (_isManager)
			{
				resourceDelegationsRow.RES_UID = new Guid(idActingForUid.Text);
			}
			else
			{
				resourceDelegationsRow.RES_UID = base.PjContext.UserGuid;
			}
			if (tc.Date.TryParse(idFrom.Text, MissingTimeAction.None, out _from))
			{
				resourceDelegationsRow.DELEGATION_START = PJUtility.ConvertLocalToUtc(_from);
				if (tc.Date.TryParse(idTo.Text, MissingTimeAction.None, out _to))
				{
					resourceDelegationsRow.DELEGATION_FINISH = PJUtility.ConvertLocalToUtc(_to);
					if (_isNew)
					{
						ds.ResourceDelegations.AddResourceDelegationsRow(resourceDelegationsRow);
					}
					if (_isNew)
					{
						psi.ResourceWebService.CreateDelegations(ds);
					}
					else
					{
						psi.ResourceWebService.UpdateDelegations(ds);
					}
					base.PjContext.RedirectPWAPage("UserDelegation/ManageDelegations.aspx?mgm=true");
				}
				else
				{
					idError.Value = 43004.ToString();
				}
			}
			else
			{
				idError.Value = 43004.ToString();
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			Dictionary<int, int> dictionary = new Dictionary<int, int>(allErrors.Length);
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (!dictionary.ContainsKey((int)allErrors[i].ErrId))
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					dictionary.Add((int)allErrors[i].ErrId, 1);
				}
			}
		}, () => false);
	}
}
