using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

internal sealed class IndexImportLocator : IIndexImportLocator
{
	private readonly ILogFront log;

	private readonly IStorage storage;

	private readonly bool importIndex;

	private readonly bool rethrowScanException;

	private readonly string indexSystem;

	public IndexImportLocator(IStorage storage, string indexSystem, string indexCell, bool importIndex, bool rethrowScanException)
	{
		log = LoggingUtils.GetLoggerFront((LogCategory)0, indexSystem, indexCell);
		this.indexSystem = indexSystem;
		this.importIndex = importIndex;
		this.rethrowScanException = rethrowScanException;
		this.storage = storage;
	}

	public StoragePath DecideImportDirectory(StoragePath target)
	{
		log.TraceTag(6956105u, "DecideImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportLocator.cs", 35).Edge().Medium("Decide import directory for {0}", new object[1] { target });
		if (!importIndex && storage.ExistsDirectory(target))
		{
			return null;
		}
		StoragePath parent = target.Parent;
		if (!storage.ExistsDirectory(parent))
		{
			return null;
		}
		log.TraceTag(6903694u, "DecideImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportLocator.cs", 51).Edge().Medium("Directory {0} not found, checking for renames, Import {1}", new object[2] { target, importIndex });
		try
		{
			List<IStorageInfo> source = (from x in storage.Scan(parent, true)
				where x.Directory
				select x).ToList();
			log.TraceTag(6903695u, "DecideImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportLocator.cs", 57).Edge().Medium("Considering directories {0}", new object[1] { string.Join(",", source.Select((IStorageInfo d) => d.Path)) });
			StoragePath val;
			if (importIndex)
			{
				source = source.Where((IStorageInfo d) => storage.ExistsDirectory(d.Path.Append("Journal"))).ToList();
				Func<IStorageInfo, bool> predicate = (IStorageInfo d) => (d.Path.Name.IndexOf(indexSystem, StringComparison.InvariantCulture) > -1 || d.Path.Name == "importindex") && d.Path.Name.IndexOf("corrupted", StringComparison.InvariantCulture) == -1;
				if (!source.Any(predicate))
				{
					return null;
				}
				source = source.Where(predicate).ToList();
				val = (from d in source
					orderby d.ModifiedTime descending
					select d.Path).FirstOrDefault();
			}
			else
			{
				string replicaMatch = MatchReplicaDirectories(target.Name);
				val = source.Select((IStorageInfo d) => d.Path).FirstOrDefault((StoragePath d) => Regex.Match(d.Name, replicaMatch).Success) ?? source.Select((IStorageInfo d) => d.Path).FirstOrDefault((StoragePath d) => d.Name == "importindex");
			}
			if (val != null)
			{
				log.TraceTag(6903696u, "DecideImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportLocator.cs", 94).Edge().Medium("Decided on directory " + val.Path, new object[0]);
				if (val.Path == target.Path)
				{
					return null;
				}
			}
			return val;
		}
		catch (IOException ex)
		{
			log.TraceTag(6903697u, "DecideImportDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportLocator.cs", 109).Edge().Monitorable("Unable to scan {0}. Exception: {1}", new object[2] { parent, ex });
			if (rethrowScanException)
			{
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
			return null;
		}
	}

	internal static string MatchReplicaDirectories(string input)
	{
		string input2 = Regex.Escape(input);
		string text = Regex.Replace(input2, "\\\\\\.\\d*\\\\\\.(\\d*)$", "\\.\\d*\\.$1");
		return "^" + text + "$";
	}
}
