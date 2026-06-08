using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Get", "SPTaxonomySession")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPCmdletGetTaxonomySession : SPGetCmdletBase<TaxonomySession>
{
	private SPSitePipeBind site;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public SPSitePipeBind Site
	{
		get
		{
			return site;
		}
		set
		{
			site = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Site != null)
		{
			SPSite val = ((SPCmdletPipeBind<SPSite>)(object)Site).Read();
			if (val != null)
			{
				base.DataObject = new TaxonomySession(val, updateCache: true);
			}
			if (base.DataObject == null)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override IEnumerable<TaxonomySession> RetrieveDataObjects()
	{
		IEnumerable<TaxonomySession> result = null;
		if (base.DataObject != null)
		{
			Collection<TaxonomySession> collection = new Collection<TaxonomySession>();
			collection.Add(base.DataObject);
			result = collection;
		}
		return result;
	}
}
