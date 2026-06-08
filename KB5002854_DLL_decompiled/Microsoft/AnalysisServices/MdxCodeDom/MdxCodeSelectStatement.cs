using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeSelectStatement : MdxCodeNoun
{
	protected MdxCodeScriptDialect m_eDialect;

	public MdxCodeScriptDialect Dialect
	{
		get
		{
			return m_eDialect;
		}
		set
		{
			m_eDialect = value;
			m_fIsModified = true;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeSelectStatement(PCDMLSelect* in_pStmt, MdxCodeParser in_pParser)
		: base((PCDMLNoun*)in_pStmt, in_pParser)
	{
		//IL_0027: Expected I, but got I8
		try
		{
			if (in_pStmt == null)
			{
				m_eDialect = MdxCodeScriptDialect.MDX_CODE_DIALECT_INVALID;
				return;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out int eDialect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int*, byte, int>)(*(ulong*)(*(long*)in_pStmt + 680)))((nint)in_pStmt, &eDialect, 0);
			m_eDialect = (MdxCodeScriptDialect)eDialect;
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	protected override void Finalize()
	{
		base.Finalize();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public new bool IsModified()
	{
		return base.IsModified();
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
