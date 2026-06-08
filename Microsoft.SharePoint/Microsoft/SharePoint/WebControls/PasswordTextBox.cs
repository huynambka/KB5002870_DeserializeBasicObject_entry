using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A2 RID: 9122
	[ValidationProperty("Password")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PasswordTextBox : WebControl, IPostBackDataHandler
	{
		// Token: 0x060165F8 RID: 91640 RVA: 0x00892997 File Offset: 0x00890B97
		public PasswordTextBox()
			: base(HtmlTextWriterTag.Input)
		{
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x060165F9 RID: 91641 RVA: 0x008929A4 File Offset: 0x00890BA4
		// (remove) Token: 0x060165FA RID: 91642 RVA: 0x008929DC File Offset: 0x00890BDC
		public event EventHandler PasswordChanged;

		// Token: 0x17006AFD RID: 27389
		// (get) Token: 0x060165FB RID: 91643 RVA: 0x00892A14 File Offset: 0x00890C14
		// (set) Token: 0x060165FC RID: 91644 RVA: 0x00892A3D File Offset: 0x00890C3D
		public int Columns
		{
			get
			{
				object obj = this.ViewState["Columns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["Columns"] = value;
			}
		}

		// Token: 0x17006AFE RID: 27390
		// (get) Token: 0x060165FD RID: 91645 RVA: 0x00892A55 File Offset: 0x00890C55
		public string Password
		{
			get
			{
				return this.ViewState["Password"] as string;
			}
		}

		// Token: 0x17006AFF RID: 27391
		// (get) Token: 0x060165FE RID: 91646 RVA: 0x00892A6C File Offset: 0x00890C6C
		public SecureString SecurePassword
		{
			get
			{
				SecureString secureString = new SecureString();
				foreach (char c in this.Password)
				{
					secureString.AppendChar(c);
				}
				return secureString;
			}
		}

		// Token: 0x17006B00 RID: 27392
		// (get) Token: 0x060165FF RID: 91647 RVA: 0x00892AA8 File Offset: 0x00890CA8
		// (set) Token: 0x06016600 RID: 91648 RVA: 0x00892AD1 File Offset: 0x00890CD1
		public bool EditingPreviouslySavedPassword
		{
			get
			{
				object obj = this.ViewState["EditingPreviouslySavedPassword"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EditingPreviouslySavedPassword"] = value;
			}
		}

		// Token: 0x17006B01 RID: 27393
		// (get) Token: 0x06016601 RID: 91649 RVA: 0x00892AEC File Offset: 0x00890CEC
		public bool PasswordWasChanged
		{
			get
			{
				object obj = this.ViewState["PasswordWasChanged"];
				return obj != null && (bool)obj;
			}
		}

		// Token: 0x06016602 RID: 91650 RVA: 0x00892B18 File Offset: 0x00890D18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			bool flag = true;
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '`')
				{
					flag = false;
					break;
				}
			}
			bool flag2 = false;
			if (!this.EditingPreviouslySavedPassword && this.Password == null)
			{
				flag2 = true;
			}
			else if (flag)
			{
				if (!this.EditingPreviouslySavedPassword)
				{
					if (!this.Password.Equals(text))
					{
						flag2 = true;
					}
				}
				else if (!this.PasswordWasChanged)
				{
					flag2 = true;
				}
				else if (!this.Password.Equals(text))
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				this.SetPassword(text);
				this.SetPasswordWasChanged(true);
				return true;
			}
			return false;
		}

		// Token: 0x06016603 RID: 91651 RVA: 0x00892BB2 File Offset: 0x00890DB2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostDataChangedEvent()
		{
			this.OnPasswordChanged(EventArgs.Empty);
		}

		// Token: 0x06016604 RID: 91652 RVA: 0x00892BC0 File Offset: 0x00890DC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributesToRender(HtmlTextWriter output)
		{
			base.AddAttributesToRender(output);
			output.AddAttribute(HtmlTextWriterAttribute.Type, "password");
			output.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			output.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID);
			output.AddAttribute(HtmlTextWriterAttribute.AutoComplete, "off");
			if (this.Columns > 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Size, this.Columns.ToString(CultureInfo.InvariantCulture));
			}
			output.AddAttribute("onkeydown", string.Concat(new string[]
			{
				"if (event.keyCode == ",
				8.ToString(CultureInfo.InvariantCulture),
				" || event.keyCode == ",
				46.ToString(CultureInfo.InvariantCulture),
				") { return onkeypress(); }"
			}));
			output.AddAttribute("onkeypress", string.Concat(new string[]
			{
				"if (event.keyCode != ",
				13.ToString(CultureInfo.InvariantCulture),
				") {if (this.getAttribute('untouched') == '1') { this.value=''; this.setAttribute('untouched', '0'); if (event.keyCode == ",
				8.ToString(CultureInfo.InvariantCulture),
				") { return false; } }}"
			}));
			output.AddAttribute("untouched", "1");
			string text = string.Empty;
			if (this.EditingPreviouslySavedPassword || this.PasswordWasChanged)
			{
				int num = 8;
				if (this.PasswordWasChanged)
				{
					num = this.Password.Length;
				}
				StringBuilder stringBuilder = new StringBuilder(num);
				for (int i = 0; i < num; i++)
				{
					stringBuilder.Append('`');
				}
				text = stringBuilder.ToString();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Value, text);
		}

		// Token: 0x06016605 RID: 91653 RVA: 0x00892D4F File Offset: 0x00890F4F
		protected virtual void OnPasswordChanged(EventArgs args)
		{
			if (this.PasswordChanged != null)
			{
				this.PasswordChanged(this, args);
			}
		}

		// Token: 0x06016606 RID: 91654 RVA: 0x00892D66 File Offset: 0x00890F66
		private void SetPassword(string password)
		{
			this.ViewState["Password"] = password;
		}

		// Token: 0x06016607 RID: 91655 RVA: 0x00892D79 File Offset: 0x00890F79
		private void SetPasswordWasChanged(bool passwordWasChanged)
		{
			this.ViewState["PasswordWasChanged"] = passwordWasChanged;
		}

		// Token: 0x0400E535 RID: 58677
		private const char InvalidPasswordCharacter = '`';

		// Token: 0x0400E536 RID: 58678
		private const int FakePasswordLength = 8;

		// Token: 0x0400E537 RID: 58679
		private const int EnterKey = 13;

		// Token: 0x0400E538 RID: 58680
		private const int BackSpaceKey = 8;

		// Token: 0x0400E539 RID: 58681
		private const int DeleteKey = 46;
	}
}
