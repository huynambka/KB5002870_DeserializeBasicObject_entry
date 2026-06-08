using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchCrawlRule", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewSearchCrawlRule : SPNewCmdletBase<CrawlRule>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, Position = 0)]
	public string Path { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = true)]
	public CrawlRuleType Type { get; set; }

	[Parameter(Mandatory = false)]
	public bool? IsAdvancedRegularExpression { get; set; }

	[Parameter(Mandatory = false)]
	public bool? CrawlAsHttp { get; set; }

	[Parameter(Mandatory = false)]
	public bool? FollowComplexUrls { get; set; }

	[Parameter(Mandatory = false)]
	public int? PluggableSecurityTimmerId { get; set; }

	[Parameter(Mandatory = false)]
	public bool? SuppressIndexing { get; set; }

	[Parameter(Mandatory = false)]
	public int? Priority { get; set; }

	[Parameter(Mandatory = false)]
	public string ContentClass { get; set; }

	[Parameter(Mandatory = false)]
	public CrawlRuleAuthenticationType? AuthenticationType { get; set; }

	[Parameter(Mandatory = false)]
	public string AccountName { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString AccountPassword { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override CrawlRule CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Invalid comparison between Unknown and I4
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Invalid comparison between Unknown and I4
		Content val = new Content(searchApp);
		CrawlRuleCollection crawlRules = val.CrawlRules;
		CrawlRule val2 = crawlRules.Create(Type, IsAdvancedRegularExpression.HasValue && IsAdvancedRegularExpression.Value, Path);
		try
		{
			if (IsAdvancedRegularExpression.HasValue)
			{
				val2.IsAdvancedRegularExpression = IsAdvancedRegularExpression.Value;
			}
			if (CrawlAsHttp.HasValue)
			{
				val2.CrawlAsHttp = CrawlAsHttp.Value;
			}
			if (FollowComplexUrls.HasValue)
			{
				val2.FollowComplexUrls = FollowComplexUrls.Value;
			}
			if (PluggableSecurityTimmerId.HasValue)
			{
				val2.PluggableSecurityTrimmerId = PluggableSecurityTimmerId.Value;
			}
			if (SuppressIndexing.HasValue)
			{
				val2.SuppressIndexing = SuppressIndexing.Value;
			}
			if (Priority.HasValue)
			{
				val.CrawlRules.SetPriority(val2, Priority.Value);
			}
			if (!string.IsNullOrEmpty(ContentClass))
			{
				val2.ContentClass = ContentClass;
			}
			if (AuthenticationType.HasValue)
			{
				val2.SetAuthenticationType(AuthenticationType.Value);
				if ((int)val2.AuthenticationType == 6)
				{
					val2.SetCredentials(val2.AuthenticationType, string.Empty, (SecureString)null);
				}
			}
			if (!string.IsNullOrEmpty(AccountName) && ((int)val2.AuthenticationType == 2 || (int)val2.AuthenticationType == 1 || (int)val2.AuthenticationType == 3))
			{
				val2.SetCredentials(val2.AuthenticationType, AccountName, AccountPassword);
			}
			val2.Update();
			return val2;
		}
		catch
		{
			val2.Delete();
			throw;
		}
	}
}
