using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
public class CredentialFieldSection : UserControl
{
	protected SPGridView targetAppFieldGridView;

	protected static string FirstFieldId => "FieldValue0";

	protected int FieldNumber
	{
		get
		{
			return (int)ViewState["FieldNumber"];
		}
		set
		{
			ViewState["FieldNumber"] = value;
		}
	}

	protected int[] MaskedFieldIndexes
	{
		get
		{
			return (int[])ViewState["MaskedFields"];
		}
		set
		{
			ViewState["MaskedFields"] = value;
		}
	}

	protected int[] CertificateFieldIndexes
	{
		get
		{
			return (int[])ViewState["CertificateFields"];
		}
		set
		{
			ViewState["CertificateFields"] = value;
		}
	}

	protected IList<TargetApplicationField> FieldList
	{
		get
		{
			return (IList<TargetApplicationField>)ViewState["FieldList"];
		}
		set
		{
			ViewState["FieldList"] = value;
		}
	}

	protected void ValidateMaskedFieldlValue(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		List<int> list = new List<int>(MaskedFieldIndexes);
		List<int> list2 = new List<int>();
		string text = null;
		string text2 = null;
		bool flag = true;
		bool flag2 = false;
		StringBuilder stringBuilder = new StringBuilder(200);
		for (int i = 0; i < FieldNumber; i++)
		{
			flag = true;
			text = base.Request.Form["FieldValue" + i];
			if (list.Contains(i))
			{
				i++;
				text2 = base.Request.Form["FieldValue" + i];
				if (!text.Equals(text2, StringComparison.Ordinal))
				{
					flag = false;
					flag2 = true;
					list2.Add(i);
				}
			}
			stringBuilder.Append("var warning");
			stringBuilder.Append(i);
			stringBuilder.Append("=document.getElementById(\"");
			stringBuilder.Append("Warning");
			stringBuilder.Append(i);
			stringBuilder.Append("\");");
			stringBuilder.Append("if (warning");
			stringBuilder.Append(i);
			stringBuilder.Append("!=null) warning");
			stringBuilder.Append(i);
			stringBuilder.Append(".style.display = '");
			if (flag)
			{
				stringBuilder.Append("none");
			}
			stringBuilder.Append("';");
		}
		SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "__initial", stringBuilder.ToString());
		args.IsValid = !flag2;
	}

	protected void ValidateFieldsValue(object sender, ServerValidateEventArgs args)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		list.Add("CER");
		list.Add("PFX");
		List<string> list2 = list;
		ValidateMaskedFieldlValue(sender, args);
		if (CertificateFieldIndexes == null)
		{
			return;
		}
		HttpFileCollection files = base.Request.Files;
		int count = files.Count;
		if (count != CertificateFieldIndexes.Length)
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_CertificateMissing"));
		}
		for (int i = 0; i < count; i++)
		{
			HttpPostedFile httpPostedFile = files[i];
			string text = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".", StringComparison.OrdinalIgnoreCase) + 1).ToUpper(CultureInfo.InvariantCulture);
			if (text == null || !list2.Contains(text))
			{
				throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_InvalidCertificateFile"));
			}
		}
	}

	internal void InitializeGridView(IList<TargetApplicationField> fieldList)
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Invalid comparison between Unknown and I4
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		if (fieldList == null)
		{
			throw new ArgumentNullException("fieldList");
		}
		if (fieldList.Count == 0)
		{
			throw new ArgumentException("Field number cannot be 0.");
		}
		Type typeFromHandle = typeof(string);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", typeFromHandle);
		dataTable.Columns.Add("IsMasked", typeFromHandle);
		dataTable.Columns.Add("Value", typeFromHandle);
		dataTable.Columns.Add("textBoxID", typeFromHandle);
		dataTable.Columns.Add("warningID", typeFromHandle);
		dataTable.Columns.Add("title", typeFromHandle);
		dataTable.Columns.Add("credentialType", typeFromHandle);
		int num = 0;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (TargetApplicationField field in fieldList)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = SPHttpUtility.HtmlEncode(field.Name);
			dataRow["IsMasked"] = (field.IsMasked ? "Password" : "Text");
			dataRow["textBoxID"] = "FieldValue" + num;
			dataRow["warningID"] = "Warning" + num;
			dataRow["title"] = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_CredentialFieldTitle"), new object[1] { field.Name }));
			dataRow["credentialType"] = ((object)field.CredentialType).ToString();
			SetFieldValueColumnValue(dataRow, num++);
			dataTable.Rows.Add(dataRow);
			if ((int)field.CredentialType == 7)
			{
				list2.Add(num - 1);
			}
			if (field.IsMasked)
			{
				list.Add(num - 1);
				dataRow = dataTable.NewRow();
				dataRow["Name"] = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ConfirmFieldLabel"), new object[1] { field.Name }));
				dataRow["IsMasked"] = "Password";
				dataRow["textBoxID"] = "FieldValue" + num;
				dataRow["warningID"] = "Warning" + num;
				dataRow["title"] = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_CredentialFieldTitle"), new object[1] { field.Name }));
				dataRow["credentialType"] = ((object)field.CredentialType).ToString();
				SetFieldValueColumnValue(dataRow, num++);
				dataTable.Rows.Add(dataRow);
			}
		}
		FieldNumber = dataTable.Rows.Count;
		int[] array = new int[list.Count];
		list.CopyTo(array);
		MaskedFieldIndexes = array;
		if (list2.Count > 0)
		{
			int[] array2 = new int[list2.Count];
			list2.CopyTo(array2);
			CertificateFieldIndexes = array2;
		}
		DataView dataSource = new DataView(dataTable);
		((BaseDataBoundControl)(object)targetAppFieldGridView).DataSource = dataSource;
		((Control)(object)targetAppFieldGridView).DataBind();
	}

	private void SetFieldValueColumnValue(DataRow row, int count)
	{
		if (Page.IsPostBack)
		{
			row["Value"] = base.Request.Form["FieldValue" + count];
		}
		else
		{
			row["Value"] = string.Empty;
		}
	}

	internal string[] GetFieldValues()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		int index = 0;
		List<string> list = new List<string>();
		string empty = string.Empty;
		List<int> list2 = null;
		List<int> list3 = null;
		if (MaskedFieldIndexes != null)
		{
			list2 = new List<int>(MaskedFieldIndexes);
		}
		if (CertificateFieldIndexes != null)
		{
			list3 = new List<int>(CertificateFieldIndexes);
		}
		for (int i = 0; i < FieldNumber; i++)
		{
			if (list2.Contains(i))
			{
				continue;
			}
			if (list3 != null && list3.Contains(i))
			{
				if (base.Request.Files == null || base.Request.Files[index] == null)
				{
					throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_CertificateMissing"));
				}
				empty = ConvertStreamToString(base.Request.Files[index++].InputStream);
			}
			else
			{
				empty = base.Request.Form["FieldValue" + i];
				empty = (string.IsNullOrEmpty(empty) ? string.Empty : empty.Trim());
			}
			list.Add(empty);
		}
		return list.ToArray();
	}

	protected string GetFieldType(object container)
	{
		string text = null;
		if (IsCertificateTypeCredentials(container))
		{
			return "hidden";
		}
		return (string)DataBinder.Eval(container, "IsMasked");
	}

	protected bool IsCertificateTypeCredentials(object container)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		string value = (string)DataBinder.Eval(container, "credentialType");
		if (string.IsNullOrEmpty(value))
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_CredentialTypePropertyMissing"));
		}
		SecureStoreCredentialType val = (SecureStoreCredentialType)Enum.Parse(typeof(SecureStoreCredentialType), value);
		if ((int)val == 7)
		{
			result = true;
		}
		return result;
	}

	private static string ConvertStreamToString(Stream inputFileStream)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		num = Convert.ToInt32(inputFileStream.Length);
		byte[] array = new byte[num];
		if (inputFileStream.Read(array, 0, num) == 0)
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_InvalidCertificateFile"));
		}
		return Convert.ToBase64String(array);
	}
}
