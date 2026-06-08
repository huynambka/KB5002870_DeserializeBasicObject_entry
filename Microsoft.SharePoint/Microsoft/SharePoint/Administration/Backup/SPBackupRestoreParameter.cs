using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB8 RID: 3256
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreParameter
	{
		// Token: 0x06008BEB RID: 35819 RVA: 0x003D8C34 File Offset: 0x003D6E34
		internal SPBackupRestoreParameter(string key, string value)
		{
			this.m_key = key;
			this.m_value = value;
		}

		// Token: 0x170029ED RID: 10733
		// (get) Token: 0x06008BEC RID: 35820 RVA: 0x003D8C4A File Offset: 0x003D6E4A
		public string Key
		{
			get
			{
				return this.m_key;
			}
		}

		// Token: 0x170029EE RID: 10734
		// (get) Token: 0x06008BED RID: 35821 RVA: 0x003D8C52 File Offset: 0x003D6E52
		// (set) Token: 0x06008BEE RID: 35822 RVA: 0x003D8C6D File Offset: 0x003D6E6D
		public string Value
		{
			get
			{
				if (this.m_value == null)
				{
					this.m_value = string.Empty;
				}
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x170029EF RID: 10735
		// (get) Token: 0x06008BEF RID: 35823 RVA: 0x003D8C76 File Offset: 0x003D6E76
		// (set) Token: 0x06008BF0 RID: 35824 RVA: 0x003D8C7E File Offset: 0x003D6E7E
		public bool ForceInputLtr
		{
			get
			{
				return this.m_forceInputLtr;
			}
			set
			{
				this.m_forceInputLtr = value;
			}
		}

		// Token: 0x170029F0 RID: 10736
		// (get) Token: 0x06008BF1 RID: 35825 RVA: 0x003D8C87 File Offset: 0x003D6E87
		// (set) Token: 0x06008BF2 RID: 35826 RVA: 0x003D8C8F File Offset: 0x003D6E8F
		public string InputValue
		{
			get
			{
				return this.m_inputValue;
			}
			set
			{
				this.m_inputValue = value;
			}
		}

		// Token: 0x170029F1 RID: 10737
		// (get) Token: 0x06008BF3 RID: 35827 RVA: 0x003D8C98 File Offset: 0x003D6E98
		public bool HasInputValue
		{
			get
			{
				return !string.IsNullOrEmpty(this.InputValue) && !this.InputValue.Equals(this.Value);
			}
		}

		// Token: 0x170029F2 RID: 10738
		// (get) Token: 0x06008BF4 RID: 35828 RVA: 0x003D8CBD File Offset: 0x003D6EBD
		// (set) Token: 0x06008BF5 RID: 35829 RVA: 0x003D8CC5 File Offset: 0x003D6EC5
		public string InputDescription
		{
			get
			{
				return this.m_inputDescription;
			}
			set
			{
				this.m_inputDescription = value;
			}
		}

		// Token: 0x170029F3 RID: 10739
		// (get) Token: 0x06008BF6 RID: 35830 RVA: 0x003D8CCE File Offset: 0x003D6ECE
		public bool HasInputDescription
		{
			get
			{
				return !string.IsNullOrEmpty(this.InputDescription);
			}
		}

		// Token: 0x06008BF7 RID: 35831 RVA: 0x003D8CE0 File Offset: 0x003D6EE0
		internal void Serialize(XmlTextWriter writer)
		{
			if (string.Equals(this.Key, "SPNewPassword"))
			{
				return;
			}
			writer.WriteStartElement("SPParameter");
			writer.WriteAttributeString("Key", this.Key);
			if (this.HasInputDescription)
			{
				writer.WriteAttributeString("InputDescription", this.InputDescription);
			}
			if (this.HasInputValue)
			{
				writer.WriteAttributeString("InputValue", this.InputValue);
			}
			if (this.ForceInputLtr)
			{
				writer.WriteAttributeString("ForceLtr", "true");
			}
			writer.WriteCData(this.Value);
			writer.WriteEndElement();
		}

		// Token: 0x06008BF8 RID: 35832 RVA: 0x003D8D78 File Offset: 0x003D6F78
		internal static SPBackupRestoreParameter DeSerialize(XmlTextReader reader)
		{
			string text = null;
			string text2 = string.Empty;
			bool flag = false;
			reader.MoveToAttribute("Key");
			string value = reader.Value;
			if (reader.MoveToAttribute("InputDescription"))
			{
				flag = true;
				text = reader.Value;
			}
			if (!reader.IsEmptyElement)
			{
				text2 = reader.ReadString();
			}
			SPBackupRestoreParameter spbackupRestoreParameter = new SPBackupRestoreParameter(value, text2);
			spbackupRestoreParameter.InputDescription = text;
			if (!flag)
			{
				if (value == "SPServer")
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewServerName", new object[0]);
					spbackupRestoreParameter.ForceInputLtr = true;
				}
				else if (value == "SPName")
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewName", new object[0]);
				}
				else if (value == "SPLocation")
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewDirectoryName", new object[0]);
					spbackupRestoreParameter.ForceInputLtr = true;
				}
			}
			return spbackupRestoreParameter;
		}

		// Token: 0x04004E58 RID: 20056
		private string m_key;

		// Token: 0x04004E59 RID: 20057
		private string m_value;

		// Token: 0x04004E5A RID: 20058
		private string m_inputValue;

		// Token: 0x04004E5B RID: 20059
		private string m_inputDescription;

		// Token: 0x04004E5C RID: 20060
		private bool m_forceInputLtr;
	}
}
