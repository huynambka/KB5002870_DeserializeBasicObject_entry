namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PolicyLocalizedStrings
{
	internal class DefaultStrings
	{
		public const string GeneralText = "This item conflicts with a policy in your organization.";

		public const string IssuesTitle = "Issues";

		public const string PredicateDetailsContentContainsSensitiveInformation = "Item contains the following sensitive information: ";

		public const string PredicateDetailsContentContainsLabelInformation = "Item has following label: ";

		public const string PredicateDetailsContentMetadataContains = "Item contains sensitive document properties";

		public const string PredicateDetailsAccessScopeInternalUsersOnly = "Item is shared with people within your organization";

		public const string PredicateDetailsAccessScopeIncludeExternalUsers = "Item is shared with people outside your organization";

		public const string ActionBlockAccessSharePoint = "Access to this item is blocked for everyone except its owner, last modifier, and the site owner.";
	}

	public virtual string PolicyTipContent => "This item conflicts with a policy in your organization.";

	public virtual string NotifyUserGeneralText => "This item conflicts with a policy in your organization.";

	public virtual string IssuesTitle => "Issues";

	public virtual string PredicateDetailsContentContainsSensitiveInformation => "Item contains the following sensitive information: ";

	public virtual string PredicateDetailsContentContainsLabelInformation => "Item has following label: ";

	public virtual string PredicateDetailsContentMetadataContains => "Item contains sensitive document properties";

	public virtual string PredicateDetailsAccessScopeInternalUsersOnly => "Item contains sensitive document properties";

	public virtual string PredicateDetailsAccessScopeIncludeExternalUsers => "Item contains sensitive document properties";
}
