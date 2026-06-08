using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfVersionSeriesId : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.versionSeriesId.ToString();

	public override string DisplayName => enumPropertiesDocument.versionSeriesId.ToString();

	public override string QueryName => enumPropertiesDocument.versionSeriesId.ToString();

	public CmisPropertyOfVersionSeriesId(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfVersionSeriesId(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373788u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfVersionSeriesId::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = null;
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.File == null)
		{
			return new string[1] { "" };
		}
		return new string[1] { ((SPItem)val).ID.ToString(CultureInfo.CurrentCulture) };
	}
}
