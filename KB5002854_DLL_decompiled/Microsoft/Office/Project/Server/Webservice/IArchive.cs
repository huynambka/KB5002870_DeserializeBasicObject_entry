using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Archive")]
public interface IArchive
{
	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives all projects that have changed since last archive")]
	[RequiresFarmAdmin]
	void QueueArchiveProjects();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Create a project version in the versions store")]
	[RequiresFarmAdmin]
	Guid QueueArchiveProject(Guid jobUID, Guid projectUID, Guid archivedProjectUID, string versionDescription, int retentionPolicy, bool permanentArchive);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores a project from backup")]
	[RequiresFarmAdmin]
	void QueueRestoreProject(Guid jobUID, Guid projectUID, Guid versionUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Deletes a project from archive", "CustomPermissions")]
	void QueueDeleteArchivedProject(Guid jobUID, Guid projectUID, Guid archiveUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Reads Versioned Projects from the Version Store.", true, new string[] { "CleanupProjectServerDatabase" }, IsReadOnlySafeMethod = true)]
	ArchivedProjectsDataSet ReadArchivedProjectsList();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Reads a list of projects that have a project specific retention policy.", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	ProjectArchiveRetentionDataSet ReadProjectArchiveRetentionSetting();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Reads the backup schedule.", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	ArchiveScheduleDataSet ReadArchiveSchedule();

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates the backup schedule.")]
	[RequiresFarmAdmin]
	void UpdateArchiveSchedule(ArchiveScheduleDataSet scheduleDataSet);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives resource related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveResources(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores resource related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreResources(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives custom fields related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveCustomFields(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores custom fields related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreCustomFields(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives system settings related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveSystemSettings(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores system settings related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreSystemSettings(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives categories related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveCategories(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores categories related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreCategories(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives views related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveViews(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores views related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreViews(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Archives global project related tables.")]
	[RequiresFarmAdmin]
	void QueueArchiveGlobalProject(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Restores global project related tables.")]
	[RequiresFarmAdmin]
	void QueueRestoreGlobalProject(Guid jobUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Executes scheduled backups if it is time.")]
	[RequiresFarmAdmin]
	void QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode opCode);
}
