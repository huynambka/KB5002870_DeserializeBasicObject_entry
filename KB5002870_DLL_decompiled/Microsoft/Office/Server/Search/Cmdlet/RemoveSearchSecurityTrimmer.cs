using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Security;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchSecurityTrimmer : SPRemoveCmdletBase<SecurityTrimmer>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SecurityTrimmerPipeBind Identity
	{
		get
		{
			return (SecurityTrimmerPipeBind)((SPCmdlet)this).Fields["Identity"];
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
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchServiceApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceApplication"] = value;
		}
	}

	protected override string ConfirmationMessage => string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { base.DataObject.Id });

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected IEnumerable<SecurityTrimmer> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		SearchServiceApplication searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		Content content = new Content(searchApp);
		for (int i = 0; i < searchApp.PluggableSecurityTrimmerIds.Count; i++)
		{
			yield return new SecurityTrimmer(content, searchApp, i);
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		PluggableSecurityTrimmerManager.Instance.SetSearchApplicationToUse(base.DataObject.SearchApp);
		PluggableSecurityTrimmerManager.Instance.UnregisterPluggableSecurityTrimmer(base.DataObject.Id);
		Content val = new Content(base.DataObject.SearchApp);
		IList<CrawlRule> list = new List<CrawlRule>();
		foreach (CrawlRule crawlRule in val.CrawlRules)
		{
			CrawlRule val2 = crawlRule;
			if (val2.PluggableSecurityTrimmerId == base.DataObject.Id)
			{
				val2.PluggableSecurityTrimmerId = -1;
				val2.Update();
				list.Add(val2);
			}
		}
	}
}
