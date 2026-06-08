using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class AddModifyCategoryPageCallBack : PJServerCallBack
{
	private Guid _categoryUid;

	private Guid[] _categoriesToDelete;

	private SecurityCategoriesDataSet _category;

	private bool _create;

	protected override void ProcessRequest()
	{
		base.Error = 0;
		base.Message = "Success";
		PJContext.Current.TryPSITag(1593621u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			ExtractFormValues();
			if (_categoriesToDelete != null)
			{
				psi.SecurityWebService.DeleteCategories(_categoriesToDelete);
			}
			else if (_create)
			{
				psi.SecurityWebService.CreateCategories(_category);
			}
			else
			{
				psi.SecurityWebService.SetCategories(_category);
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AppendErrorList(err.GetAllErrors());
		}, () => false);
	}

	private void ExtractFormValues()
	{
		try
		{
			string inputAsString = GetInputAsString("idCategoriesToDelete");
			PopulateCategoriesToDelete(inputAsString);
			if (_categoriesToDelete != null)
			{
				return;
			}
			string inputAsString2 = GetInputAsString("idCategoryUid");
			string inputAsString3 = GetInputAsString("idCategoryName");
			string inputAsString4 = GetInputAsString("idCategoryDesc");
			string inputAsString5 = GetInputAsString("idUserPermissionsXml");
			string inputAsString6 = GetInputAsString("idGroupPermissionsXml");
			string inputAsString7 = GetInputAsString("idUsersAndGroups");
			string inputAsString8 = GetInputAsString("idProjects");
			string inputAsString9 = GetInputAsString("idResources");
			string inputAsString10 = GetInputAsString("idViewsXml");
			string inputAsString11 = GetInputAsString("idProjectRules");
			string inputAsString12 = GetInputAsString("idResourceRules");
			string inputAsString13 = GetInputAsString("idCreate");
			string inputAsString14 = GetInputAsString("idGroupGuids");
			_categoryUid = new Guid(inputAsString2);
			_create = inputAsString13 == true.ToString();
			_category = new SecurityCategoriesDataSet();
			SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = _category.SecurityCategories.NewSecurityCategoriesRow();
			securityCategoriesRow.WSEC_CAT_UID = _categoryUid;
			securityCategoriesRow.WSEC_CAT_NAME = inputAsString3;
			securityCategoriesRow.WSEC_CAT_DESC = inputAsString4;
			_category.SecurityCategories.AddSecurityCategoriesRow(securityCategoriesRow);
			_category.UserPermissions.ReadXml(new StringReader(inputAsString5));
			_category.GroupPermissions.ReadXml(new StringReader(inputAsString6));
			_category.SecurityCategoryObjects.ReadXml(new StringReader(inputAsString10));
			_category.AcceptChanges();
			PopulateUsersAndGroups(_categoryUid, inputAsString7, inputAsString14);
			PopulateObjects(_categoryUid, PSSecurityObjectType.Project, inputAsString8);
			PopulateObjects(_categoryUid, PSSecurityObjectType.Resource, inputAsString9);
			PopulateRules(_categoryUid, PSSecurityObjectType.Project, inputAsString11);
			PopulateRules(_categoryUid, PSSecurityObjectType.Resource, inputAsString12);
			_category.AcceptChanges();
			if (!_create)
			{
				return;
			}
			for (int i = 0; i < _category.Tables.Count; i++)
			{
				for (int j = 0; j < _category.Tables[i].Rows.Count; j++)
				{
					_category.Tables[i].Rows[j].AcceptChanges();
					_category.Tables[i].Rows[j].SetAdded();
				}
			}
		}
		catch (Exception ex)
		{
			throw new ArgumentException(ex.Message + "Invalid form input");
		}
	}

	private void PopulateCategoriesToDelete(string categoriesToDelete)
	{
		if (categoriesToDelete != null)
		{
			string[] array = categoriesToDelete.Split(',');
			_categoriesToDelete = new Guid[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref _categoriesToDelete[i];
				reference = new Guid(array[i]);
			}
		}
	}

	private void PopulateUsersAndGroups(Guid categoryUid, string usersAndGroups, string groupUids)
	{
		if (string.IsNullOrEmpty(usersAndGroups))
		{
			return;
		}
		string[] array = usersAndGroups.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (groupUids.Contains(array[i]))
			{
				SecurityCategoriesDataSet.GroupRelationsRow groupRelationsRow = _category.GroupRelations.NewGroupRelationsRow();
				groupRelationsRow.WSEC_CAT_UID = categoryUid;
				groupRelationsRow.WSEC_GRP_UID = new Guid(array[i]);
				_category.GroupRelations.AddGroupRelationsRow(groupRelationsRow);
			}
			else
			{
				SecurityCategoriesDataSet.UserRelationsRow userRelationsRow = _category.UserRelations.NewUserRelationsRow();
				userRelationsRow.WSEC_CAT_UID = categoryUid;
				userRelationsRow.RES_UID = new Guid(array[i]);
				_category.UserRelations.AddUserRelationsRow(userRelationsRow);
			}
		}
	}

	private void PopulateObjects(Guid categoryUid, Guid objTypeUid, string objects)
	{
		if (!string.IsNullOrEmpty(objects))
		{
			string[] array = objects.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				SecurityCategoriesDataSet.SecurityCategoryObjectsRow securityCategoryObjectsRow = _category.SecurityCategoryObjects.NewSecurityCategoryObjectsRow();
				securityCategoryObjectsRow.WSEC_CAT_UID = categoryUid;
				securityCategoryObjectsRow.WSEC_OBJ_TYPE_UID = objTypeUid;
				securityCategoryObjectsRow.WSEC_OBJ_UID = new Guid(array[i]);
				_category.SecurityCategoryObjects.AddSecurityCategoryObjectsRow(securityCategoryObjectsRow);
			}
		}
	}

	private void PopulateRules(Guid categoryUid, Guid objTypeUid, string rules)
	{
		if (!string.IsNullOrEmpty(rules))
		{
			string[] array = rules.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				SecurityCategoriesDataSet.SecurityCategoryRulesRow securityCategoryRulesRow = _category.SecurityCategoryRules.NewSecurityCategoryRulesRow();
				securityCategoryRulesRow.WSEC_CAT_UID = categoryUid;
				securityCategoryRulesRow.WSEC_OBJ_TYPE_UID = objTypeUid;
				securityCategoryRulesRow.WSEC_OBJ_RULE_TYPE = int.Parse(array[i], Thread.CurrentThread.CurrentCulture);
				_category.SecurityCategoryRules.AddSecurityCategoryRulesRow(securityCategoryRulesRow);
			}
		}
	}
}
