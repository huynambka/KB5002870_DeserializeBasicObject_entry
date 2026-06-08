using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidServiceClassException : Exception
{
	private string m_Message;

	private Guid m_ActualClassId = Guid.Empty;

	private Guid m_ExpectedClassId = Guid.Empty;

	public Guid ActualClassId => m_ActualClassId;

	public Guid ExpectedClassId => m_ExpectedClassId;

	public override string Message => m_Message;

	internal InvalidServiceClassException(Guid actualClassId, Guid expectedClassId)
	{
		m_ActualClassId = actualClassId;
		m_ExpectedClassId = expectedClassId;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Invalid service class '{0}'. Expected class '{1}'", actualClassId, expectedClassId);
		m_Message = stringBuilder.ToString();
	}
}
