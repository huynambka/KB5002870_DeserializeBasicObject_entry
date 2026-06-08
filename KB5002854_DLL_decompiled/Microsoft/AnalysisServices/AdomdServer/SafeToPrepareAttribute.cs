using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1018:MarkAttributesWithAttributeUsage")]
[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
public sealed class SafeToPrepareAttribute : Attribute
{
	private bool m_fSafeToPrepare;

	public bool IsSafeToPrepare
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fSafeToPrepare;
		}
	}

	private SafeToPrepareAttribute()
	{
		m_fSafeToPrepare = false;
	}

	public SafeToPrepareAttribute([MarshalAs(UnmanagedType.U1)] bool safeToPrepare)
	{
		m_fSafeToPrepare = safeToPrepare;
	}

	protected sealed void Finalize()
	{
		base.Finalize();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
