using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchCrawlLogReadPermission : SPRemoveCmdletBase<SecurityRole>
{
	private SearchServiceApplication searchApp;

	private Guid m_Tenant = SPServiceApplicationUtilities.DefaultPartitionId;

	private string m_UserNames;

	protected override string ConfirmationMessage => UserNames;

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public CrawlLogReadPermissionPipeBind Identity
	{
		get
		{
			return (CrawlLogReadPermissionPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid Tenant
	{
		get
		{
			return m_Tenant;
		}
		set
		{
			m_Tenant = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string UserNames
	{
		get
		{
			return m_UserNames;
		}
		set
		{
			m_UserNames = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SecurityRole>)Identity).Read();
			searchApp = base.DataObject.SearchApplication;
		}
		if (base.DataObject == null)
		{
			searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
			if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(StringResourceManager.GetStringWithCultureInfo((LocStringId)1620, CultureInfo.CurrentCulture)), (ErrorCategory)5, (object)searchApp);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		EnsureSearchAdmin();
		if (base.DataObject != null)
		{
			removeUsers(base.DataObject);
			return;
		}
		try
		{
			SecurityRole role = new SecurityRole(searchApp, Tenant, SecurityRole.CrawlLogReadRole);
			removeUsers(role);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionExTag(2135067u, ULSCat.msoulscat_SEARCH_Admin, ex, "", "Exception stacktrace: {0}", ex.StackTrace);
			throw;
		}
	}

	private void removeUsers(SecurityRole role)
	{
		if (string.IsNullOrEmpty(UserNames))
		{
			return;
		}
		try
		{
			SPAcl<SecurityRoleRights> sPAcl = role.GetSPAcl();
			UserNames = UserNames.Trim();
			string[] array = UserNames.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					sPAcl.Remove(text.Trim());
				}
			}
			role.Acl = sPAcl;
			role.Update();
		}
		catch (UpdatedConcurrencyException)
		{
			removeUsers(role);
		}
	}

	private void EnsureSearchAdmin()
	{
		if (!UserVerification.IsSearchAdmin((IInternalSearchServiceApplication)(object)searchApp))
		{
			throw new UnauthorizedAccessException(StringResourceManager.GetStringWithCultureInfo((LocStringId)3897, CultureInfo.CurrentCulture));
		}
	}
}
