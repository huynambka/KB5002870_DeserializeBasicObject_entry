using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class SharedRemoteServiceLocationInfo
{
	[DataMember]
	public Guid? LatestRevisionIdGuid { get; set; }

	[DataMember]
	public uint LatestRevisionIdExtension { get; set; }

	[DataMember]
	public byte[] SerializedKnowledge { get; set; }

	[DataMember]
	public string ServerId { get; set; }

	[DataMember]
	public string ClusterId { get; set; }

	[DataMember]
	public string SessionId { get; set; }

	[DataMember(Order = 2)]
	public string BackupServerId { get; set; }

	[DataMember(Order = 2)]
	public string BackupSessionId { get; set; }

	[DataMember]
	public AppEnvironment Environment { get; set; }

	[DataMember(Order = 4)]
	public DateTime? LastModified { get; set; }

	public static SharedRemoteServiceLocationInfo Empty => new SharedRemoteServiceLocationInfo(null, null, null, null, null);

	public SharedRemoteServiceLocationInfo()
	{
	}

	public SharedRemoteServiceLocationInfo(string serverId, string clusterId, string sessionId, string backupServerId, string backupSessionId, AppEnvironment environment, Guid? latestRevisionIdGuid, uint latestRevisionIdExtension, byte[] serializedKnowledge, DateTime? lastModified)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ServerId = serverId;
		ClusterId = clusterId;
		SessionId = sessionId;
		BackupServerId = backupServerId;
		BackupSessionId = backupSessionId;
		Environment = environment;
		LatestRevisionIdGuid = latestRevisionIdGuid;
		LatestRevisionIdExtension = latestRevisionIdExtension;
		SerializedKnowledge = serializedKnowledge;
		LastModified = lastModified;
	}

	public SharedRemoteServiceLocationInfo(string clusterId, string serverId, string sessionId, string backupServerId, string backupSessionId)
		: this(serverId, clusterId, sessionId, backupServerId, backupSessionId, AApplication.GetCurrentEnvironment(), null, 0u, null, null)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	public SharedRemoteServiceLocationInfo(SharedRemoteServiceLocationInfo other)
		: this(other.ServerId, other.ClusterId, other.SessionId, other.BackupServerId, other.BackupSessionId, other.Environment, other.LatestRevisionIdGuid, other.LatestRevisionIdExtension, other.SerializedKnowledge, other.LastModified)
	{
	}//IL_0020: Unknown result type (might be due to invalid IL or missing references)


	public override string ToString()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "[Server: {0}] [Cluster: {1}] [Session: {2}] [BackupServer: {3}] [BackupSession: {4}] [Environment: {5}]", ServerId, ClusterId, SessionId, BackupServerId, BackupSessionId, Environment);
	}
}
