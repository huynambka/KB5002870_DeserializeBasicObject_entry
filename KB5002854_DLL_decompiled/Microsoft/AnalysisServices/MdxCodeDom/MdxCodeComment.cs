using System;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeComment : MdxCodeStatement
{
	public MdxCodeComment()
	{
	}

	public unsafe MdxCodeComment(PCASTDMLNode* pStmt, MdxCodeParser in_pParser)
		: base(pStmt, in_pParser)
	{
	}

	protected override void Finalize()
	{
		base.Finalize();
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
