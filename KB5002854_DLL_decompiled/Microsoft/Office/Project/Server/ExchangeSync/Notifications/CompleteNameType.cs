using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class CompleteNameType
{
	private string titleField;

	private string firstNameField;

	private string middleNameField;

	private string lastNameField;

	private string suffixField;

	private string initialsField;

	private string fullNameField;

	private string nicknameField;

	private string yomiFirstNameField;

	private string yomiLastNameField;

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

	public string FirstName
	{
		get
		{
			return firstNameField;
		}
		set
		{
			firstNameField = value;
		}
	}

	public string MiddleName
	{
		get
		{
			return middleNameField;
		}
		set
		{
			middleNameField = value;
		}
	}

	public string LastName
	{
		get
		{
			return lastNameField;
		}
		set
		{
			lastNameField = value;
		}
	}

	public string Suffix
	{
		get
		{
			return suffixField;
		}
		set
		{
			suffixField = value;
		}
	}

	public string Initials
	{
		get
		{
			return initialsField;
		}
		set
		{
			initialsField = value;
		}
	}

	public string FullName
	{
		get
		{
			return fullNameField;
		}
		set
		{
			fullNameField = value;
		}
	}

	public string Nickname
	{
		get
		{
			return nicknameField;
		}
		set
		{
			nicknameField = value;
		}
	}

	public string YomiFirstName
	{
		get
		{
			return yomiFirstNameField;
		}
		set
		{
			yomiFirstNameField = value;
		}
	}

	public string YomiLastName
	{
		get
		{
			return yomiLastNameField;
		}
		set
		{
			yomiLastNameField = value;
		}
	}
}
