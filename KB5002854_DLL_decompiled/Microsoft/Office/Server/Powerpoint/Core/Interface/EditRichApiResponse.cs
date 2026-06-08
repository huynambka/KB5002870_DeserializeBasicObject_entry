using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class EditRichApiResponse : OutEditParams
{
	public int StatusCode;

	public string[] Headers;

	public string Body;
}
