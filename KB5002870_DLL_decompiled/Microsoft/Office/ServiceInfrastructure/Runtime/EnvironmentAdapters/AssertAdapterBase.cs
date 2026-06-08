using System;
using System.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class AssertAdapterBase : IAssertAdapter2, IAssertAdapter
{
	public virtual void DebugAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void DebugAssertTag(uint tag, OsiUlsCategory category, bool condition, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void DebugAssertTag(uint tag, OsiUlsCategory category, bool condition, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTag(uint tag, OsiUlsCategory category, bool condition, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTag(uint tag, OsiUlsCategory category, bool condition, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, OsiUlsCategory category, string formatString, params object[] data)
	{
		throw new NotImplementedException();
	}
}
