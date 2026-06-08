using System;

namespace Microsoft.Office.Access.Server.Administration;

internal sealed class ManagementUIAttribute : Attribute
{
	internal const int DefaultListLocation = -1;

	private const StringManager.StringId NotApplicable = StringManager.StringId.Unknown;

	private StringManager.StringId m_labelText;

	private StringManager.StringId m_description;

	private StringManager.StringId m_controlName;

	private StringManager.StringId m_exampleText;

	private bool m_required;

	private int m_listLocation = -1;

	public int ListLocation
	{
		get
		{
			return m_listLocation;
		}
		set
		{
			m_listLocation = value;
		}
	}

	internal string ControlName
	{
		get
		{
			string result = string.Empty;
			if (m_controlName != StringManager.StringId.Unknown)
			{
				result = StringManager.GetString(m_controlName, false, StringManager.EncodingType.NoEncoding);
			}
			return result;
		}
	}

	internal string Description
	{
		get
		{
			string result = string.Empty;
			if (m_description != StringManager.StringId.Unknown)
			{
				result = StringManager.GetString(m_description, false, StringManager.EncodingType.NoEncoding);
			}
			return result;
		}
	}

	internal string ExampleText
	{
		get
		{
			string result = string.Empty;
			if (m_exampleText != StringManager.StringId.Unknown)
			{
				result = StringManager.GetString(m_exampleText, false, StringManager.EncodingType.NoEncoding);
			}
			return result;
		}
	}

	internal string LabelText => StringManager.GetString(m_labelText, false, StringManager.EncodingType.NoEncoding);

	internal bool Required => m_required;

	internal ManagementUIAttribute(StringManager.StringId labelText)
		: this(labelText, StringManager.StringId.Unknown)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, StringManager.StringId description)
		: this(labelText, description, requiredField: false)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, bool requiredField, StringManager.StringId controlName)
		: this(labelText, StringManager.StringId.Unknown, requiredField, controlName)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, bool requiredField, StringManager.StringId controlName, StringManager.StringId exampleText)
		: this(labelText, StringManager.StringId.Unknown, requiredField, controlName, exampleText)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, StringManager.StringId description, bool requiredField)
		: this(labelText, description, requiredField, labelText)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, StringManager.StringId description, bool requiredField, StringManager.StringId controlName)
		: this(labelText, description, requiredField, controlName, StringManager.StringId.Unknown)
	{
	}

	internal ManagementUIAttribute(StringManager.StringId labelText, StringManager.StringId description, bool requiredField, StringManager.StringId controlName, StringManager.StringId exampleText)
	{
		m_labelText = labelText;
		m_description = description;
		m_controlName = controlName;
		m_exampleText = exampleText;
		m_required = requiredField;
	}
}
