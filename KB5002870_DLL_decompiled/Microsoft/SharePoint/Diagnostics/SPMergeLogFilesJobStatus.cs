using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("56A4BB78-1327-4bbb-AAE3-11CDE35F9C56")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMergeLogFilesJobStatus : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_folder = Guid.Empty;

	[Persisted]
	private ULSLogFileProcessor.FilterDefinition m_filter;

	public Guid Folder
	{
		get
		{
			return m_folder;
		}
		set
		{
			m_folder = value;
		}
	}

	public ULSLogFileProcessor.FilterDefinition Filter
	{
		get
		{
			return m_filter;
		}
		set
		{
			m_filter = value;
		}
	}
}
