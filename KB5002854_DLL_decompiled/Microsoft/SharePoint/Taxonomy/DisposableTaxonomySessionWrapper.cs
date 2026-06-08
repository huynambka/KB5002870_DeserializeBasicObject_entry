using System;

namespace Microsoft.SharePoint.Taxonomy;

internal class DisposableTaxonomySessionWrapper : IDisposable
{
	public TaxonomySession Session { get; set; }

	public DisposableTaxonomySessionWrapper(TaxonomySession session)
	{
		Session = session;
	}

	public void Dispose()
	{
		if (Session != null)
		{
			Session.CloseWebForPermissionsIfNecessary();
		}
	}
}
