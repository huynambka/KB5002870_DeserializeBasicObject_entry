using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchQueryKeyword", SupportsShouldProcess = true)]
[Obsolete("Search Query Keywords are obsolete, use Query Rules instead")]
internal sealed class NewSearchQueryKeyword : SPNewCmdletBase<Keyword>
{
	private Keywords keywords;

	[Parameter(Mandatory = true, Position = 0)]
	public string Term { get; set; }

	[Parameter(Mandatory = true)]
	public SPSitePipeBind Site { get; set; }

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public string Definition { get; set; }

	[Alias(new string[] { "c" })]
	[Parameter(Mandatory = false)]
	public string Contact { get; set; }

	[Alias(new string[] { "s" })]
	[Parameter(Mandatory = false)]
	public DateTime? StartDate { get; set; }

	[Alias(new string[] { "e" })]
	[Parameter(Mandatory = false)]
	public DateTime? EndDate { get; set; }

	[Alias(new string[] { "r" })]
	[Parameter(Mandatory = false)]
	public DateTime? ReviewDate { get; set; }

	protected override void InternalValidate()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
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

	protected override Keyword CreateDataObject()
	{
		DateTime dateTime = (StartDate.HasValue ? StartDate.Value : DateTime.Now);
		Keyword val = keywords.AllKeywords.Create(Term, dateTime);
		bool flag = false;
		if (!string.IsNullOrEmpty(Definition))
		{
			val.Definition = Definition;
			flag = true;
		}
		if (!string.IsNullOrEmpty(Contact))
		{
			val.Contact = Contact;
			flag = true;
		}
		if (EndDate.HasValue)
		{
			val.EndDate = EndDate.Value;
			flag = true;
		}
		if (ReviewDate.HasValue)
		{
			val.ReviewDate = ReviewDate.Value;
			flag = true;
		}
		if (flag)
		{
			val.Update();
		}
		return val;
	}
}
