using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.SiteHealth;

[ScriptType("SP.SiteHealth.SiteHealthSummary", ServerTypeId = "{9b6a775c-ee99-4df4-b251-3e004216d5b0}")]
public sealed class SiteHealthSummary : ClientObject
{
	[Remote]
	public int FailedErrorCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FailedErrorCount");
			return (int)((ClientObject)this).ObjectData.Properties["FailedErrorCount"];
		}
	}

	[Remote]
	public int FailedWarningCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FailedWarningCount");
			return (int)((ClientObject)this).ObjectData.Properties["FailedWarningCount"];
		}
	}

	[Remote]
	public int PassedCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PassedCount");
			return (int)((ClientObject)this).ObjectData.Properties["PassedCount"];
		}
	}

	[Remote]
	public IList<SiteHealthResult> Results
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Results");
			return (IList<SiteHealthResult>)((ClientObject)this).ObjectData.Properties["Results"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SiteHealthSummary(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "FailedErrorCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FailedErrorCount"] = reader.ReadInt32();
			break;
		case "FailedWarningCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FailedWarningCount"] = reader.ReadInt32();
			break;
		case "PassedCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PassedCount"] = reader.ReadInt32();
			break;
		case "Results":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Results"] = reader.ReadList<SiteHealthResult>();
			break;
		}
		return flag;
	}
}
