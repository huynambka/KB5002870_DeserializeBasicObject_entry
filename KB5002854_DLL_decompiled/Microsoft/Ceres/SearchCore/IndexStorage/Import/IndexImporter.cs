using System;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

internal sealed class IndexImporter : IIndexImporter
{
	private readonly ILogFront log;

	private readonly IStorage storage;

	public IndexImporter(IStorage storage, string indexSystem, string indexCell)
	{
		log = LoggingUtils.GetLoggerFront((LogCategory)0, indexSystem, indexCell);
		this.storage = storage;
	}

	public void ImportDirectory(StoragePath source, StoragePath target)
	{
		try
		{
			log.TraceTag(6903690u, "ImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImporter.cs", 26).Edge().Medium("Importing {0} to {1}", new object[2] { source, target });
			if (storage.ExistsDirectory(target))
			{
				StoragePath val = target.Parent.Append(target.Name + ".old");
				if (storage.ExistsDirectory(val))
				{
					log.TraceTag(6903691u, "ImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImporter.cs", 33).Edge().High("Deleting exisiting old directory {0}", new object[1] { val });
					storage.DeleteDirectoryOrRenameIfCorrupted(val);
				}
				log.TraceTag(6903692u, "ImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImporter.cs", 38).Edge().High("Moving exisiting directory {0} to {1}", new object[2] { target, val });
				storage.MoveDirectory(target, val);
			}
			storage.MoveDirectory(source, target);
		}
		catch (IOException ex)
		{
			log.TraceTag(6903693u, "ImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImporter.cs", 47).Edge().Monitorable("Unable to move {0} to {1}, Exception: {2}", new object[3] { source, target, ex });
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
	}
}
