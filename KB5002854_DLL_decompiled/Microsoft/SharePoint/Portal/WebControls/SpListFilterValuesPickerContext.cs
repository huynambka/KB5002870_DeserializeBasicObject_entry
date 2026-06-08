using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SpListFilterValuesPickerContext : ListFilterValuesPickerUIContextBase
{
	private string listUrl;

	private Guid valueFieldGuid;

	private Guid descriptionFieldGuid;

	private Guid viewGuid;

	public string ListUrl
	{
		get
		{
			return listUrl;
		}
		set
		{
			listUrl = value;
		}
	}

	public Guid ViewGuid
	{
		get
		{
			return viewGuid;
		}
		set
		{
			viewGuid = value;
		}
	}

	public Guid ValueFieldGuid
	{
		get
		{
			return valueFieldGuid;
		}
		set
		{
			valueFieldGuid = value;
		}
	}

	public Guid DescriptionFieldGuid
	{
		get
		{
			return descriptionFieldGuid;
		}
		set
		{
			descriptionFieldGuid = value;
		}
	}
}
