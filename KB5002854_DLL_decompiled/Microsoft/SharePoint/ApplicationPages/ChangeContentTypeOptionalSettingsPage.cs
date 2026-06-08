using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ChangeContentTypeOptionalSettingsPage : ContentTypePageBase
{
	protected TextBox tbxDocTemplate;

	protected Literal litDocTemplate;

	protected RadioButton rdo_urlDoc;

	protected RadioButton rdo_uploadDoc;

	protected Button btnOK;

	protected TextBox urlDoc;

	protected EditDocumentLink linkDoc;

	protected RadioButton RadReadOnlyYes;

	protected RadioButton RadReadOnlyNo;

	protected InputFormSection PushDownSection;

	protected RadioButton RadPushDownYes;

	protected InputFormSection DocumentSection;

	protected override void OnLoad(EventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		base.OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		btnOK.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
		TrackVersion();
		if (base.CurrentList != null)
		{
			((Control)(object)PushDownSection).Visible = false;
			flag = base.CurrentList.DoesUserHavePermissionsForUI((SPBasePermissions)68719476736L);
		}
		else
		{
			flag = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)68719476736L);
		}
		SPContentTypeId id = base.ContentType.Id;
		if (((SPContentTypeId)(ref id)).IsFile)
		{
			((Control)(object)DocumentSection).Visible = true;
			urlDoc.Text = base.ContentType.DocumentTemplate;
			if (base.ContentType.DocumentTemplate != null && base.ContentType.DocumentTemplate.Length > 0 && flag)
			{
				if (SPContentType.LinkedDocTempUrl(base.ContentType.DocumentTemplateUrl))
				{
					string text = base.ContentType.DocumentTemplateUrl;
					if (text.StartsWith("/"))
					{
						text = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(text);
					}
					linkDoc.DocumentUrl = text;
				}
				else
				{
					linkDoc.DocumentUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + base.ContentType.DocumentTemplateUrl;
				}
				SPContentTypeId id2 = base.ContentType.Id;
				if (((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.XMLDocument))
				{
					linkDoc.IsXmlForm = true;
				}
			}
		}
		else
		{
			((Control)(object)DocumentSection).Visible = false;
		}
		if (base.ContentType.ReadOnly)
		{
			RadReadOnlyYes.Checked = true;
		}
		else
		{
			RadReadOnlyNo.Checked = true;
		}
	}

	protected void OnSubmit(object o, EventArgs e)
	{
		UpdateContentType();
	}

	private void RedirectToPreviousPage()
	{
		SPUtility.Redirect("ManageContentType.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, base.UrlFragment);
	}

	private void UpdateContentType()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		if (!base.HasSameVersion)
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		bool flag = false;
		SPContentTypeId id = base.ContentType.Id;
		if (((SPContentTypeId)(ref id)).IsFile)
		{
			if (rdo_uploadDoc.Checked)
			{
				HttpFileCollection files = ((Page)(object)this).Request.Files;
				HttpPostedFile httpPostedFile = files[0];
				if (httpPostedFile.FileName.Length > 0 && httpPostedFile.ContentLength > 0)
				{
					string fileName = httpPostedFile.FileName;
					fileName = fileName.Substring(fileName.LastIndexOf('\\') + 1);
					if (!SPUtility.IsContentTypeTemplateValid(base.ContentType.Web.Site.WebApplication.WebFileExtensions, fileName))
					{
						ULS.SendTraceTag(504231116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Unsafe template file '{0}' rejected for content type '{1}'. Upload blocked due to blocked file extension.", new object[2]
						{
							fileName,
							base.ContentType.Name
						});
						throw new SPException(SPResource.GetString("UnsafeTemplateAttached", new object[0]));
					}
					SPFolder resourceFolder = base.ContentType.ResourceFolder;
					resourceFolder.Files.Add(fileName, httpPostedFile.InputStream, true);
					base.ContentType.DocumentTemplate = fileName;
					flag = true;
				}
				else
				{
					base.ContentType.DocumentTemplate = "";
					flag = true;
				}
			}
			else
			{
				string text = urlDoc.Text;
				if (!string.Equals(text, base.ContentType.DocumentTemplate, StringComparison.OrdinalIgnoreCase))
				{
					if (!SPUtility.IsContentTypeTemplateValid(base.ContentType.Web.Site.WebApplication.WebFileExtensions, text))
					{
						ULS.SendTraceTag(503589021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Unsafe template URL '{0}' rejected for content type '{1}'. Update blocked due to blocked file extension.", new object[2]
						{
							text,
							base.ContentType.Name
						});
						throw new SPException(SPResource.GetString("UnsafeTemplateAttached", new object[0]));
					}
					base.ContentType.DocumentTemplate = text;
					flag = true;
				}
			}
		}
		if (base.ContentType.ReadOnly != RadReadOnlyYes.Checked)
		{
			base.ContentType.ReadOnly = RadReadOnlyYes.Checked;
			flag = true;
		}
		SPLongOperation val = null;
		try
		{
			if (flag)
			{
				if (base.CurrentList != null)
				{
					base.ContentType.Update();
				}
				else
				{
					bool flag2 = RadPushDownYes.Checked;
					if (!flag2)
					{
						base.ContentType.Update(flag2);
					}
					else
					{
						val = new SPLongOperation((Page)(object)this);
						val.Begin();
						base.ContentType.Update(flag2);
						val.End("ManageContentType.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, base.UrlFragment);
					}
				}
			}
			if (val == null)
			{
				RedirectToPreviousPage();
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}
}
