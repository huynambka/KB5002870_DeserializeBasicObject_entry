using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{85614AD4-7A40-49E0-B272-6D1807DBFCC6}", ValueObject = true, Name = "EncryptionOption")]
[SubsetCallableType]
public class EncryptionOption
{
	private byte[] _key;

	[ClientCallable]
	public byte[] AES256CBCKey
	{
		get
		{
			return _key;
		}
		set
		{
			if (value.Length != 32)
			{
				throw new ArgumentOutOfRangeException();
			}
			_key = value;
		}
	}
}
