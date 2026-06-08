using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
public class DeploymentUser
{
	private string idField;

	private string nameField;

	private string loginField;

	private string emailField;

	private bool isDomainGroupField;

	private bool isDomainGroupFieldSpecified;

	private bool isSiteAdminField;

	private bool isSiteAdminFieldSpecified;

	private string systemIdField;

	private bool isDeletedField;

	private string mobilePhoneField;

	private int flagsField;

	private bool flagsFieldSpecified;

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string Login
	{
		get
		{
			return loginField;
		}
		set
		{
			loginField = value;
		}
	}

	[XmlAttribute]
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

	[XmlAttribute]
	public bool IsDomainGroup
	{
		get
		{
			return isDomainGroupField;
		}
		set
		{
			isDomainGroupField = value;
		}
	}

	[XmlIgnore]
	public bool IsDomainGroupSpecified
	{
		get
		{
			return isDomainGroupFieldSpecified;
		}
		set
		{
			isDomainGroupFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsSiteAdmin
	{
		get
		{
			return isSiteAdminField;
		}
		set
		{
			isSiteAdminField = value;
		}
	}

	[XmlIgnore]
	public bool IsSiteAdminSpecified
	{
		get
		{
			return isSiteAdminFieldSpecified;
		}
		set
		{
			isSiteAdminFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string SystemId
	{
		get
		{
			return systemIdField;
		}
		set
		{
			systemIdField = value;
		}
	}

	[XmlAttribute]
	public bool IsDeleted
	{
		get
		{
			return isDeletedField;
		}
		set
		{
			isDeletedField = value;
		}
	}

	[XmlAttribute]
	public string MobilePhone
	{
		get
		{
			return mobilePhoneField;
		}
		set
		{
			mobilePhoneField = value;
		}
	}

	[XmlAttribute]
	public int Flags
	{
		get
		{
			return flagsField;
		}
		set
		{
			flagsField = value;
		}
	}

	[XmlIgnore]
	public bool FlagsSpecified
	{
		get
		{
			return flagsFieldSpecified;
		}
		set
		{
			flagsFieldSpecified = value;
		}
	}
}
