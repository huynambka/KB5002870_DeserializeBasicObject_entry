using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CAE RID: 3246
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("709f1b55-ba21-42fb-be9b-a0cba1a8a6b4")]
	internal sealed class SPRestoreRenameObject : SPAutoSerializingObject
	{
		// Token: 0x06008B57 RID: 35671 RVA: 0x003D6E70 File Offset: 0x003D5070
		public SPRestoreRenameObject(SPBackupRestoreJobDefinition parent)
		{
			this.m_Parent = parent;
		}

		// Token: 0x06008B58 RID: 35672 RVA: 0x003D6E7F File Offset: 0x003D507F
		public SPRestoreRenameObject()
		{
		}

		// Token: 0x170029BE RID: 10686
		// (get) Token: 0x06008B59 RID: 35673 RVA: 0x003D6E87 File Offset: 0x003D5087
		// (set) Token: 0x06008B5A RID: 35674 RVA: 0x003D6E8F File Offset: 0x003D508F
		public string UserName
		{
			get
			{
				return this.m_UserName;
			}
			set
			{
				this.m_UserName = value;
			}
		}

		// Token: 0x170029BF RID: 10687
		// (get) Token: 0x06008B5B RID: 35675 RVA: 0x003D6E98 File Offset: 0x003D5098
		// (set) Token: 0x06008B5C RID: 35676 RVA: 0x003D6EBC File Offset: 0x003D50BC
		public string Password
		{
			internal get
			{
				if (!(this.m_Password == null))
				{
					return SPSecureString.ToString(this.m_Password.SecureStringValue);
				}
				return null;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					if (this.m_Password != null)
					{
						this.m_Password.Delete();
					}
					this.m_Password = null;
					return;
				}
				this.m_Password = new SPEncryptedString(null, this.m_Parent);
				this.m_Password.SetSecureStringValue(SPSecureString.FromString(value));
				this.m_PasswordChanged = true;
			}
		}

		// Token: 0x170029C0 RID: 10688
		// (get) Token: 0x06008B5D RID: 35677 RVA: 0x003D6F1C File Offset: 0x003D511C
		public Dictionary<string, string> Dictionary
		{
			get
			{
				return this.m_dictionary;
			}
		}

		// Token: 0x06008B5E RID: 35678 RVA: 0x003D6F24 File Offset: 0x003D5124
		internal void updatePassword()
		{
			if (this.m_PasswordChanged)
			{
				this.m_Password.UpdateSecureStringValue(this.m_Password.SecureStringValue);
				this.m_PasswordChanged = false;
			}
		}

		// Token: 0x06008B5F RID: 35679 RVA: 0x003D6F4B File Offset: 0x003D514B
		public void SetInputValue(string key, string inputValue)
		{
			if (this.m_dictionary == null)
			{
				this.m_dictionary = new Dictionary<string, string>();
			}
			this.m_dictionary.Add(key, inputValue);
		}

		// Token: 0x04004E33 RID: 20019
		[Persisted]
		private Dictionary<string, string> m_dictionary;

		// Token: 0x04004E34 RID: 20020
		[Persisted]
		private string m_UserName;

		// Token: 0x04004E35 RID: 20021
		[Persisted]
		private SPEncryptedString m_Password;

		// Token: 0x04004E36 RID: 20022
		private bool m_PasswordChanged;

		// Token: 0x04004E37 RID: 20023
		private SPBackupRestoreJobDefinition m_Parent;
	}
}
