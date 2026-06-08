using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ItemPickerExtendedData
{
	private string primaryColumnName;

	private bool usesFileBackedMetadataCatalog;

	private string entityName;

	private string entityNamespace;

	private string systemInstanceName;

	private bool fillDefaultSecondaryColumns;

	private string[] secondaryColumnNames;

	public string PrimaryColumnName
	{
		get
		{
			return primaryColumnName;
		}
		set
		{
			primaryColumnName = value;
		}
	}

	public bool UsesFileBackedMetadataCatalog
	{
		get
		{
			return usesFileBackedMetadataCatalog;
		}
		set
		{
			usesFileBackedMetadataCatalog = value;
		}
	}

	public string EntityName
	{
		get
		{
			return entityName;
		}
		set
		{
			entityName = value;
		}
	}

	public string EntityNamespace
	{
		get
		{
			return entityNamespace;
		}
		set
		{
			entityNamespace = value;
		}
	}

	public string SystemInstanceName
	{
		get
		{
			return systemInstanceName;
		}
		set
		{
			systemInstanceName = value;
		}
	}

	public bool FillDefaultSecondaryColumns
	{
		get
		{
			return fillDefaultSecondaryColumns;
		}
		set
		{
			fillDefaultSecondaryColumns = value;
		}
	}

	public string[] GetSecondaryColumnNames()
	{
		if (secondaryColumnNames == null && fillDefaultSecondaryColumns)
		{
			IMetadataCatalog val = (usesFileBackedMetadataCatalog ? BdcClientUtil.GetFileBackedMetadataCatalog(SPContext.Current.Web) : BdcClientUtil.MetadataCatalog);
			IEntity entity = val.GetEntity(entityNamespace, entityName);
			IFieldCollection fields = entity.GetDefaultSpecificFinderView().Fields;
			secondaryColumnNames = new string[((IReadOnlyCollection<IField>)(object)fields).Count];
			for (int i = 0; i < ((IReadOnlyCollection<IField>)(object)fields).Count; i++)
			{
				secondaryColumnNames[i] = ((IReadOnlyCollection<IField>)(object)fields)[i].Name;
			}
		}
		return secondaryColumnNames;
	}

	public void SetSecondaryColumnNames(string[] columnNames)
	{
		secondaryColumnNames = columnNames;
	}
}
