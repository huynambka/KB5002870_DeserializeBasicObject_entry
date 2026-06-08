using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfBaseTypeId : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.baseTypeId.ToString();

	public override string DisplayName => enumPropertiesDocument.baseTypeId.ToString();

	public override string QueryName => enumPropertiesDocument.baseTypeId.ToString();

	public CmisPropertyOfBaseTypeId(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfBaseTypeId(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373772u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOdBaseTypeId::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		string[] array = new string[1];
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.File != null)
		{
			array[0] = "cmis:document";
		}
		else if (val.Folder != null)
		{
			array[0] = "cmis:folder";
		}
		else
		{
			array[0] = "";
		}
		return array;
	}
}
