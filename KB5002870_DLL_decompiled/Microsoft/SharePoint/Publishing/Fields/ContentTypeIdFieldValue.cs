using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentTypeIdFieldValue : SPFieldMultiColumnValue
{
	private const int NumberOfFields = 2;

	public bool IsEmpty => string.IsNullOrEmpty(((SPFieldMultiColumnValue)this)[1]);

	public SPContentTypeId Id => new SPContentTypeId(((SPFieldMultiColumnValue)this)[1]);

	internal string StoredName => ((SPFieldMultiColumnValue)this)[0];

	public ContentTypeIdFieldValue()
		: base(2)
	{
	}

	public ContentTypeIdFieldValue(string value)
		: base(value)
	{
	}

	public ContentTypeIdFieldValue(SPContentType contentType)
		: base(2)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		((SPFieldMultiColumnValue)this)[1] = ((object)contentType.Id/*cast due to .constrained prefix*/).ToString();
		((SPFieldMultiColumnValue)this)[0] = contentType.Name;
	}
}
