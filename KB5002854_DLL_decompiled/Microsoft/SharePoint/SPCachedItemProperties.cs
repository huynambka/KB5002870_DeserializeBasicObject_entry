using System;

namespace Microsoft.SharePoint;

internal sealed class SPCachedItemProperties
{
	internal delegate object GetFieldValueCallback(Guid fieldId);

	internal delegate void SetFieldValueCallback(Guid fieldId, object value);

	private GetFieldValueCallback getCallback;

	private SetFieldValueCallback setCallback;

	internal object this[Guid fieldId]
	{
		get
		{
			return getCallback(fieldId);
		}
		set
		{
			setCallback(fieldId, value);
		}
	}

	internal SPCachedItemProperties(GetFieldValueCallback getCallback, SetFieldValueCallback setCallback)
	{
		this.getCallback = getCallback;
		this.setCallback = setCallback;
	}
}
