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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldFile : SPField
{
	private static Guid s_guidUseSPResourcePath = new Guid("{C5DED5B7-FA89-46BF-A83D-DBD5F9AB05E1}");

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new FileField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileFileField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileFileField();

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldFile))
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

	internal SPFieldFile(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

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
			throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField"));
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!(SPKillSwitch.IsActivated(s_guidUseSPResourcePath, "12/31/2016", "ValidateAndParseValueKillSwitch") ? SPUrlUtility.IsLegalFileName(text) : SPUrlUtility.IsLegalFileName(item.Web, text)))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidFileOrFolderName", text));
			}
			if (SPUtility.EndsWithAspNetSuffix(text))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoAspNetSuffix", text));
			}
		}
		return value;
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		SPListItem sPListItem = item as SPListItem;
		if (item != null && sPListItem != null)
		{
			switch (mode)
			{
			case SPControlMode.Invalid:
			case SPControlMode.New:
				break;
			case SPControlMode.Edit:
			{
				object obj = item[base.InternalName];
				if (obj != null)
				{
					return obj;
				}
				return string.Empty;
			}
			case SPControlMode.Display:
			{
				SPFileSystemObjectType fileSystemObjectType = sPListItem.FileSystemObjectType;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				switch (fileSystemObjectType)
				{
				case SPFileSystemObjectType.File:
					dictionary["serverurl_progid"] = GetServerUrlProgId(sPListItem);
					dictionary["File_x0020_Type_progid"] = GetFileTypeProgId(sPListItem);
					dictionary["BaseName"] = sPListItem.GetValue(base.InternalName, bThrowException: false);
					dictionary["FileUrl"] = SPEncode.UrlEncodeAsUrl(sPListItem.GetValue("ServerUrl", bThrowException: false) as string);
					break;
				case SPFileSystemObjectType.Folder:
					dictionary["FolderName"] = sPListItem.GetValue(base.InternalName, bThrowException: false);
					dictionary["FolderUrl"] = SPEncode.UrlEncodeAsUrl(sPListItem.GetValue("ServerUrl", bThrowException: false) as string);
					break;
				}
				return dictionary;
			}
			default:
				return string.Empty;
			}
		}
		return string.Empty;
	}

	private string GetServerUrlProgId(SPListItem listItem)
	{
		string text = listItem.GetValue("FileRef", bThrowException: false) as string;
		int num = ((text == null) ? (-1) : SPUtility.StsBinaryCompareIndexOf(text, ";#"));
		if (num > 0)
		{
			text = text.Substring(num + 2);
		}
		if (!string.IsNullOrEmpty(text) && text[0] != '/')
		{
			text = "/" + text;
		}
		string strProgId = listItem.GetValue("HTML_x0020_File_x0020_Type", bThrowException: false) as string;
		return SPUtility.MapToServerFileRedirect(base.Fields.Web, text, strProgId, listItem.UniqueId, bForHtmlRender: true, -1);
	}

	private string GetFileTypeProgId(SPListItem listItem)
	{
		string text = listItem.GetValue("File_x0020_Type", bThrowException: false) as string;
		if (!string.IsNullOrEmpty(text))
		{
			return SPUtility.HtmlTransProgID(text);
		}
		return "FALSE";
	}
}
