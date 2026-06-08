using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DatabaseException : Exception
{
	private const string m_DefaultMessage = "Data error.";

	private string m_Message;

	private int m_Number;

	public int Number => m_Number;

	public override string Message => m_Message;

	public DatabaseException(string message)
		: this(message, 0, null)
	{
	}

	public DatabaseException(string message, int number)
		: this(message, number, null)
	{
	}

	public DatabaseException(string message, int number, Exception innerException)
		: base(null, innerException)
	{
		m_Number = number;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} ({1})", (message == null) ? "Data error." : message, number);
		m_Message = stringBuilder.ToString();
	}
}
