using System;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPQuery))]
internal class SPQueryWrapper : SPWrapperBase<SPQuery>, ISPQuery
{
	public bool AllowIncrementalResults
	{
		get
		{
			return Get<bool>(null, "AllowIncrementalResults");
		}
		set
		{
			Set(value, null, "AllowIncrementalResults");
		}
	}

	public bool AutoHyperlink
	{
		get
		{
			return Get<bool>(null, "AutoHyperlink");
		}
		set
		{
			Set(value, null, "AutoHyperlink");
		}
	}

	public DateTime CalendarDate
	{
		get
		{
			return Get<DateTime>(null, "CalendarDate");
		}
		set
		{
			Set(value, null, "CalendarDate");
		}
	}

	public bool DatesInUtc
	{
		get
		{
			return Get<bool>(null, "DatesInUtc");
		}
		set
		{
			Set(value, null, "DatesInUtc");
		}
	}

	public bool ExpandRecurrence
	{
		get
		{
			return Get<bool>(null, "ExpandRecurrence");
		}
		set
		{
			Set(value, null, "ExpandRecurrence");
		}
	}

	public bool ExpandUserField
	{
		get
		{
			return Get<bool>(null, "ExpandUserField");
		}
		set
		{
			Set(value, null, "ExpandUserField");
		}
	}

	public ISPFolder Folder
	{
		get
		{
			return GetWrapper<ISPFolder, SPFolder>(null, null, "Folder");
		}
		set
		{
			SetWrapper<ISPFolder, SPFolder>(value, null, null, "Folder");
		}
	}

	public bool IncludeAllUserPermissions
	{
		get
		{
			return Get<bool>(null, "IncludeAllUserPermissions");
		}
		set
		{
			Set(value, null, "IncludeAllUserPermissions");
		}
	}

	public bool IncludeAttachmentUrls
	{
		get
		{
			return Get<bool>(null, "IncludeAttachmentUrls");
		}
		set
		{
			Set(value, null, "IncludeAttachmentUrls");
		}
	}

	public bool IncludeAttachmentVersion
	{
		get
		{
			return Get<bool>(null, "IncludeAttachmentVersion");
		}
		set
		{
			Set(value, null, "IncludeAttachmentVersion");
		}
	}

	public bool IncludeMandatoryColumns
	{
		get
		{
			return Get<bool>(null, "IncludeMandatoryColumns");
		}
		set
		{
			Set(value, null, "IncludeMandatoryColumns");
		}
	}

	public bool IncludePermissions
	{
		get
		{
			return Get<bool>(null, "IncludePermissions");
		}
		set
		{
			Set(value, null, "IncludePermissions");
		}
	}

	public bool IndividualProperties
	{
		get
		{
			return Get<bool>(null, "IndividualProperties");
		}
		set
		{
			Set(value, null, "IndividualProperties");
		}
	}

	public bool ItemIdQuery
	{
		get
		{
			return Get<bool>(null, "ItemIdQuery");
		}
		set
		{
			Set(value, null, "ItemIdQuery");
		}
	}

	public string Joins
	{
		get
		{
			return Get<string>(null, "Joins");
		}
		set
		{
			Set(value, null, "Joins");
		}
	}

	public int MeetingInstanceId
	{
		get
		{
			return Get<int>(null, "MeetingInstanceId");
		}
		set
		{
			Set(value, null, "MeetingInstanceId");
		}
	}

	public string Method
	{
		get
		{
			return Get<string>(null, "Method");
		}
		set
		{
			Set(value, null, "Method");
		}
	}

	public string ProjectedFields
	{
		get
		{
			return Get<string>(null, "ProjectedFields");
		}
		set
		{
			Set(value, null, "ProjectedFields");
		}
	}

	public string Query
	{
		get
		{
			return Get<string>(null, "Query");
		}
		set
		{
			Set(value, null, "Query");
		}
	}

	public SPQueryThrottleOption QueryThrottleMode
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return Get<SPQueryThrottleOption>(null, "QueryThrottleMode");
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Set<SPQueryThrottleOption>(value, null, "QueryThrottleMode");
		}
	}

	public bool RecurrenceOrderBy
	{
		get
		{
			return Get<bool>(null, "RecurrenceOrderBy");
		}
		set
		{
			Set(value, null, "RecurrenceOrderBy");
		}
	}

	public ResourceHandle ResourceHandle { get; set; }

	public uint RowLimit
	{
		get
		{
			return Get<uint>(null, "RowLimit");
		}
		set
		{
			Set(value, null, "RowLimit");
		}
	}

	public string ViewAttributes
	{
		get
		{
			return Get<string>(null, "ViewAttributes");
		}
		set
		{
			Set(value, null, "ViewAttributes");
		}
	}

	public string ViewFields
	{
		get
		{
			return Get<string>(null, "ViewFields");
		}
		set
		{
			Set(value, null, "ViewFields");
		}
	}

	public bool ViewFieldsOnly
	{
		get
		{
			return Get<bool>(null, "ViewFieldsOnly");
		}
		set
		{
			Set(value, null, "ViewFieldsOnly");
		}
	}

	public string ViewXml
	{
		get
		{
			return Get<string>(null, "ViewXml");
		}
		set
		{
			Set(value, null, "ViewXml");
		}
	}

	public SPQueryWrapper(SPQuery underlying, ISelma selma)
		: base(underlying, selma)
	{
	}
}
