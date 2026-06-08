using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001401 RID: 5121
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldAttachments : SPField
	{
		// Token: 0x0600CD32 RID: 52530 RVA: 0x005204DB File Offset: 0x0051E6DB
		internal SPFieldAttachments(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E27 RID: 15911
		// (get) Token: 0x0600CD33 RID: 52531 RVA: 0x005204E5 File Offset: 0x0051E6E5
		public override Type FieldValueType
		{
			get
			{
				return typeof(bool);
			}
		}

		// Token: 0x17003E28 RID: 15912
		// (get) Token: 0x0600CD34 RID: 52532 RVA: 0x005204F1 File Offset: 0x0051E6F1
		public override object PreviewValueTyped
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E29 RID: 15913
		// (get) Token: 0x0600CD35 RID: 52533 RVA: 0x005204FC File Offset: 0x0051E6FC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new AttachmentsField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E2A RID: 15914
		// (get) Token: 0x0600CD36 RID: 52534 RVA: 0x0052051C File Offset: 0x0051E71C
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileAttachmentsField();
			}
		}

		// Token: 0x17003E2B RID: 15915
		// (get) Token: 0x0600CD37 RID: 52535 RVA: 0x00520523 File Offset: 0x0051E723
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileAttachmentsField();
			}
		}

		// Token: 0x0600CD38 RID: 52536 RVA: 0x0052052C File Offset: 0x0051E72C
		protected internal override bool HasValue(object value)
		{
			bool flag = false;
			if (value != DBNull.Value && value != null && value is bool && (bool)value)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x17003E2C RID: 15916
		// (get) Token: 0x0600CD39 RID: 52537 RVA: 0x00520559 File Offset: 0x0051E759
		internal override bool ShowInVersionHistoryDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CD3A RID: 52538 RVA: 0x0052055C File Offset: 0x0051E75C
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return ((bool)value).ToString();
		}

		// Token: 0x0600CD3B RID: 52539 RVA: 0x00520580 File Offset: 0x0051E780
		internal override int Compare(string lhs, string rhs, params object[] argsRest)
		{
			int num;
			if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
			{
				if (!string.IsNullOrEmpty(lhs))
				{
					num = 1;
				}
				else if (!string.IsNullOrEmpty(rhs))
				{
					num = -1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				bool flag = (bool)this.GetFieldValue(lhs);
				bool flag2 = (bool)this.GetFieldValue(rhs);
				num = flag.CompareTo(flag2);
			}
			return num;
		}

		// Token: 0x0600CD3C RID: 52540 RVA: 0x005205DF File Offset: 0x0051E7DF
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x17003E2D RID: 15917
		// (get) Token: 0x0600CD3D RID: 52541 RVA: 0x005205FC File Offset: 0x0051E7FC
		// (set) Token: 0x0600CD3E RID: 52542 RVA: 0x0052063C File Offset: 0x0051E83C
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldAttachments))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x0600CD3F RID: 52543 RVA: 0x00520648 File Offset: 0x0051E848
		[SuppressPoundPercentUnsafeRef(new string[] { "8570b726-b891-40d8-a7fd-212f246dcad9" })]
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			object obj = item[base.InternalName];
			if (mode == SPControlMode.New || obj == null || !(bool)obj)
			{
				return string.Empty;
			}
			SPListItem splistItem = item as SPListItem;
			if (splistItem == null)
			{
				return string.Empty;
			}
			SPAttachmentCollection attachments = splistItem.Attachments;
			if (attachments.Count == 0)
			{
				return string.Empty;
			}
			SPWeb parentWeb = base.ParentList.ParentWeb;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			for (int i = 0; i < attachments.Count; i++)
			{
				SPAttachment attachmentByIndex = attachments.GetAttachmentByIndex(i);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				SPResourcePath fileName = attachmentByIndex.FileName;
				string text = SPUtility.HtmlTransProgIdFromFileName(SPResourcePath.GetDecodedUrlOrDefault(fileName));
				dictionary2["FileName"] = SPResourcePath.GetDecodedUrlOrDefault(fileName);
				dictionary2["FileTypeProgId"] = text;
				dictionary2["AttachmentId"] = attachmentByIndex.ROWID.ToString("B");
				string text2;
				parentWeb.Request.GetServerFileRedirect(parentWeb.Site.CompatibilityLevel, text, SPResourcePath.Concat(attachments.ServerRelativePathPrefix, fileName).DecodedUrl, parentWeb.Url, true, -1, parentWeb.Site.WebApplication.UseClaimsAuthentication, Guid.Empty, out text2);
				dictionary2["RedirectUrl"] = text2;
				list.Add(dictionary2);
			}
			dictionary["Attachments"] = list;
			dictionary["UrlPrefix"] = attachments.UrlPrefix;
			return dictionary;
		}
	}
}
