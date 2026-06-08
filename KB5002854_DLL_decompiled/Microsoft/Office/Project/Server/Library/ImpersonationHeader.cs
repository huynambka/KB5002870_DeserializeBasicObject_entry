using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Library;

[DataContract]
public class ImpersonationHeader
{
	public const string HeaderName = "ImpersonationHeader";

	public const string HeaderNamespace = "http://Microsoft.Office.Project.Server";

	[DataMember]
	public Guid UserUid { get; private set; }

	public ImpersonationHeader(Guid userUid)
	{
		UserUid = userUid;
	}

	public static string SerializeToString(ImpersonationHeader header)
	{
		return DataContractHelper.SerializeToString(header);
	}

	public static ImpersonationHeader DeserializeFromString(string serialized)
	{
		return DataContractHelper.DeserializeFromString<ImpersonationHeader>(serialized);
	}
}
