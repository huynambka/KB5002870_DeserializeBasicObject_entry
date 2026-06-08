using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteWebEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteWebEventProperties
{
	private string fullUrlField;

	private string serverRelativeUrlField;

	private string newServerRelativeUrlField;

	[DataMember]
	public string FullUrl
	{
		get
		{
			return fullUrlField;
		}
		internal set
		{
			fullUrlField = value;
		}
	}

	[DataMember]
	public string ServerRelativeUrl
	{
		get
		{
			return serverRelativeUrlField;
		}
		internal set
		{
			serverRelativeUrlField = value;
		}
	}

	[DataMember]
	public string NewServerRelativeUrl
	{
		get
		{
			return newServerRelativeUrlField;
		}
		internal set
		{
			newServerRelativeUrlField = value;
		}
	}
}
