using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeSolutionProxiedException : Exception
{
	private string m_stackTrace;

	private string m_typeName;

	public override string StackTrace
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_stackTrace;
		}
	}

	internal string TypeName => m_typeName;

	private SPUserCodeSolutionProxiedException()
	{
	}

	internal SPUserCodeSolutionProxiedException(Exception exception)
		: base(exception.Message, (exception.InnerException != null) ? new SPUserCodeSolutionProxiedException(exception.InnerException) : null)
	{
		m_stackTrace = exception.StackTrace;
		m_typeName = exception.GetType().Name;
	}

	private SPUserCodeSolutionProxiedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_stackTrace = info.GetString("proxyStackTrace");
		m_typeName = info.GetString("proxyTypeName");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("proxyStackTrace", m_stackTrace);
		info.AddValue("proxyTypeName", m_typeName);
	}
}
