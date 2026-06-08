using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddModifyTemplatePage : PJWebPage
{
	internal class AddModifyTemplatePageCallBack : PJServerCallBack
	{
		private SecurityTemplatesDataSet _template;

		private bool _create;

		protected override void ProcessRequest()
		{
			base.Error = 0;
			base.Message = "Success";
			PJContext.Current.TryPSITag(1622434u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				ExtractFormValues();
				if (_create)
				{
					psi.SecurityWebService.CreateTemplates(_template);
				}
				else
				{
					psi.SecurityWebService.SetTemplates(_template);
				}
			}, delegate(PSI psi, PSClientError err)
			{
				PSErrorInfo[] allErrors = err.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					AppendErrorList(((int)allErrors[i].ErrId).ToString(CultureInfo.InvariantCulture));
					if (allErrors[i].ErrId == PSErrorID.GeneralSecurityAccessDenied)
					{
						break;
					}
				}
			}, () => false);
		}

		private void ExtractFormValues()
		{
			try
			{
				string inputAsString = GetInputAsString("idTemplateXml");
				string inputAsString2 = GetInputAsString("idPermissionsXml");
				string inputAsString3 = GetInputAsString("idGlobalPermissionsXml");
				string inputAsString4 = GetInputAsString("idCreate");
				_template = new SecurityTemplatesDataSet();
				using (StringReader reader = new StringReader(inputAsString))
				{
					_template.SecurityTemplates.ReadXml(reader);
				}
				using (StringReader reader2 = new StringReader(inputAsString2))
				{
					_template.CategoryPermissions.ReadXml(reader2);
				}
				using (StringReader reader3 = new StringReader(inputAsString3))
				{
					_template.GlobalPermissions.ReadXml(reader3);
				}
				_create = inputAsString4 == true.ToString();
				if (!_create)
				{
					_template.SecurityTemplates.Rows[0].AcceptChanges();
					_template.SecurityTemplates.Rows[0].SetModified();
					return;
				}
				for (int i = 0; i < _template.Tables.Count; i++)
				{
					for (int j = 0; j < _template.Tables[i].Rows.Count; j++)
					{
						_template.Tables[i].Rows[j].AcceptChanges();
						_template.Tables[i].Rows[j].SetAdded();
					}
				}
			}
			catch (Exception ex)
			{
				throw new ArgumentException(ex.Message + "Invalid form input");
			}
		}
	}

	protected internal const string ALLOW = "ALLOW";

	protected internal const string DENY = "DENY";

	protected internal const string PARENT_NAME = "PARENT_NAME";

	protected internal const string ENABLED = "ENABLED";

	protected Guid _templateUid;

	protected Guid _copyTemplateUid;

	protected SecurityTemplatesDataSet _template;

	protected PSErrorID _error;

	protected string _errEnum = string.Empty;

	protected XmlGrid idGrdCatPerms;

	protected XmlGrid idGrdGlobalPerms;

	protected bool _create;

	protected bool _hideCopy;

	protected int _orgOrdinal;

	protected DropDownList idDdlTemplateList;

	protected PlaceHolder CatPermGrid;

	protected PlaceHolder GlobalPermGrid;

	protected Label idDdlTemplateList_Label;

	protected HtmlInputHidden idXmlTemplate;

	protected HtmlInputHidden idXmlCategoryPermissions;

	protected HtmlInputHidden idXmlGlobalPermissions;

	protected SecurityTemplatesDataSet.SecurityTemplatesRow templateInfo;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyTemplate;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	protected SecurityTemplatesDataSet.SecurityTemplatesRow TemplateInfo
	{
		get
		{
			if (templateInfo == null)
			{
				templateInfo = _template.SecurityTemplates.FindByWSEC_TMPL_UID(_templateUid);
			}
			return templateInfo;
		}
	}

	protected string TemplateXml
	{
		get
		{
			if (_template == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_template.SecurityTemplates.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string GlobalPermissionXml
	{
		get
		{
			if (_template == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_template.GlobalPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string PermissionXml
	{
		get
		{
			if (_template == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_template.CategoryPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	private XmlGridStructure CatPermsGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridTextColumn value = new XmlGridTextColumn("WSEC_FEA_ACT_NAME", PJUtility.GetLocalizedString("ADMIN_GROUPS_NAME_LBL"), "WSEC_FEA_ACT_NAME", editable: false, isFiller: true, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ALLOW", PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL"), "ALLOW", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			XmlGridCheckboxColumn xmlGridCheckboxColumn2 = new XmlGridCheckboxColumn("DENY", PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL"), "DENY", editable: true, base.PjContext);
			xmlGridCheckboxColumn2.SuperEditable = true;
			XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("ENABLED", "", "ENABLED", base.PjContext);
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridStructure.KeyColumn = "WSEC_FEA_ACT_UID";
			xmlGridStructure.Columns.Add(xmlGridImageColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn2);
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			xmlGridStructure.GroupDisplayColumn = "WSEC_FEA_ACT_NAME";
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	private XmlGridStructure GlobalPermsGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridTextColumn value = new XmlGridTextColumn("WSEC_FEA_ACT_NAME", PJUtility.GetLocalizedString("ADMIN_GROUPS_NAME_LBL"), "WSEC_FEA_ACT_NAME", editable: false, isFiller: true, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ALLOW", PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL"), "ALLOW", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			XmlGridCheckboxColumn xmlGridCheckboxColumn2 = new XmlGridCheckboxColumn("DENY", PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL"), "DENY", editable: true, base.PjContext);
			xmlGridCheckboxColumn2.SuperEditable = true;
			XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("ENABLED", "", "ENABLED", base.PjContext);
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridStructure.KeyColumn = "WSEC_FEA_ACT_UID";
			xmlGridStructure.Columns.Add(xmlGridImageColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn2);
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			xmlGridStructure.GroupDisplayColumn = "WSEC_FEA_ACT_NAME";
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		try
		{
			InitGlobals();
			InitControls();
			AddClientIdReferences();
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (allErrors[i].ErrId == PSErrorID.GeneralInvalidObject)
				{
					_error = PSErrorID.GeneralInvalidObject;
					_errEnum = allErrors[i].ErrId.ToString();
					break;
				}
			}
		}
		LogUserEngagement("AddModifyTemplate");
	}

	protected void InitGlobals()
	{
		_create = string.IsNullOrEmpty(((Page)(object)this).Request["templateUid"]);
		if (!string.IsNullOrEmpty(base.PjContext.Request.Form["idCopyTemplateUid"]))
		{
			_copyTemplateUid = new Guid(base.PjContext.Request.Form["idCopyTemplateUid"]);
			_template = base.PjContext.PSI.SecurityWebService.ReadTemplate(_copyTemplateUid);
			_templateUid = new Guid(base.PjContext.Request.Form["idTemplateUid"]);
			SecurityTemplatesDataSet.SecurityTemplatesRow securityTemplatesRow = _template.SecurityTemplates[0];
			securityTemplatesRow.WSEC_TMPL_UID = _templateUid;
			securityTemplatesRow.WSEC_TMPL_NAME = base.PjContext.Request.Form["idTemplateName"];
			securityTemplatesRow.WSEC_TMPL_DESC = base.PjContext.Request.Form["idTemplateDesc"];
			foreach (SecurityTemplatesDataSet.CategoryPermissionsRow row in _template.CategoryPermissions.Rows)
			{
				row.WSEC_TMPL_UID = _templateUid;
			}
			{
				foreach (SecurityTemplatesDataSet.GlobalPermissionsRow row2 in _template.GlobalPermissions.Rows)
				{
					row2.WSEC_TMPL_UID = _templateUid;
				}
				return;
			}
		}
		if (_create)
		{
			_template = new SecurityTemplatesDataSet();
			SecurityTemplatesDataSet.SecurityTemplatesRow securityTemplatesRow2 = _template.SecurityTemplates.NewSecurityTemplatesRow();
			_templateUid = PSUtility.NewSequentialUid();
			securityTemplatesRow2.WSEC_TMPL_NAME = "";
			securityTemplatesRow2.WSEC_TMPL_DESC = "";
			securityTemplatesRow2.WSEC_TMPL_UID = _templateUid;
			_template.SecurityTemplates.Rows.Add(securityTemplatesRow2);
		}
		else
		{
			_templateUid = new Guid(((Page)(object)this).Request["templateUid"]);
			_template = base.PjContext.PSI.SecurityWebService.ReadTemplate(_templateUid);
		}
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYTEMPLATE");
		InitCatPermsGrid();
		InitGlobalPermsGrid();
		InitTemplateDropDownList();
		idDdlTemplateList_Label.AccessKey = "Y";
		idDdlTemplateList.SelectedValue = Guid.Empty.ToString();
		idXmlTemplate.Value = TemplateXml;
		idXmlTemplate.ClientIDMode = ClientIDMode.Static;
		idXmlCategoryPermissions.Value = PermissionXml;
		idXmlCategoryPermissions.ClientIDMode = ClientIDMode.Static;
		idXmlGlobalPermissions.Value = GlobalPermissionXml;
		idXmlGlobalPermissions.ClientIDMode = ClientIDMode.Static;
	}

	protected void InitCatPermsGrid()
	{
		if (idGrdCatPerms == null)
		{
			idGrdCatPerms = new XmlGrid("idGrdCatPerms");
		}
		if (!CatPermGrid.Controls.Contains(idGrdCatPerms))
		{
			CatPermGrid.Controls.Add(idGrdCatPerms);
		}
		PermissionDataSet permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadCategoryPermissions();
		DataColumn dataColumn = new DataColumn("ALLOW", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("DENY", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("PARENT_NAME", typeof(string), "Parent.WSEC_FEA_ACT_NAME");
		permissionDataSet.Actions.Columns.Add(dataColumn);
		AddEnabledColumn(permissionDataSet);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdCatPerms.GridStructure = CatPermsGridStruct;
			idGrdCatPerms.HeaderStyle.Height = new Unit(22);
		}
		idGrdCatPerms.DataSource = permissionDataSet.Actions;
		idGrdCatPerms.AllowSorting = false;
		idGrdCatPerms.AllowPaging = false;
		idGrdCatPerms.BackImageUrl = "";
		idGrdCatPerms.DataBind();
	}

	protected void InitGlobalPermsGrid()
	{
		if (idGrdGlobalPerms == null)
		{
			idGrdGlobalPerms = new XmlGrid("idGrdGlobalPerms");
		}
		if (!GlobalPermGrid.Controls.Contains(idGrdGlobalPerms))
		{
			GlobalPermGrid.Controls.Add(idGrdGlobalPerms);
		}
		PermissionDataSet permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadGlobalPermissions();
		permissionDataSet.Features.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
		permissionDataSet.Actions.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
		DataColumn dataColumn = new DataColumn("ALLOW", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("DENY", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("PARENT_NAME", typeof(string), "Parent.WSEC_FEA_ACT_NAME");
		permissionDataSet.Actions.Columns.Add(dataColumn);
		AddEnabledColumn(permissionDataSet);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdGlobalPerms.GridStructure = GlobalPermsGridStruct;
			idGrdGlobalPerms.HeaderStyle.Height = new Unit(22);
		}
		idGrdGlobalPerms.DataSource = permissionDataSet.Actions.DefaultView.ToTable();
		idGrdGlobalPerms.AllowSorting = false;
		idGrdGlobalPerms.AllowPaging = false;
		idGrdGlobalPerms.BackImageUrl = "";
		idGrdGlobalPerms.DataBind();
	}

	protected void InitTemplateDropDownList()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = base.PjContext.PSI.SecurityWebService.ReadTemplateList();
		if (securityTemplatesDataSet.SecurityTemplates.Rows.Count == 0)
		{
			_hideCopy = true;
			return;
		}
		SecurityTemplatesDataSet.SecurityTemplatesRow securityTemplatesRow = securityTemplatesDataSet.SecurityTemplates.NewSecurityTemplatesRow();
		securityTemplatesRow.WSEC_TMPL_NAME = PJUtility.GetLocalizedString("ADMIN_ADDMODIFYTEMPLATE_SELECT_TEMPLATE");
		securityTemplatesRow.WSEC_TMPL_UID = Guid.Empty;
		securityTemplatesDataSet.SecurityTemplates.AddSecurityTemplatesRow(securityTemplatesRow);
		idDdlTemplateList.DataSource = securityTemplatesDataSet;
		idDdlTemplateList.DataMember = "SecurityTemplates";
		idDdlTemplateList.DataTextField = "WSEC_TMPL_NAME";
		idDdlTemplateList.DataValueField = "WSEC_TMPL_UID";
		idDdlTemplateList.DataBind();
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(idGrdGlobalPerms);
		AddClientIDReference(idGrdCatPerms);
		AddClientIDReference(idDdlTemplateList);
		AddClientIDReference(idXmlTemplate);
		AddClientIDReference(idXmlCategoryPermissions);
		AddClientIDReference(idXmlGlobalPermissions);
	}

	private void AddEnabledColumn(PermissionDataSet ds)
	{
		DataColumn dataColumn = new DataColumn("ENABLED", typeof(string));
		dataColumn.DefaultValue = "";
		ds.Actions.Columns.Add(dataColumn);
		_orgOrdinal = dataColumn.Ordinal;
	}

	protected override string ProcessCallback(string arg)
	{
		return new AddModifyTemplatePageCallBack().ProcessCallBack(arg);
	}
}
