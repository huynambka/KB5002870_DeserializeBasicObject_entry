using System.Text;

namespace Microsoft.Search.Administration.CommandLine;

internal class Parameter
{
	private string m_Name;

	protected Field[] m_Fields;

	private ParameterValidator m_Validator;

	internal string Name => m_Name;

	internal virtual bool IsMissing
	{
		get
		{
			bool flag = true;
			for (int i = 0; i < m_Fields.Length; i++)
			{
				if (m_Fields[i].Required && m_Fields[i].Value == null)
				{
					flag = false;
				}
			}
			return !flag;
		}
	}

	internal bool IsSpecified
	{
		get
		{
			bool result = false;
			for (int i = 0; i < m_Fields.Length; i++)
			{
				if (m_Fields[i].Value != null || m_Fields[i].IsSpecified)
				{
					result = true;
				}
			}
			return result;
		}
	}

	internal ParameterValidator Validator => m_Validator;

	internal Parameter(string name, Field[] defaults, ParameterValidator validator)
	{
		m_Name = name;
		m_Fields = defaults;
		m_Validator = validator;
	}

	internal Parameter(string name, Field[] defaults)
	{
		m_Name = name;
		m_Fields = defaults;
	}

	internal Parameter(string name, Field defaults, ParameterValidator validator)
	{
		m_Name = name;
		m_Fields = new Field[1] { defaults };
		m_Validator = validator;
	}

	internal Parameter(string name, Field defaults)
	{
		m_Name = name;
		m_Fields = new Field[1] { defaults };
	}

	internal void SetValue(string value, int position)
	{
		m_Fields[position].Value = value;
	}

	internal string GetValue()
	{
		return m_Fields[0].Value;
	}

	internal string GetValue(int position)
	{
		return m_Fields[position].Value;
	}

	internal int GetFieldCount()
	{
		return m_Fields.Length;
	}

	internal virtual void Initialize()
	{
	}

	internal string Validate()
	{
		string text = null;
		if (m_Validator != null)
		{
			text = m_Validator.Validate(m_Fields);
			if (text != null)
			{
				text = Name + ": " + text;
			}
		}
		return text;
	}

	internal virtual bool Run(ref StringBuilder output)
	{
		return true;
	}
}
