using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.PeopleSoapProxy;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class PrincipalInfo
{
	private string accountNameField;

	private int userInfoIDField;

	private string displayNameField;

	private string emailField;

	private string departmentField;

	private string titleField;

	private bool isResolvedField;

	private PrincipalInfo[] moreMatchesField;

	private SPPrincipalType principalTypeField;

	public string AccountName
	{
		get
		{
			return accountNameField;
		}
		set
		{
			accountNameField = value;
		}
	}

	public int UserInfoID
	{
		get
		{
			return userInfoIDField;
		}
		set
		{
			userInfoIDField = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public string Email
	{
		get
		{
			return emailField;
		}
		set
		{
			emailField = value;
		}
	}

	public string Department
	{
		get
		{
			return departmentField;
		}
		set
		{
			departmentField = value;
		}
	}

	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public bool IsResolved
	{
		get
		{
			return isResolvedField;
		}
		set
		{
			isResolvedField = value;
		}
	}

	[XmlArrayItem(IsNullable = false)]
	public PrincipalInfo[] MoreMatches
	{
		get
		{
			return moreMatchesField;
		}
		set
		{
			moreMatchesField = value;
		}
	}

	public SPPrincipalType PrincipalType
	{
		get
		{
			return principalTypeField;
		}
		set
		{
			principalTypeField = value;
		}
	}
}
