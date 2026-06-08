using System;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SessionWorkbook : MandatoryDisposeObject
{
	internal sealed class OpenWorkbookAsyncArgs : AsyncArgsWithCallback<OpenWorkbookAsyncArgs>
	{
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	private Session m_session;

	private bool m_openWorkbookComplete;

	internal bool RequiresCheckOut => m_session.Site.RequiresCheckOut;

	internal string ClientWorkbookUri => m_session.Site.ClientWorkbookUri;

	internal string PrivacyUri => m_session.Site.PrivacyUri;

	internal string TermsUri => m_session.Site.TermsUri;

	internal bool HasUnsupportedFeatures => m_session.Site.HasUnsupportedFeatures;

	internal Session Session => m_session;

	internal static bool NeedsCalcOnSave => false;

	internal bool HasWorkbook => m_openWorkbookComplete;

	internal bool OpenWorkbookComplete => m_openWorkbookComplete;

	internal SessionWorkbook(Session session)
	{
		m_session = session;
	}

	internal void SetOpenWorkbookComplete()
	{
		if (m_openWorkbookComplete)
		{
			throw new InvalidOperationException("SessionWorkbook.SetOpenWorkbookComplete: OpenWorkbook is already complete.");
		}
		m_openWorkbookComplete = true;
	}
}
