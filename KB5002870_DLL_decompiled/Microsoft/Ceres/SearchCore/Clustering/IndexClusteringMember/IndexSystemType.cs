using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

[DataContract]
[Serializable]
public enum IndexSystemType
{
	Unknown,
	FastServer,
	GraphServer
}
