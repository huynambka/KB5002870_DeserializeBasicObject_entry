using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum PhoneNumberKeyType
{
	AssistantPhone,
	BusinessFax,
	BusinessPhone,
	BusinessPhone2,
	Callback,
	CarPhone,
	CompanyMainPhone,
	HomeFax,
	HomePhone,
	HomePhone2,
	Isdn,
	MobilePhone,
	OtherFax,
	OtherTelephone,
	Pager,
	PrimaryPhone,
	RadioPhone,
	Telex,
	TtyTddPhone
}
