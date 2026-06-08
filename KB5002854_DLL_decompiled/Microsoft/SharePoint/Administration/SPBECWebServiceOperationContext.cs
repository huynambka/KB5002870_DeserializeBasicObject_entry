using System.ServiceModel;
using Microsoft.Online.Administration.WebService;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPBECWebServiceOperationContext : IExtension<IContextChannel>
{
	private Context m_ContextHeaderValue;

	private bool m_DiagnosticLoggingEnabled;

	internal Context ContextHeaderValue
	{
		get
		{
			return m_ContextHeaderValue;
		}
		set
		{
			m_ContextHeaderValue = value;
		}
	}

	internal bool DiagnosticLoggingEnabled
	{
		get
		{
			return m_DiagnosticLoggingEnabled;
		}
		set
		{
			m_DiagnosticLoggingEnabled = value;
		}
	}

	internal SPBECWebServiceOperationContext()
	{
	}

	void IExtension<IContextChannel>.Attach(IContextChannel channel)
	{
	}

	void IExtension<IContextChannel>.Detach(IContextChannel channel)
	{
	}
}
