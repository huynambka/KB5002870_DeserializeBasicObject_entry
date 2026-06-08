using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ProofLexOut
{
	internal string pwszCopyright;

	internal IntPtr lex;

	internal uint cchCopyright;

	internal uint version;

	internal int readOnly;

	internal ushort lid;

	public override bool Equals(object obj)
	{
		ProofLexOut proofLexOut = (ProofLexOut)obj;
		if (version == proofLexOut.version)
		{
			return lid == proofLexOut.lid;
		}
		return false;
	}

	public static bool operator ==(ProofLexOut pi1, ProofLexOut pi2)
	{
		return pi1.Equals(pi2);
	}

	public static bool operator !=(ProofLexOut pi1, ProofLexOut pi2)
	{
		return !pi1.Equals(pi2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
