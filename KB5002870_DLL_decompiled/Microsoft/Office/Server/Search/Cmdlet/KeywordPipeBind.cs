using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class KeywordPipeBind : SPCmdletPipeBind<Keyword>
{
	private string term;

	private Keyword pipedObject;

	public KeywordPipeBind(string stringValue)
	{
		term = stringValue;
	}

	public KeywordPipeBind(Keyword inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Keyword keyword)
	{
		term = keyword.Term;
		pipedObject = keyword;
	}

	public override Keyword Read()
	{
		return pipedObject;
	}

	public Keyword Read(SPSitePipeBind sitePipeBind)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SPSite val = ((SPCmdletPipeBind<SPSite>)(object)sitePipeBind).Read();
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
		Keywords val3 = new Keywords(val2, new Uri(val.Url));
		return val3.AllKeywords[term];
	}
}
