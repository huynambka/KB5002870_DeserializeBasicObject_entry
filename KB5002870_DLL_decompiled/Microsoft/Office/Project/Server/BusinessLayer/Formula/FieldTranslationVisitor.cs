using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FieldTranslationVisitor : StandardVisitor
{
	private const string fieldPrefix = "MSPJ{0}";

	private IPlatformContext platformContext;

	private List<Guid> entityList;

	private Guid entityUid;

	internal FieldTranslationVisitor(IPlatformContext platformContext, List<Guid> entityList, Guid entityUid)
	{
		this.platformContext = platformContext;
		this.entityList = entityList;
		this.entityUid = entityUid;
	}

	internal override Expression VisitFieldExpression(FieldExpression expression)
	{
		FieldInfo fieldInfo = expression.FieldInfo;
		string name = fieldInfo.Name;
		if (string.IsNullOrEmpty(name))
		{
			throw new EnterpriseCustomFieldNotFoundException(name);
		}
		int num = -1;
		int num2 = 0;
		Guid guid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
		Guid guid2 = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);
		Guid guid3 = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);
		Guid item = entityUid;
		int lCID = platformContext.LCID;
		string[] array = FindBuiltInField(expression.FieldInfo.Name, entityUid, lCID);
		if (array.Length == 0)
		{
			if (entityUid == guid)
			{
				array = FindBuiltInField(expression.FieldInfo.Name, guid3, lCID);
				if (array.Length > 0)
				{
					item = guid3;
				}
			}
			else if (entityUid == guid3 || entityUid == guid2)
			{
				array = FindBuiltInField(expression.FieldInfo.Name, guid, lCID);
				if (array.Length > 0)
				{
					item = guid;
				}
			}
		}
		if (0 < array.Length)
		{
			num2 = entityList.IndexOf(item);
			if (-1 == num2)
			{
				throw new EntityNotFoundException(name, entityUid);
			}
			Microsoft.Office.Project.Server.Library.PropertyCollection properties = EntityCollection.Entities[num2].Properties;
			int num3 = 0;
			int num4 = array.Length;
			while (num == -1 && num3 < num4)
			{
				string text = array[num3];
				if (!string.IsNullOrEmpty(text))
				{
					num = FindFieldInPropCollection(text, properties);
				}
				num3++;
			}
			if (-1 == num)
			{
				throw new EntityPropertyNotFoundException(name);
			}
			if (P11FieldInfo.IsP11EnterpriseCustomField(num))
			{
				throw new UseOfP11PropertyException(name);
			}
		}
		if (-1 == num)
		{
			CustomFieldDataSet customFieldDataSet = platformContext.Dal.Operational.CustomField.ReadCustomFields(new string[1] { expression.FieldInfo.Name });
			if (customFieldDataSet == null)
			{
				throw new EnterpriseCustomFieldNotFoundException(name);
			}
			num = FindFieldInEnterpriseFieldCollection(customFieldDataSet, entityUid);
			if (-1 == num)
			{
				if (entityUid == guid)
				{
					num = FindFieldInEnterpriseFieldCollection(customFieldDataSet, guid3);
					if (num != -1)
					{
						item = guid3;
					}
				}
				else if (entityUid == guid3)
				{
					num = FindFieldInEnterpriseFieldCollection(customFieldDataSet, guid);
					if (num != -1)
					{
						item = guid;
					}
				}
				if (num == -1)
				{
					throw new EnterpriseCustomFieldNotFoundException(expression.FieldInfo.Name);
				}
				num2 = entityList.IndexOf(item);
			}
		}
		num = FilterFreeformFields(num);
		string name2 = $"MSPJ{num}";
		expression.UpdateFieldInfo(new FieldInfo(fieldInfo.EntityId, num, fieldInfo.Name, fieldInfo.Formula));
		return new FieldExpression(name2, num2, num);
	}

	private int FilterFreeformFields(int propId)
	{
		return propId switch
		{
			188744968 => 188744967, 
			188744964 => 188744966, 
			188744963 => 188744965, 
			_ => propId, 
		};
	}

	private string[] FindBuiltInField(string fieldName, Guid entityUid, int lcid)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		if (Guid.Empty == entityUid)
		{
			throw new ArgumentException("entityUid");
		}
		DataSet dataSet = platformContext.Dal.Operational.CustomField.ReadBuiltInFields(lcid, entityUid, fieldName);
		int count = dataSet.Tables[0].Rows.Count;
		if (0 < count)
		{
			string[] array = new string[count];
			int num = 0;
			{
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					array[num++] = row[0] as string;
				}
				return array;
			}
		}
		return new string[0];
	}

	private int FindFieldInEnterpriseFieldCollection(CustomFieldDataSet cfds, Guid entityUid)
	{
		if (cfds.CustomFields.Rows.Count == 0)
		{
			return -1;
		}
		if (cfds.CustomFields.Rows.Count == 1)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfds.CustomFields[0];
			if (!entityUid.Equals(customFieldsRow.MD_ENT_TYPE_UID))
			{
				return -1;
			}
			return customFieldsRow.MD_PROP_ID;
		}
		foreach (CustomFieldDataSet.CustomFieldsRow row in cfds.CustomFields.Rows)
		{
			if (this.entityUid == row.MD_ENT_TYPE_UID)
			{
				return row.MD_PROP_ID;
			}
		}
		return -1;
	}

	private int FindFieldInPropCollection(string fieldName, Microsoft.Office.Project.Server.Library.PropertyCollection propertyCollection)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		if (propertyCollection == null)
		{
			throw new ArgumentNullException("propertyCollection");
		}
		foreach (Property item in propertyCollection)
		{
			if (item.DatabaseColumnName == fieldName)
			{
				if (WinProjProjectData.IsScheduledBaselineProperty(item.WinprojPid))
				{
					return WinProjProjectData.ConvertBaselineScheduledPidToFreeform(item.WinprojPid);
				}
				return item.WinprojPid;
			}
		}
		IWinProjProjectData winProjProjectData = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
		int baselinePropertyPid = winProjProjectData.GetBaselinePropertyPid(platformContext.Dal, fieldName);
		if (baselinePropertyPid != -1)
		{
			return baselinePropertyPid;
		}
		fieldName = winProjProjectData.GetBaselineScheduledFromEstimateField(platformContext.Dal, fieldName);
		return winProjProjectData.GetBaselinePropertyPid(platformContext.Dal, fieldName);
	}
}
