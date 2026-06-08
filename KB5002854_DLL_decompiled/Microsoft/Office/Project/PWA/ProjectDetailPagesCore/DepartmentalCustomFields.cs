using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal sealed class DepartmentalCustomFields
{
	private DepartmentalCustomFields()
	{
	}

	public static string GetDepartmentalFilteringStartupScript(ICustomFieldInformation cfInformation, bool hideByDefault, string[] containingElements, string[] validators)
	{
		if (cfInformation == null || !cfInformation.RequiresFiltering || string.IsNullOrEmpty(cfInformation.DepartmentUid))
		{
			return string.Empty;
		}
		string departmentUid = cfInformation.DepartmentUid;
		GetScriptCommandFormats(out var addContainingElemFormat, out var addValidatorCtrlFormat, out var customFieldFormat, hideByDefault);
		StringBuilder stringBuilder = new StringBuilder();
		AddScriptCommandsForItems(stringBuilder, customFieldFormat, StringToArray(cfInformation.CustomFieldGuid), departmentUid);
		AddScriptCommandsForItems(stringBuilder, addContainingElemFormat, containingElements, departmentUid);
		AddScriptCommandsForItems(stringBuilder, addValidatorCtrlFormat, validators, departmentUid);
		return stringBuilder.ToString();
	}

	private static string[] StringToArray(string stringData)
	{
		if (string.IsNullOrEmpty(stringData))
		{
			return null;
		}
		return new string[1] { stringData };
	}

	private static void AddScriptCommandsForItems(StringBuilder scriptContents, string scriptFormat, string[] itemIds, string deptId)
	{
		if (itemIds != null)
		{
			foreach (string text in itemIds)
			{
				scriptContents.AppendFormat(CultureInfo.InvariantCulture, scriptFormat, new object[2] { text, deptId });
			}
		}
	}

	private static void GetScriptCommandFormats(out string addContainingElemFormat, out string addValidatorCtrlFormat, out string customFieldFormat, bool hideByDefault)
	{
		addContainingElemFormat = "DepartmentalCF.AddContainingElemById(\"{0}\",\"{1}\");";
		addValidatorCtrlFormat = "DepartmentalCF.AddValidatorCtrlById(\"{0}\",\"{1}\");";
		if (hideByDefault)
		{
			addContainingElemFormat += "CtrlMgmt_HideElem(\"{0}\");";
			addValidatorCtrlFormat += "CtrlMgmt_DisableValidator(\"{0}\");";
			customFieldFormat = "DepartmentalCF.AddCustomField(\"{0}\",\"{1}\",1);";
		}
		else
		{
			customFieldFormat = "DepartmentalCF.AddCustomField(\"{0}\",\"{1}\",0);";
		}
	}

	public static string GetDepartmentChangeScript(string deptIdScript)
	{
		return "DepartmentalCF.SetDepartment(" + deptIdScript + ");";
	}
}
