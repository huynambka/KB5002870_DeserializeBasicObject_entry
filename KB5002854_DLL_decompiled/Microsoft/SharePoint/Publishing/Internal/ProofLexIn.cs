using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ProofLexIn
{
	internal string pwszLex;

	internal int create;

	internal ProofLexType lxt;

	internal ushort lidExpected;

	public override bool Equals(object obj)
	{
		ProofLexIn proofLexIn = (ProofLexIn)obj;
		if (pwszLex == proofLexIn.pwszLex && lxt == proofLexIn.lxt)
		{
			return lidExpected == proofLexIn.lidExpected;
		}
		return false;
	}

	public static bool operator ==(ProofLexIn pi1, ProofLexIn pi2)
	{
		return pi1.Equals(pi2);
	}

	public static bool operator !=(ProofLexIn pi1, ProofLexIn pi2)
	{
		return !pi1.Equals(pi2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
