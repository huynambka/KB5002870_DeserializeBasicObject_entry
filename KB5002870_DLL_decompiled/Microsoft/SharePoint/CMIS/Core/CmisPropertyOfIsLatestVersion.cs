using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfIsLatestVersion : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.isLatestVersion.ToString();

	public override string DisplayName => enumPropertiesDocument.isLatestVersion.ToString();

	public override string QueryName => enumPropertiesDocument.isLatestVersion.ToString();

	public CmisPropertyOfIsLatestVersion(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfIsLatestVersion(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373782u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfIsLatestVersion::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = null;
		if (base.TargetListItemVersion != null)
		{
			return new object[1] { base.TargetListItemVersion.IsCurrentVersion };
		}
		return new object[1] { "" };
	}
}
