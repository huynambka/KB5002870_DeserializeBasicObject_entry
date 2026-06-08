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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetDelegateType : BaseDelegateType
{
	private UserIdType[] userIdsField;

	private bool includePermissionsField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("UserId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public UserIdType[] UserIds
	{
		get
		{
			return userIdsField;
		}
		set
		{
			userIdsField = value;
		}
	}

	[XmlAttribute]
	public bool IncludePermissions
	{
		get
		{
			return includePermissionsField;
		}
		set
		{
			includePermissionsField = value;
		}
	}
}
