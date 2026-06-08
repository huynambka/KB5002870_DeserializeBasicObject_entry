using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class DistributionListType : ItemType
{
	private string displayNameField;

	private string fileAsField;

	private ContactSourceType contactSourceField;

	private bool contactSourceFieldSpecified;

	private MemberType[] membersField;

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

	public string FileAs
	{
		get
		{
			return fileAsField;
		}
		set
		{
			fileAsField = value;
		}
	}

	public ContactSourceType ContactSource
	{
		get
		{
			return contactSourceField;
		}
		set
		{
			contactSourceField = value;
		}
	}

	[XmlIgnore]
	public bool ContactSourceSpecified
	{
		get
		{
			return contactSourceFieldSpecified;
		}
		set
		{
			contactSourceFieldSpecified = value;
		}
	}

	[XmlArrayItem("Member", IsNullable = false)]
	public MemberType[] Members
	{
		get
		{
			return membersField;
		}
		set
		{
			membersField = value;
		}
	}
}
