using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryKeyword")]
[Obsolete("Search Query Keywords are obsolete, use Query Rules instead")]
internal sealed class GetSearchQueryKeyword : SPGetCmdletBase<Keyword>
{
	private Keywords keywords;

	[Parameter(Mandatory = false, Position = 0)]
	public KeywordPipeBind Identity
	{
		get
		{
			return (KeywordPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SPSitePipeBind Site
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPSitePipeBind)((SPCmdlet)this).Fields["Site"];
		}
		set
		{
			((SPCmdlet)this).Fields["Site"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		if (Identity != null)
		{
			base.DataObject = Identity.Read(Site);
			return;
		}
		SPSite val = ((SPCmdletPipeBind<SPSite>)(object)Site).Read();
		if (val == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2072));
		}
		SiteSettings.ThrowIfUpgraded(val, StringResourceManager.GetString((LocStringId)4102));
		SPServiceContext context = SPServiceContext.GetContext(val);
		SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		SearchServiceApplicationProxy val2 = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2073));
		}
		keywords = new Keywords(val2, new Uri(val.Url));
	}

	protected override IEnumerable<Keyword> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		foreach (Keyword allKeyword in keywords.AllKeywords)
		{
			yield return allKeyword;
		}
	}
}
