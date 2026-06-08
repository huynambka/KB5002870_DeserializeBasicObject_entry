using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class EditRichApiRequest : InEditParams
{
	public string CustomData;

	public string Method;

	public string PathAndQuery;

	public string[] Headers;

	public string Body;

	public int AppPermission;

	public int RequestFlags;

	public string SolutionId;

	public string InstanceId;

	public string MarketplaceType;
}
