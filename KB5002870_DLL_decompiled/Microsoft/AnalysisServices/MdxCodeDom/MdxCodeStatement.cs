using System;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal abstract class MdxCodeStatement : MdxCodeObject
{
	public MdxCodeStatement()
	{
	}

	public unsafe MdxCodeStatement(PCASTDMLNode* in_pStmt, MdxCodeParser in_pParser)
		: base(in_pStmt, in_pParser)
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
