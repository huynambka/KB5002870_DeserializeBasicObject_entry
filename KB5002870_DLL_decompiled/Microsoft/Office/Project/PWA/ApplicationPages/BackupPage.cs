using System;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BackupPage : PJWebPage
{
	private enum BackupItemSelect
	{
		Projects,
		ERP,
		CustomFields,
		EnterpriseGlobals,
		ViewDefinitions,
		CatGrpSettings
	}

	protected CheckBoxList _backupItems;

	protected Button _backupButton;

	protected Button _cancelButton;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Backup;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_BACKUP");
		_backupButton.AccessKey = "B";
		_cancelButton.AccessKey = "C";
		AddClientIDReferences();
		_cancelButton.Click += Cancel_Click;
		if (base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			_backupItems.Items.Remove(_backupItems.Items.FindByValue(5.ToString()));
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("Backup");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_backupItems);
		AddClientIDReference(_backupButton);
		AddClientIDReference(_cancelButton);
	}

	protected void BackupButton_OnClick(object sender, EventArgs e)
	{
		try
		{
			for (int i = 0; i < _backupItems.Items.Count; i++)
			{
				BackupItemSelect backupItemSelect = (BackupItemSelect)Enum.Parse(typeof(BackupItemSelect), _backupItems.Items[i].Value);
				if (_backupItems.Items[i].Selected)
				{
					switch (backupItemSelect)
					{
					case BackupItemSelect.Projects:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveProjects();
						break;
					case BackupItemSelect.ERP:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveResources(PSUtility.NewSequentialUid());
						break;
					case BackupItemSelect.CustomFields:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveCustomFields(PSUtility.NewSequentialUid());
						break;
					case BackupItemSelect.EnterpriseGlobals:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveGlobalProject(PSUtility.NewSequentialUid());
						break;
					case BackupItemSelect.ViewDefinitions:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveViews(PSUtility.NewSequentialUid());
						break;
					case BackupItemSelect.CatGrpSettings:
						base.PjContext.InProc.Archive.ElevatedQueueArchiveCategories(PSUtility.NewSequentialUid());
						break;
					}
				}
			}
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
		}
		catch (SoapException e2)
		{
			AddPageError(new PSClientError(e2));
		}
	}

	private void Cancel_Click(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
	}
}
