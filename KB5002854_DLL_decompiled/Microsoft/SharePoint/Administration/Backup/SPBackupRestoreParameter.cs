using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreParameter
{
	private string m_key;

	private string m_value;

	private string m_inputValue;

	private string m_inputDescription;

	private bool m_forceInputLtr;

	public string Key => m_key;

	public string Value
	{
		get
		{
			if (m_value == null)
			{
				m_value = string.Empty;
			}
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	public bool ForceInputLtr
	{
		get
		{
			return m_forceInputLtr;
		}
		set
		{
			m_forceInputLtr = value;
		}
	}

	public string InputValue
	{
		get
		{
			return m_inputValue;
		}
		set
		{
			m_inputValue = value;
		}
	}

	public bool HasInputValue
	{
		get
		{
			if (!string.IsNullOrEmpty(InputValue))
			{
				return !InputValue.Equals(Value);
			}
			return false;
		}
	}

	public string InputDescription
	{
		get
		{
			return m_inputDescription;
		}
		set
		{
			m_inputDescription = value;
		}
	}

	public bool HasInputDescription => !string.IsNullOrEmpty(InputDescription);

	internal SPBackupRestoreParameter(string key, string value)
	{
		m_key = key;
		m_value = value;
	}

	internal void Serialize(XmlTextWriter writer)
	{
		if (!string.Equals(Key, "SPNewPassword"))
		{
			writer.WriteStartElement("SPParameter");
			writer.WriteAttributeString("Key", Key);
			if (HasInputDescription)
			{
				writer.WriteAttributeString("InputDescription", InputDescription);
			}
			if (HasInputValue)
			{
				writer.WriteAttributeString("InputValue", InputValue);
			}
			if (ForceInputLtr)
			{
				writer.WriteAttributeString("ForceLtr", "true");
			}
			writer.WriteCData(Value);
			writer.WriteEndElement();
		}
	}

	internal static SPBackupRestoreParameter DeSerialize(XmlTextReader reader)
	{
		string text = null;
		string inputDescription = null;
		string value = string.Empty;
		bool flag = false;
		reader.MoveToAttribute("Key");
		text = reader.Value;
		if (reader.MoveToAttribute("InputDescription"))
		{
			flag = true;
			inputDescription = reader.Value;
		}
		if (!reader.IsEmptyElement)
		{
			value = reader.ReadString();
		}
		SPBackupRestoreParameter sPBackupRestoreParameter = new SPBackupRestoreParameter(text, value);
		sPBackupRestoreParameter.InputDescription = inputDescription;
		if (!flag)
		{
			switch (text)
			{
			case "SPServer":
				sPBackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewServerName");
				sPBackupRestoreParameter.ForceInputLtr = true;
				break;
			case "SPName":
				sPBackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewName");
				break;
			case "SPLocation":
				sPBackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewDirectoryName");
				sPBackupRestoreParameter.ForceInputLtr = true;
				break;
			}
		}
		return sPBackupRestoreParameter;
	}
}
