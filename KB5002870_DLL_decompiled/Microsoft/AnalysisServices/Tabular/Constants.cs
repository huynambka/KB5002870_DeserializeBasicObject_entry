namespace Microsoft.AnalysisServices.Tabular;

internal static class Constants
{
	internal static class Savepoints
	{
		internal const string Synced = "Synced";

		internal const string SyncedMostRecent = "SyncedMostRecent";

		internal const string Modified = "Modified";

		internal const string BeginTransaction = "BeginTransaction";
	}

	internal static class CompatibilityLevel
	{
		internal const int Unknown = -2;

		internal const int Unbound = -1;

		internal const int Default = 1200;

		internal const int Latest = 1200;
	}

	internal static class JsonApiSerializationOptions
	{
		internal static SerializeOptions ObjectWithDescendants
		{
			get
			{
				SerializeOptions serializeOptions = new SerializeOptions();
				serializeOptions.IgnoreTimestamps = true;
				serializeOptions.IgnoreInferredObjects = true;
				serializeOptions.IgnoreInferredProperties = true;
				serializeOptions.SplitMultilineStrings = true;
				return serializeOptions;
			}
		}

		internal static SerializeOptions TopLevelObjectOnly
		{
			get
			{
				SerializeOptions serializeOptions = new SerializeOptions();
				serializeOptions.IgnoreTimestamps = true;
				serializeOptions.IgnoreInferredObjects = true;
				serializeOptions.IgnoreInferredProperties = true;
				serializeOptions.IgnoreChildren = true;
				return serializeOptions;
			}
		}
	}

	internal static class JsonApiDeserializationOptions
	{
		internal static DeserializeOptions ObjectWithDescendants
		{
			get
			{
				DeserializeOptions deserializeOptions = new DeserializeOptions();
				deserializeOptions.PartitionsMergedWithTable = false;
				return deserializeOptions;
			}
		}

		internal static DeserializeOptions TopLevelObjectOnly
		{
			get
			{
				DeserializeOptions deserializeOptions = new DeserializeOptions();
				deserializeOptions.PartitionsMergedWithTable = false;
				return deserializeOptions;
			}
		}
	}

	internal static class JsonApi
	{
		public const string ObjectTag = "object";

		public const string ObjectsTag = "objects";

		public const string ParentObjectTag = "parentObject";

		public const string DatabaseTag = "database";

		public const string FileTag = "file";

		public const string FolderTag = "folder";

		public const string PasswordTag = "password";

		public const string DbStorageLocationTag = "dbStorageLocation";

		public const string ApplyCompressionTag = "applyCompression";

		public const string AllowOverwriteTag = "allowOverwrite";

		public const string ReadWriteModeTag = "readWriteMode";

		public const string TypeTag = "type";

		public const string MaxParallelismTag = "maxParallelism";

		public const string OperationsTag = "operations";

		public const string OverridesTag = "overrides";

		public const string ScopeTag = "scope";

		public const string OriginalObjectTag = "originalObject";

		public const string DataSourcesTag = "dataSources";

		public const string ColumnsTag = "columns";

		public const string PartitionsTag = "partitions";

		public const string SourceTag = "source";

		public const string SourcesTag = "sources";

		public const string TargetTag = "target";

		public const string SynchronizeSecurityTag = "synchronizeSecurity";

		public const string CreateCommandTag = "create";

		public const string CreateOrReplaceCommandTag = "createOrReplace";

		public const string AlterCommandTag = "alter";

		public const string DeleteCommandTag = "delete";

		public const string RefreshCommandTag = "refresh";

		public const string SequenceCommandTag = "sequence";

		public const string BackupCommandTag = "backup";

		public const string RestoreCommandTag = "restore";

		public const string AttachCommandTag = "attach";

		public const string DetachCommandTag = "detach";

		public const string SynchronizeCommandTag = "synchronize";

		public const string MergePartitionsCommandTag = "mergePartitions";

		public const string CreateCommandNameInSchema = "Create";

		public const string CreateOrReplaceCommandNameInSchema = "CreateOrReplace";

		public const string AlterCommandNameInSchema = "Alter";

		public const string DeleteCommandNameInSchema = "Delete";

		public const string RefreshCommandNameInSchema = "Refresh";

		public const string SequenceCommandNameInSchema = "Sequence";

		public const string BackupCommandNameInSchema = "Backup";

		public const string RestoreCommandNameInSchema = "Restore";

		public const string AttachCommandNameInSchema = "Attach";

		public const string DetachCommandNameInSchema = "Detach";

		public const string SynchronizeCommandNameInSchema = "Synchronize";

		public const string MergePartitionsCommandNameInSchema = "MergePartitions";
	}
}
