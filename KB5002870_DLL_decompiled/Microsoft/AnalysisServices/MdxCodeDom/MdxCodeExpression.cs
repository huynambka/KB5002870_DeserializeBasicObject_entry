using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeExpression : MdxCodeObject
{
	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeExpression(PCFormula* in_Expression, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_Expression, in_pParser)
	{
		try
		{
			m_strComment = MdxCodeObject.ParseComment(m_Parser.ScriptText, base.EndOffset);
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

	internal override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		in_pStringBuilder.Append(Text);
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
