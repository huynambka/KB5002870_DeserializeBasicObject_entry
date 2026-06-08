namespace Microsoft.Office.Server.CommandLine;

internal class Parameter
{
	private string m_Name;

	private Field[] m_Fields;

	private ParameterValidator m_Validator;

	public string Name => m_Name;

	public bool IsMissing
	{
		get
		{
			bool flag = true;
			for (int i = 0; i < m_Fields.Length; i = checked(i + 1))
			{
				if (m_Fields[i].Required && m_Fields[i].Value == null)
				{
					flag = false;
				}
			}
			return !flag;
		}
	}

	public bool IsSpecified
	{
		get
		{
			bool result = false;
			for (int i = 0; i < m_Fields.Length; i = checked(i + 1))
			{
				if (m_Fields[i].Value != null)
				{
					result = true;
				}
			}
			return result;
		}
	}

	internal ParameterValidator Validator => m_Validator;

	public Parameter(string name, Field[] defaults, ParameterValidator validator)
	{
		m_Name = name;
		m_Fields = defaults;
		m_Validator = validator;
	}

	public Parameter(string name, Field[] defaults)
	{
		m_Name = name;
		m_Fields = defaults;
	}

	public Parameter(string name, Field defaults, ParameterValidator validator)
	{
		m_Name = name;
		m_Fields = new Field[1] { defaults };
		m_Validator = validator;
	}

	public Parameter(string name, Field defaults)
	{
		m_Name = name;
		m_Fields = new Field[1] { defaults };
	}

	public void SetValue(string value, int position)
	{
		m_Fields[position].Value = value;
	}

	public string GetValue()
	{
		return m_Fields[0].Value;
	}

	public string GetValue(int position)
	{
		return m_Fields[position].Value;
	}

	public string Validate()
	{
		string result = null;
		if (m_Validator != null)
		{
			result = m_Validator.Validate(m_Fields);
		}
		return result;
	}
}
