using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class StatusingException : Exception
{
	internal Guid Guid = Guid.Empty;

	public override string Message
	{
		get
		{
			if (Guid == Guid.Empty)
			{
				return base.Message;
			}
			return base.Message + "  Attempted to load Guid - " + Guid.ToString();
		}
	}

	public StatusingException()
	{
	}

	public StatusingException(string message)
		: base(message)
	{
	}

	public StatusingException(string message, Guid guid)
		: base(message)
	{
		Guid = guid;
	}
}
