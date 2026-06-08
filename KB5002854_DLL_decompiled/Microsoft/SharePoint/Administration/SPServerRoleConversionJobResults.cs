using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("3BE528FE-562F-442D-9D6F-4459988EA3D3")]
internal sealed class SPServerRoleConversionJobResults : SPPersistedObject
{
	[Persisted]
	private bool m_Succeeded = true;

	public bool Succeeded
	{
		get
		{
			return m_Succeeded;
		}
		set
		{
			m_Succeeded = value;
		}
	}

	public SPServerRoleConversionJobResults()
	{
	}

	public SPServerRoleConversionJobResults(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}
}
