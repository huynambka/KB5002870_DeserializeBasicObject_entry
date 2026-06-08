using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.PeopleSoapProxy;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.3038")]
public class ResolvePrincipalsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public PrincipalInfo[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (PrincipalInfo[])results[0];
		}
	}

	internal ResolvePrincipalsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
