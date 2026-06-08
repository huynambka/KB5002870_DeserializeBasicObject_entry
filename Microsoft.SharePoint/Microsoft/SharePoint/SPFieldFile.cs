using System;
using System.Collections.Generic;
using System.Globalization;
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
	// Token: 0x02001402 RID: 5122
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldFile : SPField
	{
		// Token: 0x0600CD40 RID: 52544 RVA: 0x005207C9 File Offset: 0x0051E9C9
		internal SPFieldFile(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E2E RID: 15918
		// (get) Token: 0x0600CD41 RID: 52545 RVA: 0x005207D4 File Offset: 0x0051E9D4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new FileField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E2F RID: 15919
		// (get) Token: 0x0600CD42 RID: 52546 RVA: 0x005207F4 File Offset: 0x0051E9F4
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileFileField();
			}
		}

		// Token: 0x0600CD43 RID: 52547 RVA: 0x005207FC File Offset: 0x0051E9FC
		[SuppressPoundPercentUnsafeRef(new string[] { "69cce4ed-c814-4931-9822-7d76845ac0df" })]
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			string text = value;
			if (item.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				int num = (string.IsNullOrEmpty(value) ? (-1) : value.LastIndexOf('.'));
				text = ((num != -1) ? value.Substring(0, num) : value);
			}
			if (base.Required && string.IsNullOrEmpty(text))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
			}
			if (!string.IsNullOrEmpty(text))
			{
				bool flag;
				if (!SPKillSwitch.IsActivated(SPFieldFile.s_guidUseSPResourcePath, "12/31/2016", "ValidateAndParseValueKillSwitch"))
				{
					flag = SPUrlUtility.IsLegalFileName(item.Web, text);
				}
				else
				{
					flag = SPUrlUtility.IsLegalFileName(text);
				}
				if (!flag)
				{
					throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidFileOrFolderName", new object[] { text }));
				}
				if (SPUtility.EndsWithAspNetSuffix(text))
				{
					throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoAspNetSuffix", new object[] { text }));
				}
			}
			return value;
		}

		// Token: 0x17003E30 RID: 15920
		// (get) Token: 0x0600CD44 RID: 52548 RVA: 0x005208F5 File Offset: 0x0051EAF5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileFileField();
			}
		}

		// Token: 0x17003E31 RID: 15921
		// (get) Token: 0x0600CD45 RID: 52549 RVA: 0x005208FC File Offset: 0x0051EAFC
		// (set) Token: 0x0600CD46 RID: 52550 RVA: 0x0052093C File Offset: 0x0051EB3C
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldFile))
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

		// Token: 0x0600CD47 RID: 52551 RVA: 0x00520948 File Offset: 0x0051EB48
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			SPListItem splistItem = item as SPListItem;
			if (item == null || splistItem == null || mode == SPControlMode.Invalid || mode == SPControlMode.New)
			{
				return string.Empty;
			}
			if (mode == SPControlMode.Edit)
			{
				object obj = item[base.InternalName];
				if (obj != null)
				{
					return obj;
				}
				return string.Empty;
			}
			else
			{
				if (mode == SPControlMode.Display)
				{
					SPFileSystemObjectType fileSystemObjectType = splistItem.FileSystemObjectType;
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					if (fileSystemObjectType == SPFileSystemObjectType.File)
					{
						dictionary["serverurl_progid"] = this.GetServerUrlProgId(splistItem);
						dictionary["File_x0020_Type_progid"] = this.GetFileTypeProgId(splistItem);
						dictionary["BaseName"] = splistItem.GetValue(base.InternalName, false);
						dictionary["FileUrl"] = SPEncode.UrlEncodeAsUrl(splistItem.GetValue("ServerUrl", false) as string);
					}
					else if (fileSystemObjectType == SPFileSystemObjectType.Folder)
					{
						dictionary["FolderName"] = splistItem.GetValue(base.InternalName, false);
						dictionary["FolderUrl"] = SPEncode.UrlEncodeAsUrl(splistItem.GetValue("ServerUrl", false) as string);
					}
					return dictionary;
				}
				return string.Empty;
			}
		}

		// Token: 0x0600CD48 RID: 52552 RVA: 0x00520A48 File Offset: 0x0051EC48
		private string GetServerUrlProgId(SPListItem listItem)
		{
			string text = listItem.GetValue("FileRef", false) as string;
			int num = ((text == null) ? (-1) : SPUtility.StsBinaryCompareIndexOf(text, ";#"));
			if (num > 0)
			{
				text = text.Substring(num + 2);
			}
			if (!string.IsNullOrEmpty(text) && text[0] != '/')
			{
				text = "/" + text;
			}
			string text2 = listItem.GetValue("HTML_x0020_File_x0020_Type", false) as string;
			return SPUtility.MapToServerFileRedirect(base.Fields.Web, text, text2, new Guid?(listItem.UniqueId), true, -1);
		}

		// Token: 0x0600CD49 RID: 52553 RVA: 0x00520AD8 File Offset: 0x0051ECD8
		private string GetFileTypeProgId(SPListItem listItem)
		{
			string text = listItem.GetValue("File_x0020_Type", false) as string;
			if (!string.IsNullOrEmpty(text))
			{
				return SPUtility.HtmlTransProgID(text);
			}
			return "FALSE";
		}

		// Token: 0x040083A4 RID: 33700
		private static Guid s_guidUseSPResourcePath = new Guid("{C5DED5B7-FA89-46BF-A83D-DBD5F9AB05E1}");
	}
}
