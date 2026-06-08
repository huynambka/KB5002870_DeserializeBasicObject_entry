using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class DeploymentUserX
{
	private SecurityModificationType operationField;

	private string idField;

	private string nameField;

	private string loginField;

	private string emailField;

	private string systemIdField;

	private bool isDomainGroupField;

	private bool isDomainGroupFieldSpecified;

	private bool isSiteAdminField;

	private bool isSiteAdminFieldSpecified;

	private bool isDeletedField;

	private bool isDeletedFieldSpecified;

	private string mobilePhoneField;

	private string flagsField;

	[XmlAttribute]
	public SecurityModificationType Operation
	{
		get
		{
			return operationField;
		}
		set
		{
			operationField = value;
		}
	}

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

	[XmlIgnore]
	public bool IsDeletedSpecified
	{
		get
		{
			return isDeletedFieldSpecified;
		}
		set
		{
			isDeletedFieldSpecified = value;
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
	public string Flags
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
}
