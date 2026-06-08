using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeScript
{
	protected ArrayList m_rgStmts;

	public ArrayList Statements
	{
		get
		{
			ArrayList rgStmts = m_rgStmts;
			return (rgStmts == null) ? (m_rgStmts = new ArrayList()) : rgStmts;
		}
	}

	public MdxCodeScript()
	{
		m_rgStmts = new ArrayList();
	}

	protected virtual void Finalize()
	{
	}

	public void AddStatement(MdxCodeStatement in_Statement)
	{
		m_rgStmts.Add(in_Statement);
	}

	public unsafe string Generate()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int count = m_rgStmts.Count;
		if (0 < count)
		{
			do
			{
				MdxCodeObject mdxCodeObject = m_rgStmts[num] as MdxCodeObject;
				if (null != mdxCodeObject.Comment)
				{
					stringBuilder.Append(mdxCodeObject.Comment);
				}
				else if (num > 0)
				{
					stringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13LBAGMAIH_0040_003F_0024AA_003F6_003F_0024AA_003F_0024AA_0040)));
				}
				int length = stringBuilder.Length;
				mdxCodeObject.GenerateTo(stringBuilder);
				if (stringBuilder.Length - length > 0)
				{
					stringBuilder.Insert(LastCommentBeginning(stringBuilder, length), MdxCodeObject.strSemiColon);
				}
				num++;
			}
			while (num < count);
		}
		return stringBuilder.ToString();
	}

	internal static int LastCommentBeginning(StringBuilder stringBuilder, int in_iStartChar)
	{
		int num = stringBuilder.Length - 1;
		if (num >= in_iStartChar)
		{
			int num2 = num - 1;
			do
			{
				if (stringBuilder[num] == '-')
				{
					if (num > in_iStartChar && stringBuilder[num2] == '-')
					{
						return num - 1;
					}
				}
				else if (stringBuilder[num] == '/')
				{
					if (num > in_iStartChar && stringBuilder[num2] == '/')
					{
						return num - 1;
					}
				}
				else if (stringBuilder[num] == '\n' || stringBuilder[num] == '\r')
				{
					return stringBuilder.Length;
				}
				num += -1;
				num2 += -1;
			}
			while (num >= in_iStartChar);
		}
		return stringBuilder.Length;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
