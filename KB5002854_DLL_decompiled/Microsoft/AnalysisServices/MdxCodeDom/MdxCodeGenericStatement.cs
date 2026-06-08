using System;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeGenericStatement : MdxCodeStatement
{
	protected MdxCodeGenericStatementType m_eStatementType;

	public MdxCodeGenericStatementType StatementType => m_eStatementType;

	public MdxCodeGenericStatement()
	{
		try
		{
			m_eStatementType = MdxCodeGenericStatementType.MDX_CODE_STATEMENT_UNKNOWN;
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	public unsafe MdxCodeGenericStatement(PCASTDMLNode* pStmt, MdxCodeParser in_pParser, int statementType)
		: base(pStmt, in_pParser)
	{
		try
		{
			if (statementType == 218)
			{
				m_eStatementType = MdxCodeGenericStatementType.MDX_CODE_STATEMENT_CALL;
			}
			else
			{
				m_eStatementType = MdxCodeGenericStatementType.MDX_CODE_STATEMENT_OTHER;
			}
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

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
