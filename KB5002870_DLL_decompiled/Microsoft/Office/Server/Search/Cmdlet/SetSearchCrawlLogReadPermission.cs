using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchCrawlLogReadPermission", SupportsShouldProcess = true)]
internal sealed class SetSearchCrawlLogReadPermission : SPSetCmdletBase<SecurityRole>
{
	private SearchServiceApplication searchApp;

	private Guid m_Tenant = SPServiceApplicationUtilities.DefaultPartitionId;

	private string m_UserNames;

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
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3896), new object[2]
			{
				Tenant.ToString(),
				UserNames
			});
			if (!((Cmdlet)this).ShouldProcess(text))
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		EnsureSearchAdmin();
		if (base.DataObject != null)
		{
			AddUsers(base.DataObject);
		}
		try
		{
			SecurityRole role = new SecurityRole(searchApp, Tenant, SecurityRole.CrawlLogReadRole);
			AddUsers(role);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionExTag(2135068u, ULSCat.msoulscat_SEARCH_Admin, ex, "", "Exception stacktrace: {0}", ex.StackTrace);
			throw;
		}
	}

	private void AddUsers(SecurityRole role)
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
				sPAcl.Add(text.Trim(), (SecurityRoleRights)1, (SecurityRoleRights)0);
			}
			role.Acl = sPAcl;
			role.Update();
		}
		catch (UpdatedConcurrencyException)
		{
			AddUsers(role);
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
