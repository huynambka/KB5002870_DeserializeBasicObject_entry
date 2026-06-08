using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPEventReceiverStatus
{
	Continue,
	CancelNoError,
	CancelWithError,
	[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
	[SubsetCallableIncludeObsoleteMember]
	CancelWithRedirectUrl
}
