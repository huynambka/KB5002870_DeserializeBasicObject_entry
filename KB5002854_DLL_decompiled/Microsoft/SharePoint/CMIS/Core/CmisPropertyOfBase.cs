using System;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public abstract class CmisPropertyOfBase : ICmisProperty, ICmisPropertyReadable
{
	protected string localNameField;

	protected string queryNameField;

	protected string displayNameField;

	protected SPListItem targetListItemField;

	protected SPListItemVersion targetListItemVersionField;

	public virtual string LocalName
	{
		get
		{
			return localNameField;
		}
		set
		{
			localNameField = value;
		}
	}

	public virtual string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public virtual string QueryName
	{
		get
		{
			return queryNameField;
		}
		set
		{
			queryNameField = value;
		}
	}

	public SPListItem TargetListItem
	{
		get
		{
			return targetListItemField;
		}
		set
		{
			targetListItemField = value;
			targetListItemVersionField = null;
			if (targetListItemField != null)
			{
				if (targetListItemField.File != null)
				{
					targetListItemVersionField = targetListItemField.Versions[0];
				}
				else
				{
					targetListItemVersionField = null;
				}
			}
		}
	}

	public SPListItemVersion TargetListItemVersion
	{
		get
		{
			return targetListItemVersionField;
		}
		set
		{
			targetListItemVersionField = value;
			targetListItemField = null;
			if (targetListItemVersionField != null)
			{
				targetListItemField = targetListItemVersionField.ListItem;
			}
		}
	}

	public cmisProperty OriginalCmisObject { get; set; }

	protected CmisPropertyOfBase(SPListItem item)
	{
		TargetListItem = item;
	}

	protected CmisPropertyOfBase(SPListItemVersion version)
	{
		TargetListItemVersion = version;
	}

	public abstract void Update(bool isCreatingObject);

	public virtual void Update()
	{
		Update(isCreatingObject: false);
	}

	public virtual object[] GetValue()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (OriginalCmisObject == null && TargetListItemVersion == null && TargetListItem == null)
		{
			ULS.SendTraceTag(373779u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "BothOriginalCmisObjectAndTargetListItemIsNull. Throwing.");
			throw new InvalidArgumentException(QueryName, CMISResourcesHelper.GetResourceString("BothOriginalCmisObjectAndTargetListItemIsNull"));
		}
		object[] result = null;
		if (OriginalCmisObject != null)
		{
			localNameField = OriginalCmisObject.localName;
			displayNameField = OriginalCmisObject.displayName;
			PropertyInfo property = ((object)OriginalCmisObject).GetType().GetProperty("value");
			object value = property.GetValue(OriginalCmisObject, null);
			if (value == null)
			{
				result = null;
			}
			if (value != null)
			{
				result = ((Array)value).Cast<object>().ToArray();
			}
		}
		return result;
	}
}
