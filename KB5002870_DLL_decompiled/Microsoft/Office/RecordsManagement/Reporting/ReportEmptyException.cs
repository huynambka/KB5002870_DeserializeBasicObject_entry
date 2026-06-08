using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.Reporting;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ReportEmptyException : SPException
{
	public ReportEmptyException()
		: this(Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_Err_NoData))
	{
	}

	public ReportEmptyException(string message)
		: base(message)
	{
	}

	public ReportEmptyException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
