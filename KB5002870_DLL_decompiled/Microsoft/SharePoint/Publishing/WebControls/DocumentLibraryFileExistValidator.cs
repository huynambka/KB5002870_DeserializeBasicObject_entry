using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocumentLibraryFileExistValidator : BaseValidator
{
	private SPDocumentLibrary documentLibrary;

	private string appendFileExtension = string.Empty;

	private string folderUrlPart = string.Empty;

	private bool validIfExist = true;

	private bool fireIfSecondary = true;

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("true")]
	public bool ValidIfExists
	{
		get
		{
			return validIfExist;
		}
		set
		{
			validIfExist = value;
		}
	}

	public SPDocumentLibrary DocumentLibrary
	{
		get
		{
			return documentLibrary;
		}
		set
		{
			documentLibrary = value;
		}
	}

	public string AppendFileExtension
	{
		get
		{
			return appendFileExtension;
		}
		set
		{
			appendFileExtension = value;
		}
	}

	public string FolderUrlPart
	{
		get
		{
			return folderUrlPart;
		}
		set
		{
			folderUrlPart = value;
		}
	}

	public bool FireIfSecondary
	{
		get
		{
			return fireIfSecondary;
		}
		set
		{
			fireIfSecondary = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		DataBind();
		if (!FireIfSecondary && !Page.IsValid)
		{
			return true;
		}
		string controlValidationValue = GetControlValidationValue(base.ControlToValidate);
		if (controlValidationValue == null)
		{
			return true;
		}
		bool flag = false;
		string text = SPHttpUtility.HtmlEncode(controlValidationValue);
		if (!string.IsNullOrEmpty(AppendFileExtension) && !controlValidationValue.EndsWith(AppendFileExtension, StringComparison.OrdinalIgnoreCase))
		{
			text += SPHttpUtility.HtmlEncode(AppendFileExtension);
		}
		if (DocumentLibrary != null)
		{
			text = CommonUtilities.ConcatUrls(FolderUrlPart, text);
			text = CommonUtilities.ConcatUrls(((SPList)DocumentLibrary).RootFolder.Url, text);
			text = CommonUtilities.ConcatUrls(((SPList)DocumentLibrary).ParentWeb.Url, text);
		}
		try
		{
			SPSite val = new SPSite(text);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					SPFile file = val2.GetFile(text);
					flag = file.Exists;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UriFormatException)
		{
			flag = false;
		}
		if (validIfExist)
		{
			return flag;
		}
		return !flag;
	}
}
