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
public class DistributionListType : ItemType
{
	private string displayNameField;

	private string fileAsField;

	private ContactSourceType contactSourceField;

	private bool contactSourceFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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
}
