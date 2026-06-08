using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ProofInfo
{
	internal string pwszCopyright;

	internal uint versionAPI;

	internal uint versionVendor;

	internal int vendorid;

	internal uint cchCopyright;

	internal uint xcap;

	public override bool Equals(object obj)
	{
		ProofInfo proofInfo = (ProofInfo)obj;
		if (versionAPI == proofInfo.versionAPI && versionVendor == proofInfo.versionVendor)
		{
			return vendorid == proofInfo.vendorid;
		}
		return false;
	}

	public static bool operator ==(ProofInfo pi1, ProofInfo pi2)
	{
		return pi1.Equals(pi2);
	}

	public static bool operator !=(ProofInfo pi1, ProofInfo pi2)
	{
		return !pi1.Equals(pi2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
