using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "SPRemoteEventResult", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteEventResult
{
	private Dictionary<string, object> ChangedItemPropertiesField;

	private string errorMessageField;

	private string redirectUrlField;

	private SPRemoteEventServiceStatus statusField;

	[DataMember]
	public Dictionary<string, object> ChangedItemProperties
	{
		get
		{
			return ChangedItemPropertiesField;
		}
		set
		{
			ChangedItemPropertiesField = value;
		}
	}

	[DataMember]
	public string ErrorMessage
	{
		get
		{
			return errorMessageField;
		}
		set
		{
			errorMessageField = value;
		}
	}

	[DataMember]
	[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
	public string RedirectUrl
	{
		get
		{
			return redirectUrlField;
		}
		set
		{
			redirectUrlField = value;
		}
	}

	[DataMember]
	public SPRemoteEventServiceStatus Status
	{
		get
		{
			return statusField;
		}
		set
		{
			statusField = value;
		}
	}
}
