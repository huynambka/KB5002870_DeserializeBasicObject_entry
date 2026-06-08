using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchCrawlRule", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSearchCrawlRule : SPSetCmdletBase<CrawlRule>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CrawlRulePipeBind Identity
	{
		get
		{
			return (CrawlRulePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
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

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = false)]
	public CrawlRuleType? Type
	{
		get
		{
			return (CrawlRuleType?)((SPCmdlet)this).Fields["CrawlRuleType"];
		}
		set
		{
			((SPCmdlet)this).Fields["CrawlRuleType"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? IsAdvancedRegularExpression
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["RegularExpression"];
		}
		set
		{
			((SPCmdlet)this).Fields["RegularExpression"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? CrawlAsHttp
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["CrawlAsHttp"];
		}
		set
		{
			((SPCmdlet)this).Fields["CrawlAsHttp"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? FollowComplexUrls
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["FollowComplexUrls"];
		}
		set
		{
			((SPCmdlet)this).Fields["FollowComplexUrls"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? PluggableSecurityTimmerId
	{
		get
		{
			return (int?)((SPCmdlet)this).Fields["PluggableSecurityTimmerId"];
		}
		set
		{
			((SPCmdlet)this).Fields["PluggableSecurityTimmerId"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? SuppressIndexing
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["SuppressIndexing"];
		}
		set
		{
			((SPCmdlet)this).Fields["SuppressIndexing"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? Priority
	{
		get
		{
			return (int?)((SPCmdlet)this).Fields["Priority"];
		}
		set
		{
			((SPCmdlet)this).Fields["Priority"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ContentClass
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ContentClass"];
		}
		set
		{
			((SPCmdlet)this).Fields["ContentClass"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public CrawlRuleAuthenticationType? AuthenticationType
	{
		get
		{
			return (CrawlRuleAuthenticationType?)((SPCmdlet)this).Fields["AuthenticationType"];
		}
		set
		{
			((SPCmdlet)this).Fields["AuthenticationType"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string AccountName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["AccountName"];
		}
		set
		{
			((SPCmdlet)this).Fields["AccountName"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SecureString AccountPassword
	{
		get
		{
			return (SecureString)((SPCmdlet)this).Fields["AccountPassword"];
		}
		set
		{
			((SPCmdlet)this).Fields["AccountPassword"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		searchApp = base.DataObject.Parent.Parent.SearchApplication;
	}

	protected override void UpdateDataObject()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Invalid comparison between Unknown and I4
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Invalid comparison between Unknown and I4
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Invalid comparison between Unknown and I4
		if (Type.HasValue)
		{
			base.DataObject.Type = Type.Value;
		}
		if (IsAdvancedRegularExpression.HasValue)
		{
			base.DataObject.IsAdvancedRegularExpression = IsAdvancedRegularExpression.Value;
		}
		if (CrawlAsHttp.HasValue)
		{
			base.DataObject.CrawlAsHttp = CrawlAsHttp.Value;
		}
		if (FollowComplexUrls.HasValue)
		{
			base.DataObject.FollowComplexUrls = FollowComplexUrls.Value;
		}
		if (PluggableSecurityTimmerId.HasValue)
		{
			base.DataObject.PluggableSecurityTrimmerId = PluggableSecurityTimmerId.Value;
		}
		if (SuppressIndexing.HasValue)
		{
			base.DataObject.SuppressIndexing = SuppressIndexing.Value;
		}
		if (Priority.HasValue)
		{
			Content val = new Content(searchApp);
			val.CrawlRules.SetPriority(base.DataObject, Priority.Value);
			base.DataObject.Priority = Priority.Value;
		}
		if (!string.IsNullOrEmpty(ContentClass))
		{
			base.DataObject.ContentClass = ContentClass;
		}
		if (AuthenticationType.HasValue)
		{
			base.DataObject.SetAuthenticationType(AuthenticationType.Value);
		}
		if (!string.IsNullOrEmpty(AccountName) && ((int)base.DataObject.AuthenticationType == 2 || (int)base.DataObject.AuthenticationType == 1 || (int)base.DataObject.AuthenticationType == 3))
		{
			base.DataObject.SetCredentials(base.DataObject.AuthenticationType, AccountName, AccountPassword);
		}
		base.DataObject.Update();
	}
}
