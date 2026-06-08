using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContentSlice
{
	private Guid idField;

	private string changeTokenField;

	public Guid Id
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

	public string ChangeToken
	{
		get
		{
			return changeTokenField;
		}
		set
		{
			changeTokenField = value;
		}
	}
}
