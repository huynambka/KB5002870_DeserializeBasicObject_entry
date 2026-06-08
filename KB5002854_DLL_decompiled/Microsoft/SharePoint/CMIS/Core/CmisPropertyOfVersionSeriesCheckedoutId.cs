using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfVersionSeriesCheckedoutId : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.versionSeriesCheckedOutId.ToString();

	public override string DisplayName => enumPropertiesDocument.versionSeriesCheckedOutId.ToString();

	public override string QueryName => enumPropertiesDocument.versionSeriesCheckedOutId.ToString();

	public CmisPropertyOfVersionSeriesCheckedoutId(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfVersionSeriesCheckedoutId(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373785u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfVersionSeriesCheckedOutId::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		return new object[1] { "" };
	}
}
