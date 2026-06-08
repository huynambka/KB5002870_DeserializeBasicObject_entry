using System;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeScriptException : ApplicationException
{
	protected int m_startLine;

	protected int m_startCol;

	protected int m_endLine;

	protected int m_endCol;

	public int EndCol => m_endCol;

	public int EndLine => m_endLine;

	public int StartCol => m_startCol;

	public int StartLine => m_startLine;

	public unsafe MdxCodeScriptException(PFString* in_rStrMessage, PFIFormulaLocator* in_pLocator)
		: base(new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)in_rStrMessage)))
	{
		//IL_0045: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_0073: Expected I, but got I8
		//IL_008a: Expected I, but got I8
		if (0L == (nint)in_pLocator)
		{
			m_startLine = -1;
			m_startCol = -1;
			m_endLine = -1;
			m_endCol = -1;
		}
		else
		{
			m_startLine = (int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_pLocator + 416)))((nint)in_pLocator);
			m_startCol = (int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_pLocator + 424)))((nint)in_pLocator);
			m_endLine = (int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_pLocator + 432)))((nint)in_pLocator);
			m_endCol = (int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_pLocator + 440)))((nint)in_pLocator);
		}
	}
}
