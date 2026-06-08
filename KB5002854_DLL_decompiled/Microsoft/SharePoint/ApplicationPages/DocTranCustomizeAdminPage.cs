using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DocTranCustomizeAdminPage : GlobalAdminPageBase
{
	protected InputFormCheckBox DocTranUI;

	protected Label LblConverterName;

	protected Label LblConvertFrom;

	protected Label LblConvertTo;

	protected InputFormTextBox TxtConverterTimeout;

	protected InputFormTextBox TxtConverterMaxRetries;

	protected InputFormTextBox TxtConverterMaxFileSize;

	protected Label LblConverterUIPage;

	protected Label LblConverterSpecificSettingsUI;

	protected Label LblConverterSettingsForContentTypePage;

	protected InputFormControl IFCConverterUIPage;

	protected InputFormControl IFCConverterSpecificSettingsUI;

	protected InputFormControl IFCConverterSettingsForContentTypePage;

	protected LinksTable DocTransLinks;

	private Guid m_transformerId;

	private bool m_fGotTransformerId;

	private SPWebApplication m_webApplication;

	private string m_strPageToRedirect;

	public override string PageToRedirectOnCancel
	{
		get
		{
			if (m_strPageToRedirect == null)
			{
				m_strPageToRedirect = "DocTransAdmin.aspx";
				if (base.Request.Params["WebApplicationId"] != null)
				{
					m_strPageToRedirect = SPUtilityInternal.AppendQueryStringParameterToUrl(m_strPageToRedirect, "WebApplicationId", base.Request.Params["WebApplicationId"]);
				}
			}
			return m_strPageToRedirect;
		}
	}

	private SPWebApplication WebApplication
	{
		get
		{
			if ((SPPersistedObject)(object)m_webApplication == (SPPersistedObject)null)
			{
				try
				{
					Guid guid = new Guid(base.Request.Params["WebApplicationId"]);
					ref SPWebApplication webApplication = ref m_webApplication;
					SPPersistedObject obj = SPFarm.Local.GetObject(guid);
					webApplication = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
				}
				catch
				{
					m_webApplication = null;
				}
			}
			return m_webApplication;
		}
	}

	private Guid TransformerId
	{
		get
		{
			if (!m_fGotTransformerId)
			{
				try
				{
					m_transformerId = new Guid(base.Request.Params["TID"]);
				}
				catch
				{
					m_transformerId = Guid.Empty;
				}
				m_fGotTransformerId = true;
			}
			return m_transformerId;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		if ((SPPersistedObject)(object)WebApplication == (SPPersistedObject)null || TransformerId == Guid.Empty)
		{
			SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)1, Context);
		}
		if (!base.IsPostBack)
		{
			InitPropertyValues();
		}
	}

	private void SetLabel(Label lbl, InputFormControl ifc, string val)
	{
		if (string.IsNullOrEmpty(val))
		{
			((Control)(object)ifc).Visible = false;
			return;
		}
		((Control)(object)ifc).Visible = true;
		lbl.Text = val;
	}

	private void InitPropertyValues()
	{
		SPDocumentConverter converter = WebApplication.DocumentConverters.GetConverter(TransformerId);
		((CheckBox)(object)DocTranUI).Checked = converter.DisplayInUI;
		LblConverterName.Text = ((SPPersistedObject)converter).DisplayName;
		LblConvertFrom.Text = converter.ConvertFrom;
		LblConvertTo.Text = converter.ConvertTo;
		((TextBox)(object)TxtConverterTimeout).Text = converter.Timeout.ToString();
		((TextBox)(object)TxtConverterMaxRetries).Text = converter.Retries.ToString();
		if (converter.MaxFileSize != SPDocumentConverter.NoFileSizeLimit)
		{
			((TextBox)(object)TxtConverterMaxFileSize).Text = converter.MaxFileSize.ToString();
		}
		else
		{
			((TextBox)(object)TxtConverterMaxFileSize).Text = string.Empty;
		}
		SetLabel(LblConverterUIPage, IFCConverterUIPage, SPHttpUtility.NoEncode(converter.ConverterUIPage));
		SetLabel(LblConverterSpecificSettingsUI, IFCConverterSpecificSettingsUI, SPHttpUtility.NoEncode(converter.ConverterSpecificSettingsUI));
		SetLabel(LblConverterSettingsForContentTypePage, IFCConverterSettingsForContentTypePage, SPHttpUtility.NoEncode(converter.ConverterSettingsForContentType));
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		ValidateAndSetErrorStrings();
		if (base.IsValid)
		{
			SPDocumentConverter converter = WebApplication.DocumentConverters.GetConverter(TransformerId);
			converter.LanguageCulture = base.Web.LanguageCulture;
			converter.DisplayInUI = ((CheckBox)(object)DocTranUI).Checked;
			converter.Timeout = int.Parse(((TextBox)(object)TxtConverterTimeout).Text.Trim());
			converter.Retries = int.Parse(((TextBox)(object)TxtConverterMaxRetries).Text.Trim());
			string text = ((TextBox)(object)TxtConverterMaxFileSize).Text.Trim();
			if (text == string.Empty)
			{
				converter.MaxFileSize = SPDocumentConverter.NoFileSizeLimit;
			}
			else
			{
				converter.MaxFileSize = int.Parse(text);
			}
			((SPPersistedObject)converter).Update();
			SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)1, Context);
		}
	}

	private void ValidateAndSetErrorStrings()
	{
		ValidateConverterTimeout();
		ValidateConverterMaxRetries();
		ValidateConverterMaxFileSize();
	}

	protected void ValidateConverterTimeout()
	{
		string text = ((TextBox)(object)TxtConverterTimeout).Text.Trim();
		TxtConverterTimeout.IsValid = false;
		try
		{
			if (text == string.Empty)
			{
				TxtConverterTimeout.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformTimeoutMissing", new object[0]));
				return;
			}
			int iVal = 0;
			if (!FValidateAsInt(text, out iVal) || !SPDocumentConverter.ValidateTimeout(iVal))
			{
				TxtConverterTimeout.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidTimeoutLength", new object[2]
				{
					SPDocumentConverter.MinAllowedTimeout,
					SPDocumentConverter.MaxAllowedTimeout
				}));
				return;
			}
		}
		catch
		{
			TxtConverterTimeout.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidTimeoutLength", new object[2]
			{
				SPDocumentConverter.MinAllowedTimeout,
				SPDocumentConverter.MaxAllowedTimeout
			}));
			return;
		}
		TxtConverterTimeout.IsValid = true;
	}

	protected void ValidateConverterMaxRetries()
	{
		string text = ((TextBox)(object)TxtConverterMaxRetries).Text.Trim();
		TxtConverterMaxRetries.IsValid = false;
		try
		{
			if (text == string.Empty)
			{
				TxtConverterMaxRetries.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformRetriesMissing", new object[0]));
				return;
			}
			int iVal = 0;
			if (!FValidateAsInt(text, out iVal) || !SPDocumentConverter.ValidateRetries(iVal))
			{
				TxtConverterMaxRetries.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidRetryCount", new object[2]
				{
					SPDocumentConverter.MinAllowedRetries,
					SPDocumentConverter.MaxAllowedRetries
				}));
				return;
			}
		}
		catch
		{
			TxtConverterMaxRetries.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidRetryCount", new object[2]
			{
				SPDocumentConverter.MinAllowedRetries,
				SPDocumentConverter.MaxAllowedRetries
			}));
			return;
		}
		TxtConverterMaxRetries.IsValid = true;
	}

	protected void ValidateConverterMaxFileSize()
	{
		string text = ((TextBox)(object)TxtConverterMaxFileSize).Text.Trim();
		TxtConverterMaxFileSize.IsValid = false;
		try
		{
			if (text != string.Empty)
			{
				int iVal = 0;
				if (!FValidateAsInt(text, out iVal) || !SPDocumentConverter.ValidateFileSize(iVal))
				{
					TxtConverterMaxFileSize.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidFileSize", new object[2]
					{
						SPDocumentConverter.MinAllowedFileSize,
						SPDocumentConverter.MaxAllowedFileSize
					}));
					return;
				}
			}
		}
		catch
		{
			TxtConverterMaxFileSize.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidFileSize", new object[2]
			{
				SPDocumentConverter.MinAllowedFileSize,
				SPDocumentConverter.MaxAllowedFileSize
			}));
			return;
		}
		TxtConverterMaxFileSize.IsValid = true;
	}

	private bool FValidateAsInt(string strVal, out int iVal)
	{
		iVal = -1;
		try
		{
			iVal = int.Parse(strVal);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}
}
