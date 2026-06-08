using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCompoundName : MdxCodeStatement
{
	protected string m_SimpleName;

	protected string m_CompoundName;

	public string CompoundName
	{
		get
		{
			return m_CompoundName;
		}
		set
		{
			m_CompoundName = value;
			m_fIsModified = true;
		}
	}

	public string SimpleName
	{
		get
		{
			return m_SimpleName;
		}
		set
		{
			m_SimpleName = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeCompoundName()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeCompoundName(PCCompoundName* in_Stmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_Stmt, in_pParser)
	{
		try
		{
			int num = (int)global::_003CModule_003E.PCCompoundName_002EGetNamesCount(in_Stmt);
			global::_003CModule_003E.PCCompoundName_002EGetName(in_Stmt, num - 1);
			string text = Text;
			if (text.LastIndexOf(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase) == text.Length - 1)
			{
				m_SimpleName = text.Substring(text.LastIndexOf(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase), text.Length - text.LastIndexOf(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase));
			}
			else
			{
				int num2 = -1 - text.LastIndexOf(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase);
				m_SimpleName = text.Substring(text.LastIndexOf(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase) + 1, text.Length + num2);
			}
			if (num > 1)
			{
				PCLocator* locator = m_Locator;
				m_CompoundName = m_Parser.ScriptText.Substring((int)(*(long*)((ulong)(nint)locator + 8uL) + *(long*)((ulong)(nint)locator + 40uL) - 1), (int)(*(long*)((ulong)(nint)locator + 32uL) - m_SimpleName.Length - 1));
			}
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
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			in_pStringBuilder.Append(GetComment());
			return;
		}
		string compoundName = m_CompoundName;
		if (null == compoundName)
		{
			in_pStringBuilder.Append(m_SimpleName);
			return;
		}
		if (compoundName.Length > 0)
		{
			in_pStringBuilder.Append(m_CompoundName);
			in_pStringBuilder.Append(MdxCodeObject.strDot);
		}
		in_pStringBuilder.Append(m_SimpleName);
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
