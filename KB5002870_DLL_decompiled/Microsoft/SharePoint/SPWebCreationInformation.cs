using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebCreationInformation", ServerTypeId = "{8f9e9fbe-189e-492f-884f-98f9ef9cc4d6}", ValueObject = true)]
internal class SPWebCreationInformation
{
	private string m_url;

	private string m_title;

	private string m_description;

	private int m_language;

	private string m_webTemplate;

	private bool m_useSamePermissionsAsParentSite;

	[ClientCallableConstraint(FixedId = "beginswithendswith", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT begin with or end with '/', '.'.", Expression = "!({0}.StartsWith(\"/\", StringComparison.OrdinalIgnoreCase) || {0}.StartsWith(\".\", StringComparison.OrdinalIgnoreCase) || {0}.EndsWith(\"/\", StringComparison.OrdinalIgnoreCase) || {0}.EndsWith(\".\", StringComparison.OrdinalIgnoreCase))")]
	[ClientCallableConstraint(FixedId = "illegalcharsnew", Type = ClientCallableConstraintType.Custom, Value = " It MUST NOT contain any of the following characters: \"#%\\*:<>?\\\\|\\x7F.")]
	[ClientCallableConstraint(FixedId = "illegalstrings", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT contain consecutive '/' or '.'.", Expression = "({0}.IndexOf(\"//\", StringComparison.OrdinalIgnoreCase) < 0)&& ({0}.IndexOf(\"..\", StringComparison.OrdinalIgnoreCase) < 0)")]
	[ClientCallableConstraint(FixedId = "urlReservednew", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT contain /wpresources.", Expression = "{0}.IndexOf(\"/wpresources\", StringComparison.OrdinalIgnoreCase) < 0")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallable]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[ClientCallableConstraint(FixedId = "validLCID", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid LCID.")]
	[ClientCallable]
	public int Language
	{
		get
		{
			return m_language;
		}
		set
		{
			m_language = value;
		}
	}

	[ClientCallable]
	public string WebTemplate
	{
		get
		{
			return m_webTemplate;
		}
		set
		{
			m_webTemplate = value;
		}
	}

	[ClientCallable]
	public bool UseSamePermissionsAsParentSite
	{
		get
		{
			return m_useSamePermissionsAsParentSite;
		}
		set
		{
			m_useSamePermissionsAsParentSite = value;
		}
	}
}
