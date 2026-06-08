namespace Microsoft.SharePoint.Utilities;

internal class AttributeCollection
{
	private bool m_Commited;

	private ThemingAnnotations.RecolorImageAttribute m_RIA;

	private ThemingAnnotations.ReplaceColorAttribute m_RCA;

	private ThemingAnnotations.ReplaceTwoColorsAttribute m_RTCA;

	private ThemingAnnotations.ReplaceFontAttribute m_RFA;

	private ThemingAnnotations.ReplaceBGImageAttribute m_RBGIA;

	private bool m_CNA;

	public bool IsCommited => m_Commited;

	public ThemingAnnotations.RecolorImageAttribute RecolorImageAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return null;
			}
			return m_RIA;
		}
		set
		{
			m_RIA = value;
		}
	}

	public ThemingAnnotations.ReplaceColorAttribute ReplaceColorAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return null;
			}
			return m_RCA;
		}
		set
		{
			m_RCA = value;
		}
	}

	public ThemingAnnotations.ReplaceTwoColorsAttribute ReplaceTwoColorsAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return null;
			}
			return m_RTCA;
		}
		set
		{
			m_RTCA = value;
		}
	}

	public ThemingAnnotations.ReplaceFontAttribute ReplaceFontAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return null;
			}
			return m_RFA;
		}
		set
		{
			m_RFA = value;
		}
	}

	public ThemingAnnotations.ReplaceBGImageAttribute ReplaceBGImageAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return null;
			}
			return m_RBGIA;
		}
		set
		{
			m_RBGIA = value;
		}
	}

	public bool ColorNameAttribute
	{
		get
		{
			if (!m_Commited)
			{
				return false;
			}
			return m_CNA;
		}
		set
		{
			m_CNA = value;
		}
	}

	public void Clear()
	{
		m_RIA = null;
		m_RCA = null;
		m_RTCA = null;
		m_RFA = null;
		m_RBGIA = null;
		m_CNA = false;
		m_Commited = false;
	}

	public void Commit()
	{
		m_Commited = true;
	}
}
