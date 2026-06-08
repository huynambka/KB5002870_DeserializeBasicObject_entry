using System;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtContextChangedEventArgs : EventArgs
{
	private string smtContext;

	internal string SmtContext
	{
		get
		{
			return smtContext;
		}
		set
		{
			smtContext = value;
		}
	}

	internal SmtContextChangedEventArgs(string smtContext)
	{
		SmtContext = smtContext;
	}
}
