using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CallbackMenuGenerationEventArgs : EventArgs
{
	private MenuTemplate callbackTemplate;

	private string callbackArgument;

	public MenuTemplate CallbackTemplate => callbackTemplate;

	public string CallbackArgument => callbackArgument;

	public CallbackMenuGenerationEventArgs(MenuTemplate callbackTemplate, string callbackArgument)
	{
		this.callbackTemplate = callbackTemplate;
		this.callbackArgument = callbackArgument;
	}
}
