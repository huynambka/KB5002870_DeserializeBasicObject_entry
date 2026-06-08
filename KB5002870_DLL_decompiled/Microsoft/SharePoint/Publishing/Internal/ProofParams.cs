using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ProofParams
{
	internal uint versionAPI;

	public override bool Equals(object obj)
	{
		ProofParams proofParams = (ProofParams)obj;
		return versionAPI == proofParams.versionAPI;
	}

	public static bool operator ==(ProofParams pp1, ProofParams pp2)
	{
		return pp1.Equals(pp2);
	}

	public static bool operator !=(ProofParams pp1, ProofParams pp2)
	{
		return !pp1.Equals(pp2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
