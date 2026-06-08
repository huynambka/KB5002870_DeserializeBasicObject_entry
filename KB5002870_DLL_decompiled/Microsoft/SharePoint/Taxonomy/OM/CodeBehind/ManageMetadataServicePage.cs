using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageMetadataServicePage : GlobalAdminPageBase
{
	protected TextBox nameTextBox;

	protected ContentDatabaseSection databaseSection;

	protected TextBox hubUrlTextBox;

	protected CheckBox reportErrorCheckBox;

	protected CheckBox associationCheckBox;

	protected InputFormSection contentTypeSyncAndProxySection;

	protected IisWebServiceApplicationPoolSection applicationPoolSection;

	protected EncodedLiteral hubUrlReadonlyLiteral;

	protected DelegateValidationControl metadataAppValidation;

	protected DelegateValidationControl nameValidation;

	protected override bool AccessibleByDelegatedAdminGroup => false;

	private Guid ApplicationId
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			Guid result = Guid.Empty;
			if (SPRequestParameterUtility.IsNotNull(((Page)this).Request))
			{
				try
				{
					result = SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "appid");
				}
				catch (FormatException)
				{
					throw new SPException(Resources.GetString("ErrorInvalidApplicationIdQueryString"));
				}
			}
			return result;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Page)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
			return;
		}
		metadataAppValidation.ValidationCallback = MetadataApplicationValidationCallback;
		nameValidation.ValidationCallback = NameValidationCallback;
	}

	protected void LoadValues()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		databaseSection.Description = "";
		databaseSection.FailoverServerDescription = "";
		Guid applicationId = ApplicationId;
		if (applicationId == Guid.Empty)
		{
			InitializeForCreate();
			return;
		}
		MetadataWebServiceApplication applicationById = MetadataWebServiceApplication.GetApplicationById(applicationId);
		if ((SPPersistedObject)(object)applicationById != (SPPersistedObject)null)
		{
			InitializeForEdit(applicationById);
			return;
		}
		throw new SPException(Resources.GetString("ErrorInvalidApplicationIdQueryString"));
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.ValidateFormDigest();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = string.Empty;
		if (hubUrlTextBox.Enabled && !string.IsNullOrEmpty(hubUrlTextBox.Text))
		{
			text = hubUrlTextBox.Text.Trim();
		}
		try
		{
			Guid applicationId = ApplicationId;
			SPIisWebServiceApplicationPool val = null;
			try
			{
				val = applicationPoolSection.GetOrCreateApplicationPool();
			}
			catch (SPDuplicateObjectException)
			{
				metadataAppValidation.IsValid = false;
				metadataAppValidation.ErrorMessage = Resources.GetString("ErrorDuplicateApplicationPool");
				return;
			}
			if (applicationId != Guid.Empty)
			{
				MetadataWebServiceApplication applicationById = MetadataWebServiceApplication.GetApplicationById(applicationId);
				if (!((SPPersistedObject)(object)applicationById != (SPPersistedObject)null))
				{
					throw new SPException(Resources.GetString("ErrorInvalidApplicationIdQueryString"));
				}
				PartitionSettings partitionSettings = null;
				try
				{
					partitionSettings = applicationById.DatabaseMapper.GetServiceApplicationPartitionSettings();
				}
				catch (TermStoreOperationException)
				{
					partitionSettings = null;
				}
				applicationById.Update(nameTextBox.Text, databaseSection.DatabaseName, databaseSection.DatabaseServer, doSetAuthenticationMode: true, databaseSection.DatabaseUserName, databaseSection.DatabasePassword, doSetFailoverServer: true, databaseSection.FailoverDatabaseServer, val, unpublishAllPackages: false, text, reportErrorCheckBox.Enabled, reportErrorCheckBox.Checked, partitionSettings?.cacheCheckIntervalInSeconds ?? PartitionSettings.DefaultCacheCheckInterval, partitionSettings?.maxChannelCacheSize ?? PartitionSettings.DefaultCacheChannelSize);
			}
			else
			{
				MetadataWebServiceApplication.Create(nameTextBox.Text, databaseSection.DatabaseName, databaseSection.DatabaseServer, databaseSection.DatabaseUserName, databaseSection.DatabasePassword, databaseSection.FailoverDatabaseServer, val, text, reportErrorCheckBox.Checked, associationCheckBox.Checked, isPartitioned: false, PartitionSettings.DefaultCacheCheckInterval, PartitionSettings.DefaultCacheChannelSize, forceProxyCreation: true);
			}
		}
		catch (InvalidOperationException ex3)
		{
			metadataAppValidation.IsValid = false;
			metadataAppValidation.ErrorMessage = ex3.Message;
			ULS.SendTraceTag(1630823525u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "InvalidOperationException while attempting to create service {0}: Message {1}, callstack {2}", nameTextBox.Text, ex3.Message, ex3.StackTrace);
			return;
		}
		bool flag = true;
		if (!string.IsNullOrEmpty(text))
		{
			flag = TaxonomyDatabaseMapper.ProvisionContentTypeSyndicationHub(new Uri(text));
		}
		CommitPopup((Page)(object)this, !flag, Resources.GetString("ErrorFailedToProvisionHub"));
	}

	private static void CommitPopup(Page page, bool showWarning, string warningMessage)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		page.Response.Clear();
		page.Response.Write("<script type=\"text/javascript\">");
		if (showWarning && !string.IsNullOrEmpty(warningMessage))
		{
			page.Response.Write("window.alert(\"");
			page.Response.Write(SPHttpUtility.HtmlEncode(warningMessage));
			page.Response.Write("\");");
		}
		if (SPContext.Current != null && SPContext.Current.IsPopUI)
		{
			page.Response.Write("window.frameElement.commitPopup();");
		}
		else
		{
			page.Response.Write("window.close();");
		}
		page.Response.Write("</script>");
		page.Response.End();
	}

	internal static void CommitPopup(Page page)
	{
		CommitPopup(page, showWarning: false, null);
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		CloseOrRedirect();
	}

	protected void ValidateHubUrl(object source, ServerValidateEventArgs args)
	{
		CommonUtilities.ConfirmNotNull(source, "source");
		CommonUtilities.ConfirmNotNull(args, "args");
		CustomValidator customValidator = (CustomValidator)source;
		TextBox textBox = (TextBox)customValidator.FindControl(customValidator.ControlToValidate);
		bool isValid = true;
		if (textBox.Enabled)
		{
			isValid = CommonValidator.IsValidHubUrl(textBox.Text);
		}
		args.IsValid = isValid;
	}

	private void CloseOrRedirect()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ReturnSelectionPage");
		if (!string.IsNullOrEmpty(value))
		{
			SPUtility.Redirect(value, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(Page), "CloseWindow", "window.close();");
	}

	private void InitializeForCreate()
	{
		reportErrorCheckBox.Checked = true;
		associationCheckBox.Checked = true;
		InitializeHubUrlControls(null);
	}

	private void InitializeForEdit(MetadataWebServiceApplication metadataApp)
	{
		associationCheckBox.Visible = false;
		if (metadataApp.IsPartitioned)
		{
			((Control)(object)contentTypeSyncAndProxySection).Visible = false;
		}
		nameTextBox.Text = ((SPPersistedObject)metadataApp).Name;
		databaseSection.DatabaseName = metadataApp.DatabaseName;
		databaseSection.DatabaseServer = metadataApp.DatabaseServer;
		if (metadataApp.UseWindowsAuthentication)
		{
			databaseSection.UseWindowsAuthentication = true;
		}
		else
		{
			databaseSection.UseWindowsAuthentication = false;
			databaseSection.DatabaseUserName = metadataApp.SqlAuthenticationUserName;
		}
		databaseSection.FailoverDatabaseServer = metadataApp.FailoverServer;
		Uri hubUri = null;
		bool flag = false;
		try
		{
			hubUri = metadataApp.DatabaseMapper.GetContentTypeSyndicationHubLocal(SPServiceApplicationUtilities.DefaultPartitionId);
		}
		catch (TermStoreOperationException)
		{
			flag = true;
		}
		if (!flag)
		{
			InitializeHubUrlControls(hubUri);
		}
		else
		{
			hubUrlTextBox.Enabled = false;
			hubUrlTextBox.Visible = true;
			((Control)(object)hubUrlReadonlyLiteral).Visible = false;
		}
		if ((SPPersistedObject)(object)((SPIisWebServiceApplication)metadataApp).ApplicationPool != (SPPersistedObject)null)
		{
			applicationPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)metadataApp).ApplicationPool);
		}
		if (!flag)
		{
			reportErrorCheckBox.Checked = metadataApp.DatabaseMapper.GetIsSyndicationErrorReportEnabledLocal(SPServiceApplicationUtilities.DefaultPartitionId);
		}
		else
		{
			reportErrorCheckBox.Enabled = false;
		}
	}

	private void InitializeHubUrlControls(Uri hubUri)
	{
		if (hubUri != null)
		{
			hubUrlTextBox.Enabled = false;
			hubUrlTextBox.Visible = false;
			((Control)(object)hubUrlReadonlyLiteral).Visible = true;
			((Literal)(object)hubUrlReadonlyLiteral).Text = SPHttpUtility.HtmlEncode(hubUri.ToString());
		}
		else
		{
			hubUrlTextBox.Enabled = true;
			hubUrlTextBox.Visible = true;
			((Control)(object)hubUrlReadonlyLiteral).Visible = false;
		}
	}

	private void MetadataApplicationValidationCallback(DelegateValidationControl validationControl)
	{
		string errorMessage = "";
		bool flag = true;
		Guid applicationId = ApplicationId;
		if (applicationId != Guid.Empty)
		{
			MetadataWebServiceApplication applicationById = MetadataWebServiceApplication.GetApplicationById(applicationId);
			if ((SPPersistedObject)(object)applicationById != (SPPersistedObject)null && databaseSection.DatabaseName.Equals(applicationById.DatabaseName, StringComparison.OrdinalIgnoreCase) && databaseSection.DatabaseServer.Equals(applicationById.DatabaseServer, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
		}
		bool flag2 = true;
		if (flag)
		{
			flag2 = MetadataWebServiceDatabase.IsDatabaseValid(databaseSection.DatabaseName, databaseSection.DatabaseServer, out errorMessage);
		}
		validationControl.IsValid = flag2;
		if (!flag2)
		{
			validationControl.ErrorMessage = errorMessage;
		}
	}

	private void NameValidationCallback(DelegateValidationControl validationControl)
	{
		string errorMessage = "";
		bool flag = true;
		Guid applicationId = ApplicationId;
		if (applicationId != Guid.Empty)
		{
			MetadataWebServiceApplication applicationById = MetadataWebServiceApplication.GetApplicationById(applicationId);
			if ((SPPersistedObject)(object)applicationById != (SPPersistedObject)null && nameTextBox.Text.Equals(((SPPersistedObject)applicationById).Name, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
		}
		bool flag2 = true;
		if (flag)
		{
			flag2 = MetadataWebServiceApplication.IsNameValid(nameTextBox.Text, out errorMessage);
		}
		validationControl.IsValid = flag2;
		if (!flag2)
		{
			validationControl.ErrorMessage = errorMessage;
		}
	}
}
