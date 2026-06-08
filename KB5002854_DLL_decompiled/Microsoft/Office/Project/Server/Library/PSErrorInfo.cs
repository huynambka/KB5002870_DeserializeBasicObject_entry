using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class PSErrorInfo
{
	private PSErrorID errId;

	private Guid errUid;

	private string errName;

	private string[] errAttrs;

	private string[] errAttrNames;

	public PSErrorID ErrId => errId;

	public Guid ErrUid => errUid;

	public string ErrName => errName;

	public string[] ErrorAttributes => errAttrs;

	internal PSErrorInfo(PSErrorID errId, Guid errUid, string errName, string[] errAttrNames, string[] errAttrs)
	{
		this.errId = errId;
		this.errUid = errUid;
		this.errName = errName;
		this.errAttrNames = errAttrNames;
		this.errAttrs = errAttrs;
	}

	public string[] ErrorAttributeNames()
	{
		return (string[])errAttrNames.Clone();
	}
}
