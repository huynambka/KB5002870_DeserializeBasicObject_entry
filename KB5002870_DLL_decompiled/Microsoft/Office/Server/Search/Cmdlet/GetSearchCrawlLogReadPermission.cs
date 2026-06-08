using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchCrawlLogReadPermission")]
internal sealed class GetSearchCrawlLogReadPermission : SPGetCmdletBase<SecurityRole>
{
	private SearchServiceApplication searchApp;

	private Guid m_Tenant = SPServiceApplicationUtilities.DefaultPartitionId;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(StringResourceManager.GetStringWithCultureInfo((LocStringId)1620, CultureInfo.CurrentCulture)), (ErrorCategory)5, (object)searchApp);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SecurityRole> RetrieveDataObjects()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		EnsureSearchAdmin();
		List<SecurityRole> list = new List<SecurityRole>();
		SecurityRole val = new SecurityRole(searchApp, Tenant, SecurityRole.CrawlLogReadRole);
		list.Add(val);
		if (val.DoesRoleExists())
		{
			val.GetSPAcl();
		}
		return list;
	}

	private void EnsureSearchAdmin()
	{
		if (!UserVerification.IsSearchAdmin((IInternalSearchServiceApplication)(object)searchApp))
		{
			throw new UnauthorizedAccessException(StringResourceManager.GetStringWithCultureInfo((LocStringId)3897, CultureInfo.CurrentCulture));
		}
	}
}
