using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8D RID: 3981
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class UrlValidator : InputFormCustomValidator
	{
		// Token: 0x17003184 RID: 12676
		// (get) Token: 0x0600A245 RID: 41541
		protected abstract string DefaultClientValidationFunction { get; }

		// Token: 0x17003185 RID: 12677
		// (get) Token: 0x0600A246 RID: 41542
		protected abstract string DefaultMessagePrefix { get; }

		// Token: 0x0600A247 RID: 41543
		protected abstract int GetIndexOfIllegalChar(string text);

		// Token: 0x0600A249 RID: 41545 RVA: 0x0041AA38 File Offset: 0x00418C38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (string.IsNullOrEmpty(base.ClientValidationFunction))
			{
				base.ClientValidationFunction = this.DefaultClientValidationFunction;
			}
			if (string.IsNullOrEmpty(base.Attributes["MessagePrefix"]))
			{
				base.Attributes["MessagePrefix"] = this.DefaultMessagePrefix;
			}
			if (string.IsNullOrEmpty(base.ErrorMessage))
			{
				base.ErrorMessage = SPResource.GetString("UrlContainsIllegalSubstring", new object[] { this.MessagePrefix });
			}
		}

		// Token: 0x17003186 RID: 12678
		// (get) Token: 0x0600A24A RID: 41546 RVA: 0x0041AAC0 File Offset: 0x00418CC0
		// (set) Token: 0x0600A24B RID: 41547 RVA: 0x0041AAD2 File Offset: 0x00418CD2
		public string MessagePrefix
		{
			get
			{
				return base.Attributes["MessagePrefix"];
			}
			set
			{
				base.Attributes["MessagePrefix"] = value;
			}
		}

		// Token: 0x0600A24C RID: 41548 RVA: 0x0041AAE8 File Offset: 0x00418CE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool EvaluateIsValid()
		{
			string controlValidationValue = base.GetControlValidationValue(base.ControlToValidate);
			int indexOfIllegalChar = this.GetIndexOfIllegalChar(controlValidationValue);
			if (indexOfIllegalChar >= 0)
			{
				base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("UrlContainsIllegalChar", new object[]
				{
					this.MessagePrefix,
					controlValidationValue[indexOfIllegalChar]
				}));
				return false;
			}
			if (UrlValidator.UrlContainsIllegalSubstring(controlValidationValue))
			{
				base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("UrlContainsIllegalSubstring", new object[] { this.MessagePrefix }));
				return false;
			}
			return true;
		}

		// Token: 0x0600A24D RID: 41549 RVA: 0x0041AB78 File Offset: 0x00418D78
		private static bool UrlContainsIllegalSubstring(string strWebName)
		{
			return strWebName.IndexOf("//") >= 0 || strWebName.IndexOf("/.") >= 0 || strWebName.IndexOf("./") >= 0 || strWebName.StartsWith(".") || strWebName.EndsWith(".");
		}

		// Token: 0x04005D3B RID: 23867
		private const string MESSAGE_PREFIX = "MessagePrefix";
	}
}
