using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ResultItemTypePipeBind : SPCmdletPipeBind<ResultItemType>
{
	private int? id;

	private ResultItemType pipedObject;

	public ResultItemTypePipeBind(string value)
	{
		try
		{
			id = Convert.ToInt32(value);
		}
		catch (FormatException)
		{
			id = null;
		}
		catch (OverflowException)
		{
			id = null;
		}
	}

	public ResultItemTypePipeBind(ResultItemType inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(ResultItemType type)
	{
		id = type.ID;
		pipedObject = type;
	}

	public override ResultItemType Read()
	{
		return pipedObject;
	}

	public ResultItemType Read(ISearchSiteAdministrationServiceApplication searchApp, SearchObjectOwner owner)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (pipedObject != null)
		{
			id = pipedObject.ID;
		}
		if (searchApp == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ResultItemTypeManager val = new ResultItemTypeManager(searchApp);
		ResultItemType val2 = null;
		if (id.HasValue)
		{
			val2 = val.GetResultItemTypeByID(id.Value, owner);
			if (val2 == null)
			{
				throw new SPCmdletPipeBindException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2715), new object[1] { id.Value }));
			}
		}
		return val2;
	}
}
