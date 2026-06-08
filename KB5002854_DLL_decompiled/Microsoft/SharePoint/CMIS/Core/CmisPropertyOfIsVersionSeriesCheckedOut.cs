using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfIsVersionSeriesCheckedOut : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.isVersionSeriesCheckedOut.ToString();

	public override string DisplayName => enumPropertiesDocument.isVersionSeriesCheckedOut.ToString();

	public override string QueryName => enumPropertiesDocument.isVersionSeriesCheckedOut.ToString();

	public CmisPropertyOfIsVersionSeriesCheckedOut(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfIsVersionSeriesCheckedOut(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373778u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfIsVersionSeriesCheckedOut::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		object[] array = new object[1];
		if (val.File != null && val.File.CheckedOutByUser != null)
		{
			array[0] = true;
		}
		else
		{
			array[0] = false;
		}
		return array;
	}
}
