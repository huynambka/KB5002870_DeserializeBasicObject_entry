using System.Text;

namespace Microsoft.Office.Access.Services;

internal abstract class ExpressionBuilder
{
	private StringBuilder m_sb;

	protected StringBuilder Sb => m_sb;

	internal ExpressionBuilder(int startingSize)
	{
		m_sb = new StringBuilder(startingSize);
	}

	public override string ToString()
	{
		return m_sb.ToString();
	}
}
