using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfCheckinComment : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.checkinComment.ToString();

	public override string DisplayName => enumPropertiesDocument.checkinComment.ToString();

	public override string QueryName => enumPropertiesDocument.checkinComment.ToString();

	public CmisPropertyOfCheckinComment(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfCheckinComment(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373786u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfCheckinComment::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] value = base.GetValue();
		if (value != null)
		{
			return value;
		}
		string text = null;
		SPFileVersion val = null;
		checked
		{
			if (base.TargetListItemVersion != null)
			{
				SPFile file = base.TargetListItemVersion.ListItem.File;
				if (file == null)
				{
					return null;
				}
				val = file.Versions.GetVersionFromID(base.TargetListItemVersion.VersionId);
				if (val == null && base.TargetListItemVersion.IsCurrentVersion)
				{
					text = base.TargetListItemVersion["_CheckinComment"].ToString();
					int num = text.IndexOf('#');
					text = ((num != -1 && num != text.Length - 1) ? text.Substring(num + 1) : "");
					return new object[1] { text };
				}
			}
			else if (base.TargetListItem != null)
			{
				SPFile file2 = base.TargetListItem.File;
				if (file2 == null)
				{
					return null;
				}
				if (((SPBaseCollection)file2.Versions).Count < 1)
				{
					return null;
				}
				val = file2.Versions[((SPBaseCollection)file2.Versions).Count - 1];
			}
			if (val == null)
			{
				return null;
			}
			text = val.CheckInComment;
			return new string[1] { text };
		}
	}
}
