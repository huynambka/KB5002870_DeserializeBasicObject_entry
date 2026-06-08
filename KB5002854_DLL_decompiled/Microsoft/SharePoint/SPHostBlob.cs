using System;
using Cobalt.Base.IO;

namespace Microsoft.SharePoint;

internal class SPHostBlob
{
	private long m_bsn;

	private long m_id;

	private Atom m_atom;

	private SPFileStreamType m_type;

	private DateTime? m_expiryUTC;

	public SPFileStreamType Type => m_type;

	public long Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	public Atom Data => m_atom;

	public long BSN
	{
		get
		{
			return m_bsn;
		}
		set
		{
			m_bsn = value;
		}
	}

	public DateTime? ExpirationUTC => m_expiryUTC;

	public SPHostBlob(long bsn, long id, Atom atom, SPFileStreamType type, DateTime? expirationUTC = null)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		m_type = type;
		m_id = id;
		m_bsn = bsn;
		m_atom = atom;
		m_expiryUTC = expirationUTC;
	}
}
