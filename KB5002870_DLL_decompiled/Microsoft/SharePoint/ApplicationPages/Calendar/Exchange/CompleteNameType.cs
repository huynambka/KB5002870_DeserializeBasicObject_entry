using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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

	[XmlElement(Order = 6)]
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

	[XmlElement(Order = 7)]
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

	[XmlElement(Order = 8)]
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

	[XmlElement(Order = 9)]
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
