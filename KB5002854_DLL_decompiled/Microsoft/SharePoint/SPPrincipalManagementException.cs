using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPrincipalManagementException : Exception
{
	private const string DetailPropertyName = "Detail";

	private SPPrincipalManagementExceptionDetail m_Detail;

	public SPPrincipalManagementExceptionDetail Detail => m_Detail;

	public SPPrincipalManagementException()
	{
	}

	public SPPrincipalManagementException(string message)
		: base(message)
	{
	}

	public SPPrincipalManagementException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SPPrincipalManagementException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		m_Detail = (SPPrincipalManagementExceptionDetail)info.GetInt32("Detail");
	}

	internal SPPrincipalManagementException(SPPrincipalManagementExceptionDetail detail, Exception innerException, string message)
		: base(message, innerException)
	{
		m_Detail = detail;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("Detail", (int)Detail);
	}
}
