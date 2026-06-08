using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class MiniCheckKeySet
{
	public byte[] CurrentPublicKey { get; set; }

	public int CurrentPublicKeySize { get; set; }

	public byte[] OldPublicKey { get; set; }

	public int OldPublicKeySize { get; set; }

	public string LogString()
	{
		return string.Format("CurrentPublicKey:{0},CurrentPublicKeySize:{1},OldPublicKey:{2},OldPublicKeySize:{3}", (CurrentPublicKey == null) ? "null" : Convert.ToBase64String(CurrentPublicKey), CurrentPublicKeySize, (OldPublicKey == null) ? "null" : Convert.ToBase64String(OldPublicKey), OldPublicKeySize);
	}
}
