using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConsumerInformation
{
	private Consumer consumer;

	public string Name => consumer.Name;

	public Uri Url => consumer.Url;

	internal ConsumerInformation(Consumer consumer)
	{
		DataVerification.ThrowIfNull(consumer, "consumer");
		this.consumer = consumer;
	}
}
